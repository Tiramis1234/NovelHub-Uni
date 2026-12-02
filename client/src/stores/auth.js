import { defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { authApi } from '@/api';
import { configureAuth } from '@/api/client';
import { readJson, writeJson } from '@/utils/storage';
import router from '@/router';

const KEY = 'novelhub.session';

/**
 * Session = { token, expiresAt, user }. Stored in localStorage (see CLAUDE.md for the XSS trade-off).
 * Expired sessions are dropped on load; a 401 from the API logs the user out.
 */
export const useAuthStore = defineStore('auth', () => {
  const session = ref(loadSession());

  const user = computed(() => session.value?.user ?? null);
  const token = computed(() => session.value?.token ?? null);
  const isAuthenticated = computed(() => !!session.value);

  function loadSession() {
    const saved = readJson(KEY, null);
    if (!saved?.token || !saved?.expiresAt) return null;
    return new Date(saved.expiresAt) > new Date() ? saved : null;
  }

  function setSession(response) {
    session.value = { token: response.token, expiresAt: response.expiresAt, user: response.user };
    writeJson(KEY, session.value);
  }

  async function login(credentials) {
    setSession(await authApi.login(credentials));
  }

  async function register(data) {
    setSession(await authApi.register(data));
  }

  function logout({ expired = false } = {}) {
    session.value = null;
    writeJson(KEY, null);
    const route = router.currentRoute.value;
    if (route.meta.requiresAuth || expired) {
      router.push({ name: 'login', query: { redirect: route.fullPath, ...(expired ? { expired: '1' } : {}) } });
    }
  }

  /** Verifies the stored token on startup (user deleted, key rotated, ...). */
  async function refreshUser() {
    if (!session.value) return;
    try {
      const me = await authApi.me();
      session.value = { ...session.value, user: me };
      writeJson(KEY, session.value);
    } catch {
      /* 401 is handled by onUnauthorized; network errors keep the session */
    }
  }

  configureAuth({
    getToken: () => token.value,
    onUnauthorized: () => {
      if (session.value) logout({ expired: true });
    },
  });

  return { user, token, isAuthenticated, login, register, logout, refreshUser };
});
