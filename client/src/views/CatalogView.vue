<template>
  <div class="container catalog">
    <header class="catalog__header">
      <div>
        <h1>Katalog</h1>
        <p class="text-muted" aria-live="polite">
          <template v-if="result.data.value">{{ pluralize(result.data.value.totalCount, 'powieść', 'powieści', 'powieści') }}</template>
          <template v-else>&nbsp;</template>
        </p>
      </div>
      <div class="catalog__controls">
        <BaseInput v-model="search" :icon="Search" type="search" placeholder="Tytuł lub autor…" aria-label="Szukaj w katalogu" class="catalog__search" />
        <label class="select">
          <span class="sr-only">Sortowanie</span>
          <ArrowDownUp :size="16" aria-hidden="true" />
          <select :value="filters.sort || 'updated'" @change="apply({ sort: $event.target.value === 'updated' ? undefined : $event.target.value })">
            <option v-for="o in SORT_OPTIONS" :key="o.value" :value="o.value">{{ o.label }}</option>
          </select>
        </label>
        <BaseButton variant="secondary" :icon="SlidersHorizontal" class="catalog__filters-btn" @click="filtersOpen = true">
          Filtry<span v-if="activeFilterCount" class="badge">{{ activeFilterCount }}</span>
        </BaseButton>
      </div>
    </header>

    <div class="catalog__layout">
      <aside class="catalog__sidebar" aria-label="Filtry">
        <CatalogFilters :model-value="filters" :genres="genres.data.value ?? []" @update:model-value="apply" @reset="reset" />
      </aside>

      <section class="catalog__results" aria-label="Wyniki">
        <ErrorState v-if="result.error.value" :error="result.error.value" @retry="load" />
        <EmptyState
          v-else-if="!result.loading.value && result.data.value?.items.length === 0"
          :icon="SearchX"
          title="Brak wyników"
          description="Nie znaleźliśmy powieści pasujących do wybranych filtrów."
        >
          <BaseButton variant="secondary" :icon="RotateCcw" @click="reset">Wyczyść filtry</BaseButton>
        </EmptyState>
        <template v-else>
          <NovelGrid :novels="result.data.value?.items ?? []" :loading="result.loading.value && !result.data.value" :skeletons="12" class="catalog__grid" :class="{ 'is-refreshing': result.loading.value }" />
          <BasePagination v-if="result.data.value" :page="result.data.value.page" :total-pages="result.data.value.totalPages" @change="goToPage" />
        </template>
      </section>
    </div>

    <BaseDrawer :open="filtersOpen" title="Filtry" side="bottom" @close="filtersOpen = false">
      <CatalogFilters :model-value="filters" :genres="genres.data.value ?? []" @update:model-value="apply" @reset="reset" />
      <template #footer>
        <BaseButton block @click="filtersOpen = false">Pokaż wyniki</BaseButton>
      </template>
    </BaseDrawer>
  </div>
</template>

<script setup>
import { computed, ref, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ArrowDownUp, RotateCcw, Search, SearchX, SlidersHorizontal } from 'lucide-vue-next';
import { novelsApi } from '@/api';
import { useAsync } from '@/composables/useAsync';
import { useDebouncedRef } from '@/composables/useDebounce';
import { SORT_OPTIONS, pluralize } from '@/utils/format';
import CatalogFilters from '@/components/novel/CatalogFilters.vue';
import NovelGrid from '@/components/novel/NovelGrid.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseInput from '@/components/ui/BaseInput.vue';
import BaseDrawer from '@/components/ui/BaseDrawer.vue';
import BasePagination from '@/components/ui/BasePagination.vue';
import EmptyState from '@/components/ui/EmptyState.vue';
import ErrorState from '@/components/ui/ErrorState.vue';

const route = useRoute();
const router = useRouter();
const filtersOpen = ref(false);

// The URL query is the single source of truth for filters (shareable, back button works).
const filters = computed(() => {
  const pick = (key) => (typeof route.query[key] === 'string' && route.query[key] ? route.query[key] : undefined);
  return { q: pick('q'), genres: pick('genres'), status: pick('status'), sort: pick('sort'), page: pick('page') };
});

const activeFilterCount = computed(() => (filters.value.genres ? filters.value.genres.split(',').length : 0) + (filters.value.status ? 1 : 0));

function apply(patch) {
  const next = { ...filters.value, ...patch, page: undefined };
  Object.keys(next).forEach((k) => next[k] === undefined && delete next[k]);
  router.replace({ query: next });
}

function reset() {
  search.value = '';
  router.replace({ query: filters.value.sort ? { sort: filters.value.sort } : {} });
}

function goToPage(page) {
  router.push({ query: { ...route.query, page: page > 1 ? String(page) : undefined } });
  window.scrollTo({ top: 0, behavior: 'smooth' });
}

const search = ref(filters.value.q ?? '');
const debouncedSearch = useDebouncedRef(search, 300);
watch(debouncedSearch, (value) => {
  const q = value.trim();
  if ((q || undefined) !== filters.value.q) apply({ q: q || undefined });
});
watch(() => filters.value.q, (q) => {
  if ((q ?? '') !== search.value.trim()) search.value = q ?? '';
});

const genres = useAsync(() => novelsApi.genres());

let controller;
const result = useAsync(
  () => {
    controller?.abort();
    controller = new AbortController();
    const f = filters.value;
    return novelsApi.search({ q: f.q, genres: f.genres, status: f.status, sort: f.sort, page: f.page, pageSize: 24 }, controller.signal);
  },
  { immediate: false },
);
const load = () => result.run();
watch(filters, load, { immediate: true });
</script>

<style scoped lang="scss">
.catalog { padding-top: var(--space-6); }

.catalog__header {
  display: flex;
  flex-direction: column;
  gap: var(--space-4);
  margin-bottom: var(--space-5);
  h1 { font-size: 2rem; @include md { font-size: 2.6rem; } }
  @include md { flex-direction: row; align-items: flex-end; justify-content: space-between; }
}

.catalog__controls { display: flex; gap: var(--space-3); flex-wrap: wrap; align-items: center; }
.catalog__search { flex: 1 1 100%; @include md { flex: 1 1 280px; min-width: 240px; } }

.select {
  flex: 1;
  @include md { flex: none; }
  position: relative;
  display: inline-flex;
  align-items: center;
  height: 46px;
  padding: 0 var(--space-3) 0 var(--space-4);
  gap: var(--space-2);
  border-radius: var(--radius-md);
  border: 1px solid var(--border-strong);
  background: var(--bg-elevated);
  color: var(--text-muted);
  &:has(:focus-visible) { @include focus-ring; }
  select { flex: 1; border: 0; background: transparent; color: var(--text); font-weight: 600; outline: none; cursor: pointer; padding-right: var(--space-2); }
  option { background: var(--bg-elevated); color: var(--text); }
}

.catalog__filters-btn { height: 46px; @include md { display: none; } }
.badge {
  display: inline-grid;
  place-items: center;
  min-width: 20px;
  height: 20px;
  margin-left: 6px;
  padding: 0 6px;
  border-radius: var(--radius-pill);
  background: var(--accent);
  color: var(--on-accent);
  font-size: 0.75rem;
}

.catalog__layout {
  display: grid;
  gap: var(--space-6);
  @include md { grid-template-columns: 260px 1fr; }
}

.catalog__sidebar {
  display: none;
  @include md {
    display: block;
    position: sticky;
    top: calc(var(--header-height) + var(--space-5));
    align-self: start;
    padding: var(--space-5);
    border-radius: var(--radius-lg);
    border: 1px solid var(--border);
    background: var(--surface);
  }
}

.catalog__results :deep(.grid) {
  @include md { grid-template-columns: repeat(4, minmax(0, 1fr)); }
  @include lg { grid-template-columns: repeat(5, minmax(0, 1fr)); }
}
.catalog__grid { transition: opacity var(--duration) ease; }
.catalog__grid.is-refreshing { opacity: 0.55; }
</style>
