import { onBeforeUnmount, ref, watch } from 'vue';

export function useDebouncedRef(source, delay = 300) {
  const debounced = ref(source.value);
  let timer;
  watch(source, (value) => {
    clearTimeout(timer);
    timer = setTimeout(() => (debounced.value = value), delay);
  });
  onBeforeUnmount(() => clearTimeout(timer));
  return debounced;
}
