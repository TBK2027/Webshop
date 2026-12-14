
<template>
  <header class="navbar">
    <div class="nav-inner">

      <RouterLink class="brand" to="/">
        <img class="logo" alt="GamerGear logó" :src="logo" />

        <span>
          GAMER
          <span class="dim">GEAR</span>
        </span>
      </RouterLink>

      <nav>
        <RouterLink to="/">
          Főoldal
        </RouterLink>

        <RouterLink to="/products">
          Termékek
        </RouterLink>

        <RouterLink v-if="loggedIn && !isAdmin" to="/my-orders">
          Rendeléseim
        </RouterLink>

        <RouterLink v-if="isAdmin" to="/admin/orders">
          <i class="bi bi-truck"></i> Rendelések
        </RouterLink>
      </nav>

      <div class="tools">

        <RouterLink
          to="/profile"
          class="tool-link"
          aria-label="Profil"
          title="Profil"
        >
          <i class="bi bi-person-circle"></i>
        </RouterLink>

        <RouterLink
          to="/favorites"
          class="tool-link"
          aria-label="Kedvencek"
        >
          <i class="bi bi-heart"></i>

          <span v-if="favoriteCount > 0" class="nav-count">
            {{ favoriteCount }}
          </span>
        </RouterLink>

        <RouterLink
          to="/cart"
          class="tool-link"
          aria-label="Kosár"
        >
          <i class="bi bi-cart3"></i>

          <span v-if="cartCount > 0" class="nav-count">
            {{ cartCount }}
          </span>
        </RouterLink>

      </div>
    </div>
  </header>
</template>

<script setup>
import {
  ref,
  computed,
  watch,
  onMounted,
  onUnmounted
} from "vue";

import { useRoute } from "vue-router";

import logo from "../assets/logo.png";

import {
  cartItems,
  loadCart
} from "../services/cartService";

import {
  favorites,
  loadFavorites
} from "../services/favoriteService";

import "../styles/SearchBar.css";

const route = useRoute();

const loggedIn = ref(!!localStorage.getItem("gamergear_token"));
const isAdmin = ref(localStorage.getItem("gamergear_role") === "ADMIN");

const cartCount = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + Number(item.quantity || 0),
    0
  );
});

const favoriteCount = computed(() => {
  return favorites.value.length;
});

async function loadUserData() {
  if (!loggedIn.value) {
    cartItems.value = [];
    favorites.value = [];
    return;
  }

  try {
    await Promise.all([
      loadCart(),
      loadFavorites()
    ]);
  } catch (error) {
    console.error("Nem sikerült betölteni a felhasználói adatokat:", error);
  }
}

async function updateAuthState() {
  const previousToken = loggedIn.value;

  loggedIn.value = !!localStorage.getItem("gamergear_token");
  isAdmin.value = localStorage.getItem("gamergear_role") === "ADMIN";

  if (!loggedIn.value) {
    cartItems.value = [];
    favorites.value = [];
    return;
  }

  if (!previousToken || loggedIn.value) {
    await loadUserData();
  }
}

watch(
  () => route.fullPath,
  () => {
    updateAuthState();
  }
);

onMounted(() => {
  window.addEventListener("gamergear-auth-changed", updateAuthState);
  loadUserData();
});

onUnmounted(() => {
  window.removeEventListener("gamergear-auth-changed", updateAuthState);
});
</script>
