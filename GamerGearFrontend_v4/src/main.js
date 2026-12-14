
import { createApp } from "vue";
import { createRouter, createWebHistory } from "vue-router";

import App from "./App.vue";

import Home from "./views/Home.vue";
import Products from "./views/Products.vue";
import CartView from "./views/CartView.vue";
import FavoritesView from "./views/FavoritesView.vue";
import ProfileView from "./views/ProfileView.vue";
import AdminUsersView from "./views/AdminUsersView.vue";
import AdminProductsView from "./views/AdminProductsView.vue";
import ProductDetailsView from "./views/ProductDetailsView.vue";
import MyOrdersView from "./views/MyOrdersView.vue";
import AdminOrdersView from "./views/AdminOrdersView.vue";


// CSS
import "./styles/main.css";
import "./styles/Navbar.css";
import "./styles/Hero.css";
import "./styles/SearchBar.css";
import "./styles/ProductSection.css";
import "./styles/ProductCard.css";
import "./styles/Newsletter.css";
import "./styles/Footer.css";
import "./styles/Responsive.css";
import "./styles/CartFavorites.css";
import "./styles/ProductDetails.css";
import "./styles/AdminUsers.css";
import "./styles/UserTable.css";
import "./styles/Orders.css";

import "bootstrap-icons/font/bootstrap-icons.css";

// ROUTER
const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: "/",
      name: "home",
      component: Home
    },
    {
      path: "/products",
      name: "products",
      component: Products
    },
    {
      path: "/products/:id",
      name: "product-details",
      component: ProductDetailsView
    },
    {
      path: "/cart",
      name: "cart",
      component: CartView
    },
    {
      path: "/favorites",
      name: "favorites",
      component: FavoritesView
    },
    {
      path: "/profile",
      name: "profile",
      component: ProfileView
    },
    {
      path: "/my-orders",
      name: "my-orders",
      component: MyOrdersView
    },
    {
      path: "/admin/orders",
      name: "admin-orders",
      component: AdminOrdersView
    },
    {
      path: "/admin/users",
      name: "admin-users",
      component: AdminUsersView
    },
    {
      path: "/admin/products",
      name: "admin-products",
      component: AdminProductsView
    }
  ]
});

createApp(App)
  .use(router)
  .mount("#app");
