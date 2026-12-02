<template>
  <nav class="tabbar" :class="{ 'tabbar--hidden': hidden }" aria-label="Nawigacja mobilna">
    <RouterLink v-for="tab in tabs" :key="tab.to" :to="tab.to" class="tabbar__item" :class="{ 'is-active': isActive(tab) }">
      <component :is="tab.icon" :size="22" aria-hidden="true" />
      <span>{{ tab.label }}</span>
    </RouterLink>
  </nav>
</template>

<script setup>
import { computed } from 'vue';
import { useRoute } from 'vue-router';
import { Compass, House, LibraryBig, UserRound } from 'lucide-vue-next';
import { useAuthStore } from '@/stores/auth';

defineProps({ hidden: Boolean });

const route = useRoute();
const auth = useAuthStore();

const tabs = computed(() => [
  { to: '/', label: 'Główna', icon: House, exact: true },
  { to: '/series', label: 'Katalog', icon: Compass },
  { to: '/library', label: 'Biblioteka', icon: LibraryBig },
  auth.isAuthenticated
    ? { to: '/profile', label: 'Profil', icon: UserRound }
    : { to: '/login', label: 'Zaloguj', icon: UserRound },
]);

const isActive = (tab) => (tab.exact ? route.path === tab.to : route.path.startsWith(tab.to));
</script>

<style scoped lang="scss">
.tabbar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  z-index: 50;
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  height: calc(var(--tabbar-height) + env(safe-area-inset-bottom));
  padding-bottom: env(safe-area-inset-bottom);
  background: var(--header-bg);
  backdrop-filter: saturate(160%) blur(16px);
  border-top: 1px solid var(--border);
  transition: transform 260ms var(--ease-out);

  @include sm { display: none; }
}
.tabbar--hidden { transform: translateY(100%); }

.tabbar__item {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 2px;
  color: var(--text-subtle);
  font-size: 0.72rem;
  font-weight: 600;
  &.is-active { color: var(--accent-text); }
}
</style>
