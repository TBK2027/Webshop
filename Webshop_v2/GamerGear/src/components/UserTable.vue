
<template>
  <div class="table-container">
    <table class="users-table">
      <thead>
        <tr>
          <th>FELHASZNÁLÓ</th>
          <th>REGISZTRÁCIÓ</th>
          <th>SZEREPKÖR</th>
          <th>MŰVELETEK</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="user in users" :key="user.id">
          <td>
            <div class="user-identity">
              <div class="user-avatar">
                {{ (user.username || "?").charAt(0).toUpperCase() }}
              </div>

              <div>
                <strong>{{ user.username }}</strong>
                <small>{{ user.email }}</small>

                <span
                  v-if="user.username === currentUsername"
                  class="own-account"
                >
                  Saját fiók
                </span>
              </div>
            </div>
          </td>

          <td>{{ formatDate(user.createdAt) }}</td>

          <td>
            <span
              class="role-badge"
              :class="String(user.role).toLowerCase()"
            >
              {{ user.role === "ADMIN" ? "Admin" : "Felhasználó" }}
            </span>
          </td>

          <td>
            <div class="user-actions">
              <button
                type="button"
                class="edit-button"
                :disabled="user.username === currentUsername"
                title="Szerepkör módosítása"
                @click="emit('edit', user)"
              >
                <i class="bi bi-pencil"></i>
              </button>

              <button
                type="button"
                class="delete-button"
                :disabled="user.username === currentUsername"
                title="Felhasználó törlése"
                @click="emit('delete', user)"
              >
                <i class="bi bi-trash3"></i>
              </button>
            </div>
          </td>
        </tr>

        <tr v-if="users.length === 0">
          <td colspan="4" class="no-users">
            Nem található felhasználó.
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup>
defineProps({
  users: {
    type: Array,
    default: () => []
  },
  currentUsername: {
    type: String,
    default: ""
  }
});

const emit = defineEmits(["edit", "delete"]);

function formatDate(date) {
  if (!date) return "-";

  const parsed = new Date(date);

  if (Number.isNaN(parsed.getTime())) return "-";

  return new Intl.DateTimeFormat("hu-HU").format(parsed);
}
</script>
