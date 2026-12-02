<template>
  <EmptyState :icon="TriangleAlert" :title="title" :description="message">
    <BaseButton variant="secondary" :icon="RotateCcw" @click="$emit('retry')">Spróbuj ponownie</BaseButton>
  </EmptyState>
</template>

<script setup>
import { computed } from 'vue';
import { RotateCcw, TriangleAlert } from 'lucide-vue-next';
import EmptyState from './EmptyState.vue';
import BaseButton from './BaseButton.vue';

const props = defineProps({
  error: { type: Object, default: null },
  title: { type: String, default: 'Coś poszło nie tak' },
});
defineEmits(['retry']);

const message = computed(() => props.error?.message || 'Nie udało się wczytać danych.');
</script>
