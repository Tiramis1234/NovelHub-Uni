<template>
  <div class="auth container">
    <div class="auth__card">
      <RouterLink to="/" class="auth__logo" aria-label="NovelHub – strona główna">
        <img src="@/assets/logo.png" alt="" width="44" height="44" />
      </RouterLink>
      <h1 class="auth__title">{{ title }}</h1>
      <p class="auth__subtitle text-muted">{{ subtitle }}</p>
      <slot />
    </div>
  </div>
</template>

<script setup>
defineProps({ title: String, subtitle: String });
</script>

<style scoped lang="scss">
.auth { display: grid; place-items: center; padding-top: var(--space-7); padding-bottom: var(--space-7); }
.auth__card {
  position: relative;
  width: 100%;
  max-width: 440px;
  padding: var(--space-6) var(--space-5);
  border-radius: var(--radius-xl);
  border: 1px solid var(--border);
  background: var(--surface);
  box-shadow: var(--shadow-lg);
  display: flex;
  flex-direction: column;
  gap: var(--space-4);
  @include sm { padding: var(--space-7) var(--space-6); }
  &::before {
    content: '';
    position: absolute;
    inset: -1px;
    z-index: -1;
    border-radius: inherit;
    background: var(--gradient-accent);
    filter: blur(40px);
    opacity: 0.25;
  }
}
.auth__logo { align-self: center; img { border-radius: var(--radius-md); } }
.auth__title { text-align: center; font-size: 1.7rem; }
.auth__subtitle { text-align: center; margin-top: calc(-1 * var(--space-2)); }
</style>
