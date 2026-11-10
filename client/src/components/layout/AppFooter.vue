<template>
  <footer class="footer">
    <div class="footer__inner container">
      <div class="footer__brand">
        <RouterLink to="/" class="footer__logo">Novel<span class="gradient-text">Hub</span></RouterLink>
        <p class="text-muted">Projekt studencki. Teksty pochodzą z biblioteki
          <a href="https://wolnelektury.pl" target="_blank" rel="noopener">Wolne Lektury</a>.</p>
      </div>
      <nav class="footer__links" aria-label="Stopka">
        <RouterLink to="/series">Katalog</RouterLink>
        <RouterLink to="/privacy">Polityka prywatności</RouterLink>
        <a href="https://po.edu.pl/" target="_blank" rel="noopener" class="footer__uni">
          <img
            src="https://wi.po.edu.pl/wp-content/uploads/sites/33/2025/07/cropped-cropped-Logo-WI-uprs-blk-m.png"
            alt="Wydział Informatyki Politechniki Opolskiej"
            loading="lazy"
          />
        </a>
      </nav>
    </div>
  </footer>
</template>

<style scoped lang="scss">
.footer {
  margin-top: var(--space-8);
  border-top: 1px solid var(--border);
  background: var(--bg-elevated);
}
.footer__inner {
  display: flex;
  flex-direction: column;
  gap: var(--space-5);
  padding-top: var(--space-6);
  padding-bottom: var(--space-6);
  @include sm { flex-direction: row; align-items: center; justify-content: space-between; }
}
.footer__brand { display: flex; flex-direction: column; gap: var(--space-2); max-width: 46ch; font-size: 0.9rem;
  a { color: var(--accent-text); text-decoration: underline; text-underline-offset: 2px; } }
.footer__logo { font-family: var(--font-display); font-weight: 800; font-size: 1.25rem; }
.footer__links {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: var(--space-5);
  font-weight: 600;
  font-size: 0.9rem;
  color: var(--text-muted);
  a:hover { color: var(--text); }
}
.footer__uni img { height: 36px; width: auto; border-radius: var(--radius-sm); background: #fff; padding: 4px 8px; }
</style>
