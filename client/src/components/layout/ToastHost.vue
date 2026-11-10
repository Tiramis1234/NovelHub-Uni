<template>
  <div class="toasts" aria-live="polite" aria-atomic="false">
    <TransitionGroup name="toast">
      <div v-for="t in toast.toasts" :key="t.id" class="toast" :class="`toast--${t.type}`" :role="t.type === 'error' ? 'alert' : 'status'">
        <component :is="icons[t.type]" :size="18" aria-hidden="true" />
        <span>{{ t.message }}</span>
        <button type="button" class="toast__close" aria-label="Zamknij powiadomienie" @click="toast.dismiss(t.id)">
          <X :size="16" aria-hidden="true" />
        </button>
      </div>
    </TransitionGroup>
  </div>
</template>

<script setup>
import { CircleAlert, CircleCheck, Info, X } from 'lucide-vue-next';
import { useToastStore } from '@/stores/toast';

const toast = useToastStore();
const icons = { success: CircleCheck, error: CircleAlert, info: Info };
</script>

<style scoped lang="scss">
.toasts {
  position: fixed;
  z-index: 200;
  left: var(--space-4);
  right: var(--space-4);
  bottom: calc(var(--tabbar-height) + var(--space-4) + env(safe-area-inset-bottom));
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: var(--space-2);
  pointer-events: none;
  @include sm { left: auto; right: var(--space-5); bottom: var(--space-5); align-items: flex-end; }
}

.toast {
  pointer-events: auto;
  display: flex;
  align-items: center;
  gap: var(--space-3);
  max-width: 420px;
  padding: var(--space-3) var(--space-3) var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  box-shadow: var(--shadow-lg);
  font-weight: 500;
  font-size: 0.92rem;
}
.toast--success svg:first-child { color: var(--success); }
.toast--error svg:first-child { color: var(--danger); }
.toast--info svg:first-child { color: var(--accent-text); }
.toast__close { border: 0; background: transparent; color: var(--text-subtle); padding: 4px; border-radius: var(--radius-sm); display: grid; }

.toast-enter-active, .toast-leave-active { transition: all 220ms var(--ease-out); }
.toast-enter-from, .toast-leave-to { opacity: 0; transform: translateY(10px) scale(0.98); }
</style>
