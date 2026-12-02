<template>
  <div class="container privacy">
    <h1>Polityka prywatności</h1>
    <p class="text-muted">NovelHub to projekt studencki. Poniżej opisujemy, jakie dane przetwarzamy i po co.</p>

    <section>
      <h2>Jakie dane zbieramy</h2>
      <ul>
        <li><strong>Konto:</strong> nazwa użytkownika, adres e-mail i hasło. Hasło przechowujemy wyłącznie jako skrót (hash), nigdy w postaci jawnej.</li>
        <li><strong>Aktywność:</strong> oceny, komentarze, biblioteka i postęp czytania, które sam dodajesz.</li>
        <li><strong>Wyświetlenia:</strong> do liczenia popularności zapisujemy anonimowy, losowy identyfikator przeglądarki i datę odwiedzin powieści.</li>
      </ul>
    </section>

    <section>
      <h2>Pamięć przeglądarki</h2>
      <p>
        W <code>localStorage</code> zapisujemy token sesji, wybrany motyw, ustawienia czytnika oraz anonimowy identyfikator
        przeglądarki. Nie używamy plików cookie śledzących ani narzędzi reklamowych.
      </p>
    </section>

    <section>
      <h2>Zewnętrzne zasoby</h2>
      <p>
        Czcionki wczytujemy z Google Fonts. Teksty utworów i okładki pochodzą z serwisu
        <a href="https://wolnelektury.pl" target="_blank" rel="noopener">Wolne Lektury</a>; ich licencje podajemy na stronie każdej powieści.
      </p>
    </section>

    <section>
      <h2>Twoje prawa</h2>
      <p>Możesz poprosić o wgląd w swoje dane lub ich usunięcie, kontaktując się z autorami projektu.</p>
    </section>
  </div>
</template>

<style scoped lang="scss">
.privacy {
  max-width: 760px;
  padding-top: var(--space-6);
  display: flex;
  flex-direction: column;
  gap: var(--space-5);
  line-height: 1.7;
  h1 { font-size: 2.2rem; }
  h2 { font-size: 1.25rem; margin-bottom: var(--space-2); }
  ul { padding-left: 1.2em; display: flex; flex-direction: column; gap: var(--space-2); }
  a { color: var(--accent-text); text-decoration: underline; }
  code { padding: 1px 6px; border-radius: 4px; background: var(--surface-2); font-size: 0.9em; }
}
</style>
