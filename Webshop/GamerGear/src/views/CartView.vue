
<template>
  <main class="shop-page">
    <header class="shop-page-header">
      <div>
        <p class="shop-eyebrow">GAMER GEAR / VÁSÁRLÁS</p>
        <h1>A kosaram<span>.</span></h1>
        <p>A kosárba helyezett termékeid.</p>
      </div>

      <RouterLink to="/products" class="continue-shopping">
        Vásárlás folytatása →
      </RouterLink>
    </header>

    <div v-if="cartItems.length === 0" class="empty-state">
      <span class="empty-icon"><i class="bi bi-cart3"></i></span>
      <h2>A kosarad jelenleg üres.</h2>
      <p>Nézz körül a termékek között, és válaszd ki kedvenceidet!</p>

      <RouterLink to="/products" class="shop-button">
        Termékek megtekintése
      </RouterLink>
    </div>

    <div v-else class="cart-layout">
      <section class="cart-list">
        <CartItem
          v-for="item in cartItems"
          :key="item.id"
          :product="item"
          :quantity="item.quantity"
          @remove="removeFromCart"
          @update-quantity="updateCartQuantity"
        />
      </section>

      <aside class="order-summary">
        <h2>Összesítés</h2>

        <div class="summary-row">
          <span>Termékek száma:</span>
          <strong>{{ totalQuantity }} db</strong>
        </div>

        <div class="summary-row">
          <span>Részösszeg:</span>
          <strong>{{ formatPrice(cartTotal) }} Ft</strong>
        </div>

        <div class="summary-divider"></div>

        <div class="summary-total">
          <span>Végösszeg:</span>
          <strong>{{ formatPrice(cartTotal) }} Ft</strong>
        </div>

        <button
          type="button"
          class="clear-cart-button"
          @click="clearCart"
        >
          Kosár ürítése
        </button>

        <p class="summary-note">
          A szállítási költség nincs beleszámítva.
        </p>
      </aside>
    </div>
  </main>
</template>

<script setup>
import { computed } from "vue";
import CartItem from "../components/CartItem.vue";

import {
  cartItems,
  removeFromCart,
  updateCartQuantity,
  clearCart
} from "../services/cartService";

const totalQuantity = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + item.quantity,
    0
  );
});

const cartTotal = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + item.price * item.quantity,
    0
  );
});

function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}
</script>
