<template>
  <section class="hero" aria-roledescription="karuzela" aria-label="Wyróżnione powieści">
    <div v-if="loading" class="hero__slide hero__slide--loading container">
      <BaseSkeleton class="hero__cover-skeleton" height="auto" radius="var(--radius-lg)" />
      <div class="hero__content">
        <BaseSkeleton height="1rem" width="140px" />
        <BaseSkeleton height="2.6rem" width="80%" />
        <BaseSkeleton height="1rem" width="95%" />
        <BaseSkeleton height="1rem" width="70%" />
      </div>
    </div>
    <Swiper
      v-else-if="novels.length"
      :modules="modules"
      :slides-per-view="1"
      :loop="novels.length > 1"
      :autoplay="autoplay"
      :pagination="{ clickable: true }"
      :keyboard="{ enabled: true }"
      :a11y="{ prevSlideMessage: 'Poprzedni slajd', nextSlideMessage: 'Następny slajd', paginationBulletMessage: 'Przejdź do slajdu {{index}}' }"
      class="hero__swiper"
    >
      <SwiperSlide v-for="novel in novels" :key="novel.slug">
        <div class="hero__backdrop" aria-hidden="true">
          <img v-if="novel.coverUrl" :src="assetUrl(novel.coverUrl)" alt="" />
        </div>
        <div class="hero__slide container">
          <RouterLink :to="{ name: 'novel', params: { slug: novel.slug } }" class="hero__cover" tabindex="-1">
            <NovelCover :url="novel.coverUrl" :title="novel.title" size="lg" decorative />
          </RouterLink>
          <div class="hero__content">
            <span class="hero__eyebrow"><Flame :size="16" aria-hidden="true" /> Na czasie</span>
            <h2 class="hero__title">{{ novel.title }}</h2>
            <p class="hero__author">{{ novel.author }}</p>
            <div class="hero__tags">
              <BaseTag v-for="g in novel.genres" :key="g.slug" variant="glass">{{ g.name }}</BaseTag>
            </div>
            <p class="hero__synopsis">{{ novel.synopsis }}</p>
            <div class="hero__stats">
              <StarRating :value="novel.ratingAverage" :count="novel.ratingCount" />
              <span><Eye :size="16" aria-hidden="true" /> {{ formatCompact(novel.viewCount) }}</span>
              <span><BookOpen :size="16" aria-hidden="true" /> {{ pluralize(novel.chapterCount, 'rozdział', 'rozdziały', 'rozdziałów') }}</span>
            </div>
            <div class="hero__actions">
              <BaseButton :to="{ name: 'chapter', params: { slug: novel.slug, number: 1 } }" size="lg" :icon="Play">Czytaj</BaseButton>
              <BaseButton :to="{ name: 'novel', params: { slug: novel.slug } }" size="lg" variant="secondary">Szczegóły</BaseButton>
            </div>
          </div>
        </div>
      </SwiperSlide>
    </Swiper>
  </section>
</template>

<script setup>
import { computed } from 'vue';
import { Swiper, SwiperSlide } from 'swiper/vue';
import { A11y, Autoplay, Keyboard, Pagination } from 'swiper/modules';
import 'swiper/css';
import 'swiper/css/pagination';
import { BookOpen, Eye, Flame, Play } from 'lucide-vue-next';
import { assetUrl } from '@/api/client';
import { formatCompact, pluralize } from '@/utils/format';
import NovelCover from './NovelCover.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseTag from '@/components/ui/BaseTag.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import StarRating from '@/components/ui/StarRating.vue';

defineProps({
  novels: { type: Array, default: () => [] },
  loading: Boolean,
});

const modules = [A11y, Autoplay, Keyboard, Pagination];
const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
const autoplay = computed(() => (reducedMotion ? false : { delay: 7000, pauseOnMouseEnter: true, disableOnInteraction: false }));
</script>

<style scoped lang="scss">
.hero {
  position: relative;
  overflow: hidden;
  min-height: 520px;
  background: var(--bg-elevated);
  border-bottom: 1px solid var(--border);
}

.hero__swiper { --swiper-pagination-color: #fff; --swiper-pagination-bullet-inactive-color: #fff; --swiper-pagination-bullet-inactive-opacity: 0.4; }

.hero__backdrop {
  position: absolute;
  inset: 0;
  overflow: hidden;
  img { width: 100%; height: 100%; object-fit: cover; filter: blur(48px) saturate(1.4); transform: scale(1.3); opacity: 0.55; }
  &::after {
    content: '';
    position: absolute;
    inset: 0;
    background: linear-gradient(90deg, rgba(8, 8, 14, 0.92) 0%, rgba(8, 8, 14, 0.72) 55%, rgba(8, 8, 14, 0.45) 100%),
      linear-gradient(0deg, rgba(8, 8, 14, 0.75) 0%, transparent 40%);
  }
}

.hero__slide {
  position: relative;
  display: grid;
  gap: var(--space-5);
  align-items: center;
  padding-top: var(--space-6);
  padding-bottom: var(--space-8);
  color: #f6f6fb;
  grid-template-columns: 1fr;
  @include sm { grid-template-columns: 200px 1fr; gap: var(--space-6); }
  @include md { grid-template-columns: 260px 1fr; padding-top: var(--space-7); gap: var(--space-7); }
}

.hero__slide--loading { color: var(--text); }
.hero__cover-skeleton { aspect-ratio: 2 / 3; width: 160px; @include sm { width: 100%; } }

.hero__cover { width: 150px; @include sm { width: 100%; } }

.hero__content { display: flex; flex-direction: column; gap: var(--space-3); max-width: 640px; }
.hero__eyebrow {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  font-weight: 700;
  font-size: 0.85rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: #fda4af;
}
.hero__title { font-size: clamp(1.9rem, 5vw, 3.4rem); font-weight: 800; letter-spacing: -0.02em; }
.hero__author { color: rgba(246, 246, 251, 0.78); font-weight: 500; }
.hero__tags { display: flex; gap: var(--space-2); flex-wrap: wrap; }
.hero__synopsis { color: rgba(246, 246, 251, 0.85); @include line-clamp(3); }
.hero__stats {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-4);
  color: rgba(246, 246, 251, 0.85);
  font-size: 0.9rem;
  span { display: inline-flex; align-items: center; gap: 6px; }
  :deep(.stars__count), :deep(.stars__none) { color: rgba(246, 246, 251, 0.7); }
}
.hero__actions { display: flex; gap: var(--space-3); flex-wrap: wrap; margin-top: var(--space-2);
  :deep(.btn--secondary) { background: rgba(255, 255, 255, 0.12); color: #fff; border-color: rgba(255, 255, 255, 0.22); }
}
</style>
