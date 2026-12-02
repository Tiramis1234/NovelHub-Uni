import { fileURLToPath, URL } from 'node:url';
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  css: {
    preprocessorOptions: {
      scss: {
        // Breakpoint and helper mixins available in every <style lang="scss">.
        additionalData: `@use "@/styles/mixins" as *;\n`,
      },
    },
  },
  server: {
    port: 5173,
  },
});
