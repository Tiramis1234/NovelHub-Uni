<template>
  <div class="settings">
    <div class="setting">
      <span class="setting__label" :id="ids.size">Rozmiar czcionki</span>
      <div class="stepper" role="group" :aria-labelledby="ids.size">
        <BaseButton variant="secondary" size="sm" icon-only :icon="Minus" aria-label="Zmniejsz czcionkę" :disabled="s.fontSize <= FONT_SIZE_MIN" @click="store.changeFontSize(-1)" />
        <output class="stepper__value" aria-live="polite">{{ s.fontSize }} px</output>
        <BaseButton variant="secondary" size="sm" icon-only :icon="Plus" aria-label="Zwiększ czcionkę" :disabled="s.fontSize >= FONT_SIZE_MAX" @click="store.changeFontSize(1)" />
      </div>
    </div>

    <OptionGroup v-model="s.font" label="Krój pisma" :options="[{ value: 'serif', label: 'Szeryfowy', style: 'font-family: var(--font-serif)' }, { value: 'sans', label: 'Bezszeryfowy', style: 'font-family: var(--font-ui)' }]" />
    <OptionGroup v-model="s.width" label="Szerokość tekstu" :options="[{ value: 'narrow', label: 'Wąska' }, { value: 'medium', label: 'Średnia' }, { value: 'wide', label: 'Szeroka' }]" />
    <OptionGroup v-model="s.lineHeight" label="Interlinia" :options="[{ value: 1.4, label: '1,4' }, { value: 1.6, label: '1,6' }, { value: 1.8, label: '1,8' }]" />
    <OptionGroup
      v-model="s.theme"
      label="Motyw czytnika"
      :options="[
        { value: null, label: 'Auto' },
        { value: 'light', label: 'Jasny', swatch: '#fbfaf7' },
        { value: 'sepia', label: 'Sepia', swatch: '#f4ecd8' },
        { value: 'dark', label: 'Ciemny', swatch: '#14141c' },
      ]"
    />

    <BaseButton variant="ghost" size="sm" :icon="RotateCcw" @click="store.reset()">Przywróć domyślne</BaseButton>
  </div>
</template>

<script setup>
import { defineComponent, h, useId } from 'vue';
import { Minus, Plus, RotateCcw } from 'lucide-vue-next';
import { FONT_SIZE_MAX, FONT_SIZE_MIN, useReaderSettingsStore } from '@/stores/readerSettings';
import BaseButton from '@/components/ui/BaseButton.vue';

const store = useReaderSettingsStore();
const s = store.settings;
const ids = { size: useId() };

/** Segmented control backed by radio buttons. */
const OptionGroup = defineComponent({
  props: { modelValue: { type: [String, Number, null], default: null }, label: String, options: Array },
  emits: ['update:modelValue'],
  setup(props, { emit }) {
    const name = useId();
    return () =>
      h('fieldset', { class: 'setting' }, [
        h('legend', { class: 'setting__label' }, props.label),
        h(
          'div',
          { class: 'segmented' },
          props.options.map((o) =>
            h('label', { class: ['segmented__option', { 'is-on': props.modelValue === o.value }], style: o.style }, [
              h('input', {
                type: 'radio',
                name,
                class: 'sr-only',
                checked: props.modelValue === o.value,
                onChange: () => emit('update:modelValue', o.value),
              }),
              o.swatch ? h('span', { class: 'segmented__swatch', style: { background: o.swatch }, 'aria-hidden': 'true' }) : null,
              o.label,
            ]),
          ),
        ),
      ]);
  },
});
</script>

<style scoped lang="scss">
.settings { display: flex; flex-direction: column; gap: var(--space-5); }
.settings :deep(.setting) { border: 0; margin: 0; padding: 0; display: flex; flex-direction: column; gap: var(--space-2); }
.settings :deep(.setting__label) { font-weight: 700; font-size: 0.9rem; padding: 0; }

.stepper { display: flex; align-items: center; gap: var(--space-3); }
.stepper__value { min-width: 64px; text-align: center; font-weight: 700; font-variant-numeric: tabular-nums; }

.settings :deep(.segmented) {
  display: flex;
  gap: 4px;
  padding: 4px;
  border-radius: var(--radius-md);
  background: var(--surface-2);
}
.settings :deep(.segmented__option) {
  flex: 1;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
  min-height: 38px;
  padding: 0 var(--space-2);
  border-radius: var(--radius-sm);
  font-weight: 600;
  font-size: 0.85rem;
  text-align: center;
  cursor: pointer;
  color: var(--text-muted);
  transition: background-color var(--duration) ease, color var(--duration) ease;
  &:hover { color: var(--text); }
  &:has(:focus-visible) { @include focus-ring; }
  &.is-on { background: var(--bg-elevated); color: var(--text); box-shadow: var(--shadow-sm); }
}
.settings :deep(.segmented__swatch) { width: 14px; height: 14px; border-radius: 50%; border: 1px solid var(--border-strong); }
</style>
