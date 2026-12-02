<template>
  <div class="state" role="status">
    <div class="state__icon"><component :is="icon" :size="28" aria-hidden="true" /></div>
    <h3 class="state__title">{{ title }}</h3>
    <p v-if="description" class="state__text">{{ description }}</p>
    <div v-if="$slots.default" class="state__actions"><slot /></div>
  </div>
</template>

<script setup>
import { Inbox } from 'lucide-vue-next';

defineProps({
  title: { type: String, required: true },
  description: { type: String, default: null },
  icon: { type: [Object, Function], default: Inbox },
});
</script>

<style scoped lang="scss">
.state {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  gap: var(--space-3);
  padding: var(--space-7) var(--space-4);
  border: 1px dashed var(--border-strong);
  border-radius: var(--radius-lg);
}

.state__icon {
  display: grid;
  place-items: center;
  width: 64px;
  height: 64px;
  border-radius: 50%;
  background: var(--surface-2);
  color: var(--accent-text);
}

.state__title { font-size: 1.15rem; }
.state__text { color: var(--text-muted); max-width: 42ch; }
.state__actions { margin-top: var(--space-2); display: flex; gap: var(--space-3); flex-wrap: wrap; justify-content: center; }
</style>
