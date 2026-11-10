<template>
  <Teleport to="body">
    <Transition name="drawer">
      <div v-if="open" class="drawer-root" @keydown.esc.stop="close">
        <div class="drawer__overlay" aria-hidden="true" @click="close" />
        <aside
          ref="panel"
          class="drawer"
          :class="`drawer--${side}`"
          role="dialog"
          aria-modal="true"
          :aria-labelledby="titleId"
          tabindex="-1"
          @keydown.tab="trapFocus"
        >
          <header class="drawer__header">
            <h2 :id="titleId" class="drawer__title">{{ title }}</h2>
            <BaseButton variant="ghost" size="sm" icon-only :icon="X" aria-label="Zamknij" @click="close" />
          </header>
          <div class="drawer__body"><slot /></div>
          <footer v-if="$slots.footer" class="drawer__footer"><slot name="footer" /></footer>
        </aside>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup>
import { nextTick, onBeforeUnmount, ref, useId, watch } from 'vue';
import { X } from 'lucide-vue-next';
import BaseButton from './BaseButton.vue';

/** Side panel on desktop; `side="bottom"` gives a bottom sheet. Focus is trapped while open. */
const props = defineProps({
  open: Boolean,
  title: { type: String, required: true },
  side: { type: String, default: 'right' }, // left | right | bottom
});
const emit = defineEmits(['close']);

const panel = ref(null);
const titleId = useId();
let previouslyFocused = null;

const close = () => emit('close');

watch(
  () => props.open,
  async (open) => {
    if (open) {
      previouslyFocused = document.activeElement;
      document.body.style.overflow = 'hidden';
      await nextTick();
      panel.value?.focus();
    } else {
      document.body.style.overflow = '';
      previouslyFocused?.focus?.();
    }
  },
);

onBeforeUnmount(() => (document.body.style.overflow = ''));

function trapFocus(event) {
  const focusable = panel.value?.querySelectorAll('a[href], button:not([disabled]), input, select, textarea, [tabindex]:not([tabindex="-1"])');
  if (!focusable?.length) return;
  const first = focusable[0];
  const last = focusable[focusable.length - 1];
  if (event.shiftKey && document.activeElement === first) {
    last.focus();
    event.preventDefault();
  } else if (!event.shiftKey && document.activeElement === last) {
    first.focus();
    event.preventDefault();
  }
}
</script>

<style scoped lang="scss">
.drawer-root { position: fixed; inset: 0; z-index: 100; }
.drawer__overlay { position: absolute; inset: 0; background: var(--overlay); backdrop-filter: blur(2px); }

.drawer {
  position: absolute;
  display: flex;
  flex-direction: column;
  background: var(--bg-elevated);
  color: var(--text);
  box-shadow: var(--shadow-lg);
  outline: none;
}

.drawer--right, .drawer--left { top: 0; bottom: 0; width: min(400px, 92vw); }
.drawer--right { right: 0; border-left: 1px solid var(--border); }
.drawer--left { left: 0; border-right: 1px solid var(--border); }
.drawer--bottom {
  left: 0;
  right: 0;
  bottom: 0;
  max-height: 85vh;
  border-radius: var(--radius-xl) var(--radius-xl) 0 0;
  border-top: 1px solid var(--border);
}

.drawer__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: var(--space-4) var(--space-5);
  border-bottom: 1px solid var(--border);
}
.drawer__title { font-size: 1.15rem; }
.drawer__body { flex: 1; overflow-y: auto; padding: var(--space-5); overscroll-behavior: contain; }
.drawer__footer { padding: var(--space-4) var(--space-5); border-top: 1px solid var(--border); }

.drawer-enter-active, .drawer-leave-active {
  transition: opacity 220ms ease;
  .drawer { transition: transform 260ms var(--ease-out); }
}
.drawer-enter-from, .drawer-leave-to {
  opacity: 0;
  .drawer--right { transform: translateX(100%); }
  .drawer--left { transform: translateX(-100%); }
  .drawer--bottom { transform: translateY(100%); }
}
</style>
