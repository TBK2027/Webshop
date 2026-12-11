
<template>
  <main class="product-admin">

    <!-- FEJLÉC -->
    <header class="admin-header">
      <div>
        <p class="admin-eyebrow">GAMER GEAR / ADMINISZTRÁCIÓ</p>
        <h1>Termékek<span>.</span></h1>
        <p class="admin-subtitle">
          A webshop termékeinek kezelése.
        </p>
      </div>

      <button
        type="button"
        class="add-product-button"
        @click="openAdd"
      >
        <i class="bi bi-plus-lg"></i>
        Új termék
      </button>
    </header>

    <!-- ADMIN NAVIGÁCIÓ -->
    <nav class="admin-navigation">
      <RouterLink to="/admin/users">
        <i class="bi bi-people"></i>
        Felhasználók
      </RouterLink>

      <RouterLink to="/admin/products" class="active">
        <i class="bi bi-box-seam"></i>
        Termékek
      </RouterLink>
    </nav>

    <!-- STATISZTIKÁK -->
    <section class="product-admin-stats">

      <div class="stat-card">
        <i class="bi bi-box-seam"></i>
        <div>
          <p>Összes termék</p>
          <h2>{{ products.length }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <i class="bi bi-tags"></i>
        <div>
          <p>Kategóriák</p>
          <h2>{{ categories.length }}</h2>
        </div>
      </div>

      <div class="stat-card">
        <i class="bi bi-award"></i>
        <div>
          <p>Márkák</p>
          <h2>{{ brands.length }}</h2>
        </div>
      </div>

    </section>

    <!-- TERMÉKLISTA -->
    <section class="products-management">

      <div class="management-heading">
        <div>
          <h2>Terméklista</h2>
          <p>{{ filteredProducts.length }} találat</p>
        </div>
      </div>

      <!-- KERESÉS ÉS SZŰRÉS -->
      <div class="product-admin-filters">

        <div class="admin-search">
          <i class="bi bi-search"></i>

          <input
            v-model="searchQuery"
            type="search"
            placeholder="Keresés terméknév vagy márka alapján..."
          />
        </div>

        <select v-model="categoryFilter">
          <option value="all">Minden kategória</option>

          <option
            v-for="category in categories"
            :key="category"
            :value="category"
          >
            {{ category }}
          </option>
        </select>

      </div>

      <!-- ÜZENET -->
      <div
        v-if="notification"
        class="admin-notification"
        role="status"
      >
        <i class="bi bi-check-circle"></i>
        {{ notification }}
      </div>

      <p v-if="loading" class="admin-status">
        Termékek betöltése...
      </p>

      <p v-else-if="error" class="admin-status error">
        {{ error }}
      </p>

      <!-- TÁBLÁZAT -->
      <div v-else class="table-container">

        <table class="products-table">

          <thead>
            <tr>
              <th>TERMÉK</th>
              <th>KATEGÓRIA</th>
              <th>MÁRKA</th>
              <th>ÁR</th>
              <th>MŰVELETEK</th>
            </tr>
          </thead>

          <tbody>

            <tr
              v-for="product in filteredProducts"
              :key="product.id"
            >

              <td>
                <div class="product-identity">

                  <img
                    :src="product.image"
                    :alt="product.name"
                    class="admin-product-image"
                    @error="handleImageError"
                  />

                  <div>
                    <strong>{{ product.name }}</strong>
                    <small v-if="product.badge">
                      {{ product.badge }}
                    </small>
                  </div>

                </div>
              </td>

              <td>{{ product.category }}</td>

              <td>{{ product.brand }}</td>

              <td class="admin-product-price">
                {{ formatPrice(product.price) }} Ft
              </td>

              <td>
                <div class="product-actions">

                  <button
                    type="button"
                    class="edit-button"
                    title="Szerkesztés"
                    aria-label="Termék szerkesztése"
                    @click="openEdit(product)"
                  >
                    <i class="bi bi-pencil"></i>
                  </button>

                  <button
                    type="button"
                    class="delete-button"
                    title="Törlés"
                    aria-label="Termék törlése"
                    @click="openDelete(product)"
                  >
                    <i class="bi bi-trash3"></i>
                  </button>

                </div>
              </td>

            </tr>

            <tr v-if="filteredProducts.length === 0">
              <td colspan="5" class="no-products">
                Nem található termék.
              </td>
            </tr>

          </tbody>
        </table>

      </div>

    </section>

    <!-- ÚJ TERMÉK / SZERKESZTÉS MODAL -->
    <div
      v-if="modalOpen"
      class="modal-overlay"
      @click.self="closeModal"
    >

      <section class="product-modal">

        <div class="modal-header">

          <div>
            <p class="admin-eyebrow">TERMÉKKEZELÉS</p>

            <h2>
              {{ modalMode === "add"
                ? "Új termék hozzáadása"
                : "Termék szerkesztése" }}
            </h2>
          </div>

          <button
            type="button"
            class="modal-close"
            @click="closeModal"
          >
            ×
          </button>

        </div>

        <form @submit.prevent="saveProduct">

          <div class="modal-grid">

            <div class="modal-field full-width">
              <label for="productName">Termék neve</label>

              <input
                id="productName"
                v-model.trim="productForm.name"
                type="text"
                placeholder="Például Logitech G305"
                required
              />
            </div>

            <div class="modal-field">
              <label for="productCategory">Kategória</label>

              <input
                id="productCategory"
                v-model.trim="productForm.category"
                type="text"
                placeholder="Például Egér"
                list="category-options"
                required
              />

              <datalist id="category-options">
                <option
                  v-for="category in categories"
                  :key="category"
                  :value="category"
                />
              </datalist>
            </div>

            <div class="modal-field">
              <label for="productBrand">Márka</label>

              <input
                id="productBrand"
                v-model.trim="productForm.brand"
                type="text"
                placeholder="Például Logitech"
                list="brand-options"
                required
              />

              <datalist id="brand-options">
                <option
                  v-for="brand in brands"
                  :key="brand"
                  :value="brand"
                />
              </datalist>
            </div>

            <div class="modal-field">
              <label for="productPrice">Ár (Ft)</label>

              <input
                id="productPrice"
                v-model="productForm.price"
                type="number"
                min="1"
                step="1"
                placeholder="17990"
                required
              />
            </div>

            <div class="modal-field">
              <label for="productBadge">Termékjelölés</label>

              <input
                id="productBadge"
                v-model.trim="productForm.badge"
                type="text"
                placeholder="Például RGB"
              />
            </div>

            <div class="modal-field full-width">
              <label for="productImage">Termékkép URL</label>

              <input
                id="productImage"
                v-model.trim="productForm.image"
                type="url"
                placeholder="https://..."
                required
              />
            </div>

            <div class="modal-field full-width">
              <label for="productDescription">Termékleírás</label>

              <textarea
                id="productDescription"
                v-model.trim="productForm.description"
                rows="4"
                placeholder="A termék rövid leírása..."
                required
              ></textarea>
            </div>

          </div>

          <div
            v-if="formError"
            class="form-error"
          >
            {{ formError }}
          </div>

          <div class="modal-actions">

            <button
              type="button"
              class="cancel-button"
              @click="closeModal"
            >
              Mégse
            </button>

            <button type="submit" class="save-button">
              {{ modalMode === "add"
                ? "Termék hozzáadása"
                : "Módosítások mentése" }}
            </button>

          </div>

        </form>

      </section>
    </div>

    <!-- TÖRLÉS MODAL -->
    <div
      v-if="deletingProduct"
      class="modal-overlay"
      @click.self="deletingProduct = null"
    >

      <section class="product-modal delete-modal">

        <div class="delete-icon">
          <i class="bi bi-trash3"></i>
        </div>

        <h2>Termék törlése</h2>

        <p>
          Biztosan törölni szeretnéd ezt a terméket?
        </p>

        <strong>{{ deletingProduct.name }}</strong>

        <div class="modal-actions">

          <button
            type="button"
            class="cancel-button"
            @click="deletingProduct = null"
          >
            Mégse
          </button>

          <button
            type="button"
            class="confirm-delete-button"
            @click="confirmDelete"
          >
            Törlés
          </button>

        </div>

      </section>
    </div>

  </main>
</template>


<script setup>
import { ref, computed, reactive, onMounted } from "vue";

import {
  getProducts,
  createProduct,
  updateProduct,
  deleteProduct
} from "../services/productService.js";

// TERMÉKEK
const products = ref([]);
const loading = ref(true);
const error = ref("");

// KERESÉS ÉS SZŰRÉS
const searchQuery = ref("");
const categoryFilter = ref("all");

// ÉRTESÍTÉSEK
const notification = ref("");
const formError = ref("");

// MODAL
const modalOpen = ref(false);
const modalMode = ref("add");
const editingId = ref(null);

// ÚJ TERMÉK ADATAI
const emptyForm = () => ({
  name: "",
  category: "",
  brand: "",
  price: "",
  badge: "",
  description: "",
  image: ""
});

const productForm = reactive(emptyForm());

// TÖRLÉS
const deletingProduct = ref(null);

// API HIBAÜZENETEK
function getFriendlyError(err) {
  const message = err.message || "";

  if (message.includes("401")) {
    return "Jelentkezz be az admin fiókoddal!";
  }

  if (message.includes("403")) {
    return "Nincs admin jogosultságod ehhez a művelethez!";
  }

  return message || "Ismeretlen hiba történt.";
}

// KATEGÓRIÁK
const categories = computed(() => {
  return [
    ...new Set(
      products.value
        .map(product => product.category)
        .filter(Boolean)
    )
  ].sort((a, b) => a.localeCompare(b, "hu"));
});

// MÁRKÁK
const brands = computed(() => {
  return [
    ...new Set(
      products.value
        .map(product => product.brand)
        .filter(Boolean)
    )
  ].sort((a, b) => a.localeCompare(b, "hu"));
});

// TERMÉKEK SZŰRÉSE
const filteredProducts = computed(() => {
  const search = searchQuery.value.trim().toLocaleLowerCase("hu");

  return products.value.filter(product => {

    const productText = `
      ${product.name || ""}
      ${product.brand || ""}
      ${product.category || ""}
    `.toLocaleLowerCase("hu");

    const matchesSearch = productText.includes(search);

    const matchesCategory =
      categoryFilter.value === "all" ||
      product.category === categoryFilter.value;

    return matchesSearch && matchesCategory;
  });
});

// ÁR FORMÁZÁSA
function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(Number(price));
}

// KÉPHIBA KEZELÉSE
function handleImageError(event) {
  event.target.style.visibility = "hidden";
}

// TERMÉKEK LEKÉRÉSE
async function loadProducts() {
  loading.value = true;
  error.value = "";

  try {
    products.value = await getProducts();
  } catch (err) {
    error.value = getFriendlyError(err);
    console.error(err);
  } finally {
    loading.value = false;
  }
}

// ÚJ TERMÉK MODAL
function openAdd() {
  modalMode.value = "add";
  editingId.value = null;

  Object.assign(productForm, emptyForm());

  formError.value = "";
  notification.value = "";
  modalOpen.value = true;
}

// SZERKESZTÉS MODAL
function openEdit(product) {
  modalMode.value = "edit";
  editingId.value = product.id;

  Object.assign(productForm, {
    name: product.name || "",
    category: product.category || "",
    brand: product.brand || "",
    price: String(product.price ?? ""),
    badge: product.badge || "",
    description: product.description || "",
    image: product.image || ""
  });

  formError.value = "";
  notification.value = "";
  modalOpen.value = true;
}

// MODAL BEZÁRÁSA
function closeModal() {
  modalOpen.value = false;
  formError.value = "";
}

// ÚJ TERMÉK VAGY MÓDOSÍTÁS MENTÉSE
async function saveProduct() {
  formError.value = "";

  const price = Number(productForm.price);

  if (!Number.isInteger(price) || price < 0) {
    formError.value = "Adj meg egy érvényes, nem negatív egész árat!";
    return;
  }

  const productData = {
    name: productForm.name.trim(),
    category: productForm.category.trim(),
    brand: productForm.brand.trim(),
    price: price,
    badge: productForm.badge.trim(),
    description: productForm.description.trim(),
    image: productForm.image.trim()
  };

  try {
    if (modalMode.value === "add") {

      await createProduct(productData);

      notification.value = "Az új termék sikeresen hozzáadva.";

    } else {

      await updateProduct(editingId.value, productData);

      notification.value = "A termék sikeresen módosítva.";
    }

    closeModal();

    // Új adatok lekérése az adatbázisból
    await loadProducts();

  } catch (err) {
    formError.value = getFriendlyError(err);
    console.error(err);
  }
}

// TÖRLÉS MEGNYITÁSA
function openDelete(product) {
  deletingProduct.value = product;
  notification.value = "";
}

// TÖRLÉS MEGERŐSÍTÉSE
async function confirmDelete() {
  if (!deletingProduct.value) return;

  try {
    await deleteProduct(deletingProduct.value.id);

    deletingProduct.value = null;

    notification.value = "A termék sikeresen törölve.";

    await loadProducts();

  } catch (err) {
    notification.value = getFriendlyError(err);
    console.error(err);
  }
}

// OLDAL BETÖLTÉSE
onMounted(() => {
  loadProducts();
});
</script>


<style scoped>
.product-admin {
  width: 92%;
  max-width: 1500px;
  min-height: 75vh;
  margin: 0 auto;
  padding: 65px 0 90px;
  color: #eee;
}

.admin-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 20px;
  margin-bottom: 30px;
}

.admin-eyebrow {
  color: #b7ff00;
  font-size: 10px;
  font-weight: 800;
  letter-spacing: 2px;
}

.admin-header h1 {
  margin-top: 12px;
  font-size: clamp(35px, 5vw, 55px);
  font-weight: 900;
}

.admin-header h1 span {
  color: #b7ff00;
}

.admin-subtitle {
  margin-top: 10px;
  color: #888;
  font-size: 12px;
}

.add-product-button {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 14px 19px;
  color: #080808;
  background: #b7ff00;
  border: none;
  font-size: 11px;
  font-weight: 900;
  cursor: pointer;
}

.add-product-button:hover,
.save-button:hover {
  background: #d0ff55;
}

/* NAVIGÁCIÓ */

.admin-navigation {
  display: flex;
  gap: 10px;
  margin-bottom: 30px;
  border-bottom: 1px solid #292929;
}

.admin-navigation a {
  display: flex;
  align-items: center;
  gap: 9px;
  padding: 13px 18px;
  color: #888;
  text-decoration: none;
  font-size: 12px;
  border-bottom: 2px solid transparent;
}

.admin-navigation a:hover,
.admin-navigation a.active {
  color: #b7ff00;
  border-bottom-color: #b7ff00;
}

/* STATISZTIKÁK */

.product-admin-stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 17px;
  margin-bottom: 38px;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 17px;
  padding: 23px;
  background: #090909;
  border: 1px solid #292929;
}

.stat-card > i {
  width: 45px;
  height: 45px;
  display: grid;
  place-items: center;
  background: #172006;
  color: #b7ff00;
  font-size: 21px;
}

.stat-card p {
  color: #888;
  font-size: 10px;
}

.stat-card h2 {
  margin-top: 7px;
  font-size: 25px;
}

/* TERMÉKLISTA */

.products-management {
  padding: 25px;
  background: #090909;
  border: 1px solid #292929;
}

.management-heading {
  margin-bottom: 22px;
}

.management-heading h2 {
  font-size: 20px;
}

.management-heading p {
  margin-top: 7px;
  color: #888;
  font-size: 11px;
}

.product-admin-filters {
  display: grid;
  grid-template-columns: minmax(200px, 1fr) 220px;
  gap: 12px;
  margin-bottom: 22px;
}

.admin-search {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 13px;
  color: #888;
  background: #111;
  border: 1px solid #303030;
}

.admin-search input {
  width: 100%;
  height: 42px;
  color: #eee;
  background: transparent;
  border: none;
  outline: none;
  font-size: 12px;
}

.product-admin-filters select {
  padding: 0 12px;
  color: #ccc;
  background: #111;
  border: 1px solid #303030;
  outline: none;
  font-size: 11px;
}

.admin-search:focus-within,
.product-admin-filters select:focus {
  border-color: #b7ff00;
}

/* ÜZENETEK */

.admin-notification {
  display: flex;
  gap: 10px;
  align-items: center;
  padding: 13px;
  margin-bottom: 18px;
  color: #b7ff00;
  background: #151c09;
  border: 1px solid #354b08;
  font-size: 12px;
}

.admin-status {
  padding: 35px;
  color: #aaa;
  text-align: center;
}

.admin-status.error {
  color: #ff7777;
}

/* TÁBLÁZAT */

.table-container {
  width: 100%;
  overflow-x: auto;
}

.products-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

.products-table th {
  padding: 16px 13px;
  color: #777;
  font-size: 9px;
  letter-spacing: 1px;
  border-bottom: 1px solid #292929;
  white-space: nowrap;
}

.products-table td {
  padding: 15px 13px;
  border-bottom: 1px solid #202020;
  color: #aaa;
  font-size: 11px;
}

.products-table tr:last-child td {
  border-bottom: none;
}

.product-identity {
  display: flex;
  align-items: center;
  gap: 13px;
  min-width: 210px;
}

.admin-product-image {
  width: 55px;
  height: 55px;
  flex-shrink: 0;
  object-fit: contain;
  background: #151515;
}

.product-identity strong {
  display: block;
  max-width: 220px;
  color: #eee;
  font-size: 11px;
}

.product-identity small {
  display: block;
  margin-top: 6px;
  color: #b7ff00;
  font-size: 9px;
}

.admin-product-price {
  color: #b7ff00 !important;
  font-weight: 800;
  white-space: nowrap;
}

.product-actions {
  display: flex;
  gap: 8px;
}

.product-actions button {
  width: 34px;
  height: 34px;
  background: #151515;
  border: 1px solid #303030;
  cursor: pointer;
  transition: 0.2s;
}

.edit-button {
  color: #b7ff00;
}

.delete-button {
  color: #ff7777;
}

.product-actions button:hover {
  border-color: currentColor;
}

.no-products {
  padding: 45px !important;
  text-align: center;
  color: #777 !important;
}

/* MODAL */

.modal-overlay {
  position: fixed;
  inset: 0;
  z-index: 1000;
  display: grid;
  place-items: center;
  padding: 20px;
  overflow-y: auto;
  background: rgba(0, 0, 0, 0.85);
}

.product-modal {
  width: 100%;
  max-width: 620px;
  max-height: 90vh;
  overflow-y: auto;
  padding: 30px;
  color: #eee;
  background: #0c0c0c;
  border: 1px solid #383838;
  box-shadow: 0 20px 70px rgba(0,0,0,0.5);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 25px;
}

.modal-header h2 {
  margin-top: 9px;
  font-size: 19px;
}

.modal-close {
  color: #aaa;
  background: transparent;
  border: none;
  font-size: 27px;
  cursor: pointer;
}

.modal-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 18px;
}

.modal-field {
  display: flex;
  flex-direction: column;
  gap: 9px;
}

.modal-field.full-width {
  grid-column: 1 / -1;
}

.modal-field label {
  color: #888;
  font-size: 11px;
}

.modal-field input,
.modal-field textarea {
  width: 100%;
  padding: 12px;
  color: #eee;
  background: #151515;
  border: 1px solid #333;
  outline: none;
  font-size: 12px;
}

.modal-field input {
  height: 43px;
}

.modal-field textarea {
  resize: vertical;
  font-family: inherit;
  line-height: 1.5;
}

.modal-field input:focus,
.modal-field textarea:focus {
  border-color: #b7ff00;
}

.form-error {
  margin-top: 18px;
  padding: 12px;
  color: #ff8888;
  background: #271111;
  font-size: 11px;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 27px;
}

.modal-actions button {
  padding: 12px 19px;
  border: none;
  font-size: 11px;
  font-weight: 800;
  cursor: pointer;
}

.cancel-button {
  color: #ccc;
  background: #242424;
}

.save-button {
  color: #080808;
  background: #b7ff00;
}

/* TÖRLÉS */

.delete-modal {
  max-width: 430px;
  text-align: center;
}

.delete-icon {
  margin-bottom: 18px;
  color: #ff7777;
  font-size: 35px;
}

.delete-modal h2 {
  font-size: 21px;
}

.delete-modal p {
  margin-top: 15px;
  color: #aaa;
  font-size: 12px;
}

.delete-modal > strong {
  display: block;
  margin-top: 12px;
  color: #eee;
  font-size: 13px;
}

.confirm-delete-button {
  color: white;
  background: #c83333;
}

/* RESZPONZÍV */

@media (max-width: 800px) {
  .product-admin-stats {
    grid-template-columns: 1fr 1fr;
  }

  .product-admin-filters {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 550px) {
  .admin-header {
    align-items: flex-start;
    flex-direction: column;
  }

  .product-admin-stats {
    grid-template-columns: 1fr;
  }

  .products-management {
    padding: 14px;
  }

  .modal-grid {
    grid-template-columns: 1fr;
  }

  .modal-field.full-width {
    grid-column: auto;
  }

  .product-modal {
    padding: 20px;
  }

  .admin-navigation a {
    padding: 12px 10px;
    font-size: 10px;
  }
}
</style>
