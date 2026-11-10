<template>
  <article class="card">
    <RouterLink :to="{ name: 'novel', params: { slug: novel.slug } }" class="card__link">
      <div class="card__cover">
        <NovelCover :url="novel.coverUrl" :title="novel.title" decorative />
        <span v-if="novel.ratingAverage != null" class="card__rating">
          <Star :size="12" aria-hidden="true" /> {{ formatRating(novel.ratingAverage) }}
        </span>
      </div>
      <h3 class="card__title">{{ novel.title }}</h3>
    </RouterLink>
    <p class="card__author">{{ novel.author }}</p>
    <p class="card__meta">
      <span>{{ pluralize(novel.chapterCount, 'rozdział', 'rozdziały', 'rozdziałów') }}</span>
      <span class="card__status">{{ STATUS_LABELS[novel.status] }}</span>
    </p>
  </article>
</template>

<script setup>
import { Star } from 'lucide-vue-next';
import NovelCover from './NovelCover.vue';
import { STATUS_LABELS, formatRating, pluralize } from '@/utils/format';

defineProps({ novel: { type: Object, required: true } });
</script>

<style scoped lang="scss">
.card { display: flex; flex-direction: column; gap: 6px; min-width: 0; }
.card__link { display: flex; flex-direction: column; gap: var(--space-3); border-radius: var(--radius-md);
  &:hover .card__cover :deep(.cover) { transform: translateY(-4px); box-shadow: var(--shadow-lg), var(--glow); }
  &:hover .card__title { color: var(--accent-text); }
}
.card__cover { position: relative;
  :deep(.cover) { transition: transform 260ms var(--ease-out), box-shadow 260ms ease; }
}
.card__rating {
  position: absolute;
  top: 8px;
  left: 8px;
  display: inline-flex;
  align-items: center;
  gap: 3px;
  padding: 3px 8px;
  border-radius: var(--radius-pill);
  background: rgba(10, 10, 18, 0.72);
  backdrop-filter: blur(6px);
  color: #fff;
  font-size: 0.78rem;
  font-weight: 700;
  svg { color: var(--star); fill: var(--star); }
}
.card__title { font-size: 1rem; font-weight: 700; line-height: 1.25; transition: color var(--duration) ease; @include line-clamp(2); }
.card__author { color: var(--text-muted); font-size: 0.85rem; @include line-clamp(1); }
.card__meta { display: flex; column-gap: 6px; color: var(--text-subtle); font-size: 0.8rem; flex-wrap: wrap; }
.card__status::before { content: '·'; margin-right: 6px; }
</style>
