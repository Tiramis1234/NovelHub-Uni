<template>
  <div class="container library">
    <header class="library__header">
      <h1>Biblioteka</h1>
      <p class="text-muted">Powieści, które obserwujesz, z miejscem, w którym skończyłeś czytać.</p>
    </header>

    <ErrorState v-if="library.error.value" :error="library.error.value" @retry="library.run()" />
    <div v-else-if="library.loading.value && !library.data.value" class="items">
      <div v-for="n in 4" :key="n" class="item">
        <BaseSkeleton height="auto" style="aspect-ratio: 2 / 3" radius="var(--radius-sm)" />
        <div class="item__body"><BaseSkeleton width="60%" height="1.2rem" /><BaseSkeleton width="40%" /><BaseSkeleton width="100%" height="6px" /></div>
      </div>
    </div>
    <EmptyState
      v-else-if="!library.data.value?.length"
      :icon="LibraryBig"
      title="Twoja biblioteka jest pusta"
      description="Dodaj powieść przyciskiem „Dodaj do biblioteki” na jej stronie, a pojawi się tutaj razem z postępem czytania."
    >
      <BaseButton to="/series" :icon="Compass">Przeglądaj katalog</BaseButton>
    </EmptyState>
    <ul v-else class="items">
      <li v-for="item in library.data.value" :key="item.slug" class="item">
        <RouterLink :to="{ name: 'novel', params: { slug: item.slug } }" tabindex="-1">
          <NovelCover :url="item.coverUrl" :title="item.title" size="sm" decorative />
        </RouterLink>
        <div class="item__body">
          <RouterLink :to="{ name: 'novel', params: { slug: item.slug } }" class="item__title">{{ item.title }}</RouterLink>
          <p class="item__author">{{ item.author }}</p>
          <p class="item__progress-label">
            <template v-if="item.lastChapterNumber">Rozdział {{ item.lastChapterNumber }}/{{ item.chapterCount }} · {{ percent(item) }}%</template>
            <template v-else>Jeszcze nie zaczęto · {{ pluralize(item.chapterCount, 'rozdział', 'rozdziały', 'rozdziałów') }}</template>
          </p>
          <div class="progress" role="progressbar" :aria-valuenow="percent(item)" aria-valuemin="0" aria-valuemax="100" :aria-label="`Postęp: ${percent(item)}%`">
            <span :style="{ width: `${percent(item)}%` }" />
          </div>
          <div class="item__actions">
            <BaseButton size="sm" :icon="Play" :to="{ name: 'chapter', params: { slug: item.slug, number: item.lastChapterNumber ?? 1 } }">
              {{ item.lastChapterNumber ? 'Czytaj dalej' : 'Zacznij czytać' }}
            </BaseButton>
            <BaseButton size="sm" variant="ghost" :icon="Trash2" :loading="removing === item.slug" @click="remove(item)">Usuń</BaseButton>
          </div>
        </div>
      </li>
    </ul>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { Compass, LibraryBig, Play, Trash2 } from 'lucide-vue-next';
import { meApi } from '@/api';
import { useAsync } from '@/composables/useAsync';
import { useToastStore } from '@/stores/toast';
import { pluralize } from '@/utils/format';
import NovelCover from '@/components/novel/NovelCover.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import EmptyState from '@/components/ui/EmptyState.vue';
import ErrorState from '@/components/ui/ErrorState.vue';

const toast = useToastStore();
const library = useAsync(() => meApi.library());
const removing = ref(null);

const percent = (item) => Math.round(((item.lastChapterNumber ?? 0) / Math.max(1, item.chapterCount)) * 100);

async function remove(item) {
  removing.value = item.slug;
  try {
    await meApi.removeFromLibrary(item.slug);
    library.data.value = library.data.value.filter((i) => i.slug !== item.slug);
    toast.success(`Usunięto „${item.title}” z biblioteki.`);
  } catch (e) {
    toast.error(e.message);
  } finally {
    removing.value = null;
  }
}
</script>

<style scoped lang="scss">
.library { padding-top: var(--space-6); }
.library__header { margin-bottom: var(--space-5); display: flex; flex-direction: column; gap: var(--space-2);
  h1 { font-size: 2rem; @include md { font-size: 2.6rem; } }
}
.items { list-style: none; margin: 0; padding: 0; display: grid; gap: var(--space-4); @include md { grid-template-columns: 1fr 1fr; } }
.item {
  display: grid;
  grid-template-columns: 92px 1fr;
  gap: var(--space-4);
  padding: var(--space-4);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--surface);
}
.item__body { display: flex; flex-direction: column; gap: 6px; min-width: 0; }
.item__title { font-family: var(--font-display); font-weight: 700; font-size: 1.15rem; @include line-clamp(2); &:hover { color: var(--accent-text); } }
.item__author { color: var(--text-muted); font-size: 0.88rem; @include line-clamp(1); }
.item__progress-label { font-size: 0.85rem; color: var(--text-muted); margin-top: auto; }
.item__actions { display: flex; gap: var(--space-2); flex-wrap: wrap; margin-top: var(--space-2); }
.progress {
  height: 6px;
  border-radius: var(--radius-pill);
  background: var(--surface-2);
  overflow: hidden;
  span { display: block; height: 100%; background: var(--gradient-accent); border-radius: inherit; }
}
</style>
