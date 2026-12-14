
const API_URL = "http://localhost:5080/api/products";

async function apiRequest(url, options = {}) {
  const token = localStorage.getItem("gamergear_token");

  const headers = {
    ...options.headers
  };

  if (options.body) {
    headers["Content-Type"] = "application/json";
  }

  if (token) {
    headers.Authorization = `Bearer ${token}`;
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

// Termékek lekérése
export async function getProducts(filters = {}) {
  const params = new URLSearchParams();

  Object.entries(filters).forEach(([key, value]) => {
    if (value !== "" && value !== null && value !== undefined) {
      params.append(key, value);
    }
  });

  const query = params.toString();
  const url = query ? `${API_URL}?${query}` : API_URL;

  return await apiRequest(url);
}

// Egy termék lekérése
export async function getProductById(id) {
  return await apiRequest(`${API_URL}/${id}`);
}

// Új termék hozzáadása
export async function createProduct(product) {
  return await apiRequest(API_URL, {
    method: "POST",
    body: JSON.stringify(product)
  });
}

// Termék módosítása
export async function updateProduct(id, product) {
  return await apiRequest(`${API_URL}/${id}`, {
    method: "PUT",
    body: JSON.stringify(product)
  });
}

// Termék törlése
export async function deleteProduct(id) {
  return await apiRequest(`${API_URL}/${id}`, {
    method: "DELETE"
  });
}
