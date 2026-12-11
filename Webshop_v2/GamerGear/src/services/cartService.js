
import { ref, watch } from "vue";

function loadCart() {
  try {
    return JSON.parse(localStorage.getItem("gamergear_cart")) || [];
  } catch {
    return [];
  }
}

export const cartItems = ref(loadCart());


watch(
  cartItems,
  (items) => {
    localStorage.setItem("gamergear_cart", JSON.stringify(items));
  },
  { deep: true }
);


export function addToCart(product) {
  if (!product || product.id == null) return;

  const existing = cartItems.value.find(
    (item) => String(item.id) === String(product.id)
  );

  if (existing) {
    existing.quantity++;
  } else {
    cartItems.value.push({
      ...product,
      quantity: 1
    });
  }
}


export function removeFromCart(productId) {
  cartItems.value = cartItems.value.filter(
    (item) => String(item.id) !== String(productId)
  );
}


export function updateCartQuantity(productId, quantity) {
  const product = cartItems.value.find(
    (item) => String(item.id) === String(productId)
  );

  if (product) {
    product.quantity = Math.max(1, Number(quantity) || 1);
  }
}


export function clearCart() {
  cartItems.value = [];
}
