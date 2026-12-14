
import { ref } from "vue";

const API_URL = "http://localhost:5080/api/cart";

export const cartItems = ref([]);

async function apiRequest(url, options = {}) {
  const token = localStorage.getItem("gamergear_token");

  if (!token) {
    throw new Error("A kosár használatához jelentkezz be!");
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

export async function loadCart() {
  const data = await apiRequest(API_URL);

  cartItems.value = Array.isArray(data) ? data : [];

  return cartItems.value;
}

export async function addToCart(product) {
  const productId = Number(product?.productId ?? product?.id);

  if (!Number.isInteger(productId) || productId <= 0) {
    throw new Error("Érvénytelen termékazonosító!");
  }

  await apiRequest(API_URL, {
    method: "POST",
    body: JSON.stringify({
      productId,
      quantity: 1
    })
  });

  return await loadCart();
}

export async function removeFromCart(productId) {
  await apiRequest(`${API_URL}/${Number(productId)}`, {
    method: "DELETE"
  });

  return await loadCart();
}

export async function updateCartQuantity(productId, quantity) {
  const validQuantity = Number(quantity);

  if (!Number.isInteger(validQuantity) || validQuantity < 1 || validQuantity > 99) {
    throw new Error("A mennyiség 1 és 99 között lehet!");
  }

  await apiRequest(`${API_URL}/${Number(productId)}`, {
    method: "PUT",
    body: JSON.stringify({
      quantity: validQuantity
    })
  });

  return await loadCart();
}

export async function clearCart() {
  await apiRequest(`${API_URL}/clear`, {
    method: "DELETE"
  });

  cartItems.value = [];
}
