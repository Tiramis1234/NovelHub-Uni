<template>
  <component :is="to ? RouterLink : 'span'" :to="to" class="tag" :class="[`tag--${variant}`, { 'tag--active': active }]">
    <slot />
  </component>
</template>

<script setup>
import { RouterLink } from 'vue-router';

defineProps({
  to: { type: [String, Object], default: null },
  variant: { type: String, default: 'default' }, // default | accent | success | warning | glass
  active: Boolean,
});
</script>

<style scoped lang="scss">
.tag {
  display: inline-flex;
  align-items: center;
  gap: var(--space-1);
  height: 26px;
  padding: 0 10px;
  border-radius: var(--radius-pill);
  font-size: 0.78rem;
  font-weight: 600;
  white-space: nowrap;
  background: var(--surface-2);
  color: var(--text-muted);
  border: 1px solid var(--border);
  transition: background-color var(--duration) ease, color var(--duration) ease;
}

a.tag:hover { background: var(--surface-hover); color: var(--text); }

.tag--accent, .tag--active { background: rgba(124, 58, 237, 0.16); color: var(--accent-text); border-color: rgba(124, 58, 237, 0.35); }
.tag--success { background: var(--success-bg); color: var(--success); border-color: transparent; }
.tag--warning { background: rgba(251, 191, 36, 0.14); color: var(--warning); border-color: transparent; }
.tag--glass { background: rgba(255, 255, 255, 0.14); color: #fff; border-color: rgba(255, 255, 255, 0.2); backdrop-filter: blur(8px); }
</style>
