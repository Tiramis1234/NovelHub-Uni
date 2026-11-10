<template>
  <div class="field" :class="{ 'field--error': error }">
    <label v-if="label" :for="id" class="field__label">{{ label }}</label>
    <div class="field__control">
      <component :is="icon" v-if="icon" class="field__icon" :size="18" aria-hidden="true" />
      <component
        :is="multiline ? 'textarea' : 'input'"
        :id="id"
        v-bind="$attrs"
        class="field__input"
        :class="{ 'has-icon': icon }"
        :value="modelValue"
        :rows="multiline ? rows : undefined"
        :aria-invalid="error ? 'true' : undefined"
        :aria-describedby="error ? `${id}-error` : hint ? `${id}-hint` : undefined"
        @input="$emit('update:modelValue', $event.target.value)"
      />
    </div>
    <p v-if="error" :id="`${id}-error`" class="field__error" role="alert">{{ error }}</p>
    <p v-else-if="hint" :id="`${id}-hint`" class="field__hint">{{ hint }}</p>
  </div>
</template>

<script setup>
import { useId } from 'vue';

defineOptions({ inheritAttrs: false });
defineProps({
  modelValue: { type: String, default: '' },
  label: { type: String, default: null },
  error: { type: String, default: null },
  hint: { type: String, default: null },
  icon: { type: [Object, Function], default: null },
  multiline: Boolean,
  rows: { type: Number, default: 3 },
});
defineEmits(['update:modelValue']);

const id = useId();
</script>

<style scoped lang="scss">
.field { display: flex; flex-direction: column; gap: var(--space-2); }
.field__label { font-weight: 600; font-size: 0.9rem; }
.field__control { position: relative; }
.field__icon {
  position: absolute;
  left: 14px;
  top: 50%;
  transform: translateY(-50%);
  color: var(--text-subtle);
  pointer-events: none;
}

.field__input {
  width: 100%;
  min-height: 46px;
  padding: 0 var(--space-4);
  border-radius: var(--radius-md);
  border: 1px solid var(--border-strong);
  background: var(--bg-elevated);
  color: var(--text);
  transition: border-color var(--duration) ease, box-shadow var(--duration) ease;

  &.has-icon { padding-left: 42px; }
  &::placeholder { color: var(--text-subtle); }
  &:focus { outline: none; border-color: var(--accent-text); box-shadow: 0 0 0 3px rgba(124, 58, 237, 0.25); }
}

textarea.field__input { padding: var(--space-3) var(--space-4); resize: vertical; line-height: 1.5; }

.field--error .field__input { border-color: var(--danger); }
.field__error { color: var(--danger); font-size: 0.85rem; }
.field__hint { color: var(--text-muted); font-size: 0.85rem; }
</style>
