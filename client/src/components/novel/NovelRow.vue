<template>
  <RouterLink :to="{ name: 'novel', params: { slug: novel.slug } }" class="row">
    <NovelCover :url="novel.coverUrl" :title="novel.title" size="sm" decorative class="row__cover" />
    <div class="row__body">
      <h3 class="row__title">{{ novel.title }}</h3>
      <p v-if="novel.latestChapter" class="row__chapter">
        Rozdział {{ novel.latestChapter.number }}<template v-if="novel.latestChapter.title !== novel.title">: {{ novel.latestChapter.title }}</template>
      </p>
      <div class="row__genres">
        <span v-for="g in novel.genres.slice(0, 2)" :key="g.slug">{{ g.name }}</span>
      </div>
    </div>
    <time class="row__time" :datetime="novel.updatedAt">{{ relativeTime(novel.updatedAt) }}</time>
  </RouterLink>
</template>

<script setup>
import NovelCover from './NovelCover.vue';
import { relativeTime } from '@/utils/format';

defineProps({ novel: { type: Object, required: true } });
</script>

<style scoped lang="scss">
.row {
  display: grid;
  grid-template-columns: 56px 1fr;
  gap: var(--space-4);
  align-items: center;
  padding: var(--space-3);
  border-radius: var(--radius-md);
  transition: background-color var(--duration) ease;
  &:hover { background: var(--surface-2); .row__title { color: var(--accent-text); } }
  @include sm { grid-template-columns: 56px 1fr auto; }
}
.row__cover { box-shadow: var(--shadow-sm); }
.row__body { min-width: 0; display: flex; flex-direction: column; gap: 2px; }
.row__title { font-size: 1rem; font-weight: 700; transition: color var(--duration) ease; @include line-clamp(1); }
.row__chapter { color: var(--text-muted); font-size: 0.88rem; @include line-clamp(1); }
.row__genres { display: flex; gap: var(--space-2); font-size: 0.78rem; color: var(--text-subtle); }
.row__time { grid-column: 2; color: var(--text-subtle); font-size: 0.82rem; white-space: nowrap; @include sm { grid-column: auto; } }
</style>
