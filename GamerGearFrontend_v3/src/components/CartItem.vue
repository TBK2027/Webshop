
<template>
  <article class="cart-item">
    <img
      :src="product.image"
      :alt="product.name"
      class="cart-item-image"
    />

    <div class="cart-item-info">
      <small>{{ product.category }}</small>
      <h3>{{ product.name }}</h3>
      <p>{{ formatPrice(product.price) }} Ft / db</p>
    </div>

    <div class="cart-item-actions">
      <div class="quantity-control">
        <button
          type="button"
          :disabled="quantity <= 1"
          @click="emit('update-quantity', product.id, quantity - 1)"
        >
          −
        </button>

        <span>{{ quantity }}</span>

        <button
          type="button"
          @click="emit('update-quantity', product.id, quantity + 1)"
        >
          +
        </button>
      </div>

      <strong class="cart-item-total">
        {{ formatPrice(product.price * quantity) }} Ft
      </strong>

      <button
        type="button"
        class="remove-button"
        @click="emit('remove', product.id)"
      >
        Eltávolítás
      </button>
    </div>
  </article>
</template>

<script setup>
const props = defineProps({
  product: {
    type: Object,
    required: true
  },
  quantity: {
    type: Number,
    default: 1
  }
});

const emit = defineEmits([
  "remove",
  "update-quantity"
]);

function formatPrice(price) {
  return new Intl.NumberFormat("hu-HU").format(price);
}
</script>
