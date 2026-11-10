<template>
  <nav v-if="totalPages > 1" class="pagination" aria-label="Stronicowanie">
    <BaseButton variant="secondary" size="sm" :icon="ChevronLeft" icon-only :disabled="page <= 1" aria-label="Poprzednia strona" @click="$emit('change', page - 1)" />
    <template v-for="item in items" :key="item.key">
      <span v-if="item.gap" class="pagination__gap" aria-hidden="true">…</span>
      <button
        v-else
        type="button"
        class="pagination__page"
        :class="{ 'is-current': item.page === page }"
        :aria-current="item.page === page ? 'page' : undefined"
        @click="$emit('change', item.page)"
      >
        {{ item.page }}
      </button>
    </template>
    <BaseButton variant="secondary" size="sm" :icon="ChevronRight" icon-only :disabled="page >= totalPages" aria-label="Następna strona" @click="$emit('change', page + 1)" />
  </nav>
</template>

<script setup>
import { computed } from 'vue';
import { ChevronLeft, ChevronRight } from 'lucide-vue-next';
import BaseButton from './BaseButton.vue';

const props = defineProps({
  page: { type: Number, required: true },
  totalPages: { type: Number, required: true },
});
defineEmits(['change']);

const items = computed(() => {
  const pages = new Set([1, props.totalPages, props.page - 1, props.page, props.page + 1]);
  const sorted = [...pages].filter((p) => p >= 1 && p <= props.totalPages).sort((a, b) => a - b);
  const result = [];
  sorted.forEach((p, i) => {
    if (i > 0 && p - sorted[i - 1] > 1) result.push({ gap: true, key: `gap-${p}` });
    result.push({ page: p, key: p });
  });
  return result;
});
</script>

<style scoped lang="scss">
.pagination { display: flex; align-items: center; justify-content: center; gap: var(--space-2); margin-top: var(--space-6); flex-wrap: wrap; }
.pagination__gap { color: var(--text-subtle); padding: 0 var(--space-1); }
.pagination__page {
  min-width: 34px;
  height: 34px;
  padding: 0 var(--space-2);
  border-radius: var(--radius-pill);
  border: 1px solid var(--border);
  background: var(--surface);
  font-weight: 600;
  &:hover { background: var(--surface-hover); }
  &.is-current { background: var(--gradient-accent); color: var(--on-accent); border-color: transparent; }
}
</style>
