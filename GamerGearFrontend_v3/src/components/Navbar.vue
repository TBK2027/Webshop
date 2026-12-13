
<template>
  <header class="navbar">
    <div class="nav-inner">

      <RouterLink class="brand" to="/">
        <img class="logo" alt="GamerGear logó" :src="logo" />
          

        <span>GAMER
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

        <!-- KERESŐMEZŐ -->
        <!-- <div v-if="open" class="search-bar">
          <input
            ref="searchInput"
            v-model="searchText"
            type="search"
            placeholder="Mit keresel?"
            @keydown.enter.prevent="searchProducts"
            @keyup.esc="open = false"
          />

          <button
            type="button"
            @click="searchProducts"
            aria-label="Keresés indítása"
          >
            ⌕
          </button>

          <button
            type="button"
            @click="open = false"
            aria-label="Keresés bezárása"
          >
            ×
          </button>
        </div> -->

        <!-- KERESÉS IKON -->
        <!-- <button
          v-else
          type="button"
          class="search-button"
          @click="openSearch"
        >
          ⌕
          <span>Keresés</span>
        </button> -->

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
import { ref, computed, nextTick, watch, onMounted, onUnmounted } from "vue";
import { useRouter, useRoute } from "vue-router";

import logo from "../assets/logo.png";
import { cartItems } from "../services/cartService";
import { favorites } from "../services/favoriteService";

import "../styles/SearchBar.css";

const router = useRouter();
const route = useRoute();
const loggedIn = ref(!!localStorage.getItem("gamergear_token"));
const isAdmin = ref(localStorage.getItem("gamergear_role") === "ADMIN");
function updateAuthState() {
  loggedIn.value = !!localStorage.getItem("gamergear_token");
  isAdmin.value = localStorage.getItem("gamergear_role") === "ADMIN";
}
watch(() => route.fullPath, updateAuthState);
onMounted(() => window.addEventListener("gamergear-auth-changed", updateAuthState));
onUnmounted(() => window.removeEventListener("gamergear-auth-changed", updateAuthState));

const open = ref(false);
const searchInput = ref(null);
const searchText = ref("");

// Kosár darabszáma
const cartCount = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + item.quantity,
    0
  );
});

// Kedvencek száma
const favoriteCount = computed(() => {
  return favorites.value.length;
});

// Keresőmező megnyitása
async function openSearch() {
  open.value = true;

  await nextTick();

  searchInput.value?.focus();
}

// Keresés indítása
function searchProducts() {
  const query = searchText.value.trim();

  open.value = false;

  if (query) {
    router.push({
      path: "/products",
      query: { search: query }
    });
  } else {
    router.push("/products");
  }
}
</script>
