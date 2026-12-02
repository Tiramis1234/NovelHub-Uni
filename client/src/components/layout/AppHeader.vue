<template>
  <header class="header" :class="{ 'header--hidden': hidden }">
    <div class="header__inner container">
      <RouterLink to="/" class="logo" aria-label="NovelHub – strona główna">
        <img src="@/assets/logo.png" alt="" width="32" height="32" />
        <span class="logo__text">Novel<span class="gradient-text">Hub</span></span>
      </RouterLink>

      <nav class="nav" aria-label="Główna nawigacja">
        <RouterLink to="/" class="nav__link" exact-active-class="is-active">Główna</RouterLink>
        <RouterLink to="/series" class="nav__link" active-class="is-active">Katalog</RouterLink>
        <RouterLink v-if="auth.isAuthenticated" to="/library" class="nav__link" active-class="is-active">Biblioteka</RouterLink>
      </nav>

      <div class="header__search">
        <SearchBox />
      </div>

      <div class="header__actions">
        <BaseButton
          variant="ghost"
          size="sm"
          icon-only
          class="header__search-toggle"
          :icon="Search"
          aria-label="Szukaj"
          @click="mobileSearch = !mobileSearch"
        />
        <BaseButton
          variant="ghost"
          size="sm"
          icon-only
          :icon="theme.theme === 'dark' ? Sun : Moon"
          :aria-label="theme.theme === 'dark' ? 'Włącz jasny motyw' : 'Włącz ciemny motyw'"
          @click="theme.toggle()"
        />

        <div v-if="auth.isAuthenticated" ref="menuRoot" class="user-menu">
          <button
            type="button"
            class="user-menu__trigger"
            :aria-expanded="menuOpen ? 'true' : 'false'"
            aria-haspopup="menu"
            @click="menuOpen = !menuOpen"
          >
            <span class="avatar" aria-hidden="true">{{ initial }}</span>
            <span class="user-menu__name">{{ auth.user.username }}</span>
            <ChevronDown :size="16" aria-hidden="true" />
          </button>
          <div v-if="menuOpen" class="user-menu__panel" role="menu" @keydown.esc="menuOpen = false">
            <RouterLink to="/profile" class="user-menu__item" role="menuitem" @click="menuOpen = false">
              <UserRound :size="18" aria-hidden="true" /> Profil
            </RouterLink>
            <RouterLink to="/library" class="user-menu__item" role="menuitem" @click="menuOpen = false">
              <LibraryBig :size="18" aria-hidden="true" /> Biblioteka
            </RouterLink>
            <button type="button" class="user-menu__item" role="menuitem" @click="logout">
              <LogOut :size="18" aria-hidden="true" /> Wyloguj
            </button>
          </div>
        </div>
        <template v-else>
          <BaseButton :to="loginLink" variant="ghost" size="sm" class="header__login">Zaloguj</BaseButton>
          <BaseButton to="/register" size="sm" class="header__register">Załóż konto</BaseButton>
        </template>
      </div>
    </div>

    <div v-if="mobileSearch" class="header__mobile-search container">
      <SearchBox @navigate="mobileSearch = false" />
    </div>
  </header>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import { ChevronDown, LibraryBig, LogOut, Moon, Search, Sun, UserRound } from 'lucide-vue-next';
import { useAuthStore } from '@/stores/auth';
import { useThemeStore } from '@/stores/theme';
import { useToastStore } from '@/stores/toast';
import BaseButton from '@/components/ui/BaseButton.vue';
import SearchBox from './SearchBox.vue';

defineProps({ hidden: Boolean });

const auth = useAuthStore();
const theme = useThemeStore();
const toast = useToastStore();
const route = useRoute();

const menuOpen = ref(false);
const menuRoot = ref(null);
const mobileSearch = ref(false);

const initial = computed(() => auth.user?.username?.[0]?.toUpperCase() ?? '?');
const loginLink = computed(() => ({ name: 'login', query: route.name === 'login' ? {} : { redirect: route.fullPath } }));

watch(() => route.fullPath, () => {
  menuOpen.value = false;
  mobileSearch.value = false;
});

function logout() {
  menuOpen.value = false;
  auth.logout();
  toast.info('Wylogowano.');
}

const onDocumentClick = (event) => {
  if (menuOpen.value && !menuRoot.value?.contains(event.target)) menuOpen.value = false;
};
onMounted(() => document.addEventListener('click', onDocumentClick));
onBeforeUnmount(() => document.removeEventListener('click', onDocumentClick));
</script>

<style scoped lang="scss">
.header {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 50;
  background: var(--header-bg);
  backdrop-filter: saturate(160%) blur(16px);
  border-bottom: 1px solid var(--border);
  transition: transform 260ms var(--ease-out), background-color var(--duration) ease;
}
.header--hidden { transform: translateY(-100%); }

.header__inner {
  display: flex;
  align-items: center;
  gap: var(--space-4);
  height: var(--header-height);
}

.logo {
  display: flex;
  align-items: center;
  gap: var(--space-2);
  flex: none;
  img { border-radius: var(--radius-sm); }
}
.logo__text { font-family: var(--font-display); font-weight: 800; font-size: 1.3rem; letter-spacing: -0.02em; }

.nav { display: none; gap: var(--space-1); @include sm { display: flex; } }
.nav__link {
  padding: var(--space-2) var(--space-3);
  border-radius: var(--radius-pill);
  color: var(--text-muted);
  font-weight: 600;
  font-size: 0.95rem;
  transition: color var(--duration) ease, background-color var(--duration) ease;
  &:hover { color: var(--text); }
  &.is-active { color: var(--text); background: var(--surface-2); }
}

.header__search { flex: 1; max-width: 420px; margin-left: auto; display: none; @include md { display: block; } }
.header__actions { display: flex; align-items: center; gap: var(--space-2); margin-left: auto; @include md { margin-left: 0; } }
.header__search-toggle { @include md { display: none; } }
.header__login { display: none; @include sm { display: inline-flex; } }
.header__register { @include below-sm { display: none; } }
.header__mobile-search { padding-bottom: var(--space-3); @include md { display: none; } }

.user-menu { position: relative; display: none; @include sm { display: block; } }
.user-menu__trigger {
  display: flex;
  align-items: center;
  gap: var(--space-2);
  padding: 4px 10px 4px 4px;
  border-radius: var(--radius-pill);
  border: 1px solid var(--border);
  background: var(--surface);
  &:hover { background: var(--surface-2); }
}
.user-menu__name { font-weight: 600; font-size: 0.9rem; max-width: 120px; overflow: hidden; text-overflow: ellipsis; }

.avatar {
  display: grid;
  place-items: center;
  width: 30px;
  height: 30px;
  border-radius: 50%;
  background: var(--gradient-accent);
  color: var(--on-accent);
  font-weight: 700;
  font-size: 0.85rem;
}

.user-menu__panel {
  position: absolute;
  right: 0;
  top: calc(100% + 8px);
  min-width: 200px;
  padding: var(--space-2);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  box-shadow: var(--shadow-lg);
}
.user-menu__item {
  display: flex;
  align-items: center;
  gap: var(--space-3);
  width: 100%;
  padding: var(--space-3);
  border: 0;
  border-radius: var(--radius-md);
  background: transparent;
  font-weight: 500;
  text-align: left;
  &:hover { background: var(--surface-2); }
}
</style>
