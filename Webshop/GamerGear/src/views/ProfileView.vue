
<template>
  <main class="profile-page wrap">

    <div class="profile-heading">
      <p class="eyebrow">— GAMER GEAR / FIÓK</p>
      <h1>Felhasználói fiók<span>.</span></h1>
      <p>Jelentkezz be, vagy hozz létre egy új fiókot!</p>
    </div>

    <div class="profile-layout">

      <!-- BEJELENTKEZÉS / REGISZTRÁCIÓ -->
      <section class="account-card">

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
            {{ mode === 'login'
              ? 'Üdv újra!'
              : 'Fiók létrehozása' }}
          </h2>

          <p class="account-description">
            {{ mode === 'login'
              ? 'Jelentkezz be a meglévő fiókodba.'
              : 'Töltsd ki az adatokat az új fiókod létrehozásához.' }}
          </p>

          <form @submit.prevent="handleSubmit">

            <div v-if="mode === 'register'" class="form-group">
              <label for="name">Teljes név</label>
              <input
                id="name"
                v-model.trim="name"
                type="text"
                placeholder="Teljes neved"
                required
                autocomplete="name"
              />
            </div>

            <div class="form-group">
              <label for="email">E-mail-cím</label>
              <input
                id="email"
                v-model.trim="email"
                type="email"
                placeholder="pelda@email.com"
                required
                autocomplete="email"
              />
            </div>

            <div class="form-group">
              <label for="password">Jelszó</label>
              <input
                id="password"
                v-model="password"
                type="password"
                placeholder="Jelszavad"
                minlength="6"
                required
                :autocomplete="mode === 'login'
                  ? 'current-password'
                  : 'new-password'"
              />
            </div>

            <div
              v-if="mode === 'register'"
              class="form-group"
            >
              <label for="passwordConfirm">Jelszó megerősítése</label>
              <input
                id="passwordConfirm"
                v-model="passwordConfirm"
                type="password"
                placeholder="Jelszó újra"
                minlength="6"
                required
                autocomplete="new-password"
              />
            </div>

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

            <button type="submit" class="account-submit">
              {{ mode === 'login'
                ? 'Bejelentkezés'
                : 'Regisztráció' }}
            </button>

          </form>

          <p v-if="message" class="account-message" role="status">
            {{ message }}
          </p>

          <p class="switch-mode">
            {{ mode === 'login'
              ? 'Még nincs fiókod?'
              : 'Már van fiókod?' }}

            <button
              type="button"
              @click="changeMode(
                mode === 'login' ? 'register' : 'login'
              )"
            >
              {{ mode === 'login'
                ? 'Regisztrálj!'
                : 'Jelentkezz be!' }}
            </button>
          </p>

        </div>
      </section>

      <!-- FIÓK ELŐNYEI -->
      <aside class="account-info">

        <h2>Csatlakozz a GAMER GEAR közösséghez!</h2>

        <p>
          Hozz létre egy fiókot, és kezeld egyszerűen
          a vásárlásaidat.
        </p>

        <div class="benefit">
          <i class="bi bi-box-seam"></i>
          <div>
            <h3>Rendelések kezelése</h3>
            <p>Kövesd nyomon a korábbi vásárlásaidat.</p>
          </div>
        </div>

        <div class="benefit">
          <i class="bi bi-heart"></i>
          <div>
            <h3>Kedvenc termékek</h3>
            <p>Gyűjtsd össze a számodra érdekes termékeket.</p>
          </div>
        </div>

        <div class="benefit">
          <i class="bi bi-person"></i>
          <div>
            <h3>Saját adatok</h3>
            <p>Kezeld a személyes és szállítási adataidat.</p>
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
import Footer from "../components/Footer.vue";

const mode = ref("login");

const name = ref("");
const email = ref("");
const password = ref("");
const passwordConfirm = ref("");

const message = ref("");

// Bejelentkezés és regisztráció közötti váltás
function changeMode(newMode) {
  mode.value = newMode;
  message.value = "";
  password.value = "";
  passwordConfirm.value = "";
}

// Űrlap elküldése
function handleSubmit() {
  message.value = "";

  if (mode.value === "register") {

    if (password.value !== passwordConfirm.value) {
      message.value = "A két jelszó nem egyezik!";
      return;
    }

    message.value =
      "A regisztráció még nincs összekötve a szerverrel.";

  } else {

    message.value =
      "A bejelentkezés még nincs összekötve a szerverrel.";

  }
}

// Elfelejtett jelszó
function forgotPassword() {
  message.value =
    "A jelszó-visszaállítás funkció még nincs elkészítve.";
}
</script>

<style scoped>
.profile-page {
  padding-top: 65px;
  padding-bottom: 90px;
  color: #eee;
}

.profile-heading {
  margin-bottom: 40px;
}

.eyebrow {
  color: #b7ff00;
  font-size: 11px;
  font-weight: 800;
  letter-spacing: 2px;
}

.profile-heading h1 {
  font-size: clamp(32px, 5vw, 52px);
  font-weight: 900;
  margin-top: 12px;
}

.profile-heading h1 span {
  color: #b7ff00;
}

.profile-heading > p:last-child {
  color: #888;
  font-size: 13px;
  margin-top: 10px;
}

.profile-layout {
  display: grid;
  grid-template-columns: minmax(0, 1fr) minmax(0, 0.8fr);
  gap: 35px;
  align-items: start;
}

.account-card,
.account-info {
  background: #090909;
  border: 1px solid #292929;
}

.account-tabs {
  display: grid;
  grid-template-columns: 1fr 1fr;
  border-bottom: 1px solid #292929;
}

.account-tabs button {
  padding: 18px 10px;
  background: transparent;
  border: none;
  border-bottom: 2px solid transparent;
  color: #777;
  cursor: pointer;
  font-size: 12px;
  font-weight: 700;
}

.account-tabs button.active {
  color: #b7ff00;
  border-bottom-color: #b7ff00;
}

.account-content {
  padding: 35px;
}

.account-content h2,
.account-info h2 {
  font-size: 23px;
  font-weight: 800;
}

.account-description {
  color: #888;
  font-size: 12px;
  margin: 10px 0 28px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 9px;
  margin-bottom: 20px;
}

.form-group label {
  color: #aaa;
  font-size: 11px;
}

.form-group input {
  height: 45px;
  padding: 0 13px;
  color: white;
  background: #111;
  border: 1px solid #303030;
  border-radius: 3px;
  outline: none;
  font-size: 12px;
}

.form-group input:focus {
  border-color: #b7ff00;
}

.form-group input::placeholder {
  color: #555;
}

.forgot-password {
  text-align: right;
  margin-bottom: 20px;
}

.forgot-password button,
.switch-mode button {
  background: none;
  border: none;
  color: #b7ff00;
  cursor: pointer;
  font-size: 11px;
}

.account-submit {
  width: 100%;
  height: 46px;
  background: #b7ff00;
  color: #080808;
  border: none;
  border-radius: 3px;
  font-weight: 900;
  font-size: 12px;
  cursor: pointer;
  transition: 0.2s;
}

.account-submit:hover {
  background: #d0ff55;
}

.account-message {
  margin-top: 18px;
  padding: 12px;
  background: #151515;
  border-left: 3px solid #b7ff00;
  color: #ccc;
  font-size: 12px;
  line-height: 1.5;
}

.switch-mode {
  margin-top: 25px;
  text-align: center;
  font-size: 11px;
  color: #888;
}

.account-info {
  padding: 35px;
}

.account-info > p {
  margin: 15px 0 30px;
  color: #888;
  font-size: 12px;
  line-height: 1.7;
}

.benefit {
  display: flex;
  align-items: flex-start;
  gap: 18px;
  margin-bottom: 26px;
}

.benefit > i {
  color: #b7ff00;
  font-size: 23px;
}

.benefit h3 {
  font-size: 13px;
  margin-bottom: 6px;
}

.benefit p {
  color: #888;
  font-size: 11px;
  line-height: 1.6;
}

.guest-link {
  display: inline-block;
  margin-top: 12px;
  color: #b7ff00;
  font-size: 12px;
  text-decoration: none;
}

.guest-link:hover {
  text-decoration: underline;
}

@media (max-width: 800px) {
  .profile-layout {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 500px) {
  .account-content,
  .account-info {
    padding: 22px;
  }
}
</style>
