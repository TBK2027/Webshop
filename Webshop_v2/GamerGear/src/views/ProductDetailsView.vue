
<template>
  <main class="details-page wrap">

    <p v-if="loading" class="details-status">
      Termék betöltése...
    </p>

    <p v-else-if="error" class="details-status error">
      {{ error }}
    </p>

    <div v-else-if="!product" class="empty-product">
      <i class="bi bi-box-seam"></i>
      <h2>A termék nem található.</h2>

      <RouterLink to="/products">
        Vissza a termékekhez
      </RouterLink>
    </div>

    <template v-else>

      <div class="breadcrumbs">
        <RouterLink to="/">Főoldal</RouterLink>
        <span>/</span>
        <RouterLink to="/products">Termékek</RouterLink>
        <span>/</span>
        <span>{{ product.name }}</span>
      </div>

      <section class="details-layout">

        <div class="details-image-container">

          <span v-if="product.badge" class="details-badge">
            {{ product.badge }}
          </span>

          <img
            :src="product.image"
            :alt="product.name"
            class="details-image"
          />

        </div>

        <div class="details-info">

          <p class="details-eyebrow">
            {{ product.brand }} / {{ product.category }}
          </p>

          <h1>{{ product.name }}<span>.</span></h1>

          <div class="details-divider"></div>

          <p class="details-description">
            {{ product.description }}
          </p>

          <div class="details-data">

            <div>
              <span>Kategória</span>
              <strong>{{ product.category }}</strong>
            </div>

            <div>
              <span>Márka</span>
              <strong>{{ product.brand }}</strong>
            </div>

            <div>
              <span>Termékazonosító</span>
              <strong>#{{ product.id }}</strong>
            </div>

          </div>

          <div class="details-price">
            {{ formatPrice(product.price) }} Ft
          </div>

          <div class="details-buttons">

            <button
              type="button"
              class="details-cart-button"
              @click="handleAddToCart"
            >
              <i class="bi bi-cart3"></i>
              Kosárba
            </button>

            <button
              type="button"
              class="details-favorite-button"
              :class="{ active: favorite }"
              :aria-pressed="favorite"
              @click="handleFavorite"
            >
              <i
                :class="favorite
                  ? 'bi bi-heart-fill'
                  : 'bi bi-heart'"
              ></i>

              {{ favorite
                ? 'Kedvencekből eltávolítás'
                : 'Kedvencekhez adás' }}
            </button>

          </div>

          <p v-if="message" class="details-message" role="status">
            {{ message }}
          </p>

          <RouterLink to="/products" class="back-link">
            ← Vissza a termékekhez
          </RouterLink>

        </div>

      </section>

    </template>

  </main>

  <Footer />
</template>

<script setup>
import { ref, computed, watch } from "vue";
import { useRoute } from "vue-router";

import Footer from "../components/Footer.vue";

import {
  getProductById
} from "../services/productService.js";

import { addToCart } from "../services/cartService";

import {
  toggleFavorite,
  isFavorite
} from "../services/favoriteService";

const route = useRoute();

const product = ref(null);
const loading = ref(true);
const error = ref("");
const message = ref("");

// Kedvenc állapot
const favorite = computed(() => {
  return product.value
    ? isFavorite(product.value.id)
    : false;
});

// Ár formázása
function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}

// Kosárba helyezés
function handleAddToCart() {
  addToCart(product.value);
  message.value = "A termék bekerült a kosárba!";
}

// Kedvencek kezelése
function handleFavorite() {
  toggleFavorite(product.value);

  message.value = favorite.value
    ? "A termék bekerült a kedvencek közé!"
    : "A termék eltávolítva a kedvencek közül.";
}

// Termék betöltése a backendből
async function loadProduct() {
  loading.value = true;
  error.value = "";
  message.value = "";
  product.value = null;

  try {
    product.value = await getProductById(route.params.id);

  } catch (err) {
    console.error(err);

    if (err.message.includes("404")) {
      error.value = "A keresett termék nem található.";
    } else {
      error.value = "Nem sikerült betölteni a terméket.";
    }

  } finally {
    loading.value = false;
  }
}

// Termék betöltése az oldal megnyitásakor
// Másik termékre navigáláskor is frissül.
watch(
  () => route.params.id,
  loadProduct,
  { immediate: true }
);
</script>
