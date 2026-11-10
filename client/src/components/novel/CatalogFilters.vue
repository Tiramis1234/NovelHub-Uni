<template>
  <div class="filters">
    <fieldset class="filters__group">
      <legend>Gatunki</legend>
      <p class="filters__hint">Pokazujemy powieści, które mają wszystkie zaznaczone gatunki.</p>
      <div class="filters__chips">
        <label v-for="genre in genres" :key="genre.slug" class="chip" :class="{ 'is-on': selectedGenres.includes(genre.slug) }">
          <input type="checkbox" class="sr-only" :checked="selectedGenres.includes(genre.slug)" @change="toggleGenre(genre.slug)" />
          {{ genre.name }} <span class="chip__count">{{ genre.novelCount }}</span>
        </label>
      </div>
    </fieldset>

    <fieldset class="filters__group">
      <legend>Status</legend>
      <div class="filters__radios">
        <label v-for="option in statusOptions" :key="option.value" class="radio">
          <input type="radio" name="status" :value="option.value" :checked="(modelValue.status || '') === option.value" @change="update({ status: option.value || undefined })" />
          <span>{{ option.label }}</span>
        </label>
      </div>
    </fieldset>

    <BaseButton v-if="hasFilters" variant="ghost" size="sm" :icon="RotateCcw" @click="$emit('reset')">Wyczyść filtry</BaseButton>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { RotateCcw } from 'lucide-vue-next';
import BaseButton from '@/components/ui/BaseButton.vue';
import { STATUS_LABELS } from '@/utils/format';

/** modelValue: { q, genres: 'a,b', status, sort } as stored in the URL query. */
const props = defineProps({
  modelValue: { type: Object, required: true },
  genres: { type: Array, default: () => [] },
});
const emit = defineEmits(['update:modelValue', 'reset']);

const statusOptions = [{ value: '', label: 'Wszystkie' }, ...Object.entries(STATUS_LABELS).map(([value, label]) => ({ value, label }))];

const selectedGenres = computed(() => (props.modelValue.genres ? props.modelValue.genres.split(',') : []));
const hasFilters = computed(() => !!(props.modelValue.genres || props.modelValue.status || props.modelValue.q));

function update(patch) {
  emit('update:modelValue', { ...props.modelValue, ...patch });
}

function toggleGenre(slug) {
  const set = new Set(selectedGenres.value);
  set.has(slug) ? set.delete(slug) : set.add(slug);
  update({ genres: [...set].join(',') || undefined });
}
</script>

<style scoped lang="scss">
.filters { display: flex; flex-direction: column; gap: var(--space-5); }
.filters__group { border: 0; padding: 0; margin: 0; display: flex; flex-direction: column; gap: var(--space-3);
  legend { font-family: var(--font-display); font-weight: 700; font-size: 1.05rem; margin-bottom: var(--space-2); }
}
.filters__hint { color: var(--text-subtle); font-size: 0.82rem; margin-top: calc(-1 * var(--space-2)); }
.filters__chips { display: flex; flex-wrap: wrap; gap: var(--space-2); }

.chip {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  height: 34px;
  padding: 0 var(--space-3);
  border-radius: var(--radius-pill);
  border: 1px solid var(--border-strong);
  background: var(--surface);
  font-size: 0.88rem;
  font-weight: 600;
  cursor: pointer;
  transition: all var(--duration) ease;
  &:hover { background: var(--surface-2); }
  &:has(:focus-visible) { @include focus-ring; }
  &.is-on { background: rgba(124, 58, 237, 0.16); border-color: var(--accent-text); color: var(--accent-text); }
}
.chip__count { color: var(--text-subtle); font-weight: 500; font-size: 0.78rem; }

.filters__radios { display: flex; flex-direction: column; gap: var(--space-2); }
.radio {
  display: flex;
  align-items: center;
  gap: var(--space-3);
  cursor: pointer;
  font-weight: 500;
  input { width: 18px; height: 18px; accent-color: var(--accent); }
}
</style>
