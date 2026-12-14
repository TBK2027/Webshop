
<template>
  <article class="favorite-item">
    <img
      :src="product.image"
      :alt="product.name"
      class="favorite-item-image"
    />

    <div class="favorite-item-info">
      <small>{{ product.category }}</small>
      <h3>{{ product.name }}</h3>
      <p>{{ formatPrice(product.price) }} Ft</p>
    </div>

    <div class="favorite-item-actions">
      <button
        type="button"
        class="add-to-cart-button"
        :disabled="adding || removing"
        @click="emit('add-to-cart', product)"
      >
        {{ adding ? "Hozzáadás..." : "Kosárba" }}
      </button>

      <button
        type="button"
        class="remove-favorite-button"
        :disabled="removing || adding"
        @click="handleRemove"
      >
        {{ removing ? "Eltávolítás..." : "♡ Eltávolítás" }}
      </button>
    </div>
  </article>
</template>

<script setup>
import { ref } from "vue";

const props = defineProps({
  product: {
    type: Object,
    required: true
  }
});

const emit = defineEmits([
  "add-to-cart",
  "remove"
]);

const adding = ref(false);
const removing = ref(false);

function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}

async function handleRemove() {
  if (removing.value || adding.value) return;

  removing.value = true;

  try {
    emit("remove", props.product.id);
  } finally {
    removing.value = false;
  }
}
</script>
