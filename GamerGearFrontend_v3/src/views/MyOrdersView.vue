<template>
  <main class="orders-page">
    <header class="orders-header">
      <div>
        <p class="orders-eyebrow">GAMER GEAR / FIÓK</p>
        <h1>Rendeléseim<span>.</span></h1>
        <p>Itt követheted nyomon a rendeléseid aktuális állapotát.</p>
      </div>
      <span class="orders-count"><i class="bi bi-box-seam"></i> {{ orders.length }} rendelés</span>
    </header>

    <div v-if="error" class="orders-alert error">{{ error }}
      <button @click="loadOrders">Újrapróbálás</button>
    </div>
    <p v-else-if="loading" class="orders-empty">Rendelések betöltése...</p>
    <section v-else-if="orders.length" class="orders-list">
      <article v-for="order in orders" :key="order.id" class="order-card">
        <div class="order-top">
          <div>
            <p class="order-number">RENDELÉS #{{ order.id }}</p>
            <h2>{{ formatDate(order.createdAt) }}</h2>
          </div>
          <span class="order-status" :class="statusClass(order.status)">{{ statusText(order.status) }}</span>
        </div>

        <div class="order-progress">
          <div v-for="(step, index) in steps" :key="step.key" class="progress-step"
            :class="{ complete: statusIndex(order.status) >= index, current: statusIndex(order.status) === index }">
            <span class="progress-dot"><i :class="step.icon"></i></span>
            <small>{{ step.label }}</small>
          </div>
        </div>

        <div class="order-products">
          <div v-for="item in order.items" :key="item.productId" class="order-product">
            <span>{{ item.productName }} <small>× {{ item.quantity }}</small></span>
            <strong>{{ formatPrice(item.unitPrice * item.quantity) }} Ft</strong>
          </div>
        </div>
        <div class="order-bottom">
          <span>Végösszeg</span>
          <strong>{{ formatPrice(order.totalPrice) }} Ft</strong>
        </div>
      </article>
    </section>
    <section v-else class="orders-empty">
      <i class="bi bi-box2"></i>
      <h2>Még nincs rendelésed</h2>
      <p>Ha leadsz egy rendelést, annak állapotát itt fogod látni.</p>
      <RouterLink to="/products">Termékek böngészése →</RouterLink>
    </section>
  </main>
</template>

<script setup>
import { ref, onMounted } from "vue";
import { getMyOrders } from "../services/orderService";
import "../styles/Orders.css";

const orders = ref([]);
const loading = ref(true);
const error = ref("");
const steps = [
  { key: "Processing", label: "Feldolgozás", icon: "bi bi-receipt" },
  { key: "Shipped", label: "Feladva", icon: "bi bi-truck" },
  { key: "Delivered", label: "Kézbesítve", icon: "bi bi-house-check" }
];
const statusValues = ["Processing", "Shipped", "Delivered"];
function statusIndex(status) { return statusValues.indexOf(status); }
function statusText(status) {
  return ({ Processing: "Feldolgozás alatt", Shipped: "Feladva", Delivered: "Kézbesítve" })[status] || status;
}
function statusClass(status) { return statusValues[statusIndex(status)]?.toLowerCase() || ""; }
function formatPrice(value) { return new Intl.NumberFormat("hu-HU").format(value); }
function formatDate(value) { return new Date(value).toLocaleString("hu-HU"); }
async function loadOrders() {
  loading.value = true; error.value = "";
  try { orders.value = await getMyOrders(); }
  catch (err) { error.value = err.message; }
  finally { loading.value = false; }
}
onMounted(loadOrders);
</script>
