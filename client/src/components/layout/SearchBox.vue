<template>
  <div ref="root" class="search" @keydown.down.prevent="move(1)" @keydown.up.prevent="move(-1)" @keydown.esc="close">
    <form role="search" class="search__form" @submit.prevent="submit">
      <Search class="search__icon" :size="18" aria-hidden="true" />
      <input
        ref="input"
        v-model="query"
        type="search"
        class="search__input"
        placeholder="Szukaj tytułu lub autora…"
        aria-label="Szukaj powieści"
        role="combobox"
        autocomplete="off"
        :aria-expanded="showList ? 'true' : 'false'"
        :aria-controls="listId"
        :aria-activedescendant="active >= 0 ? `${listId}-${active}` : undefined"
        @focus="focused = true"
      />
    </form>
    <ul v-if="showList" :id="listId" class="search__list" role="listbox">
      <li
        v-for="(item, index) in suggestions"
        :id="`${listId}-${index}`"
        :key="item.slug"
        role="option"
        :aria-selected="index === active"
        class="search__item"
        :class="{ 'is-active': index === active }"
        @mousedown.prevent="go(item)"
        @mouseenter="active = index"
      >
        <NovelCover :url="item.coverUrl" :title="item.title" size="sm" decorative class="search__cover" />
        <span class="search__text">
          <strong>{{ item.title }}</strong>
          <span>{{ item.author }}</span>
        </span>
      </li>
      <li class="search__all" role="option" :aria-selected="active === suggestions.length" @mousedown.prevent="submit">
        Wszystkie wyniki dla „{{ query.trim() }}”
      </li>
    </ul>
  </div>
</template>

<script setup>
import { computed, onBeforeUnmount, onMounted, ref, useId, watch } from 'vue';
import { useRouter } from 'vue-router';
import { Search } from 'lucide-vue-next';
import { novelsApi } from '@/api';
import { useDebouncedRef } from '@/composables/useDebounce';
import NovelCover from '@/components/novel/NovelCover.vue';

const emit = defineEmits(['navigate']);
const router = useRouter();
const listId = useId();
const root = ref(null);
const input = ref(null);
const query = ref('');
const debounced = useDebouncedRef(query, 300);
const suggestions = ref([]);
const focused = ref(false);
const active = ref(-1);
let controller;

const showList = computed(() => focused.value && query.value.trim().length >= 2 && suggestions.value.length > 0);

watch(debounced, async (value) => {
  const q = value.trim();
  controller?.abort();
  if (q.length < 2) {
    suggestions.value = [];
    return;
  }
  controller = new AbortController();
  try {
    suggestions.value = await novelsApi.suggest(q, controller.signal);
    active.value = -1;
  } catch {
    /* suggestions are best-effort */
  }
});

function move(delta) {
  if (!showList.value) return;
  const max = suggestions.value.length;
  active.value = (active.value + delta + max + 1) % (max + 1);
}

function go(item) {
  router.push({ name: 'novel', params: { slug: item.slug } });
  reset();
}

function submit() {
  if (active.value >= 0 && active.value < suggestions.value.length) return go(suggestions.value[active.value]);
  const q = query.value.trim();
  router.push({ name: 'catalog', query: q ? { q } : {} });
  reset();
}

function reset() {
  query.value = '';
  suggestions.value = [];
  focused.value = false;
  input.value?.blur();
  emit('navigate');
}

function close() {
  focused.value = false;
}

const onDocumentClick = (event) => {
  if (!root.value?.contains(event.target)) focused.value = false;
};
onMounted(() => document.addEventListener('click', onDocumentClick));
onBeforeUnmount(() => document.removeEventListener('click', onDocumentClick));
</script>

<style scoped lang="scss">
.search { position: relative; width: 100%; }
.search__form { position: relative; }
.search__icon { position: absolute; left: 14px; top: 50%; transform: translateY(-50%); color: var(--text-subtle); }
.search__input {
  width: 100%;
  height: 42px;
  padding: 0 var(--space-4) 0 42px;
  border-radius: var(--radius-pill);
  border: 1px solid var(--border);
  background: var(--surface);
  transition: border-color var(--duration) ease, background-color var(--duration) ease;
  &::placeholder { color: var(--text-subtle); }
  &:focus { outline: none; border-color: var(--accent-text); background: var(--bg-elevated); }
  &::-webkit-search-cancel-button { display: none; }
}

.search__list {
  position: absolute;
  top: calc(100% + 8px);
  left: 0;
  right: 0;
  z-index: 60;
  margin: 0;
  padding: var(--space-2);
  list-style: none;
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  box-shadow: var(--shadow-lg);
}

.search__item, .search__all {
  display: flex;
  align-items: center;
  gap: var(--space-3);
  padding: var(--space-2);
  border-radius: var(--radius-md);
  cursor: pointer;
  &.is-active, &:hover, &[aria-selected='true'] { background: var(--surface-2); }
}

.search__cover { width: 36px; flex: none; box-shadow: none; }
.search__text {
  display: flex;
  flex-direction: column;
  min-width: 0;
  strong, span { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
  span { color: var(--text-muted); font-size: 0.85rem; }
}
.search__all { color: var(--accent-text); font-weight: 600; font-size: 0.9rem; padding: var(--space-3); }
</style>
