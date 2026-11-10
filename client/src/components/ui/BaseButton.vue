<template>
  <component
    :is="tag"
    v-bind="linkAttrs"
    class="btn"
    :class="[`btn--${variant}`, `btn--${size}`, { 'btn--block': block, 'btn--icon': iconOnly, 'is-loading': loading }]"
    :disabled="tag === 'button' ? disabled || loading : undefined"
    :aria-disabled="tag !== 'button' && disabled ? 'true' : undefined"
    :aria-busy="loading ? 'true' : undefined"
    :type="tag === 'button' ? type : undefined"
  >
    <LoaderCircle v-if="loading" class="btn__spinner" :size="iconSize" aria-hidden="true" />
    <component :is="icon" v-else-if="icon" :size="iconSize" aria-hidden="true" />
    <span v-if="$slots.default" class="btn__label"><slot /></span>
    <component :is="iconRight" v-if="iconRight && !loading" :size="iconSize" aria-hidden="true" />
  </component>
</template>

<script setup>
import { computed } from 'vue';
import { RouterLink } from 'vue-router';
import { LoaderCircle } from 'lucide-vue-next';

const props = defineProps({
  variant: { type: String, default: 'primary' }, // primary | secondary | ghost | danger
  size: { type: String, default: 'md' }, // sm | md | lg
  to: { type: [String, Object], default: null },
  href: { type: String, default: null },
  type: { type: String, default: 'button' },
  icon: { type: [Object, Function], default: null },
  iconRight: { type: [Object, Function], default: null },
  iconOnly: Boolean,
  block: Boolean,
  loading: Boolean,
  disabled: Boolean,
});

const tag = computed(() => (props.to ? RouterLink : props.href ? 'a' : 'button'));
const linkAttrs = computed(() => (props.to ? { to: props.to } : props.href ? { href: props.href } : {}));
const iconSize = computed(() => ({ sm: 16, md: 18, lg: 20 })[props.size]);
</script>

<style scoped lang="scss">
.btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: var(--space-2);
  border: 1px solid transparent;
  border-radius: var(--radius-pill);
  font-weight: 600;
  line-height: 1;
  white-space: nowrap;
  transition: background-color var(--duration) ease, border-color var(--duration) ease,
    transform var(--duration) var(--ease-out), box-shadow var(--duration) ease, color var(--duration) ease;
  user-select: none;

  &:active:not(:disabled) { transform: scale(0.97); }
  &:disabled, &[aria-disabled='true'] { opacity: 0.5; cursor: not-allowed; pointer-events: none; }
}

.btn--sm { height: 34px; padding: 0 var(--space-3); font-size: 0.85rem; }
.btn--md { height: 42px; padding: 0 var(--space-5); font-size: 0.95rem; }
.btn--lg { height: 52px; padding: 0 var(--space-6); font-size: 1.05rem; }
.btn--icon { padding: 0; aspect-ratio: 1; }
.btn--block { width: 100%; }

.btn--primary {
  background: var(--gradient-accent);
  color: var(--on-accent);
  box-shadow: var(--glow);
  &:hover { filter: brightness(1.08); }
}

.btn--secondary {
  background: var(--surface-2);
  color: var(--text);
  border-color: var(--border);
  &:hover { background: var(--surface-hover); border-color: var(--border-strong); }
}

.btn--ghost {
  background: transparent;
  color: var(--text);
  &:hover { background: var(--surface-2); }
}

.btn--danger {
  background: var(--danger-bg);
  color: var(--danger);
  border-color: transparent;
  &:hover { border-color: var(--danger); }
}

.btn__spinner { animation: spin 0.9s linear infinite; }

@keyframes spin { to { transform: rotate(360deg); } }
</style>
