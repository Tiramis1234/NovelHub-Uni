<template>
  <div class="container not-found">
    <p class="not-found__code gradient-text" aria-hidden="true">404</p>
    <h1>Nie znaleziono strony</h1>
    <p class="text-muted">{{ message }}</p>
    <div class="not-found__actions">
      <BaseButton :to="backTo" :icon="ArrowLeft">{{ backLabel }}</BaseButton>
      <BaseButton to="/series" variant="secondary" :icon="Compass">Przeglądaj katalog</BaseButton>
    </div>
  </div>
</template>

<script setup>
import { ArrowLeft, Compass } from 'lucide-vue-next';
import BaseButton from '@/components/ui/BaseButton.vue';

defineProps({
  message: { type: String, default: 'Strona, której szukasz, nie istnieje lub została przeniesiona.' },
  backTo: { type: [String, Object], default: '/' },
  backLabel: { type: String, default: 'Strona główna' },
});
</script>

<style scoped lang="scss">
.not-found {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  gap: var(--space-3);
  padding-top: var(--space-8);
  padding-bottom: var(--space-8);
  h1 { font-size: 1.8rem; }
}
.not-found__code { font-family: var(--font-display); font-size: clamp(5rem, 18vw, 9rem); font-weight: 800; line-height: 1; }
.not-found__actions { display: flex; gap: var(--space-3); flex-wrap: wrap; justify-content: center; margin-top: var(--space-3); }
</style>
