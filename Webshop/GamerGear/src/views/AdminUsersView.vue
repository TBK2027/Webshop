
<template>
  <main class="admin-page">

    <!-- FEJLÉC -->
    <header class="admin-header">
      <div>
        <p class="admin-eyebrow">GAMER GEAR / ADMINISZTRÁCIÓ</p>
        <h1>Felhasználók<span>.</span></h1>
        <p class="admin-subtitle">
          A regisztrált felhasználói fiókok kezelése.
        </p>
      </div>

      <div class="admin-label">
        <i class="bi bi-shield-lock"></i>
        ADMIN PANEL
      </div>
    </header>

    <!-- STATISZTIKÁK -->
    <section class="admin-stats">

      <div class="stat-card">
        <div class="stat-icon">
          <i class="bi bi-people"></i>
        </div>
        <div>
          <p>Összes felhasználó</p>
          <h2>{{ users.length }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <div class="stat-icon">
          <i class="bi bi-person-check"></i>
        </div>
        <div>
          <p>Aktív fiókok</p>
          <h2>{{ activeCount }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <div class="stat-icon">
          <i class="bi bi-person-lock"></i>
        </div>
        <div>
          <p>Tiltott fiókok</p>
          <h2>{{ blockedCount }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <div class="stat-icon">
          <i class="bi bi-shield-check"></i>
        </div>
        <div>
          <p>Adminok</p>
          <h2>{{ adminCount }}</h2>
        </div>
      </div>

    </section>

    <!-- FELHASZNÁLÓKEZELÉS -->
    <section class="users-section">

      <div class="section-heading">
        <div>
          <h2>Felhasználói fiókok</h2>
          <p>{{ filteredUsers.length }} találat</p>
        </div>
      </div>

      <!-- KERESÉS ÉS SZŰRÉS -->
      <div class="user-filters">

        <div class="user-search">
          <i class="bi bi-search"></i>

          <input
            v-model="searchQuery"
            type="search"
            placeholder="Keresés név vagy e-mail alapján..."
          />
        </div>

        <select v-model="roleFilter">
          <option value="all">Minden szerepkör</option>
          <option value="user">Felhasználó</option>
          <option value="admin">Admin</option>
        </select>

        <select v-model="statusFilter">
          <option value="all">Minden állapot</option>
          <option value="active">Aktív</option>
          <option value="blocked">Tiltott</option>
        </select>

      </div>

      <!-- ÜZENET -->
      <div v-if="notification" class="admin-notification">
        <i class="bi bi-check-circle"></i>
        {{ notification }}
      </div>

      <!-- TÁBLÁZAT -->
      <div class="table-container">

        <table class="users-table">

          <thead>
            <tr>
              <th>FELHASZNÁLÓ</th>
              <th>REGISZTRÁCIÓ</th>
              <th>SZEREPKÖR</th>
              <th>ÁLLAPOT</th>
              <th>MŰVELETEK</th>
            </tr>
          </thead>

          <tbody>

            <tr
              v-for="user in filteredUsers"
              :key="user.id"
            >

              <td>
                <div class="user-identity">
                  <div class="user-avatar">
                    {{ user.name.charAt(0).toUpperCase() }}
                  </div>

                  <div>
                    <strong>{{ user.name }}</strong>
                    <small>{{ user.email }}</small>

                    <span
                      v-if="user.isCurrentUser"
                      class="own-account"
                    >
                      Saját fiók
                    </span>
                  </div>
                </div>
              </td>

              <td>{{ user.registeredAt }}</td>

              <td>
                <span
                  class="role-badge"
                  :class="user.role"
                >
                  {{ user.role === "admin" ? "Admin" : "Felhasználó" }}
                </span>
              </td>

              <td>
                <span
                  class="status-badge"
                  :class="user.status"
                >
                  {{ user.status === "active" ? "Aktív" : "Tiltott" }}
                </span>
              </td>

              <td>
                <div class="user-actions">

                  <button
                    type="button"
                    class="edit-button"
                    :disabled="user.isCurrentUser"
                    title="Szerkesztés"
                    aria-label="Felhasználó szerkesztése"
                    @click="openEdit(user)"
                  >
                    <i class="bi bi-pencil"></i>
                  </button>

                  <button
                    type="button"
                    class="delete-button"
                    :disabled="user.isCurrentUser"
                    title="Törlés"
                    aria-label="Felhasználó törlése"
                    @click="openDelete(user)"
                  >
                    <i class="bi bi-trash3"></i>
                  </button>

                </div>
              </td>

            </tr>

            <tr v-if="filteredUsers.length === 0">
              <td colspan="5" class="no-users">
                Nem található felhasználó.
              </td>
            </tr>

          </tbody>
        </table>

      </div>
    </section>

    <!-- SZERKESZTÉS MODAL -->
    <div
      v-if="editingUser"
      class="modal-overlay"
      @click.self="editingUser = null"
    >
      <section class="admin-modal">

        <div class="modal-header">
          <div>
            <p class="admin-eyebrow">FIÓKKEZELÉS</p>
            <h2>Felhasználó szerkesztése</h2>
          </div>

          <button
            type="button"
            class="modal-close"
            @click="editingUser = null"
          >
            ×
          </button>
        </div>

        <form @submit.prevent="saveEdit">

          <div class="modal-field">
            <label for="editName">Teljes név</label>
            <input
              id="editName"
              v-model.trim="editForm.name"
              type="text"
              required
            />
          </div>

          <div class="modal-field">
            <label for="editEmail">E-mail-cím</label>
            <input
              id="editEmail"
              v-model.trim="editForm.email"
              type="email"
              required
            />
          </div>

          <div class="modal-field">
            <label for="editRole">Szerepkör</label>
            <select id="editRole" v-model="editForm.role">
              <option value="user">Felhasználó</option>
              <option value="admin">Admin</option>
            </select>
          </div>

          <div class="modal-field">
            <label for="editStatus">Fiók állapota</label>
            <select id="editStatus" v-model="editForm.status">
              <option value="active">Aktív</option>
              <option value="blocked">Tiltott</option>
            </select>
          </div>

          <div class="modal-actions">
            <button
              type="button"
              class="cancel-button"
              @click="editingUser = null"
            >
              Mégse
            </button>

            <button type="submit" class="save-button">
              Mentés
            </button>
          </div>

        </form>
      </section>
    </div>

    <!-- TÖRLÉS MODAL -->
    <div
      v-if="deletingUser"
      class="modal-overlay"
      @click.self="deletingUser = null"
    >
      <section class="admin-modal delete-modal">

        <div class="delete-icon">
          <i class="bi bi-trash3"></i>
        </div>

        <h2>Felhasználó törlése</h2>

        <p>
          Biztosan törölni szeretnéd
          <strong>{{ deletingUser.name }}</strong>
          fiókját?
        </p>

        <p class="delete-warning">
          Ez a művelet a bemutató felületen eltávolítja
          a felhasználót a listából.
        </p>

        <div class="modal-actions">
          <button
            type="button"
            class="cancel-button"
            @click="deletingUser = null"
          >
            Mégse
          </button>

          <button
            type="button"
            class="confirm-delete-button"
            @click="confirmDelete"
          >
            Törlés
          </button>
        </div>

      </section>
    </div>

  </main>
</template>

<script setup>
import { ref, computed, reactive } from "vue";

// IDEIGLENES MINTA FELHASZNÁLÓK
const users = ref([
  {
    id: 1,
    name: "Admin GamerGear",
    email: "admin@gamergear.hu",
    role: "admin",
    status: "active",
    registeredAt: "2026. 11. 20.",
    isCurrentUser: true
  },
  {
    id: 2,
    name: "Kovács Anna",
    email: "anna@example.com",
    role: "user",
    status: "active",
    registeredAt: "2026. 11. 24."
  },
  {
    id: 3,
    name: "Nagy Péter",
    email: "peter@example.com",
    role: "user",
    status: "active",
    registeredAt: "2026. 11. 26."
  },
  {
    id: 4,
    name: "Tóth Bence",
    email: "bence@example.com",
    role: "user",
    status: "blocked",
    registeredAt: "2026. 11. 28."
  },
  {
    id: 5,
    name: "Szabó Lilla",
    email: "lilla@example.com",
    role: "user",
    status: "active",
    registeredAt: "2026. 12. 01."
  }
]);

// KERESÉS ÉS SZŰRÉS
const searchQuery = ref("");
const roleFilter = ref("all");
const statusFilter = ref("all");

const filteredUsers = computed(() => {
  const search = searchQuery.value.trim().toLocaleLowerCase("hu");

  return users.value.filter(user => {

    const matchesSearch =
      user.name.toLocaleLowerCase("hu").includes(search) ||
      user.email.toLocaleLowerCase("hu").includes(search);

    const matchesRole =
      roleFilter.value === "all" ||
      user.role === roleFilter.value;

    const matchesStatus =
      statusFilter.value === "all" ||
      user.status === statusFilter.value;

    return matchesSearch && matchesRole && matchesStatus;
  });
});

// STATISZTIKÁK
const activeCount = computed(() =>
  users.value.filter(user => user.status === "active").length
);

const blockedCount = computed(() =>
  users.value.filter(user => user.status === "blocked").length
);

const adminCount = computed(() =>
  users.value.filter(user => user.role === "admin").length
);

// ÉRTESÍTÉS
const notification = ref("");

// SZERKESZTÉS
const editingUser = ref(null);

const editForm = reactive({
  name: "",
  email: "",
  role: "user",
  status: "active"
});

function openEdit(user) {
  editingUser.value = user;

  Object.assign(editForm, {
    name: user.name,
    email: user.email,
    role: user.role,
    status: user.status
  });

  notification.value = "";
}

function saveEdit() {
  const user = users.value.find(
    item => item.id === editingUser.value.id
  );

  if (!user) return;

  // Az e-mail-cím egyedisége
  const emailExists = users.value.some(
    item =>
      item.id !== user.id &&
      item.email.toLowerCase() === editForm.email.toLowerCase()
  );

  if (emailExists) {
    notification.value = "Ez az e-mail-cím már használatban van!";
    return;
  }

  Object.assign(user, {
    name: editForm.name,
    email: editForm.email,
    role: editForm.role,
    status: editForm.status
  });

  editingUser.value = null;
  notification.value = "A felhasználó adatai módosultak.";
}

// TÖRLÉS
const deletingUser = ref(null);

function openDelete(user) {
  if (user.isCurrentUser) return;

  deletingUser.value = user;
  notification.value = "";
}

function confirmDelete() {
  if (!deletingUser.value) return;

  const id = deletingUser.value.id;

  users.value = users.value.filter(
    user => user.id !== id
  );

  deletingUser.value = null;
  notification.value = "A felhasználó eltávolításra került a listából.";
}
</script>

<style scoped>
.admin-page {
  width: 92%;
  max-width: 1500px;
  min-height: 75vh;
  margin: 0 auto;
  padding: 65px 0 90px;
  color: #eee;
}

.admin-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  gap: 20px;
  margin-bottom: 35px;
}

.admin-eyebrow {
  color: #b7ff00;
  font-size: 10px;
  font-weight: 800;
  letter-spacing: 2px;
}

.admin-header h1 {
  margin-top: 12px;
  font-size: clamp(35px, 5vw, 55px);
  font-weight: 900;
}

.admin-header h1 span {
  color: #b7ff00;
}

.admin-subtitle {
  margin-top: 10px;
  color: #888;
  font-size: 12px;
}

.admin-label {
  display: flex;
  align-items: center;
  gap: 9px;
  padding: 12px 16px;
  border: 1px solid #354b08;
  color: #b7ff00;
  font-size: 10px;
  font-weight: 800;
  letter-spacing: 1px;
}

/* STATISZTIKÁK */

.admin-stats {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 17px;
  margin-bottom: 40px;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 17px;
  padding: 23px;
  background: #090909;
  border: 1px solid #292929;
}

.stat-icon {
  width: 45px;
  height: 45px;
  display: grid;
  place-items: center;
  background: #172006;
  color: #b7ff00;
  font-size: 21px;
}

.stat-card p {
  color: #888;
  font-size: 10px;
}

.stat-card h2 {
  margin-top: 7px;
  font-size: 25px;
}

/* FELHASZNÁLÓK */

.users-section {
  background: #090909;
  border: 1px solid #292929;
  padding: 25px;
}

.section-heading {
  margin-bottom: 24px;
}

.section-heading h2 {
  font-size: 20px;
}

.section-heading p {
  color: #888;
  font-size: 11px;
  margin-top: 7px;
}

.user-filters {
  display: grid;
  grid-template-columns: minmax(200px, 1fr) 190px 190px;
  gap: 12px;
  margin-bottom: 22px;
}

.user-search {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 13px;
  background: #111;
  border: 1px solid #303030;
  color: #888;
}

.user-search input {
  width: 100%;
  height: 42px;
  background: transparent;
  border: none;
  outline: none;
  color: #eee;
  font-size: 12px;
}

.user-filters select {
  padding: 0 12px;
  background: #111;
  border: 1px solid #303030;
  color: #ccc;
  font-size: 11px;
  outline: none;
}

.user-filters select:focus,
.user-search:focus-within {
  border-color: #b7ff00;
}

/* ÉRTESÍTÉS */

.admin-notification {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 13px;
  margin-bottom: 18px;
  color: #b7ff00;
  background: #151c09;
  border: 1px solid #354b08;
  font-size: 12px;
}

/* TÁBLÁZAT */

.table-container {
  width: 100%;
  overflow-x: auto;
}

.users-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

.users-table th {
  padding: 16px 13px;
  color: #777;
  font-size: 9px;
  letter-spacing: 1px;
  border-bottom: 1px solid #292929;
  white-space: nowrap;
}

.users-table td {
  padding: 16px 13px;
  border-bottom: 1px solid #202020;
  color: #aaa;
  font-size: 11px;
}

.users-table tr:last-child td {
  border-bottom: none;
}

.user-identity {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 185px;
}

.user-avatar {
  width: 38px;
  height: 38px;
  display: grid;
  place-items: center;
  flex-shrink: 0;
  background: #202020;
  color: #b7ff00;
  font-size: 15px;
  font-weight: 800;
}

.user-identity strong {
  display: block;
  color: #eee;
  font-size: 12px;
}

.user-identity small {
  display: block;
  margin-top: 5px;
  color: #777;
  font-size: 10px;
}

.own-account {
  display: inline-block;
  margin-top: 5px;
  color: #b7ff00;
  font-size: 9px;
}

.role-badge,
.status-badge {
  display: inline-block;
  padding: 6px 9px;
  border-radius: 3px;
  font-size: 9px;
  font-weight: 700;
  white-space: nowrap;
}

.role-badge.admin {
  color: #b7ff00;
  background: #1b2508;
}

.role-badge.user {
  color: #aaa;
  background: #202020;
}

.status-badge.active {
  color: #9eea42;
  background: #15200b;
}

.status-badge.blocked {
  color: #ff7777;
  background: #2a1010;
}

.user-actions {
  display: flex;
  gap: 8px;
}

.user-actions button {
  width: 33px;
  height: 33px;
  background: #151515;
  border: 1px solid #303030;
  cursor: pointer;
  transition: 0.2s;
}

.edit-button {
  color: #b7ff00;
}

.delete-button {
  color: #ff7777;
}

.user-actions button:hover:not(:disabled) {
  border-color: currentColor;
}

.user-actions button:disabled {
  opacity: 0.25;
  cursor: not-allowed;
}

.no-users {
  padding: 45px !important;
  text-align: center;
  color: #777 !important;
}

/* MODAL */

.modal-overlay {
  position: fixed;
  inset: 0;
  z-index: 1000;
  display: grid;
  place-items: center;
  padding: 20px;
  background: rgba(0, 0, 0, 0.85);
}

.admin-modal {
  width: 100%;
  max-width: 480px;
  padding: 30px;
  background: #0c0c0c;
  border: 1px solid #383838;
  box-shadow: 0 20px 70px rgba(0,0,0,0.5);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 28px;
}

.modal-header h2 {
  margin-top: 9px;
  font-size: 19px;
}

.modal-close {
  background: none;
  border: none;
  color: #aaa;
  font-size: 27px;
  cursor: pointer;
}

.modal-field {
  display: flex;
  flex-direction: column;
  gap: 9px;
  margin-bottom: 19px;
}

.modal-field label {
  color: #888;
  font-size: 11px;
}

.modal-field input,
.modal-field select {
  height: 43px;
  padding: 0 12px;
  color: #eee;
  background: #151515;
  border: 1px solid #333;
  outline: none;
}

.modal-field input:focus,
.modal-field select:focus {
  border-color: #b7ff00;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 27px;
}

.modal-actions button {
  padding: 12px 19px;
  border: none;
  font-size: 11px;
  font-weight: 800;
  cursor: pointer;
}

.cancel-button {
  color: #ccc;
  background: #242424;
}

.save-button {
  color: #080808;
  background: #b7ff00;
}

.save-button:hover {
  background: #d0ff55;
}

/* TÖRLÉS */

.delete-modal {
  text-align: center;
}

.delete-icon {
  margin-bottom: 18px;
  color: #ff7777;
  font-size: 35px;
}

.delete-modal h2 {
  font-size: 21px;
}

.delete-modal > p {
  margin-top: 15px;
  color: #aaa;
  font-size: 12px;
  line-height: 1.6;
}

.delete-modal strong {
  color: #fff;
}

.delete-warning {
  color: #ff9999 !important;
  font-size: 10px !important;
}

.confirm-delete-button {
  color: #fff;
  background: #c83333;
}

/* RESZPONZÍV */

@media (max-width: 950px) {
  .admin-stats {
    grid-template-columns: repeat(2, 1fr);
  }

  .user-filters {
    grid-template-columns: 1fr 1fr;
  }

  .user-search {
    grid-column: 1 / -1;
  }
}

@media (max-width: 550px) {
  .admin-header {
    align-items: flex-start;
    flex-direction: column;
  }

  .admin-stats {
    grid-template-columns: 1fr 1fr;
    gap: 10px;
  }

  .stat-card {
    padding: 14px;
    gap: 10px;
  }

  .stat-card h2 {
    font-size: 20px;
  }

  .users-section {
    padding: 14px;
  }

  .user-filters {
    grid-template-columns: 1fr;
  }

  .user-search {
    grid-column: auto;
  }

  .admin-modal {
    padding: 22px;
  }
}
</style>
