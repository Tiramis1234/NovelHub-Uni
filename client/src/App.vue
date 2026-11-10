<template>
  <a href="#main" class="skip-link">Przejdź do treści</a>
  <AppHeader :hidden="focusHidden" />
  <main id="main" class="main" tabindex="-1">
    <RouterView v-slot="{ Component, route: r }">
      <Transition name="page" mode="out-in">
        <!-- Keyed by path: query (catalog filters) and hash (novel tabs) changes must not remount the view. -->
        <component :is="Component" :key="r.path" />
      </Transition>
    </RouterView>
  </main>
  <AppFooter v-if="!route.meta.focusMode" />
  <MobileTabBar :hidden="focusHidden" />
  <ToastHost />
</template>

<script setup>
import { computed } from 'vue';
import { useRoute } from 'vue-router';
import AppHeader from '@/components/layout/AppHeader.vue';
import AppFooter from '@/components/layout/AppFooter.vue';
import MobileTabBar from '@/components/layout/MobileTabBar.vue';
import ToastHost from '@/components/layout/ToastHost.vue';
import { useHideOnScroll } from '@/composables/useScrollDirection';

const route = useRoute();
const { hidden } = useHideOnScroll();

// In focus mode (reader) the bars slide away while scrolling down.
const focusHidden = computed(() => !!route.meta.focusMode && hidden.value);
</script>

<style lang="scss">
.main {
  min-height: calc(100vh - var(--header-height));
  padding-top: var(--header-height);
  padding-bottom: calc(var(--tabbar-height) + env(safe-area-inset-bottom));
  outline: none;
  @include sm { padding-bottom: 0; }
}

.skip-link {
  position: absolute;
  left: var(--space-4);
  top: -100px;
  z-index: 300;
  padding: var(--space-2) var(--space-4);
  border-radius: var(--radius-md);
  background: var(--accent);
  color: var(--on-accent);
  font-weight: 600;
  &:focus { top: var(--space-3); }
}

.page-enter-active, .page-leave-active { transition: opacity 160ms ease; }
.page-enter-from, .page-leave-to { opacity: 0; }
</style>
