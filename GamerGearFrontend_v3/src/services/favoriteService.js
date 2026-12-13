
import { ref, watch } from "vue";

function loadFavorites() {
  try {
    return JSON.parse(localStorage.getItem("gamergear_favorites")) || [];
  } catch {
    return [];
  }
}

export const favorites = ref(loadFavorites());

watch(
  favorites,
  (items) => {
    localStorage.setItem("gamergear_favorites", JSON.stringify(items));
  },
  { deep: true }
);


export function toggleFavorite(product) {
  if (!product || product.id == null) return;

  const index = favorites.value.findIndex(
    (item) => String(item.id) === String(product.id)
  );

  if (index !== -1) {
    favorites.value.splice(index, 1);
  } else {
    favorites.value.push({ ...product });
  }
}


export function isFavorite(productId) {
  return favorites.value.some(
    (item) => String(item.id) === String(productId)
  );
}


export function removeFavorite(productId) {
  favorites.value = favorites.value.filter(
    (item) => String(item.id) !== String(productId)
  );
}
