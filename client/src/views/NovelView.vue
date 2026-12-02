<template>
  <div>
    <NotFoundView v-if="novel.error.value?.status === 404" message="Nie znaleźliśmy takiej powieści. Może zmienił się jej adres?" />
    <div v-else-if="novel.error.value" class="container section">
      <ErrorState :error="novel.error.value" @retry="novel.run()" />
    </div>

    <template v-else>
      <section class="hero">
        <div class="hero__backdrop" aria-hidden="true">
          <img v-if="n?.coverUrl" :src="assetUrl(n.coverUrl)" alt="" />
        </div>
        <div class="hero__inner container">
          <div class="hero__cover">
            <BaseSkeleton v-if="!n" height="auto" radius="var(--radius-lg)" style="aspect-ratio: 2 / 3" />
            <NovelCover v-else :url="n.coverUrl" :title="n.title" size="lg" />
          </div>

          <div v-if="!n" class="hero__info">
            <BaseSkeleton height="2.6rem" width="70%" />
            <BaseSkeleton height="1rem" width="40%" />
            <BaseSkeleton height="1rem" width="55%" />
          </div>
          <div v-else class="hero__info">
            <div class="hero__tags">
              <BaseTag :variant="n.status === 'completed' ? 'success' : n.status === 'hiatus' ? 'warning' : 'accent'">{{ STATUS_LABELS[n.status] }}</BaseTag>
              <BaseTag v-for="g in n.genres" :key="g.slug" :to="{ name: 'catalog', query: { genres: g.slug } }">{{ g.name }}</BaseTag>
            </div>
            <h1 class="hero__title">{{ n.title }}</h1>
            <p class="hero__author">{{ n.author }}</p>

            <dl class="stats">
              <div><dt>Ocena</dt><dd><StarRating :value="n.rating.average" :count="n.rating.count" /></dd></div>
              <div><dt>Wyświetlenia</dt><dd><Eye :size="16" aria-hidden="true" /> {{ formatNumber(n.viewCount) }}</dd></div>
              <div><dt>Rozdziały</dt><dd><BookOpen :size="16" aria-hidden="true" /> {{ n.chapters.length }}</dd></div>
              <div><dt>Aktualizacja</dt><dd><Clock :size="16" aria-hidden="true" /> {{ relativeTime(n.updatedAt) }}</dd></div>
            </dl>

            <div class="hero__actions">
              <BaseButton v-if="n.chapters.length" :to="readLink" size="lg" :icon="Play">{{ readLabel }}</BaseButton>
              <BaseButton
                size="lg"
                variant="secondary"
                :icon="inLibrary ? BookmarkCheck : BookmarkPlus"
                :loading="libraryBusy"
                :aria-pressed="inLibrary ? 'true' : 'false'"
                @click="toggleLibrary"
              >
                {{ inLibrary ? 'W bibliotece' : 'Dodaj do biblioteki' }}
              </BaseButton>
            </div>

            <div class="rate">
              <span class="rate__label">{{ n.rating.myRating ? 'Twoja ocena' : 'Oceń powieść' }}</span>
              <StarRating interactive :model-value="n.rating.myRating" :size="22" :disabled="ratingBusy" @update:model-value="rate" />
              <button v-if="n.rating.myRating" type="button" class="rate__remove" :disabled="ratingBusy" @click="removeRating">Usuń ocenę</button>
            </div>
          </div>
        </div>
      </section>

      <div v-if="n" class="container">
        <div class="tabs" role="tablist" aria-label="Sekcje powieści" @keydown.right.prevent="moveTab(1)" @keydown.left.prevent="moveTab(-1)">
          <button
            v-for="t in tabs"
            :id="`tab-${t.id}`"
            :key="t.id"
            :ref="(el) => (tabRefs[t.id] = el)"
            type="button"
            role="tab"
            class="tabs__tab"
            :class="{ 'is-active': tab === t.id }"
            :aria-selected="tab === t.id ? 'true' : 'false'"
            :aria-controls="`panel-${t.id}`"
            :tabindex="tab === t.id ? 0 : -1"
            @click="selectTab(t.id)"
          >
            {{ t.label }}<span v-if="t.count != null" class="tabs__count">{{ t.count }}</span>
          </button>
        </div>

        <section v-show="tab === 'about'" id="panel-about" role="tabpanel" aria-labelledby="tab-about" class="panel about">
          <div class="about__text">
            <p v-for="(p, i) in paragraphs" :key="i">{{ p }}</p>
          </div>
          <aside class="about__source">
            <h2>Źródło</h2>
            <dl>
              <template v-if="n.sourceUrl">
                <dt>Tekst</dt>
                <dd><a :href="n.sourceUrl" target="_blank" rel="noopener">Wolne Lektury <ExternalLink :size="14" aria-hidden="true" /></a></dd>
              </template>
              <template v-if="n.license"><dt>Licencja</dt><dd>{{ n.license }}</dd></template>
              <template v-if="n.coverAttribution"><dt>Okładka</dt><dd>{{ n.coverAttribution }}</dd></template>
              <dt>Dodano</dt><dd>{{ formatDate(n.createdAt) }}</dd>
            </dl>
          </aside>
        </section>

        <section v-show="tab === 'chapters'" id="panel-chapters" role="tabpanel" aria-labelledby="tab-chapters" class="panel">
          <div class="chapters__toolbar">
            <BaseInput v-model="chapterFilter" :icon="Search" type="search" placeholder="Numer lub tytuł rozdziału…" aria-label="Szukaj rozdziału" class="chapters__search" />
            <BaseButton variant="secondary" :icon="ArrowDownUp" @click="reversed = !reversed">{{ reversed ? 'Od najnowszych' : 'Od pierwszego' }}</BaseButton>
          </div>
          <ol class="chapters">
            <li v-for="c in visibleChapters" :key="c.number">
              <RouterLink
                :to="{ name: 'chapter', params: { slug: n.slug, number: c.number } }"
                class="chapter"
                :class="{ 'is-read': lastRead && c.number <= lastRead, 'is-current': c.number === lastRead }"
              >
                <span class="chapter__number">{{ c.number }}</span>
                <span class="chapter__title">{{ c.title }}</span>
                <span v-if="c.number === lastRead" class="chapter__badge">ostatnio czytany</span>
                <time class="chapter__date" :datetime="c.createdAt">{{ formatDate(c.createdAt) }}</time>
              </RouterLink>
            </li>
          </ol>
          <p v-if="!visibleChapters.length" class="text-muted">Brak rozdziałów pasujących do wyszukiwania.</p>
        </section>

        <section v-if="commentsVisited" v-show="tab === 'comments'" id="panel-comments" role="tabpanel" aria-labelledby="tab-comments" class="panel">
          <CommentSection :slug="n.slug" title="Komentarze o powieści" />
        </section>
      </div>
    </template>
  </div>
</template>

<script setup>
import { computed, reactive, ref, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ArrowDownUp, BookmarkCheck, BookmarkPlus, BookOpen, Clock, ExternalLink, Eye, Play, Search } from 'lucide-vue-next';
import { meApi, novelsApi } from '@/api';
import { assetUrl } from '@/api/client';
import { useAsync } from '@/composables/useAsync';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';
import { STATUS_LABELS, formatDate, formatNumber, relativeTime } from '@/utils/format';
import NovelCover from '@/components/novel/NovelCover.vue';
import CommentSection from '@/components/comments/CommentSection.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseInput from '@/components/ui/BaseInput.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import BaseTag from '@/components/ui/BaseTag.vue';
import ErrorState from '@/components/ui/ErrorState.vue';
import StarRating from '@/components/ui/StarRating.vue';
import NotFoundView from './NotFoundView.vue';

const route = useRoute();
const router = useRouter();
const auth = useAuthStore();
const toast = useToastStore();

const slug = computed(() => route.params.slug);
const novel = useAsync(() => novelsApi.get(slug.value));
const n = computed(() => novel.data.value);

watch(() => auth.isAuthenticated, () => novel.run());
watch(n, (value) => {
  if (value) document.title = `${value.title} · NovelHub`;
});

// Count the view once per page visit (the API deduplicates per viewer per day).
novelsApi.recordView(slug.value).catch(() => {});

const tabs = computed(() => [
  { id: 'about', label: 'Opis' },
  { id: 'chapters', label: 'Rozdziały', count: n.value?.chapters.length },
  { id: 'comments', label: 'Komentarze' },
]);
const validTabs = ['about', 'chapters', 'comments'];
const tab = ref(validTabs.includes(route.hash.slice(1)) ? route.hash.slice(1) : 'about');
const commentsVisited = ref(tab.value === 'comments');
const tabRefs = reactive({});

function selectTab(id) {
  tab.value = id;
  if (id === 'comments') commentsVisited.value = true;
  router.replace({ hash: id === 'about' ? '' : `#${id}` });
}

function moveTab(delta) {
  const index = (validTabs.indexOf(tab.value) + delta + validTabs.length) % validTabs.length;
  selectTab(validTabs[index]);
  tabRefs[validTabs[index]]?.focus();
}

const paragraphs = computed(() => (n.value?.description ?? '').split(/\n{2,}/).filter(Boolean));

const lastRead = computed(() => n.value?.reading?.lastChapterNumber ?? null);
const inLibrary = computed(() => !!n.value?.reading?.inLibrary);
const readLink = computed(() => ({ name: 'chapter', params: { slug: slug.value, number: lastRead.value ?? n.value?.chapters[0]?.number ?? 1 } }));
const readLabel = computed(() => (lastRead.value ? `Kontynuuj od rozdziału ${lastRead.value}` : 'Czytaj od początku'));

const chapterFilter = ref('');
const reversed = ref(false);
const visibleChapters = computed(() => {
  const q = chapterFilter.value.trim().toLowerCase();
  let list = n.value?.chapters ?? [];
  if (q) list = list.filter((c) => String(c.number) === q || c.title.toLowerCase().includes(q));
  return reversed.value ? [...list].reverse() : list;
});

function requireLogin() {
  router.push({ name: 'login', query: { redirect: route.fullPath } });
}

const libraryBusy = ref(false);
async function toggleLibrary() {
  if (!auth.isAuthenticated) return requireLogin();
  libraryBusy.value = true;
  try {
    const state = inLibrary.value ? await meApi.removeFromLibrary(slug.value) : await meApi.addToLibrary(slug.value);
    novel.data.value = { ...n.value, reading: state };
    toast.success(state.inLibrary ? 'Dodano do biblioteki.' : 'Usunięto z biblioteki.');
  } catch (e) {
    toast.error(e.message);
  } finally {
    libraryBusy.value = false;
  }
}

const ratingBusy = ref(false);
async function applyRating(action, message) {
  if (!auth.isAuthenticated) return requireLogin();
  ratingBusy.value = true;
  try {
    const rating = await action();
    novel.data.value = { ...n.value, rating };
    toast.success(message);
  } catch (e) {
    toast.error(e.message);
  } finally {
    ratingBusy.value = false;
  }
}
const rate = (value) => applyRating(() => novelsApi.rate(slug.value, value), `Oceniono na ${value}/5.`);
const removeRating = () => applyRating(() => novelsApi.removeRating(slug.value), 'Usunięto ocenę.');
</script>

<style scoped lang="scss">
.hero { position: relative; overflow: hidden; border-bottom: 1px solid var(--border); background: var(--bg-elevated); }
.hero__backdrop {
  position: absolute;
  inset: 0;
  img { width: 100%; height: 100%; object-fit: cover; filter: blur(56px) saturate(1.4); transform: scale(1.3); opacity: 0.5; }
  &::after { content: ''; position: absolute; inset: 0; background: linear-gradient(180deg, rgba(8, 8, 14, 0.55) 0%, rgba(8, 8, 14, 0.88) 100%); }
}
.hero__inner {
  position: relative;
  display: grid;
  gap: var(--space-5);
  padding-top: var(--space-6);
  padding-bottom: var(--space-6);
  color: #f6f6fb;
  @include sm { grid-template-columns: 220px 1fr; gap: var(--space-6); align-items: end; }
  @include md { grid-template-columns: 280px 1fr; padding-top: var(--space-7); padding-bottom: var(--space-7); }
}
.hero__cover { width: 170px; @include sm { width: 100%; } }
.hero__info { display: flex; flex-direction: column; gap: var(--space-3); }
.hero__tags { display: flex; flex-wrap: wrap; gap: var(--space-2);
  :deep(.tag:not(.tag--success):not(.tag--warning):not(.tag--accent)) { background: rgba(255, 255, 255, 0.12); color: #fff; border-color: rgba(255, 255, 255, 0.2); }
  :deep(a.tag:hover) { background: rgba(255, 255, 255, 0.22); }
}
.hero__title { font-size: clamp(2rem, 5vw, 3.4rem); font-weight: 800; letter-spacing: -0.02em; }
.hero__author { color: rgba(246, 246, 251, 0.8); font-size: 1.05rem; }

.stats {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: var(--space-3);
  margin: var(--space-2) 0;
  @include md { grid-template-columns: repeat(4, max-content); gap: var(--space-6); }
  div { display: flex; flex-direction: column; gap: 2px; }
  dt { font-size: 0.75rem; text-transform: uppercase; letter-spacing: 0.06em; color: rgba(246, 246, 251, 0.65); }
  dd { margin: 0; display: inline-flex; align-items: center; gap: 6px; font-weight: 600; }
  :deep(.stars__count), :deep(.stars__none) { color: rgba(246, 246, 251, 0.7); }
}

.hero__actions { display: flex; flex-wrap: wrap; gap: var(--space-3);
  :deep(.btn--secondary) { background: rgba(255, 255, 255, 0.12); color: #fff; border-color: rgba(255, 255, 255, 0.22); }
  :deep(.btn--secondary[aria-pressed='true']) { background: rgba(52, 211, 153, 0.18); border-color: rgba(52, 211, 153, 0.5); }
}

.rate { display: flex; align-items: center; gap: var(--space-3); flex-wrap: wrap; margin-top: var(--space-2);
  :deep(.stars__star:not(.is-on)) { color: rgba(246, 246, 251, 0.45); }
}
.rate__label { font-size: 0.9rem; color: rgba(246, 246, 251, 0.75); }
.rate__remove { border: 0; background: transparent; color: rgba(246, 246, 251, 0.75); text-decoration: underline; font-size: 0.85rem; }

.tabs {
  position: sticky;
  top: var(--header-height);
  z-index: 10;
  display: flex;
  gap: var(--space-1);
  margin: 0 calc(-1 * var(--space-4));
  padding: var(--space-3) var(--space-4) 0;
  background: var(--bg);
  border-bottom: 1px solid var(--border);
  overflow-x: auto;
}
.tabs__tab {
  display: inline-flex;
  align-items: center;
  gap: var(--space-2);
  padding: var(--space-3) var(--space-4);
  border: 0;
  border-bottom: 3px solid transparent;
  background: transparent;
  color: var(--text-muted);
  font-weight: 700;
  white-space: nowrap;
  &:hover { color: var(--text); }
  &.is-active { color: var(--text); border-bottom-color: var(--accent); }
}
.tabs__count { padding: 1px 8px; border-radius: var(--radius-pill); background: var(--surface-2); font-size: 0.78rem; color: var(--text-muted); }

.panel { padding: var(--space-6) 0; }

.about { display: grid; gap: var(--space-6); @include md { grid-template-columns: 1fr 320px; } }
.about__text { display: flex; flex-direction: column; gap: var(--space-4); font-size: 1.05rem; line-height: 1.7; max-width: 70ch; }
.about__source {
  align-self: start;
  padding: var(--space-5);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--surface);
  h2 { font-size: 1.05rem; margin-bottom: var(--space-3); }
  dl { margin: 0; display: grid; gap: var(--space-1) 0; }
  dt { font-size: 0.75rem; text-transform: uppercase; letter-spacing: 0.06em; color: var(--text-subtle); margin-top: var(--space-2); }
  dd { margin: 0; font-size: 0.92rem; }
  a { color: var(--accent-text); display: inline-flex; align-items: center; gap: 4px; font-weight: 600; }
}

.chapters__toolbar { display: flex; gap: var(--space-3); flex-wrap: wrap; margin-bottom: var(--space-4); }
.chapters__search { flex: 1 1 240px; }
.chapters { list-style: none; margin: 0; padding: 0; display: grid; gap: var(--space-1); @include md { grid-template-columns: 1fr 1fr; column-gap: var(--space-5); } }
.chapter {
  display: grid;
  grid-template-columns: 44px 1fr auto;
  align-items: center;
  gap: var(--space-3);
  padding: var(--space-3);
  border-radius: var(--radius-md);
  transition: background-color var(--duration) ease;
  &:hover { background: var(--surface-2); }
  &.is-read { color: var(--text-subtle); .chapter__number { background: transparent; } }
  &.is-current { color: var(--text); background: rgba(124, 58, 237, 0.1); }
}
.chapter__number {
  display: grid;
  place-items: center;
  height: 32px;
  border-radius: var(--radius-sm);
  background: var(--surface-2);
  font-weight: 700;
  font-size: 0.85rem;
  font-variant-numeric: tabular-nums;
}
.chapter__title { min-width: 0; font-weight: 600; @include line-clamp(1); }
.chapter__badge { grid-column: 2; font-size: 0.75rem; color: var(--accent-text); font-weight: 700; }
.chapter__date { grid-column: 3; grid-row: 1; color: var(--text-subtle); font-size: 0.8rem; white-space: nowrap; display: none; @include sm { display: block; } }
</style>
