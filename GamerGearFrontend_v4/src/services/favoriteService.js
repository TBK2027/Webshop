
import { ref } from "vue";

const API_URL = "http://localhost:5080/api/favorites";

export const favorites = ref([]);

let favoritesLoaded = false;
let loadingPromise = null;

async function apiRequest(url, options = {}) {
  const token = localStorage.getItem("gamergear_token");

  if (!token) {
    throw new Error("A kedvencek használatához jelentkezz be!");
  }

  const headers = {
    ...options.headers,
    Authorization: `Bearer ${token}`
  };

  if (options.body) {
    headers["Content-Type"] = "application/json";
  }

  const response = await fetch(url, {
    ...options,
    headers
  });

  if (!response.ok) {
    let message = `API hiba: ${response.status}`;

    try {
      const data = await response.json();
      message = data.detail || data.message || data.title || message;
    } catch {
      // Nem JSON válasz
    }

    throw new Error(message);
  }

  if (response.status === 204) {
    return null;
  }

  return await response.json();
}

export async function loadFavorites() {
  if (!localStorage.getItem("gamergear_token")) {
    favorites.value = [];
    favoritesLoaded = false;
    return [];
  }

  if (favoritesLoaded) {
    return favorites.value;
  }

  if (loadingPromise) {
    return loadingPromise;
  }

  loadingPromise = apiRequest(API_URL)
    .then((data) => {
      favorites.value = Array.isArray(data) ? data : [];
      favoritesLoaded = true;
      return favorites.value;
    })
    .finally(() => {
      loadingPromise = null;
    });

  return loadingPromise;
}

export async function toggleFavorite(product) {
  if (!product || product.id == null) return;

  await loadFavorites();

  const productId = Number(product.id);
  const existing = favorites.value.some(
    (item) => Number(item.productId ?? item.id) === productId
  );

  if (existing) {
    await apiRequest(`${API_URL}/${productId}`, {
      method: "DELETE"
    });
  } else {
    await apiRequest(`${API_URL}/${productId}`, {
      method: "POST"
    });
  }

  favoritesLoaded = false;
  await loadFavorites();
}

export function isFavorite(productId) {
  return favorites.value.some(
    (item) => String(item.productId ?? item.id) === String(productId)
  );
}

export async function removeFavorite(productId) {
  await apiRequest(`${API_URL}/${productId}`, {
    method: "DELETE"
  });

  favorites.value = favorites.value.filter(
    (item) => String(item.productId ?? item.id) !== String(productId)
  );
}
