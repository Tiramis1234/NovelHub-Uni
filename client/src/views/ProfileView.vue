<template>
  <div class="container profile">
    <ErrorState v-if="profile.error.value" :error="profile.error.value" @retry="profile.run()" />
    <template v-else>
      <header class="profile__header">
        <span class="avatar" aria-hidden="true">{{ auth.user?.username?.[0]?.toUpperCase() }}</span>
        <div>
          <h1>{{ auth.user?.username }}</h1>
          <p v-if="p" class="text-muted">Z nami od {{ formatDate(p.createdAt) }}</p>
        </div>
        <BaseButton variant="secondary" :icon="LogOut" class="profile__logout" @click="logout">Wyloguj</BaseButton>
      </header>

      <dl class="stats">
        <div class="stat">
          <dt>W bibliotece</dt>
          <dd><BaseSkeleton v-if="!p" width="2ch" height="1.8rem" /><template v-else>{{ p.libraryCount }}</template></dd>
        </div>
        <div class="stat">
          <dt>Oceny</dt>
          <dd><BaseSkeleton v-if="!p" width="2ch" height="1.8rem" /><template v-else>{{ p.ratings.length }}</template></dd>
        </div>
        <div class="stat">
          <dt>Komentarze</dt>
          <dd><BaseSkeleton v-if="!p" width="2ch" height="1.8rem" /><template v-else>{{ p.commentCount }}</template></dd>
        </div>
      </dl>

      <section class="section" aria-labelledby="ratings-heading">
        <div class="section-header">
          <h2 id="ratings-heading">Twoje oceny</h2>
          <RouterLink to="/library" class="see-all">Biblioteka <ArrowRight :size="16" aria-hidden="true" /></RouterLink>
        </div>
        <EmptyState v-if="p && !p.ratings.length" :icon="Star" title="Nie oceniłeś jeszcze żadnej powieści" description="Oceny wystawisz na stronie powieści." />
        <ul v-else-if="p" class="ratings">
          <li v-for="r in p.ratings" :key="r.novelSlug">
            <RouterLink :to="{ name: 'novel', params: { slug: r.novelSlug } }" class="rating">
              <NovelCover :url="r.coverUrl" :title="r.novelTitle" size="sm" decorative class="rating__cover" />
              <span class="rating__title">{{ r.novelTitle }}</span>
              <span class="rating__value" :aria-label="`Twoja ocena: ${r.value} na 5`">
                <Star v-for="n in 5" :key="n" :size="14" :class="{ on: n <= r.value }" aria-hidden="true" />
              </span>
            </RouterLink>
          </li>
        </ul>
      </section>
    </template>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { ArrowRight, LogOut, Star } from 'lucide-vue-next';
import { meApi } from '@/api';
import { useAsync } from '@/composables/useAsync';
import { useAuthStore } from '@/stores/auth';
import { useToastStore } from '@/stores/toast';
import { formatDate } from '@/utils/format';
import NovelCover from '@/components/novel/NovelCover.vue';
import BaseButton from '@/components/ui/BaseButton.vue';
import BaseSkeleton from '@/components/ui/BaseSkeleton.vue';
import EmptyState from '@/components/ui/EmptyState.vue';
import ErrorState from '@/components/ui/ErrorState.vue';

const auth = useAuthStore();
const toast = useToastStore();
const profile = useAsync(() => meApi.profile());
const p = computed(() => profile.data.value);

function logout() {
  auth.logout();
  toast.info('Wylogowano.');
}
</script>

<style scoped lang="scss">
.profile { padding-top: var(--space-6); }
.profile__header {
  display: flex;
  align-items: center;
  gap: var(--space-4);
  flex-wrap: wrap;
  h1 { font-size: 1.8rem; @include md { font-size: 2.4rem; } }
}
.profile__logout { margin-left: auto; }
.avatar {
  display: grid;
  place-items: center;
  width: 72px;
  height: 72px;
  border-radius: 50%;
  background: var(--gradient-accent);
  color: var(--on-accent);
  font-family: var(--font-display);
  font-weight: 800;
  font-size: 2rem;
  box-shadow: var(--glow);
}

.stats { display: grid; grid-template-columns: repeat(3, 1fr); gap: var(--space-3); margin: var(--space-6) 0 0; }
.stat {
  padding: var(--space-4);
  border-radius: var(--radius-lg);
  border: 1px solid var(--border);
  background: var(--surface);
  dt { color: var(--text-muted); font-size: 0.82rem; font-weight: 600; }
  dd { margin: var(--space-1) 0 0; font-family: var(--font-display); font-weight: 800; font-size: 1.8rem; }
}

.see-all { display: inline-flex; align-items: center; gap: 4px; color: var(--accent-text); font-weight: 600; font-size: 0.92rem; }
.ratings { list-style: none; margin: 0; padding: 0; display: grid; gap: var(--space-2); @include md { grid-template-columns: 1fr 1fr; column-gap: var(--space-5); } }
.rating {
  display: grid;
  grid-template-columns: 44px 1fr auto;
  gap: var(--space-3);
  align-items: center;
  padding: var(--space-2);
  border-radius: var(--radius-md);
  &:hover { background: var(--surface-2); }
}
.rating__cover { box-shadow: none; }
.rating__title { font-weight: 600; @include line-clamp(1); }
.rating__value { display: inline-flex; gap: 1px; color: var(--text-subtle); .on { color: var(--star); fill: var(--star); } }
</style>
