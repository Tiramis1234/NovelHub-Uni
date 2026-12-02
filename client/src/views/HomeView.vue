<template>
  <div>
    <HeroCarousel :novels="featured.data.value ?? []" :loading="featured.loading.value" />

    <div class="container">
      <section v-if="auth.isAuthenticated && continueReading.length" class="section" aria-labelledby="continue-heading">
        <div class="section-header">
          <h2 id="continue-heading">Czytaj dalej</h2>
          <RouterLink to="/library" class="see-all">Biblioteka <ArrowRight :size="16" aria-hidden="true" /></RouterLink>
        </div>
        <div class="continue">
          <RouterLink
            v-for="item in continueReading"
            :key="item.slug"
            :to="{ name: 'chapter', params: { slug: item.slug, number: item.lastChapterNumber ?? 1 } }"
            class="continue__item"
          >
            <NovelCover :url="item.coverUrl" :title="item.title" size="sm" decorative class="continue__cover" />
            <div class="continue__body">
              <strong>{{ item.title }}</strong>
              <span>Rozdział {{ item.lastChapterNumber ?? 1 }} z {{ item.chapterCount }}</span>
              <div class="progress" role="progressbar" :aria-valuenow="percent(item)" aria-valuemin="0" aria-valuemax="100" :aria-label="`Postęp: ${percent(item)}%`">
                <span :style="{ width: `${percent(item)}%` }" />
              </div>
            </div>
          </RouterLink>
        </div>
      </section>

      <div class="home-columns">
        <section class="section" aria-labelledby="updated-heading">
          <div class="section-header">
            <h2 id="updated-heading">Ostatnio aktualizowane</h2>
            <RouterLink :to="{ name: 'catalog', query: { sort: 'updated' } }" class="see-all">Więcej <ArrowRight :size="16" aria-hidden="true" /></RouterLink>
          </div>
          <ErrorState v-if="updated.error.value" :error="updated.error.value" @retry="updated.run()" />
          <div v-else-if="updated.loading.value" class="rows">
            <div v-for="n in 6" :key="n" class="row-skeleton">
              <BaseSkeleton width="56px" height="84px" />
              <div><BaseSkeleton height="1rem" width="60%" /><BaseSkeleton height="0.8rem" width="40%" style="margin-top: 8px" /></div>
            </div>
          </div>
          <div v-else class="rows">
            <NovelRow v-for="novel in updated.data.value" :key="novel.slug" :novel="novel" />
          </div>
        </section>

        <section class="section" aria-labelledby="genres-heading">
          <div class="section-header"><h2 id="genres-heading">Gatunki</h2></div>
          <div class="genres">
            <template v-if="genres.loading.value">
              <BaseSkeleton v-for="n in 8" :key="n" height="64px" radius="var(--radius-md)" />
            </template>
            <RouterLink
              v-for="(genre, index) in genres.data.value ?? []"
              v-else
              :key="genre.slug"
              :to="{ name: 'catalog', query: { genres: genre.slug } }"
              class="genre"
              :style="{ '--hue': (index * 47 + 260) % 360 }"
            >
              <span class="genre__name">{{ genre.name }}</span>
              <span class="genre__count">{{ genre.novelCount }}</span>
            </RouterLink>
          </div>
        </section>
      </div>

      <section class="section" aria-labelledby="top-heading">
        <div class="section-header">
          <h2 id="top-heading"><Trophy :size="22" class="heading-icon" aria-hidden="true" /> Najwyżej oceniane</h2>
          <RouterLink :to="{ name: 'catalog', query: { sort: 'rating' } }" class="see-all">Więcej <ArrowRight :size="16" aria-hidden="true" /></RouterLink>
        </div>
        <ErrorState v-if="topRated.error.value" :error="topRated.error.value" @retry="topRated.run()" />
        <EmptyState v-else-if="!topRated.loading.value && !topRated.data.value?.length" title="Jeszcze nic tu nie ma" description="Ranking pojawi się, gdy powieści zbiorą co najmniej 3 oceny." />
        <NovelGrid v-else :novels="topRated.data.value ?? []" :loading="topRated.loading.value" />
      </section>
    </div>
  </div>
</template>

<script setup>
import { computed, watch } from 'vue';
import { ArrowRight, Trophy } from 'lucide-vue-next';
import { meApi, novelsApi } from '@/api';
import { useAsync } from '@/composables/useAsync';
import { useAuthStore } from '@/stores/auth';
import HeroCarousel from '@/components/novel/HeroCarousel.vue';
import NovelGrid from '@/components/novel/NovelGrid.vue';
import NovelRow from '@/components/novel/NovelRow.vue';
import NovelCover from '@/components/novel/NovelCover.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import EmptyState from '@/components/ui/EmptyState.vue';
import ErrorState from '@/components/ui/ErrorState.vue';

const auth = useAuthStore();

const featured = useAsync(() => novelsApi.featured(5));
const updated = useAsync(() => novelsApi.recentlyUpdated(8));
const topRated = useAsync(() => novelsApi.topRated(12));
const genres = useAsync(() => novelsApi.genres());
const library = useAsync(() => (auth.isAuthenticated ? meApi.library() : Promise.resolve([])));

watch(() => auth.isAuthenticated, () => library.run());

const continueReading = computed(() => (library.data.value ?? []).filter((i) => i.lastChapterNumber).slice(0, 8));
const percent = (item) => Math.round(((item.lastChapterNumber ?? 0) / Math.max(1, item.chapterCount)) * 100);
</script>

<style scoped lang="scss">
.see-all { display: inline-flex; align-items: center; gap: 4px; color: var(--accent-text); font-weight: 600; font-size: 0.92rem; white-space: nowrap; }
.heading-icon { vertical-align: -3px; color: var(--star); }

.home-columns {
  display: grid;
  gap: 0 var(--space-7);
  @include md { grid-template-columns: 1.5fr 1fr; }
}

.rows { display: flex; flex-direction: column; gap: var(--space-1); margin: 0 calc(-1 * var(--space-3)); }
.row-skeleton { display: grid; grid-template-columns: 56px 1fr; gap: var(--space-4); align-items: center; padding: var(--space-3); }

.genres { display: grid; grid-template-columns: repeat(2, 1fr); gap: var(--space-3); }
.genre {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: space-between;
  min-height: 64px;
  padding: var(--space-3) var(--space-4);
  border-radius: var(--radius-md);
  overflow: hidden;
  color: #fff;
  font-weight: 700;
  background: linear-gradient(135deg, hsl(var(--hue) 65% 42%), hsl(calc(var(--hue) + 40) 70% 30%));
  transition: transform var(--duration) var(--ease-out), box-shadow var(--duration) ease;
  &:hover { transform: translateY(-2px); box-shadow: var(--shadow-md); }
}
.genre__count { padding: 2px 8px; border-radius: var(--radius-pill); background: rgba(0, 0, 0, 0.25); font-size: 0.8rem; }

.continue {
  display: grid;
  grid-auto-flow: column;
  grid-auto-columns: minmax(270px, 1fr);
  gap: var(--space-4);
  overflow-x: auto;
  padding-bottom: var(--space-3);
  scroll-snap-type: x mandatory;
}
.continue__item {
  display: grid;
  grid-template-columns: 64px 1fr;
  gap: var(--space-4);
  align-items: center;
  padding: var(--space-3);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--surface);
  scroll-snap-align: start;
  transition: border-color var(--duration) ease, background-color var(--duration) ease;
  &:hover { border-color: var(--border-strong); background: var(--surface-2); }
}
.continue__body { display: flex; flex-direction: column; gap: 4px; min-width: 0;
  strong { @include line-clamp(1); }
  span { color: var(--text-muted); font-size: 0.85rem; }
}

.progress {
  height: 6px;
  border-radius: var(--radius-pill);
  background: var(--surface-2);
  overflow: hidden;
  margin-top: 4px;
  span { display: block; height: 100%; background: var(--gradient-accent); border-radius: inherit; }
}
</style>
