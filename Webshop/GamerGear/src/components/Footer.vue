
<template>
  <footer>
    <div class="footer wrap">

      <!-- BRAND -->
      <div>
        <div class="brand">
          <b>N</b>
          <span>GAMER<span class="dim">SHOP</span></span>
        </div>

        <p>Letisztult forma. Erős karakter. Neon energia.</p>
      </div>

      <!-- KAPCSOLAT -->
      <div>
        <h4>KAPCSOLAT</h4>
        <a href="mailto:hello@gamergear.hu">hello@gamergear.hu</a>
        <a href="tel:+3612345678">+36 1 234 5678</a>
        <span>Budapest</span>
      </div>

      <!-- INFORMÁCIÓ -->
      <div>
        <h4>INFORMÁCIÓ</h4>
        <span>Rólunk</span>
        <span>Szállítás</span>
        <span>Adatvédelem</span>
        <span>Fizetési lehetőségek</span>
        <span>Garancia</span>
        <span>Gyakori kérdések</span>
        <span>ÁSZF</span>
      </div>

      <!-- FIÓK -->
      <div>
        <h4>FIÓK</h4>
        <RouterLink to="/profile">Profil</RouterLink>
        <span>Bejelentkezés</span>

        <RouterLink to="/favorites">
          Kedvencek
        </RouterLink>

        <RouterLink to="/cart">
          Kosár
        </RouterLink>
      </div>

      <!-- SOCIAL MEDIA -->
      <div>
        <h4>SOCIAL MEDIA</h4>

        <div class="social">
          <b>f</b>
          <b>◎</b>
          <b>▶</b>
        </div>
      </div>

    </div>

    <!-- COPYRIGHT -->
    <div class="copyright wrap">
      © 2026 GAMER GEAR
      <span>DESIGNED FOR THE DIFFERENT</span>
    </div>

  </footer>
</template>
