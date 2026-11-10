<template>
  <article class="comment" :class="{ 'comment--deleted': comment.isDeleted, 'comment--reply': isReply }">
    <span class="comment__avatar" aria-hidden="true">{{ comment.author?.username?.[0]?.toUpperCase() ?? '–' }}</span>
    <div class="comment__main">
      <header class="comment__header">
        <strong v-if="comment.author">{{ comment.author.username }}</strong>
        <time :datetime="comment.createdAt" :title="formatDate(comment.createdAt)">{{ relativeTime(comment.createdAt) }}</time>
        <span v-if="comment.editedAt" class="comment__edited">(edytowano)</span>
      </header>

      <CommentForm
        v-if="editing"
        :initial="comment.content"
        submit-label="Zapisz"
        label="Edytuj komentarz"
        cancellable
        autofocus
        :on-submit="saveEdit"
        @cancel="editing = false"
      />
      <p v-else class="comment__content">
        <span v-if="comment.replyToUsername" class="comment__mention">@{{ comment.replyToUsername }}</span>
        {{ comment.content }}
      </p>

      <div v-if="!comment.isDeleted && !editing" class="comment__actions">
        <button v-if="canReply" type="button" class="comment__action" @click="$emit('reply', comment)">
          <Reply :size="15" aria-hidden="true" /> Odpowiedz
        </button>
        <button v-if="comment.canEdit" type="button" class="comment__action" @click="editing = true">
          <Pencil :size="15" aria-hidden="true" /> Edytuj
        </button>
        <button v-if="comment.canDelete" type="button" class="comment__action comment__action--danger" @click="$emit('delete', comment)">
          <Trash2 :size="15" aria-hidden="true" /> Usuń
        </button>
      </div>

      <slot />
    </div>
  </article>
</template>

<script setup>
import { ref } from 'vue';
import { Pencil, Reply, Trash2 } from 'lucide-vue-next';
import { formatDate, relativeTime } from '@/utils/format';
import CommentForm from './CommentForm.vue';

const props = defineProps({
  comment: { type: Object, required: true },
  isReply: Boolean,
  canReply: Boolean,
  onEdit: { type: Function, required: true },
});
defineEmits(['reply', 'delete']);

const editing = ref(false);

async function saveEdit(content) {
  await props.onEdit(props.comment, content);
  editing.value = false;
}
</script>

<style scoped lang="scss">
.comment { display: grid; grid-template-columns: 36px 1fr; gap: var(--space-3); }
.comment--reply { grid-template-columns: 30px 1fr; }
.comment__avatar {
  display: grid;
  place-items: center;
  width: 36px;
  height: 36px;
  border-radius: 50%;
  background: var(--surface-2);
  color: var(--accent-text);
  font-weight: 700;
  .comment--reply & { width: 30px; height: 30px; font-size: 0.85rem; }
}
.comment__main { min-width: 0; display: flex; flex-direction: column; gap: var(--space-2); }
.comment__header { display: flex; align-items: baseline; gap: var(--space-2); flex-wrap: wrap; font-size: 0.9rem;
  time, .comment__edited { color: var(--text-subtle); font-size: 0.82rem; }
}
.comment__content { white-space: pre-line; overflow-wrap: anywhere; }
.comment--deleted > .comment__main > .comment__content { color: var(--text-subtle); font-style: italic; }
.comment__mention { color: var(--accent-text); font-weight: 600; margin-right: 2px; }
.comment__actions { display: flex; gap: var(--space-2); flex-wrap: wrap; }
.comment__action {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 4px 8px;
  margin-left: -8px;
  border: 0;
  border-radius: var(--radius-sm);
  background: transparent;
  color: var(--text-muted);
  font-size: 0.82rem;
  font-weight: 600;
  &:hover { background: var(--surface-2); color: var(--text); }
  &--danger:hover { color: var(--danger); }
}
</style>
