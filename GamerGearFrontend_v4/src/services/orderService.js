
const API_URL = "http://localhost:5080/api/orders";

async function apiRequest(url, options = {}) {
  const token = localStorage.getItem("gamergear_token");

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

  const text = await response.text();

  let data = null;

  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = null;
  }

  if (!response.ok) {
    const message = response.status === 401
      ? "Jelentkezz be a rendelés megtekintéséhez!"
      : response.status === 403
        ? "Ehhez a művelethez nincs jogosultságod."
        : data?.detail || data?.message || data?.title || `API hiba: ${response.status}`;

    throw new Error(message);
  }

  return data;
}

export function createOrder(items) {
  return apiRequest(API_URL, {
    method: "POST",
    body: JSON.stringify({
      items: items.map(item => ({
        productId: Number(item.productId ?? item.id),
        quantity: Number(item.quantity)
      }))
    })
  });
}

export function getMyOrders() {
  return apiRequest(`${API_URL}/my`);
}

export function getAllOrders() {
  return apiRequest(API_URL);
}

export function updateOrderStatus(id, status) {
  return apiRequest(`${API_URL}/${id}/status`, {
    method: "PUT",
    body: JSON.stringify({ status })
  });
}
