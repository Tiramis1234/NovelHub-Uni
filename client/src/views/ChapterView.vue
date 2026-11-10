<template>
  <div class="reader" :class="[`reader--${readerTheme}`, `reader--${s.width}`]" :style="readerStyle">
    <div class="reader__progress" aria-hidden="true"><span :style="{ transform: `scaleX(${scrollProgress})` }" /></div>

    <NotFoundView v-if="chapter.error.value?.status === 404" message="Ten rozdział nie istnieje." :back-to="{ name: 'novel', params: { slug } }" back-label="Wróć do powieści" />
    <div v-else-if="chapter.error.value" class="container section">
      <ErrorState :error="chapter.error.value" @retry="chapter.run()" />
    </div>

    <template v-else>
      <div class="toolbar" :class="{ 'toolbar--hidden': barsHidden }">
        <div class="toolbar__inner">
          <BaseButton :to="{ name: 'novel', params: { slug } }" variant="ghost" size="sm" :icon="ArrowLeft" class="toolbar__back">
            <span class="toolbar__novel">{{ c?.novelTitle ?? '…' }}</span>
          </BaseButton>
          <div class="toolbar__actions">
            <BaseButton variant="ghost" size="sm" icon-only :icon="ListOrdered" aria-label="Lista rozdziałów" @click="listOpen = true" />
            <BaseButton variant="ghost" size="sm" icon-only :icon="ALargeSmall" aria-label="Ustawienia czytnika" @click="settingsOpen = true" />
          </div>
        </div>
      </div>

      <article class="page" :aria-busy="chapter.loading.value ? 'true' : 'false'">
        <header class="page__header">
          <p class="page__eyebrow">Rozdział {{ number }}<template v-if="c"> z {{ c.chapterCount }}</template></p>
          <h1 v-if="c" class="page__title">{{ c.title }}</h1>
          <BaseSkeleton v-else height="2.4rem" width="60%" />
        </header>

        <ChapterNav :chapter="c" :slug="slug" />

        <div v-if="!c" class="page__body">
          <BaseSkeleton v-for="n in 8" :key="n" :width="`${85 + (n % 3) * 5}%`" style="margin-bottom: 1.2em" />
        </div>
        <div v-else class="page__body">
          <template v-for="(p, i) in paragraphs" :key="i">
            <p v-if="p === '* * *'" class="page__break" aria-hidden="true">* * *</p>
            <p v-else :class="{ 'is-verse': p.includes('\n') }">{{ p }}</p>
          </template>
        </div>

        <footer v-if="c" class="page__footer">
          <p v-if="!c.nextNumber" class="page__end"><Sparkles :size="18" aria-hidden="true" /> To już koniec powieści.</p>
          <ChapterNav :chapter="c" :slug="slug" large />
        </footer>
      </article>

      <div v-if="c" class="reader__comments">
        <CommentSection :slug="slug" :chapter-number="number" title="Komentarze do rozdziału" />
      </div>

      <BaseDrawer :open="settingsOpen" title="Ustawienia czytnika" :side="isMobile ? 'bottom' : 'right'" @close="settingsOpen = false">
        <ReaderSettingsPanel />
      </BaseDrawer>

      <BaseDrawer :open="listOpen" title="Rozdziały" side="left" @close="listOpen = false">
        <p v-if="!novel" class="text-muted">Ładowanie…</p>
        <ol v-else class="toc">
          <li v-for="item in novel.chapters" :key="item.number">
            <RouterLink
              :ref="(el) => item.number === number && (currentTocItem = el)"
              :to="{ name: 'chapter', params: { slug, number: item.number } }"
              class="toc__item"
              :class="{ 'is-current': item.number === number }"
              :aria-current="item.number === number ? 'page' : undefined"
              @click="listOpen = false"
            >
              <span class="toc__number">{{ item.number }}</span>
              <span>{{ item.title }}</span>
            </RouterLink>
          </li>
        </ol>
      </BaseDrawer>
    </template>
  </div>
</template>

<script setup>
import { computed, defineComponent, h, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue';
import { RouterLink, useRoute, useRouter } from 'vue-router';
import { ALargeSmall, ArrowLeft, ChevronLeft, ChevronRight, ListOrdered, Sparkles } from 'lucide-vue-next';
import { meApi, novelsApi } from '@/api';
import { useAsync } from '@/composables/useAsync';
import { useHideOnScroll } from '@/composables/useScrollDirection';
import { useAuthStore } from '@/stores/auth';
import { useThemeStore } from '@/stores/theme';
import { useReaderSettingsStore } from '@/stores/readerSettings';
import ReaderSettingsPanel from '@/components/reader/ReaderSettingsPanel.vue';
import CommentSection from '@/components/comments/CommentSection.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseDrawer from '@/components/ui/BaseDrawer.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import ErrorState from '@/components/ui/ErrorState.vue';
import NotFoundView from './NotFoundView.vue';

const route = useRoute();
const router = useRouter();
const auth = useAuthStore();
const siteTheme = useThemeStore();
const { settings: s } = useReaderSettingsStore();

const slug = computed(() => route.params.slug);
const number = computed(() => Number(route.params.number));

const chapter = useAsync(() => novelsApi.chapter(slug.value, number.value));
const c = computed(() => chapter.data.value);
// Chapter list for the side panel; loaded lazily the first time it is opened.
const novelData = useAsync(() => novelsApi.get(slug.value), { immediate: false });
const novel = computed(() => novelData.data.value);

const settingsOpen = ref(false);
const listOpen = ref(false);
const currentTocItem = ref(null);

watch(listOpen, async (open) => {
  if (open && !novel.value) await novelData.run();
  if (open) {
    await nextTick();
    currentTocItem.value?.$el?.scrollIntoView({ block: 'center' });
  }
});

watch(c, (value) => {
  if (!value) return;
  document.title = `${value.title} – ${value.novelTitle} · NovelHub`;
  if (auth.isAuthenticated) meApi.progress(slug.value, value.number).catch(() => {});
});

const paragraphs = computed(() => (c.value?.content ?? '').split('\n\n'));

const readerTheme = computed(() => s.theme ?? siteTheme.theme);
const readerStyle = computed(() => ({
  '--reader-font-size': `${s.fontSize}px`,
  '--reader-line-height': s.lineHeight,
  '--reader-font': s.font === 'serif' ? 'var(--font-serif)' : 'var(--font-ui)',
}));

const { hidden: barsHidden } = useHideOnScroll();

const scrollProgress = ref(0);
const isMobile = ref(false);
function onScroll() {
  const max = document.documentElement.scrollHeight - window.innerHeight;
  scrollProgress.value = max > 0 ? Math.min(1, window.scrollY / max) : 0;
}
function onResize() {
  isMobile.value = window.innerWidth < 640;
}

function onKeydown(event) {
  if (event.defaultPrevented || event.altKey || event.ctrlKey || event.metaKey) return;
  const target = event.target;
  if (target instanceof HTMLElement && (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName))) return;
  if (settingsOpen.value || listOpen.value || !c.value) return;
  if (event.key === 'ArrowLeft' && c.value.previousNumber) router.push({ name: 'chapter', params: { slug: slug.value, number: c.value.previousNumber } });
  if (event.key === 'ArrowRight' && c.value.nextNumber) router.push({ name: 'chapter', params: { slug: slug.value, number: c.value.nextNumber } });
}

onMounted(() => {
  onResize();
  window.addEventListener('scroll', onScroll, { passive: true });
  window.addEventListener('resize', onResize);
  window.addEventListener('keydown', onKeydown);
});
onBeforeUnmount(() => {
  window.removeEventListener('scroll', onScroll);
  window.removeEventListener('resize', onResize);
  window.removeEventListener('keydown', onKeydown);
});

/** Previous / next buttons. At the first or last chapter the button is disabled (not hidden). */
const ChapterNav = defineComponent({
  props: { chapter: Object, slug: String, large: Boolean },
  setup(props) {
    const link = (n, label, icon, side) => {
      const content = [side === 'left' ? h(icon, { size: 18, 'aria-hidden': 'true' }) : null, h('span', label), side === 'right' ? h(icon, { size: 18, 'aria-hidden': 'true' }) : null];
      return n
        ? h(RouterLink, { to: { name: 'chapter', params: { slug: props.slug, number: n } }, class: ['nav-btn', `nav-btn--${side}`] }, () => content)
        : h('span', { class: ['nav-btn', `nav-btn--${side}`, 'is-disabled'], 'aria-disabled': 'true' }, content);
    };
    return () =>
      h('nav', { class: ['chapter-nav', { 'chapter-nav--large': props.large }], 'aria-label': 'Nawigacja między rozdziałami' }, [
        link(props.chapter?.previousNumber, 'Poprzedni', ChevronLeft, 'left'),
        link(props.chapter?.nextNumber, 'Następny', ChevronRight, 'right'),
      ]);
  },
});
</script>

<style scoped lang="scss">
.reader {
  --reader-bg: var(--bg);
  --reader-text: var(--text);
  --reader-muted: var(--text-muted);
  --reader-surface: var(--surface-2);
  --reader-width: 700px;
  background: var(--reader-bg);
  color: var(--reader-text);
  min-height: 100vh;
  transition: background-color var(--duration) ease, color var(--duration) ease;
}
.reader--light { --reader-bg: #fbfaf7; --reader-text: #1d1b16; --reader-muted: #5d584c; --reader-surface: #efece4; }
.reader--dark { --reader-bg: #121219; --reader-text: #e6e4ee; --reader-muted: #a09eb2; --reader-surface: #1f1f2b; }
.reader--sepia { --reader-bg: #f4ecd8; --reader-text: #433422; --reader-muted: #6e5a40; --reader-surface: #e8dcc0; }
.reader--narrow { --reader-width: 560px; }
.reader--medium { --reader-width: 700px; }
.reader--wide { --reader-width: 880px; }

.reader__progress {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 70;
  height: 3px;
  span { display: block; height: 100%; background: var(--gradient-accent); transform-origin: left; }
}

.toolbar {
  position: sticky;
  top: var(--header-height);
  z-index: 20;
  background: color-mix(in srgb, var(--reader-bg) 88%, transparent);
  backdrop-filter: blur(12px);
  border-bottom: 1px solid color-mix(in srgb, var(--reader-text) 10%, transparent);
  transition: transform 260ms var(--ease-out), top 260ms var(--ease-out);
  :deep(.btn--ghost) { color: var(--reader-text); &:hover { background: var(--reader-surface); } }
}
.toolbar--hidden { top: 0; transform: translateY(-100%); }
.toolbar__inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--space-3);
  max-width: calc(var(--reader-width) + 2 * var(--space-5));
  margin: 0 auto;
  padding: var(--space-2) var(--space-4);
}
.toolbar__back { min-width: 0; padding-left: var(--space-2); }
.toolbar__novel { overflow: hidden; text-overflow: ellipsis; max-width: 50vw; }
.toolbar__actions { display: flex; gap: var(--space-1); }

.page {
  max-width: var(--reader-width);
  margin: 0 auto;
  padding: var(--space-6) var(--space-4) var(--space-5);
  @include sm { padding-left: var(--space-5); padding-right: var(--space-5); }
}
.page__header { display: flex; flex-direction: column; gap: var(--space-2); margin-bottom: var(--space-5); text-align: center; align-items: center; }
.page__eyebrow { color: var(--reader-muted); font-weight: 700; font-size: 0.82rem; text-transform: uppercase; letter-spacing: 0.08em; }
.page__title { font-family: var(--reader-font); font-size: clamp(1.6rem, 4vw, 2.4rem); font-weight: 600; }

.page__body {
  margin-top: var(--space-6);
  font-family: var(--reader-font);
  font-size: var(--reader-font-size);
  line-height: var(--reader-line-height);
  hyphens: auto;
  overflow-wrap: break-word;
  p { margin: 0 0 1.1em; text-align: justify; text-indent: 1.4em; }
  p.is-verse { white-space: pre-line; text-indent: 0; text-align: left; margin-left: 1.5em; font-style: italic; }
  .page__break { text-align: center; text-indent: 0; color: var(--reader-muted); letter-spacing: 0.4em; margin: 1.6em 0; }
}

.page__footer { margin-top: var(--space-6); display: flex; flex-direction: column; gap: var(--space-4); }
.page__end { display: flex; align-items: center; justify-content: center; gap: var(--space-2); color: var(--reader-muted); font-weight: 600; }

.reader :deep(.chapter-nav) { display: flex; justify-content: space-between; gap: var(--space-3); }
.reader :deep(.nav-btn) {
  display: inline-flex;
  align-items: center;
  gap: var(--space-2);
  height: 40px;
  padding: 0 var(--space-4);
  border-radius: var(--radius-pill);
  background: var(--reader-surface);
  color: var(--reader-text);
  font-weight: 600;
  font-size: 0.9rem;
  transition: filter var(--duration) ease;
  &:hover:not(.is-disabled) { filter: brightness(0.95); }
  &.is-disabled { opacity: 0.4; cursor: not-allowed; }
}
.reader :deep(.chapter-nav--large .nav-btn) { flex: 1; justify-content: center; height: 52px; font-size: 1rem; }
.reader :deep(.chapter-nav--large .nav-btn--right:not(.is-disabled)) { background: var(--gradient-accent); color: var(--on-accent); }

.reader__comments {
  max-width: var(--reader-width);
  margin: 0 auto;
  padding: var(--space-6) var(--space-4) var(--space-8);
  border-top: 1px solid color-mix(in srgb, var(--reader-text) 10%, transparent);
  @include sm { padding-left: var(--space-5); padding-right: var(--space-5); }
}

.toc { list-style: none; margin: 0; padding: 0; display: flex; flex-direction: column; gap: 2px; }
.toc__item {
  display: grid;
  grid-template-columns: 36px 1fr;
  gap: var(--space-3);
  align-items: center;
  padding: var(--space-2) var(--space-3);
  border-radius: var(--radius-md);
  font-size: 0.92rem;
  &:hover { background: var(--surface-2); }
  &.is-current { background: rgba(124, 58, 237, 0.14); color: var(--accent-text); font-weight: 700; }
}
.toc__number { color: var(--text-subtle); font-variant-numeric: tabular-nums; font-weight: 700; text-align: right; }
</style>
