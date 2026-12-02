<template>
  <AuthCard title="Witaj ponownie" subtitle="Zaloguj się, aby wrócić do swojej biblioteki.">
    <p v-if="route.query.expired" class="notice" role="status">Sesja wygasła. Zaloguj się ponownie.</p>
    <p v-if="formError" class="alert" role="alert">{{ formError }}</p>

    <form class="form" novalidate @submit.prevent="submit">
      <BaseInput v-model="login" label="Nazwa użytkownika lub e-mail" :icon="UserRound" autocomplete="username" :error="touched && !login.trim() ? 'Podaj nazwę użytkownika lub e-mail.' : null" />
      <BaseInput v-model="password" label="Hasło" type="password" :icon="Lock" autocomplete="current-password" :error="touched && !password ? 'Podaj hasło.' : null" />
      <BaseButton type="submit" block size="lg" :loading="busy">Zaloguj się</BaseButton>
    </form>

    <p class="switch">Nie masz konta? <RouterLink :to="{ name: 'register', query: route.query.redirect ? { redirect: route.query.redirect } : {} }">Załóż je</RouterLink></p>
    <p class="demo text-muted">Konto demo: <code>demo</code> / <code>Demo1234</code></p>
  </AuthCard>
</template>

<script setup>
import { ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { Lock, UserRound } from 'lucide-vue-next';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';
import AuthCard from '@/components/layout/AuthCard.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseInput from '@/components/ui/BaseInput.vue';

const route = useRoute();
const router = useRouter();
const auth = useAuthStore();
const toast = useToastStore();

const login = ref('');
const password = ref('');
const touched = ref(false);
const busy = ref(false);
const formError = ref(null);

async function submit() {
  touched.value = true;
  formError.value = null;
  if (!login.value.trim() || !password.value) return;
  busy.value = true;
  try {
    await auth.login({ login: login.value.trim(), password: password.value });
    toast.success(`Witaj, ${auth.user.username}!`);
    router.replace(safeRedirect(route.query.redirect));
  } catch (e) {
    formError.value = e.message;
  } finally {
    busy.value = false;
  }
}

/** Only allow in-app paths as redirect targets. */
function safeRedirect(value) {
  return typeof value === 'string' && value.startsWith('/') && !value.startsWith('//') ? value : '/';
}
</script>

<style scoped lang="scss">
.form { display: flex; flex-direction: column; gap: var(--space-4); }
.switch { text-align: center; a { color: var(--accent-text); font-weight: 600; } }
.demo { text-align: center; font-size: 0.85rem; code { padding: 1px 6px; border-radius: 4px; background: var(--surface-2); } }
.alert { padding: var(--space-3) var(--space-4); border-radius: var(--radius-md); background: var(--danger-bg); color: var(--danger); font-weight: 500; }
.notice { padding: var(--space-3) var(--space-4); border-radius: var(--radius-md); background: var(--surface-2); color: var(--text-muted); }
</style>
