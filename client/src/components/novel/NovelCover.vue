<template>
  <div class="cover" :class="`cover--${size}`" :style="failed || !src ? fallbackStyle : null">
    <img v-if="src && !failed" :src="src" :alt="alt" loading="lazy" decoding="async" @error="failed = true" />
    <div v-else class="cover__fallback" aria-hidden="true">
      <BookOpen :size="28" />
      <span>{{ title }}</span>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch } from 'vue';
import { BookOpen } from 'lucide-vue-next';
import { assetUrl } from '@/api/client';

const props = defineProps({
  url: { type: String, default: null },
  title: { type: String, required: true },
  size: { type: String, default: 'md' }, // sm | md | lg
  decorative: Boolean,
});

const failed = ref(false);
watch(() => props.url, () => (failed.value = false));

const src = computed(() => assetUrl(props.url));
const alt = computed(() => (props.decorative ? '' : `Okładka: ${props.title}`));

// Deterministic gradient per title for novels without a cover.
const fallbackStyle = computed(() => {
  let hash = 0;
  for (const ch of props.title) hash = (hash * 31 + ch.charCodeAt(0)) >>> 0;
  const hue = hash % 360;
  return { background: `linear-gradient(150deg, hsl(${hue} 70% 45%), hsl(${(hue + 50) % 360} 75% 30%))` };
});
</script>

<style scoped lang="scss">
.cover {
  position: relative;
  aspect-ratio: 2 / 3;
  width: 100%;
  overflow: hidden;
  border-radius: var(--radius-md);
  background: var(--surface-2);
  box-shadow: var(--shadow-md);

  img { width: 100%; height: 100%; object-fit: cover; }
}

.cover--sm { border-radius: var(--radius-sm); }
.cover--lg { border-radius: var(--radius-lg); box-shadow: var(--shadow-lg); }

.cover__fallback {
  position: absolute;
  inset: 0;
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  gap: var(--space-2);
  padding: var(--space-3);
  color: #fff;
  font-family: var(--font-display);
  font-weight: 700;
  line-height: 1.15;
  span { @include line-clamp(4); }
}
.cover--sm .cover__fallback { font-size: 0.7rem; svg { display: none; } }
</style>
