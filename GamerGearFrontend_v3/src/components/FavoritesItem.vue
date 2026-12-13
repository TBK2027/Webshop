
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
        @click="emit('add-to-cart', product)"
      >
        Kosárba
      </button>

      <button
        type="button"
        class="remove-favorite-button"
        @click="emit('remove', product.id)"
      >
        ♡ Eltávolítás
      </button>
    </div>
  </article>
</template>

<script setup>
defineProps({
  product: {
    type: Object,
    required: true
  }
});

const emit = defineEmits([
  "add-to-cart",
  "remove"
]);

function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}
</script>
