// Anonymous browser id used to count a novel view at most once per day.
const KEY = 'novelhub.viewerId';
let cached = null;

export function viewerId() {
  if (cached) return cached;
  try {
    cached = localStorage.getItem(KEY);
    if (!cached || !/^[A-Za-z0-9-]{8,64}$/.test(cached)) {
      cached = crypto.randomUUID();
      localStorage.setItem(KEY, cached);
    }
  } catch {
    cached = cached || crypto.randomUUID();
  }
  return cached;
}
