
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
          @click="emit('update-quantity', product.productId, quantity - 1)"
        >
          −
        </button>

        <span>{{ quantity }}</span>

        <button
          type="button"
          :disabled="quantity >= 99"
          @click="emit('update-quantity', product.productId, quantity + 1)"
        >
          +
        </button>
      </div>

      <strong class="cart-item-total">
        {{ formatPrice(product.lineTotal) }} Ft
      </strong>

      <button
        type="button"
        class="remove-button"
        @click="emit('remove', product.productId)"
      >
        Eltávolítás
      </button>
    </div>
  </article>
</template>

<script setup>
defineProps({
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
