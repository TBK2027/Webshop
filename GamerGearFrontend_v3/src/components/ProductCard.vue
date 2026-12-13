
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
      @click="handleAddToCart"
    >
      Kosárba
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

  </article>
</template>

<script setup>
import { computed } from "vue";

import { addToCart } from "../services/cartService";

import {
  toggleFavorite,
  isFavorite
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

const price = computed(() =>
  new Intl.NumberFormat("hu-HU").format(props.product.price) + " Ft"
);

const favorite = computed(() =>
  isFavorite(props.product.id)
);

function handleAddToCart() {
  addToCart(props.product);
}

function handleToggleFavorite() {
  toggleFavorite(props.product);
}
</script>
