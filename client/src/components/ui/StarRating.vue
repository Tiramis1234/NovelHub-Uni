<template>
  <div
    v-if="interactive"
    class="stars stars--interactive"
    role="radiogroup"
    :aria-label="label"
    @mouseleave="hovered = 0"
  >
    <button
      v-for="n in 5"
      :key="n"
      type="button"
      class="stars__star"
      role="radio"
      :aria-checked="modelValue === n"
      :aria-label="`${n} na 5`"
      :class="{ 'is-on': n <= (hovered || modelValue || 0) }"
      :disabled="disabled"
      @mouseenter="hovered = n"
      @focus="hovered = n"
      @blur="hovered = 0"
      @click="$emit('update:modelValue', n)"
    >
      <Star :size="size" aria-hidden="true" />
    </button>
  </div>
  <span v-else class="stars" :aria-label="value == null ? 'Brak ocen' : `Ocena ${formatRating(value)} na 5`">
    <Star :size="size" class="stars__single" aria-hidden="true" />
    <span v-if="value != null" class="stars__value">{{ formatRating(value) }}</span>
    <span v-else class="stars__none">Brak ocen</span>
    <span v-if="count != null && value != null" class="stars__count">({{ count }})</span>
  </span>
</template>

<script setup>
import { ref } from 'vue';
import { Star } from 'lucide-vue-next';
import { formatRating } from '@/utils/format';

defineProps({
  interactive: Boolean,
  modelValue: { type: Number, default: null },
  value: { type: Number, default: null },
  count: { type: Number, default: null },
  size: { type: Number, default: 16 },
  disabled: Boolean,
  label: { type: String, default: 'Twoja ocena' },
});
defineEmits(['update:modelValue']);

const hovered = ref(0);
</script>

<style scoped lang="scss">
.stars { display: inline-flex; align-items: center; gap: 4px; font-weight: 600; }
.stars__single { color: var(--star); fill: var(--star); }
.stars__count, .stars__none { color: var(--text-muted); font-weight: 500; }

.stars--interactive { gap: 2px; }
.stars__star {
  display: grid;
  place-items: center;
  padding: 4px;
  border: 0;
  border-radius: var(--radius-sm);
  background: transparent;
  color: var(--text-subtle);
  transition: color var(--duration) ease, transform var(--duration) var(--ease-out);

  &.is-on { color: var(--star); :deep(svg) { fill: var(--star); } }
  &:hover:not(:disabled) { transform: scale(1.15); }
  &:disabled { cursor: not-allowed; opacity: 0.6; }
}
</style>
