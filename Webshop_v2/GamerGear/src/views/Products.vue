
<template>
  <main class="products-page wrap">

    <div class="heading">
      <div>
        <p class="eyebrow">— GAMER GEAR KÍNÁLAT</p>
        <h1>Összes termék</h1>
      </div>

      <p class="product-count">
        {{ filteredProducts.length }} / {{ products.length }} termék
      </p>
    </div>

    <!-- SZŰRŐK -->
    <section class="filters">

      <!-- KERESÉS -->
      <div class="filter-field search-field">
        <label for="search">Keresés</label>

        <input
          id="search"
          v-model="searchQuery"
          type="search"
          placeholder="Termék vagy márka..."
        />
      </div>

      <!-- KATEGÓRIA -->
      <div class="filter-field">
        <label for="category">Kategória</label>

        <select id="category" v-model="selectedCategory">
          <option value="">Összes</option>

          <option
            v-for="category in categories"
            :key="category"
            :value="category"
          >
            {{ category }}
          </option>
        </select>
      </div>

      <!-- MÁRKA -->
      <div class="filter-field">
        <label for="brand">Márka</label>

        <select id="brand" v-model="selectedBrand">
          <option value="">Összes</option>

          <option
            v-for="brand in brands"
            :key="brand"
            :value="brand"
          >
            {{ brand }}
          </option>
        </select>
      </div>

      <!-- MINIMUM ÁR -->
      <div class="filter-field">
        <label for="minPrice">Minimum ár (Ft)</label>

        <input
          id="minPrice"
          v-model="minPrice"
          type="number"
          min="0"
          placeholder="0"
        />
      </div>

      <!-- MAXIMUM ÁR -->
      <div class="filter-field">
        <label for="maxPrice">Maximum ár (Ft)</label>

        <input
          id="maxPrice"
          v-model="maxPrice"
          type="number"
          min="0"
          placeholder="Nincs megadva"
        />
      </div>

      <!-- RENDEZÉS -->
      <div class="filter-field">
        <label for="sort">Rendezés</label>

        <select id="sort" v-model="sortBy">
          <option value="default">Alapértelmezett</option>
          <option value="price-asc">Ár: növekvő</option>
          <option value="price-desc">Ár: csökkenő</option>
          <option value="name-asc">Név: A-Z</option>
        </select>
      </div>

      <!-- SZŰRŐK TÖRLÉSE -->
      <div class="filter-actions">
        <button type="button" @click="resetFilters">
          Szűrők törlése ✕
        </button>
      </div>

    </section>

    <!-- BETÖLTÉS -->
    <p v-if="loading" class="status">
      Termékek betöltése...
    </p>

    <!-- HIBA -->
    <p v-else-if="error" class="status">
      {{ error }}
    </p>

    <!-- TERMÉKEK -->
    <template v-else>

      <p v-if="filteredProducts.length === 0" class="no-results">
        Nem található a keresésnek megfelelő termék.
      </p>

      <div v-else class="product-grid">
        <ProductCard
          v-for="product in filteredProducts"
          :key="product.id"
          :product="product"
          :show-badge="false"
        />
      </div>

    </template>

  </main>

  <Footer />
</template>

<script setup>
import { ref, computed, onMounted, watch } from "vue";
import { useRoute } from "vue-router";

import Footer from "../components/Footer.vue";
import ProductCard from "../components/ProductCard.vue";

import { getProducts } from "../services/productService.js";

// Router
const route = useRoute();

// Termékek
const products = ref([]);

const loading = ref(true);
const error = ref("");

// Szűrők értékei
const searchQuery = ref("");
const selectedCategory = ref("");
const selectedBrand = ref("");

const minPrice = ref("");
const maxPrice = ref("");

const sortBy = ref("default");

// Navbarból érkező keresés átvétele
watch(
  () => route.query.search,
  (value) => {
    searchQuery.value =
      typeof value === "string" ? value : "";
  },
  { immediate: true }
);

// Kategóriák automatikus kigyűjtése
const categories = computed(() => {
  return [
    ...new Set(
      products.value
        .map(product => product.category)
        .filter(Boolean)
    )
  ].sort((a, b) => a.localeCompare(b, "hu"));
});

// Márkák automatikus kigyűjtése
const brands = computed(() => {
  return [
    ...new Set(
      products.value
        .map(product => product.brand)
        .filter(Boolean)
    )
  ].sort((a, b) => a.localeCompare(b, "hu"));
});

// Szűrés és rendezés
const filteredProducts = computed(() => {

  let result = products.value.filter(product => {

    // Keresés név, márka és kategória alapján
    const searchText =
      searchQuery.value.trim().toLocaleLowerCase("hu");

    const productText = `
      ${product.name || ""}
      ${product.brand || ""}
      ${product.category || ""}
    `.toLocaleLowerCase("hu");

    const matchesSearch = productText.includes(searchText);

    // Kategória
    const matchesCategory =
      !selectedCategory.value ||
      product.category === selectedCategory.value;

    // Márka
    const matchesBrand =
      !selectedBrand.value ||
      product.brand === selectedBrand.value;

    // Minimum és maximum ár
    const price = Number(product.price);

    const minimum = minPrice.value === ""
      ? null
      : Number(minPrice.value);

    const maximum = maxPrice.value === ""
      ? null
      : Number(maxPrice.value);

    const matchesMin =
      minimum === null ||
      !Number.isFinite(minimum) ||
      price >= minimum;

    const matchesMax =
      maximum === null ||
      !Number.isFinite(maximum) ||
      price <= maximum;

    return (
      matchesSearch &&
      matchesCategory &&
      matchesBrand &&
      matchesMin &&
      matchesMax
    );
  });

  // Rendezés ár szerint növekvő
  if (sortBy.value === "price-asc") {
    result.sort((a, b) => a.price - b.price);
  }

  // Rendezés ár szerint csökkenő
  if (sortBy.value === "price-desc") {
    result.sort((a, b) => b.price - a.price);
  }

  // Rendezés név szerint
  if (sortBy.value === "name-asc") {
    result.sort((a, b) =>
      a.name.localeCompare(b.name, "hu")
    );
  }

  return result;
});

// Szűrők törlése
function resetFilters() {
  searchQuery.value = "";
  selectedCategory.value = "";
  selectedBrand.value = "";
  minPrice.value = "";
  maxPrice.value = "";
  sortBy.value = "default";
}

// Termékek betöltése
onMounted(async () => {
  try {
    products.value = await getProducts();

  } catch (err) {
    error.value = "Nem sikerült betölteni a termékeket.";
    console.error(err);

  } finally {
    loading.value = false;
  }
});
</script>

<style scoped>

/* SZŰRŐK */

.filters {
  display: grid;
  grid-template-columns: 2fr 1fr 1fr 1fr 1fr 1.2fr;
  gap: 16px;
  padding: 22px;
  margin-bottom: 35px;
  border: 1px solid var(--line);
  background: #080808;
}

.filter-field {
  display: flex;
  flex-direction: column;
  gap: 9px;
}

.filter-field label {
  color: #888;
  font-size: 10px;
  letter-spacing: 1px;
  text-transform: uppercase;
}

.filter-field input,
.filter-field select {
  width: 100%;
  min-width: 0;
  height: 42px;
  padding: 0 11px;
  color: #eee;
  background: #111;
  border: 1px solid #292929;
  border-radius: 3px;
  font-size: 12px;
  outline: none;
}

.filter-field input:focus,
.filter-field select:focus {
  border-color: #b7ff00;
}

.filter-field select {
  cursor: pointer;
}

.filter-field select option {
  background: #111;
  color: #eee;
}

/* SZŰRŐK TÖRLÉSE */

.filter-actions {
  grid-column: 1 / -1;
  display: flex;
  justify-content: flex-end;
}

.filter-actions button {
  padding: 10px 17px;
  color: #b7ff00;
  background: transparent;
  border: 1px solid #333;
  cursor: pointer;
  font-size: 11px;
  transition: 0.2s;
}

.filter-actions button:hover {
  border-color: #b7ff00;
  background: #151515;
}

/* NINCS TALÁLAT */

.no-results {
  padding: 70px 20px;
  text-align: center;
  color: #888;
  border: 1px solid #292929;
  background: #080808;
}

/* TABLET */

@media (max-width: 1100px) {
  .filters {
    grid-template-columns: repeat(3, 1fr);
  }
}

/* MOBIL */

@media (max-width: 600px) {
  .filters {
    grid-template-columns: repeat(2, 1fr);
    padding: 15px;
  }

  .search-field {
    grid-column: 1 / -1;
  }
}

@media (max-width: 380px) {
  .filters {
    grid-template-columns: 1fr;
  }

  .search-field {
    grid-column: auto;
  }
}

</style>
