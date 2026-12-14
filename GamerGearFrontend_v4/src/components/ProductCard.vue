
<template>
  <article class="product">
    <div class="pic" :class="product.accent">

      <span
        v-if="showBadge && product.badge"
        class="badge"
      >
        {{ product.badge }}
      </span>

      <button
        type="button"
        class="heart"
        :class="{ 'is-favorite': favorite }"
        :aria-pressed="favorite"
        aria-label="Kedvencek"
        @click="handleToggleFavorite"
      >
        {{ favorite ? "♥" : "♡" }}
      </button>

      <img
        :src="product.image"
        :alt="product.name"
        class="product-image"
      />
    </div>

    <div class="info">
      <div>
        <small>{{ product.category }}</small>
        <h3>{{ product.name }}</h3>
      </div>

      <strong>{{ price }}</strong>
    </div>

    <button
      type="button"
      class="add"
      :disabled="adding"
      @click="handleAddToCart"
    >
      {{ adding ? "Hozzáadás..." : "Kosárba" }}
    </button>

    <RouterLink
      :to="{
        name: 'product-details',
        params: { id: product.id }
      }"
      class="details-link"
    >
      Részletek
      <i class="bi bi-arrow-right"></i>
    </RouterLink>

    <p v-if="actionError" class="action-error">
      {{ actionError }}
    </p>
  </article>
</template>

<script setup>
import { computed, onMounted, ref } from "vue";

import { addToCart } from "../services/cartService";

import {
  toggleFavorite,
  isFavorite,
  loadFavorites
} from "../services/favoriteService";

const props = defineProps({
  product: {
    type: Object,
    required: true
  },
  showBadge: {
    type: Boolean,
    default: true
  }
});

const adding = ref(false);
const actionError = ref("");

const price = computed(() =>
  new Intl.NumberFormat("hu-HU").format(props.product.price) + " Ft"
);

const favorite = computed(() =>
  isFavorite(props.product.id)
);

onMounted(async () => {
  try {
    await loadFavorites();
  } catch (error) {
    actionError.value = error.message;
  }
});

async function handleAddToCart() {
  if (adding.value) return;

  adding.value = true;
  actionError.value = "";

  try {
    await addToCart(props.product);
  } catch (error) {
    actionError.value = error.message;
  } finally {
    adding.value = false;
  }
}

async function handleToggleFavorite() {
  actionError.value = "";

  try {
    await toggleFavorite(props.product);
  } catch (error) {
    actionError.value = error.message;
  }
}
</script>
