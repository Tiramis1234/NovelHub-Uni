import { onBeforeUnmount, onMounted, ref } from 'vue';

/** `hidden` becomes true while scrolling down (past `offset`) and false when scrolling up. */
export function useHideOnScroll({ offset = 120, threshold = 6 } = {}) {
  const hidden = ref(false);
  let lastY = 0;
  let ticking = false;

  function update() {
    const y = window.scrollY;
    if (Math.abs(y - lastY) >= threshold) {
      hidden.value = y > lastY && y > offset;
      lastY = y;
    }
    ticking = false;
  }

  const onScroll = () => {
    if (!ticking) {
      ticking = true;
      requestAnimationFrame(update);
    }
  };

  onMounted(() => {
    lastY = window.scrollY;
    window.addEventListener('scroll', onScroll, { passive: true });
  });
  onBeforeUnmount(() => window.removeEventListener('scroll', onScroll));

  return { hidden };
}
