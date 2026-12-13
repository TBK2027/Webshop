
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

    <div v-if="favorites.length === 0" class="empty-state">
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
        v-for="product in favorites"
        :key="product.id"
        :product="product"
        @remove="removeFavorite"
        @add-to-cart="handleAddToCart"
      />
    </div>
  </main>
</template>

<script setup>
import FavoritesItem from "../components/FavoritesItem.vue";

import {
  favorites,
  removeFavorite
} from "../services/favoriteService";

import { addToCart } from "../services/cartService";

function handleAddToCart(product) {
  addToCart(product);
}
</script>
