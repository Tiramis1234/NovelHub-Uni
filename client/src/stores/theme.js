import { defineStore } from 'pinia';
import { ref, watch } from 'vue';

const KEY = 'novelhub.theme';

/** Site theme. The initial value is set before first paint by the inline script in index.html. */
export const useThemeStore = defineStore('theme', () => {
  const theme = ref(document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark');

  watch(theme, (value) => {
    document.documentElement.setAttribute('data-theme', value);
    try {
      localStorage.setItem(KEY, value);
    } catch {
      /* ignore */
    }
  });

  const toggle = () => {
    theme.value = theme.value === 'dark' ? 'light' : 'dark';
  };

  return { theme, toggle };
});
