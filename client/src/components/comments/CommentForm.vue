<template>
  <form class="comment-form" @submit.prevent="submit">
    <label :for="id" class="sr-only">{{ label }}</label>
    <textarea
      :id="id"
      ref="textarea"
      v-model="content"
      class="comment-form__input"
      :placeholder="placeholder"
      :maxlength="MAX"
      rows="3"
      :aria-invalid="error ? 'true' : undefined"
      @keydown.ctrl.enter="submit"
      @keydown.meta.enter="submit"
    />
    <div class="comment-form__footer">
      <span class="comment-form__counter" :class="{ 'is-near': remaining < 100 }">{{ remaining }}</span>
      <p v-if="error" class="comment-form__error" role="alert">{{ error }}</p>
      <div class="comment-form__actions">
        <BaseButton v-if="cancellable" variant="ghost" size="sm" @click="$emit('cancel')">Anuluj</BaseButton>
        <BaseButton type="submit" size="sm" :loading="busy" :disabled="!content.trim()">{{ submitLabel }}</BaseButton>
      </div>
    </div>
  </form>
</template>

<script setup>
import { computed, onMounted, ref, useId } from 'vue';
import BaseButton from '@/components/ui/BaseButton.vue';

const MAX = 2000;

const props = defineProps({
  initial: { type: String, default: '' },
  placeholder: { type: String, default: 'Napisz komentarz…' },
  label: { type: String, default: 'Treść komentarza' },
  submitLabel: { type: String, default: 'Opublikuj' },
  cancellable: Boolean,
  autofocus: Boolean,
  /** async (content) => void; throw to show an error */
  onSubmit: { type: Function, required: true },
});
defineEmits(['cancel']);

const id = useId();
const textarea = ref(null);
const content = ref(props.initial);
const busy = ref(false);
const error = ref(null);
const remaining = computed(() => MAX - content.value.length);

onMounted(() => props.autofocus && textarea.value?.focus());

async function submit() {
  if (!content.value.trim() || busy.value) return;
  busy.value = true;
  error.value = null;
  try {
    await props.onSubmit(content.value);
    content.value = '';
  } catch (e) {
    error.value = e.fieldError?.('content') || e.message;
  } finally {
    busy.value = false;
  }
}
</script>

<style scoped lang="scss">
.comment-form { display: flex; flex-direction: column; gap: var(--space-2); }
.comment-form__input {
  width: 100%;
  min-height: 92px;
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  border: 1px solid var(--border-strong);
  background: var(--bg-elevated);
  resize: vertical;
  line-height: 1.5;
  &::placeholder { color: var(--text-subtle); }
  &:focus { outline: none; border-color: var(--accent-text); box-shadow: 0 0 0 3px rgba(124, 58, 237, 0.25); }
}
.comment-form__footer { display: flex; align-items: center; gap: var(--space-3); flex-wrap: wrap; }
.comment-form__counter { color: var(--text-subtle); font-size: 0.8rem; font-variant-numeric: tabular-nums; &.is-near { color: var(--warning); } }
.comment-form__error { color: var(--danger); font-size: 0.85rem; flex: 1; }
.comment-form__actions { display: flex; gap: var(--space-2); margin-left: auto; }
</style>
