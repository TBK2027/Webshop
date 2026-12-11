
<template>
  <main class="admin-page">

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

    <nav class="admin-navigation">
      <RouterLink to="/admin/users" class="active">
        <i class="bi bi-people"></i>
        Felhasználók
      </RouterLink>

      <RouterLink to="/admin/products">
        <i class="bi bi-box-seam"></i>
        Termékek
      </RouterLink>
    </nav>

    <section class="admin-stats">

      <div class="stat-card">
        <i class="bi bi-people"></i>
        <div>
          <p>Összes felhasználó</p>
          <h2>{{ users.length }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <i class="bi bi-person"></i>
        <div>
          <p>Normál fiókok</p>
          <h2>{{ guestCount }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <i class="bi bi-shield-check"></i>
        <div>
          <p>Adminok</p>
          <h2>{{ adminCount }}</h2>
        </div>
      </div>

    </section>

    <section class="users-section">

      <div class="section-heading">
        <div>
          <h2>Felhasználói fiókok</h2>
          <p>{{ filteredUsers.length }} találat</p>
        </div>
      </div>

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
          <option value="GUEST">Felhasználó</option>
          <option value="ADMIN">Admin</option>
        </select>

      </div>

      <div v-if="notification" class="admin-notification">
        <i class="bi bi-check-circle"></i>
        {{ notification }}
      </div>

      <div v-if="error" class="admin-error">
        {{ error }}

        <button type="button" @click="loadUsers">
          Újrapróbálás
        </button>
      </div>

      <p v-if="loading" class="admin-status">
        Felhasználók betöltése...
      </p>

      <UserTable
        v-else-if="!error"
        :users="filteredUsers"
        :current-username="currentUsername"
        @edit="openEdit"
        @delete="openDelete"
      />

    </section>

    <!-- SZEREPKÖR MÓDOSÍTÁSA -->

    <div
      v-if="editingUser"
      class="modal-overlay"
      @click.self="editingUser = null"
    >

      <section class="admin-modal">

        <div class="modal-header">
          <h2>Szerepkör módosítása</h2>

          <button
            type="button"
            class="modal-close"
            @click="editingUser = null"
          >
            ×
          </button>
        </div>

        <p class="modal-user">
          {{ editingUser.username }}
        </p>

        <p class="modal-email">
          {{ editingUser.email }}
        </p>

        <form @submit.prevent="saveRole">

          <div class="modal-field">
            <label for="editRole">Szerepkör</label>

            <select id="editRole" v-model="editRole">
              <option value="GUEST">Felhasználó</option>
              <option value="ADMIN">Admin</option>
            </select>
          </div>

          <p v-if="formError" class="form-error">
            {{ formError }}
          </p>

          <div class="modal-actions">

            <button
              type="button"
              class="cancel-button"
              @click="editingUser = null"
            >
              Mégse
            </button>

            <button
              type="submit"
              class="save-button"
              :disabled="saving"
            >
              {{ saving ? "Mentés..." : "Mentés" }}
            </button>

          </div>

        </form>

      </section>
    </div>

    <!-- FELHASZNÁLÓ TÖRLÉSE -->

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
          <strong>{{ deletingUser.username }}</strong>
          fiókját?
        </p>

        <p class="delete-warning">
          A művelet véglegesen törli a fiókot.
        </p>

        <p v-if="formError" class="form-error">
          {{ formError }}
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
            :disabled="saving"
            @click="confirmDelete"
          >
            {{ saving ? "Törlés..." : "Törlés" }}
          </button>

        </div>

      </section>
    </div>

  </main>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";

import UserTable from "../components/UserTable.vue";

import {
  getUsers,
  updateUserRole,
  deleteUser
} from "../services/userService.js";

const users = ref([]);
const loading = ref(true);
const error = ref("");

const searchQuery = ref("");
const roleFilter = ref("all");

const editingUser = ref(null);
const deletingUser = ref(null);

const editRole = ref("GUEST");

const notification = ref("");
const formError = ref("");
const saving = ref(false);

const currentUsername = localStorage.getItem(
  "gamergear_username"
);

const filteredUsers = computed(() => {
  const search = searchQuery.value
    .trim()
    .toLocaleLowerCase("hu");

  return users.value.filter(user => {
    const matchesSearch =
      user.username.toLocaleLowerCase("hu").includes(search) ||
      user.email.toLocaleLowerCase("hu").includes(search);

    const matchesRole =
      roleFilter.value === "all" ||
      user.role === roleFilter.value;

    return matchesSearch && matchesRole;
  });
});

const adminCount = computed(() =>
  users.value.filter(user => user.role === "ADMIN").length
);

const guestCount = computed(() =>
  users.value.filter(user => user.role === "GUEST").length
);

function isCurrentUser(user) {
  return user.username === currentUsername;
}

async function loadUsers() {
  loading.value = true;
  error.value = "";

  try {
    users.value = await getUsers();
  } catch (err) {
    error.value = err.message || "Nem sikerült betölteni a felhasználókat.";
    console.error(err);
  } finally {
    loading.value = false;
  }
}

function openEdit(user) {
  editingUser.value = user;
  editRole.value = user.role;
  formError.value = "";
  notification.value = "";
}

async function saveRole() {
  if (!editingUser.value || saving.value) return;

  if (editingUser.value.role === editRole.value) {
    editingUser.value = null;
    return;
  }

  saving.value = true;
  formError.value = "";

  try {
    await updateUserRole(
      editingUser.value.id,
      editRole.value
    );

    editingUser.value = null;
    notification.value = "A szerepkör sikeresen módosult.";

    await loadUsers();

  } catch (err) {
    formError.value = err.message;
    console.error(err);
  } finally {
    saving.value = false;
  }
}

function openDelete(user) {
  if (isCurrentUser(user)) return;

  deletingUser.value = user;
  formError.value = "";
  notification.value = "";
}

async function confirmDelete() {
  if (!deletingUser.value || saving.value) return;

  saving.value = true;
  formError.value = "";

  try {
    await deleteUser(deletingUser.value.id);

    deletingUser.value = null;
    notification.value = "A felhasználó sikeresen törölve.";

    await loadUsers();

  } catch (err) {
    formError.value = err.message;
    console.error(err);
  } finally {
    saving.value = false;
  }
}

onMounted(loadUsers);
</script>
