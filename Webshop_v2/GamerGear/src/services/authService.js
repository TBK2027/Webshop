
const API_URL = "http://localhost:5080/api/auth";

// Általános API kérés
async function apiRequest(url, options = {}) {
  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...options.headers
    }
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

    if (data?.errors) {
      message = Object.entries(data.errors)
        .flatMap(([field, errors]) =>
          errors.map(error => `${field}: ${error}`)
        )
        .join("\n");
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

// REGISZTRÁCIÓ
export async function registerUser(user) {
  return await apiRequest(`${API_URL}/register`, {
    method: "POST",
    body: JSON.stringify({
      Username: user.username,
      Email: user.email,
      Password: user.password
    })
  });
}

// BEJELENTKEZÉS
export async function loginUser(credentials) {
  const data = await apiRequest(`${API_URL}/login`, {
    method: "POST",
    body: JSON.stringify({
      Username: credentials.username,
      Password: credentials.password
    })
  });

  // Backend válaszának feldolgozása
  const token = data?.token ?? data?.Token;
  const username = data?.username ?? data?.Username;
  const role = data?.role ?? data?.Role;
  const expiresAt = data?.expiresAt ?? data?.ExpiresAt;

  if (!token || !expiresAt) {
    throw new Error("A szerver nem küldött érvényes bejelentkezési adatokat.");
  }

  // JWT mentése
  localStorage.setItem("gamergear_token", token);
  localStorage.setItem(
    "gamergear_username",
    username || credentials.username
  );
  localStorage.setItem("gamergear_role", role || "GUEST");
  localStorage.setItem("gamergear_expires", expiresAt);

  return {
    token,
    username: username || credentials.username,
    role: role || "GUEST",
    expiresAt
  };
}

// KIJELENTKEZÉS
export function logoutUser() {
  localStorage.removeItem("gamergear_token");
  localStorage.removeItem("gamergear_username");
  localStorage.removeItem("gamergear_role");
  localStorage.removeItem("gamergear_expires");
}

// BEJELENTKEZETT FELHASZNÁLÓ LEKÉRÉSE
export function getSession() {
  const token = localStorage.getItem("gamergear_token");
  const expiresAt = localStorage.getItem("gamergear_expires");

  if (!token || !expiresAt) {
    logoutUser();
    return null;
  }

  if (new Date(expiresAt).getTime() <= Date.now()) {
    logoutUser();
    return null;
  }

  return {
    token,
    username: localStorage.getItem("gamergear_username"),
    role: localStorage.getItem("gamergear_role"),
    expiresAt
  };
}
