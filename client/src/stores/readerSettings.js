import { defineStore } from 'pinia';
import { reactive, watch } from 'vue';
import { readJson, writeJson } from '@/utils/storage';

const KEY = 'novelhub.reader';

export const FONT_SIZE_MIN = 14;
export const FONT_SIZE_MAX = 28;
export const FONT_SIZE_STEP = 2;

export const WIDTHS = ['narrow', 'medium', 'wide'];
export const LINE_HEIGHTS = [1.4, 1.6, 1.8];
export const FONTS = ['serif', 'sans'];
/** null = follow the site theme. */
export const THEMES = ['light', 'dark', 'sepia'];

export const DEFAULTS = Object.freeze({
  fontSize: 18,
  width: 'medium',
  lineHeight: 1.6,
  font: 'serif',
  theme: null,
});

/** Returns a valid settings object; every invalid or missing value falls back to its default. */
export function sanitizeSettings(raw) {
  const value = raw && typeof raw === 'object' ? raw : {};
  const size = value.fontSize;
  return {
    fontSize:
      Number.isInteger(size) && size >= FONT_SIZE_MIN && size <= FONT_SIZE_MAX && (size - FONT_SIZE_MIN) % FONT_SIZE_STEP === 0
        ? size
        : DEFAULTS.fontSize,
    width: WIDTHS.includes(value.width) ? value.width : DEFAULTS.width,
    lineHeight: LINE_HEIGHTS.includes(value.lineHeight) ? value.lineHeight : DEFAULTS.lineHeight,
    font: FONTS.includes(value.font) ? value.font : DEFAULTS.font,
    theme: THEMES.includes(value.theme) ? value.theme : DEFAULTS.theme,
  };
}

export const useReaderSettingsStore = defineStore('readerSettings', () => {
  const settings = reactive(sanitizeSettings(readJson(KEY, null)));

  watch(settings, (value) => writeJson(KEY, { ...value }), { deep: true });

  function changeFontSize(delta) {
    const next = settings.fontSize + delta * FONT_SIZE_STEP;
    settings.fontSize = Math.min(FONT_SIZE_MAX, Math.max(FONT_SIZE_MIN, next));
  }

  function reset() {
    Object.assign(settings, DEFAULTS);
  }

  return { settings, changeFontSize, reset };
});
