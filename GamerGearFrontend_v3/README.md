A teljes terméklista és a részletes termékoldal még nincs elkészítve.
A `/products` útvonal jelenleg egy ideiglenes oldal, hogy a navigáció működjön.

## Szerkezet

- `src/components/` – Navbar, Hero, termékkártyák, Footer
- `src/views/` – oldalak
- `src/data/products.js` – minta termékadatok
- `src/styles/main.css` – stílusok

## Rendelések nyomon követése

A kosár oldalon bejelentkezés után adható le rendelés. A felhasználó a
`/my-orders` oldalon követheti az állapotot, az admin pedig a navbar
Rendelések menüpontjából, a `/admin/orders` oldalon kezelheti az összes rendelést.
A felület az API `http://localhost:5080/api/orders` végpontjait használja.
Fejlesztéshez futtasd az `npm install`, majd az `npm run dev` parancsot.
