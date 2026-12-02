import { ref, shallowRef } from 'vue';

/**
 * Loading / error / data state for an async loader, with retry.
 * `run()` ignores results of calls that were superseded by a newer one.
 */
export function useAsync(loader, { immediate = true, initial = null } = {}) {
  const data = shallowRef(initial);
  const error = ref(null);
  const loading = ref(false);
  let token = 0;

  async function run(...args) {
    const current = ++token;
    loading.value = true;
    error.value = null;
    try {
      const result = await loader(...args);
      if (current === token) data.value = result;
      return result;
    } catch (e) {
      if (current === token && e.name !== 'AbortError') error.value = e;
      return undefined;
    } finally {
      if (current === token) loading.value = false;
    }
  }

  if (immediate) run();

  return { data, error, loading, run };
}
