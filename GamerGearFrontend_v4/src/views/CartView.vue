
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

    <div v-if="loading" class="empty-state">
      <p>A kosár betöltése...</p>
    </div>

    <div v-else-if="loadError" class="empty-state">
      <span class="empty-icon">
        <i class="bi bi-exclamation-circle"></i>
      </span>

      <h2>Nem sikerült betölteni a kosarat.</h2>
      <p>{{ loadError }}</p>

      <button
        class="shop-button"
        type="button"
        @click="loadCartData"
      >
        Újrapróbálás
      </button>
    </div>

    <div v-else-if="cartItems.length === 0" class="empty-state">
      <span class="empty-icon">
        <i class="bi bi-cart3"></i>
      </span>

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
          @remove="handleRemove"
          @update-quantity="handleUpdateQuantity"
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

        <p v-if="actionError" class="checkout-message error">
          {{ actionError }}
        </p>

        <p v-if="orderError" class="checkout-message error">
          {{ orderError }}
        </p>

        <p v-if="orderSuccess" class="checkout-message">
          {{ orderSuccess }}
        </p>

        <button
          type="button"
          class="checkout-button"
          :disabled="ordering || cartItems.length === 0"
          @click="submitOrder"
        >
          {{ ordering ? "Rendelés leadása..." : "Rendelés leadása" }}
        </button>

        <button
          type="button"
          class="clear-cart-button"
          :disabled="clearing"
          @click="handleClearCart"
        >
          {{ clearing ? "Kosár ürítése..." : "Kosár ürítése" }}
        </button>

        <p class="summary-note">
          A szállítási költség nincs beleszámítva.
        </p>
      </aside>
    </div>
  </main>
</template>

<script setup>
import { computed, ref, onMounted } from "vue";
import { useRouter } from "vue-router";

import CartItem from "../components/CartItem.vue";

import {
  cartItems,
  loadCart,
  removeFromCart,
  updateCartQuantity,
  clearCart
} from "../services/cartService";

import { createOrder } from "../services/orderService";

const router = useRouter();

const loading = ref(true);
const ordering = ref(false);
const clearing = ref(false);

const loadError = ref("");
const actionError = ref("");
const orderError = ref("");
const orderSuccess = ref("");

const totalQuantity = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + Number(item.quantity || 0),
    0
  );
});

const cartTotal = computed(() => {
  return cartItems.value.reduce(
    (sum, item) => sum + Number(
      item.lineTotal ?? (item.price * item.quantity)
    ),
    0
  );
});

function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}

async function loadCartData() {
  loading.value = true;
  loadError.value = "";

  try {
    await loadCart();
  } catch (error) {
    loadError.value = error.message || "Nem sikerült betölteni a kosarat.";
  } finally {
    loading.value = false;
  }
}

async function handleRemove(productId) {
  actionError.value = "";

  try {
    await removeFromCart(productId);
  } catch (error) {
    actionError.value = error.message || "Nem sikerült eltávolítani a terméket.";
  }
}

async function handleUpdateQuantity(productId, quantity) {
  actionError.value = "";

  try {
    await updateCartQuantity(productId, quantity);
  } catch (error) {
    actionError.value = error.message || "Nem sikerült módosítani a mennyiséget.";
  }
}

async function handleClearCart() {
  if (clearing.value || cartItems.value.length === 0) return;

  clearing.value = true;
  actionError.value = "";

  try {
    await clearCart();
  } catch (error) {
    actionError.value = error.message || "Nem sikerült kiüríteni a kosarat.";
  } finally {
    clearing.value = false;
  }
}

async function submitOrder() {
  if (ordering.value || cartItems.value.length === 0) return;

  if (!localStorage.getItem("gamergear_token")) {
    router.push("/profile");
    return;
  }

  ordering.value = true;
  orderError.value = "";
  orderSuccess.value = "";
  actionError.value = "";

  try {
    await createOrder(cartItems.value);

    orderSuccess.value =
      "A rendelésed sikeresen rögzítettük. A rendeléseid oldalon követheted az állapotát.";

    try {
      await clearCart();
    } catch {
      orderSuccess.value += " A kosár automatikus ürítése nem sikerült.";
    }

    setTimeout(() => {
      router.push("/my-orders");
    }, 1500);

  } catch (error) {
    orderError.value =
      error.message || "Nem sikerült leadni a rendelést.";
  } finally {
    ordering.value = false;
  }
}

onMounted(loadCartData);
</script>
