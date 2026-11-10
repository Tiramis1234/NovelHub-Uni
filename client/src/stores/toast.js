import { defineStore } from 'pinia';
import { ref } from 'vue';

let nextId = 1;

export const useToastStore = defineStore('toast', () => {
  const toasts = ref([]);

  function show(message, { type = 'success', duration = 3500 } = {}) {
    const id = nextId++;
    toasts.value.push({ id, message, type });
    if (duration > 0) setTimeout(() => dismiss(id), duration);
    return id;
  }

  function dismiss(id) {
    toasts.value = toasts.value.filter((t) => t.id !== id);
  }

  return {
    toasts,
    success: (message) => show(message, { type: 'success' }),
    error: (message) => show(message, { type: 'error', duration: 6000 }),
    info: (message) => show(message, { type: 'info' }),
    dismiss,
  };
});
