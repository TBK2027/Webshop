
const API_URL = "http://localhost:5080/api/user";

// Közös API kérés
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
    let message = `API hiba: ${response.status}`;

    if (response.status === 401) {
      message = "Lejárt vagy hiányzó bejelentkezés. Jelentkezz be újra!";
    } else if (response.status === 403) {
      message = "Nincs admin jogosultságod!";
    } else {
      message =
        data?.detail ||
        data?.message ||
        data?.title ||
        message;
    }

    throw new Error(message);
  }

  return data;
}

// Felhasználók lekérése
export async function getUsers() {
  const data = await apiRequest(API_URL);

  return data.map(user => ({
    id: user.id ?? user.Id,
    username: user.username ?? user.Username,
    email: user.email ?? user.Email,
    role: user.role ?? user.Role,
    createdAt: user.createdAt ?? user.CreatedAt
  }));
}

// Egy felhasználó lekérése
export async function getUserById(id) {
  const user = await apiRequest(`${API_URL}/${id}`);

  if (!user) return null;

  return {
    id: user.id ?? user.Id,
    username: user.username ?? user.Username,
    email: user.email ?? user.Email,
    role: user.role ?? user.Role,
    createdAt: user.createdAt ?? user.CreatedAt
  };
}

// Szerepkör módosítása
export async function updateUserRole(id, role) {
  return await apiRequest(`${API_URL}/${id}/role`, {
    method: "PUT",
    body: JSON.stringify({
      role: role
    })
  });
}

// Felhasználó törlése
export async function deleteUser(id) {
  return await apiRequest(`${API_URL}/${id}`, {
    method: "DELETE"
  });
}
