
<template>
  <main class="shop-page">
    <header class="shop-page-header">
      <div>
        <p class="shop-eyebrow">GAMER GEAR / SAJÁT LISTA</p>
        <h1>Kedvenceim<span>.</span></h1>
        <p>Az általad elmentett termékek.</p>
      </div>

      <RouterLink to="/products" class="continue-shopping">
        Termékek böngészése →
      </RouterLink>
    </header>

    <div v-if="loading" class="empty-state">
      <h2>Kedvencek betöltése...</h2>
    </div>

    <div v-else-if="favoritesError" class="empty-state">
      <h2>Nem sikerült betölteni a kedvenceket.</h2>
      <p>{{ favoritesError }}</p>

      <button type="button" class="shop-button" @click="loadData">
        Újrapróbálás
      </button>
    </div>

    <div v-else-if="displayFavorites.length === 0" class="empty-state">
      <span class="empty-icon"><i class="bi bi-heart"></i></span>
      <h2>Még nincsenek kedvenceid.</h2>
      <p>
        A termékeknél található szív ikonra kattintva
        elmentheted a kedvenc termékeidet.
      </p>

      <RouterLink to="/products" class="shop-button">
        Termékek megtekintése
      </RouterLink>
    </div>

    <div v-else class="favorites-grid">
      <FavoritesItem
        v-for="product in displayFavorites"
        :key="product.id"
        :product="product"
        @remove="handleRemoveFavorite"
        @add-to-cart="handleAddToCart"
      />
    </div>

    <p v-if="actionError" class="checkout-message error">
      {{ actionError }}
    </p>
  </main>
</template>

<script setup>
import { computed, onMounted, ref } from "vue";

import FavoritesItem from "../components/FavoritesItem.vue";

import {
  favorites,
  loadFavorites,
  removeFavorite
} from "../services/favoriteService";

import { addToCart } from "../services/cartService";

const loading = ref(true);
const favoritesError = ref("");
const actionError = ref("");

const displayFavorites = computed(() => {
  return favorites.value.map((product) => ({
    ...product,
    id: product.productId ?? product.id
  }));
});

async function loadData() {
  loading.value = true;
  favoritesError.value = "";

  try {
    await loadFavorites();
  } catch (error) {
    favoritesError.value = error.message || "Ismeretlen hiba történt.";
  } finally {
    loading.value = false;
  }
}

async function handleRemoveFavorite(productId) {
  actionError.value = "";

  try {
    await removeFavorite(productId);
  } catch (error) {
    actionError.value = error.message || "Nem sikerült eltávolítani a kedvencet.";
  }
}

async function handleAddToCart(product) {
  actionError.value = "";

  try {
    await addToCart(product);
  } catch (error) {
    actionError.value = error.message || "Nem sikerült a kosárba helyezni a terméket.";
  }
}

onMounted(loadData);
</script>
