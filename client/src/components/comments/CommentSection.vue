<template>
  <section class="comments" :aria-labelledby="headingId">
    <h2 :id="headingId" class="comments__heading">
      <MessageSquare :size="22" aria-hidden="true" />
      {{ title }}
      <span v-if="data" class="comments__count">{{ data.totalCount }}</span>
    </h2>

    <div v-if="auth.isAuthenticated" class="comments__new">
      <CommentForm :on-submit="create" :placeholder="chapterNumber ? 'Co sądzisz o tym rozdziale?' : 'Podziel się opinią o powieści…'" />
    </div>
    <p v-else class="comments__login">
      <RouterLink :to="{ name: 'login', query: { redirect: route.fullPath } }">Zaloguj się</RouterLink>, aby dodać komentarz.
    </p>

    <ErrorState v-if="error" :error="error" @retry="load(page)" />
    <div v-else-if="loading && !data" class="comments__list">
      <div v-for="n in 3" :key="n" class="comment-skeleton">
        <BaseSkeleton width="36px" height="36px" radius="50%" />
        <div><BaseSkeleton width="30%" /><BaseSkeleton width="90%" style="margin-top: 8px" /></div>
      </div>
    </div>
    <p v-else-if="data && !data.items.length" class="comments__empty">Nikt jeszcze nie skomentował. Bądź pierwszy!</p>
    <div v-else-if="data" class="comments__list">
      <CommentItem
        v-for="thread in data.items"
        :key="thread.id"
        :comment="thread"
        :can-reply="auth.isAuthenticated"
        :on-edit="edit"
        @reply="startReply"
        @delete="remove"
      >
        <div v-if="thread.replies.length || replyRoot === thread.id" class="comments__replies">
          <CommentItem
            v-for="reply in thread.replies"
            :key="reply.id"
            :comment="reply"
            is-reply
            :can-reply="auth.isAuthenticated"
            :on-edit="edit"
            @reply="startReply"
            @delete="remove"
          />
          <CommentForm
            v-if="replyRoot === thread.id"
            :key="replyTarget.id"
            :placeholder="`Odpowiedz użytkownikowi ${replyTarget.author?.username ?? ''}…`"
            submit-label="Odpowiedz"
            label="Treść odpowiedzi"
            cancellable
            autofocus
            :on-submit="reply"
            @cancel="replyTarget = null"
          />
        </div>
      </CommentItem>
      <BasePagination :page="data.page" :total-pages="data.totalPages" @change="load" />
    </div>
  </section>
</template>

<script setup>
import { computed, ref, useId, watch } from 'vue';
import { useRoute } from 'vue-router';
import { MessageSquare } from 'lucide-vue-next';
import { commentsApi } from '@/api';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';
import CommentItem from './CommentItem.vue';
import CommentForm from './CommentForm.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import BasePagination from '@/components/ui/BasePagination.vue';
import ErrorState from '@/components/ui/ErrorState.vue';

const props = defineProps({
  slug: { type: String, required: true },
  chapterNumber: { type: Number, default: null },
  title: { type: String, default: 'Komentarze' },
});

const auth = useAuthStore();
const toast = useToastStore();
const route = useRoute();
const headingId = useId();

const data = ref(null);
const loading = ref(false);
const error = ref(null);
const page = ref(1);
const replyTarget = ref(null);

/** Replies are attached to the thread root, whichever comment was clicked. */
const replyRoot = computed(() => {
  if (!replyTarget.value || !data.value) return null;
  const thread = data.value.items.find((t) => t.id === replyTarget.value.id || t.replies.some((r) => r.id === replyTarget.value.id));
  return thread?.id ?? null;
});

async function load(p = 1) {
  loading.value = true;
  error.value = null;
  try {
    data.value = await commentsApi.list(props.slug, { chapter: props.chapterNumber ?? undefined, page: p });
    page.value = p;
  } catch (e) {
    error.value = e;
  } finally {
    loading.value = false;
  }
}

watch(() => [props.slug, props.chapterNumber, auth.isAuthenticated], () => load(1), { immediate: true });

async function create(content) {
  await commentsApi.create(props.slug, { content, chapterNumber: props.chapterNumber ?? undefined });
  await load(1);
  toast.success('Dodano komentarz.');
}

function startReply(comment) {
  replyTarget.value = comment;
}

async function reply(content) {
  await commentsApi.create(props.slug, { content, parentId: replyTarget.value.id, chapterNumber: props.chapterNumber ?? undefined });
  replyTarget.value = null;
  await load(page.value);
}

async function edit(comment, content) {
  await commentsApi.edit(comment.id, content);
  await load(page.value);
  toast.success('Zapisano zmiany.');
}

async function remove(comment) {
  if (!window.confirm('Usunąć ten komentarz?')) return;
  try {
    await commentsApi.remove(comment.id);
    await load(page.value);
    toast.success('Usunięto komentarz.');
  } catch (e) {
    toast.error(e.message);
  }
}
</script>

<style scoped lang="scss">
.comments { display: flex; flex-direction: column; gap: var(--space-5); }
.comments__heading { display: flex; align-items: center; gap: var(--space-2); font-size: 1.4rem; }
.comments__count { padding: 2px 10px; border-radius: var(--radius-pill); background: var(--surface-2); color: var(--text-muted); font-size: 0.85rem; font-family: var(--font-ui); }
.comments__login, .comments__empty {
  padding: var(--space-4);
  border-radius: var(--radius-md);
  background: var(--surface);
  border: 1px solid var(--border);
  color: var(--text-muted);
  a { color: var(--accent-text); font-weight: 600; }
}
.comments__list { display: flex; flex-direction: column; gap: var(--space-5); }
.comments__replies {
  display: flex;
  flex-direction: column;
  gap: var(--space-4);
  margin-top: var(--space-2);
  padding-left: var(--space-4);
  border-left: 2px solid var(--border);
}
.comment-skeleton { display: grid; grid-template-columns: 36px 1fr; gap: var(--space-3); }
</style>
