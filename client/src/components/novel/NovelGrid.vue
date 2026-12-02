<template>
  <div class="grid" :class="{ 'grid--scroll': scroll }">
    <template v-if="loading">
      <div v-for="n in skeletons" :key="n" class="grid__skeleton">
        <BaseSkeleton height="auto" radius="var(--radius-md)" style="aspect-ratio: 2 / 3" />
        <BaseSkeleton height="1rem" width="85%" />
        <BaseSkeleton height="0.8rem" width="55%" />
      </div>
    </template>
    <NovelCard v-for="novel in novels" v-else :key="novel.slug" :novel="novel" />
  </div>
</template>

<script setup>
import NovelCard from './NovelCard.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';

defineProps({
  novels: { type: Array, default: () => [] },
  loading: Boolean,
  skeletons: { type: Number, default: 6 },
  /** Horizontal scroller instead of a wrapping grid (used for rows on the home page). */
  scroll: Boolean,
});
</script>

<style scoped lang="scss">
.grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: var(--space-5) var(--space-4);
  @include sm { grid-template-columns: repeat(3, minmax(0, 1fr)); }
  @include md { grid-template-columns: repeat(5, minmax(0, 1fr)); gap: var(--space-6) var(--space-5); }
  @include lg { grid-template-columns: repeat(6, minmax(0, 1fr)); }
}

.grid--scroll {
  display: grid;
  grid-auto-flow: column;
  grid-template-columns: none;
  grid-auto-columns: 42%;
  overflow-x: auto;
  scroll-snap-type: x mandatory;
  padding-bottom: var(--space-3);
  scrollbar-width: thin;
  > * { scroll-snap-align: start; }
  @include sm { grid-auto-columns: 28%; }
  @include md { grid-auto-columns: calc((100% - 4 * var(--space-5)) / 5); }
  @include lg { grid-auto-columns: calc((100% - 5 * var(--space-5)) / 6); }
}

.grid__skeleton { display: flex; flex-direction: column; gap: var(--space-2); }
</style>
