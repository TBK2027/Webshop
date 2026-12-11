
<template>
  <main class="profile-page wrap">

    <!-- FEJLÉC -->
    <div class="profile-heading">
      <p class="eyebrow">— GAMER GEAR / FIÓK</p>
      <h1>Felhasználói fiók<span>.</span></h1>
      <p>Üdvözlünk a GamerGear webáruházban!</p>
    </div>

    <!-- BEJELENTKEZETT FELHASZNÁLÓ -->
    <section v-if="session" class="logged-in-card">

      <div class="logged-in-icon">
        <i class="bi bi-person-circle"></i>
      </div>

      <p class="eyebrow">SIKERES BEJELENTKEZÉS</p>

      <h2>Szia, {{ session.username }}!</h2>

      <p class="logged-in-text">
        Sikeresen bejelentkeztél a GamerGear fiókodba.
      </p>

      <div class="account-details">
        <p>
          Felhasználónév:
          <strong>{{ session.username }}</strong>
        </p>

        <p>
          Jogosultság:
          <strong>
            {{ session.role === "ADMIN" ? "Adminisztrátor" : "Felhasználó" }}
          </strong>
        </p>
      </div>

      <RouterLink
        v-if="session.role === 'ADMIN'"
        to="/admin/products"
        class="admin-link"
      >
        <i class="bi bi-shield-lock"></i>
        Adminisztrációs felület
      </RouterLink>

      <button
        type="button"
        class="logout-button"
        @click="handleLogout"
      >
        <i class="bi bi-box-arrow-right"></i>
        Kijelentkezés
      </button>

    </section>

    <!-- BEJELENTKEZÉS / REGISZTRÁCIÓ -->
    <div v-else class="profile-layout">

      <section class="account-card">

        <!-- VÁLTÁS -->
        <div class="account-tabs">

          <button
            type="button"
            :class="{ active: mode === 'login' }"
            @click="changeMode('login')"
          >
            Bejelentkezés
          </button>

          <button
            type="button"
            :class="{ active: mode === 'register' }"
            @click="changeMode('register')"
          >
            Regisztráció
          </button>

        </div>

        <div class="account-content">

          <h2>
            {{ mode === 'login' ? 'Üdv újra!' : 'Fiók létrehozása' }}
          </h2>

          <p class="account-description">
            {{
              mode === 'login'
                ? 'Jelentkezz be a meglévő fiókodba.'
                : 'Hozd létre saját GamerGear fiókodat!'
            }}
          </p>

          <form @submit.prevent="handleSubmit">

            <!-- FELHASZNÁLÓNÉV -->
            <div class="form-group">

              <label for="username">
                Felhasználónév
              </label>

              <input
                id="username"
                v-model.trim="username"
                type="text"
                placeholder="Felhasználóneved"
                maxlength="50"
                required
                autocomplete="username"
              />

            </div>

            <!-- E-MAIL -->
            <div
              v-if="mode === 'register'"
              class="form-group"
            >

              <label for="email">
                E-mail-cím
              </label>

              <input
                id="email"
                v-model.trim="email"
                type="email"
                placeholder="pelda@email.com"
                maxlength="254"
                required
                autocomplete="email"
              />

            </div>

            <!-- JELSZÓ -->
            <div class="form-group">

              <label for="password">
                Jelszó
              </label>

              <input
                id="password"
                v-model="password"
                type="password"
                placeholder="Jelszavad"
                minlength="12"
                maxlength="256"
                required
                :autocomplete="
                  mode === 'login'
                    ? 'current-password'
                    : 'new-password'
                "
              />

            </div>

            <!-- JELSZÓ MEGERŐSÍTÉSE -->
            <div
              v-if="mode === 'register'"
              class="form-group"
            >

              <label for="passwordConfirm">
                Jelszó megerősítése
              </label>

              <input
                id="passwordConfirm"
                v-model="passwordConfirm"
                type="password"
                placeholder="Jelszó újra"
                minlength="12"
                maxlength="256"
                required
                autocomplete="new-password"
              />

            </div>

            <!-- ELFELEJTETT JELSZÓ -->
            <div
              v-if="mode === 'login'"
              class="forgot-password"
            >
              <button
                type="button"
                @click="forgotPassword"
              >
                Elfelejtetted a jelszavad?
              </button>
            </div>

            <!-- KÜLDÉS -->
            <button
              type="submit"
              class="account-submit"
              :disabled="loading"
            >
              {{
                loading
                  ? 'Feldolgozás...'
                  : mode === 'login'
                    ? 'Bejelentkezés'
                    : 'Regisztráció'
              }}
            </button>

          </form>

          <!-- VISSZAJELZÉS -->
          <p
            v-if="message"
            class="account-message"
            :class="{ error: isError }"
            role="status"
          >
            {{ message }}
          </p>

          <!-- MÓDVÁLTÁS -->
          <p class="switch-mode">

            {{
              mode === 'login'
                ? 'Még nincs fiókod?'
                : 'Már van fiókod?'
            }}

            <button
              type="button"
              @click="changeMode(
                mode === 'login' ? 'register' : 'login'
              )"
            >
              {{
                mode === 'login'
                  ? 'Regisztrálj!'
                  : 'Jelentkezz be!'
              }}
            </button>

          </p>

        </div>
      </section>

      <!-- FIÓK ELŐNYEI -->
      <aside class="account-info">

        <h2>
          Csatlakozz a GAMER GEAR közösséghez!
        </h2>

        <p>
          Hozz létre egy fiókot, és kezeld egyszerűen
          a vásárlásaidat.
        </p>

        <div class="benefit">

          <i class="bi bi-box-seam"></i>

          <div>
            <h3>Rendelések kezelése</h3>
            <p>
              Kövesd nyomon a korábbi vásárlásaidat.
            </p>
          </div>

        </div>

        <div class="benefit">

          <i class="bi bi-heart"></i>

          <div>
            <h3>Kedvenc termékek</h3>
            <p>
              Gyűjtsd össze a számodra érdekes termékeket.
            </p>
          </div>

        </div>

        <div class="benefit">

          <i class="bi bi-person"></i>

          <div>
            <h3>Saját adatok</h3>
            <p>
              Kezeld a személyes és szállítási adataidat.
            </p>
          </div>

        </div>

        <RouterLink to="/products" class="guest-link">
          Vásárlás folytatása fiók nélkül →
        </RouterLink>

      </aside>

    </div>

  </main>

  <Footer />
</template>

<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";

import Footer from "../components/Footer.vue";

import {
  registerUser,
  loginUser,
  logoutUser,
  getSession
} from "../services/authService.js";

import "../styles/Profile.css";

const router = useRouter();

// ADATOK
const mode = ref("login");

const username = ref("");
const email = ref("");
const password = ref("");
const passwordConfirm = ref("");

// ÁLLAPOTOK
const message = ref("");
const isError = ref(false);
const loading = ref(false);

// BEJELENTKEZETT FELHASZNÁLÓ
const session = ref(getSession());

// MÓDVÁLTÁS
function changeMode(newMode) {
  mode.value = newMode;

  message.value = "";
  isError.value = false;

  username.value = "";
  email.value = "";
  password.value = "";
  passwordConfirm.value = "";
}

// ŰRLAP ELKÜLDÉSE
async function handleSubmit() {
  if (loading.value) return;

  message.value = "";
  isError.value = false;

  // Jelszó ellenőrzése regisztrációnál
  if (mode.value === "register") {

    if (password.value.length < 12) {
      message.value = "A jelszónak legalább 12 karakteresnek kell lennie!";
      isError.value = true;
      return;
    }

    if (password.value !== passwordConfirm.value) {
      message.value = "A két jelszó nem egyezik!";
      isError.value = true;
      return;
    }
  }

  loading.value = true;

  try {

    // REGISZTRÁCIÓ
    if (mode.value === "register") {

      await registerUser({
        username: username.value,
        email: email.value,
        password: password.value
      });

      message.value =
        "Sikeres regisztráció! Most már bejelentkezhetsz.";

      isError.value = false;

      mode.value = "login";
      email.value = "";
      password.value = "";
      passwordConfirm.value = "";

    }

    // BEJELENTKEZÉS
    else {

      const result = await loginUser({
        username: username.value,
        password: password.value
      });

      session.value = getSession();

      message.value = "Sikeres bejelentkezés!";
      isError.value = false;

      // ADMIN ÁTIRÁNYÍTÁSA
      if (result.role === "ADMIN") {
        await router.push("/admin/products");
      }

    }

  } catch (error) {

    message.value = error.message || "Hiba történt!";
    isError.value = true;

    console.error("Profil hiba:", error);

  } finally {

    loading.value = false;

  }
}

// KIJELENTKEZÉS
function handleLogout() {
  logoutUser();

  session.value = null;

  username.value = "";
  email.value = "";
  password.value = "";
  passwordConfirm.value = "";

  message.value = "Sikeresen kijelentkeztél!";
  isError.value = false;

  mode.value = "login";
}

// ELFELEJTETT JELSZÓ
function forgotPassword() {
  message.value =
    "A jelszó-visszaállítás funkció még nincs elkészítve.";

  isError.value = false;
}
</script>
