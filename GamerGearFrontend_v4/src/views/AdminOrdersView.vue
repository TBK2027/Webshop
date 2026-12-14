<template>
  <main class="admin-page">
    <header class="admin-header">
      <div>
        <p class="admin-eyebrow">GAMER GEAR / ADMINISZTRÁCIÓ</p>
        <h1>Rendelések<span>.</span></h1>
        <p class="admin-subtitle">A beérkezett rendelések és a szállítási állapotok kezelése.</p>
      </div>
      <div class="admin-label"><i class="bi bi-shield-lock"></i> ADMIN PANEL</div>
    </header>

    <nav class="admin-navigation">
      <RouterLink to="/admin/users"><i class="bi bi-people"></i> Felhasználók</RouterLink>
      <RouterLink to="/admin/products"><i class="bi bi-box-seam"></i> Termékek</RouterLink>
      <RouterLink to="/admin/orders" class="active"><i class="bi bi-truck"></i> Rendelések</RouterLink>
    </nav>

    <section class="admin-stats order-admin-stats">
      <div class="stat-card"><i class="bi bi-box-seam"></i><div><p>Összes rendelés</p><h2>{{ orders.length }}</h2></div></div>
      <div class="stat-card"><i class="bi bi-hourglass-split"></i><div><p>Feldolgozás alatt</p><h2>{{ countStatus("Processing") }}</h2></div></div>
      <div class="stat-card"><i class="bi bi-truck"></i><div><p>Szállítás alatt</p><h2>{{ countStatus("Shipped") }}</h2></div></div>
    </section>

    <section class="users-section">
      <div class="section-heading">
        <div><h2>Beérkezett rendelések</h2><p>{{ filteredOrders.length }} találat</p></div>
        <button class="orders-refresh" @click="loadOrders"><i class="bi bi-arrow-clockwise"></i> Frissítés</button>
      </div>
      <div class="user-filters order-filters">
        <div class="user-search"><i class="bi bi-search"></i><input v-model="search" placeholder="Keresés rendelésazonosító vagy felhasználó alapján..." /></div>
        <select v-model="statusFilter">
          <option value="all">Minden állapot</option>
          <option value="Processing">Feldolgozás alatt</option>
          <option value="Shipped">Feladva</option>
          <option value="Delivered">Kézbesítve</option>
        </select>
      </div>
      <p v-if="notice" class="admin-notification"><i class="bi bi-check-circle"></i>{{ notice }}</p>
      <p v-if="error" class="admin-error">{{ error }} <button @click="loadOrders">Újrapróbálás</button></p>
      <p v-else-if="loading" class="admin-status">Rendelések betöltése...</p>
      <div v-else-if="filteredOrders.length" class="admin-order-list">
        <article v-for="order in filteredOrders" :key="order.id" class="admin-order-card">
          <div class="admin-order-heading">
            <div><span class="order-number">#{{ order.id }}</span><h3>{{ order.username }}</h3><small>{{ formatDate(order.createdAt) }}</small></div>
            <span class="order-status" :class="order.status.toLowerCase()">{{ statusText(order.status) }}</span>
          </div>
          <div class="admin-order-items">
            <div v-for="item in order.items" :key="item.productId + item.productName">
              <span>{{ item.productName }} <small>× {{ item.quantity }}</small></span>
              <strong>{{ formatPrice(item.unitPrice * item.quantity) }} Ft</strong>
            </div>
          </div>
          <footer class="admin-order-footer">
            <strong>Összesen: {{ formatPrice(order.totalPrice) }} Ft</strong>
            <button v-if="order.status === 'Processing'" class="order-action" :disabled="savingId === order.id" @click="changeStatus(order, 'Shipped')">
              <i class="bi bi-truck"></i> {{ savingId === order.id ? "Mentés..." : "Rendelés feladása" }}
            </button>
            <button v-else-if="order.status === 'Shipped'" class="order-action" :disabled="savingId === order.id" @click="changeStatus(order, 'Delivered')">
              <i class="bi bi-house-check"></i> {{ savingId === order.id ? "Mentés..." : "Kézbesítve" }}
            </button>
            <span v-else class="delivered-label"><i class="bi bi-check-circle-fill"></i> Lezárva</span>
          </footer>
        </article>
      </div>
      <p v-else class="orders-empty">Nincs a szűrésnek megfelelő rendelés.</p>
    </section>
  </main>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import { getAllOrders, updateOrderStatus } from "../services/orderService";
import "../styles/Orders.css";

const orders = ref([]);
const loading = ref(true);
const error = ref("");
const notice = ref("");
const search = ref("");
const statusFilter = ref("all");
const savingId = ref(null);
const filteredOrders = computed(() => {
  const q = search.value.trim().toLocaleLowerCase("hu");
  return orders.value.filter(order =>
    (statusFilter.value === "all" || order.status === statusFilter.value) &&
    (`${order.id} ${order.username}`.toLocaleLowerCase("hu").includes(q))
  );
});
function countStatus(status) { return orders.value.filter(order => order.status === status).length; }
function statusText(status) { return ({ Processing: "Feldolgozás alatt", Shipped: "Feladva", Delivered: "Kézbesítve" })[status] || status; }
function formatPrice(value) { return new Intl.NumberFormat("hu-HU").format(value); }
function formatDate(value) { return new Date(value).toLocaleString("hu-HU"); }
async function loadOrders() {
  loading.value = true; error.value = "";
  try { orders.value = await getAllOrders(); }
  catch (err) { error.value = err.message; }
  finally { loading.value = false; }
}
async function changeStatus(order, status) {
  savingId.value = order.id; notice.value = ""; error.value = "";
  try {
    const updated = await updateOrderStatus(order.id, status);
    const index = orders.value.findIndex(item => item.id === order.id);
    if (index !== -1) orders.value[index] = updated;
    notice.value = `A(z) #${order.id} rendelés állapota frissült: ${statusText(status)}.`;
  } catch (err) { error.value = err.message; }
  finally { savingId.value = null; }
}
onMounted(loadOrders);
</script>
