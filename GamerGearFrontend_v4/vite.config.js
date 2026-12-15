import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";

export default defineConfig({
  plugins: [vue()],

  server: {
    proxy: {
      "/api": {
        target: "http://localhost:5080/",
        changeOrigin: true
      }
    }
  },

  build: {
    outDir: "../GamerGearBackend_v4/GamerGear.API/wwwroot",
    emptyOutDir: true
  }
});
