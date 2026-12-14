# GamerGear backend (.NET 10 Web API)

Négyrétegű (Domain, Application, Infrastructure, API) backend a GamerGear webshophoz.
Technológiák: EF Core + MySQL/MariaDB (Microting 10.0.14), JWT, Swagger.

## 1. Adatbázis
```sql
CREATE DATABASE IF NOT EXISTS gamergear CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

## 2. Titkok (PowerShell, a solution mappájában)
```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=gamergear;User=root;Password=SAJAT_DB_JELSZO;" --project GamerGear.API
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create(); $rng.GetBytes($bytes); $rng.Dispose()
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes)) --project GamerGear.API
dotnet user-secrets set "InitialAdmin:Password" "SAJAT_EROS_ADMIN_JELSZO" --project GamerGear.API
```
Az admin jelszó legalább 12 karakter. Az első ADMIN (`admin`) induláskor jön létre, ha még nincs.

## 3. Migráció
```powershell
dotnet tool install --global dotnet-ef --version 10.0.14
dotnet ef migrations add InitialCreate --project GamerGear.Infrastructure --startup-project GamerGear.API
dotnet ef database update --project GamerGear.Infrastructure --startup-project GamerGear.API
```

## 4. Indítás
```powershell
dotnet run --project GamerGear.API --launch-profile http
```
Swagger: http://localhost:5080/swagger
Az első induláskor a 9 mintatermék automatikusan betöltődik (`Seed/products.json`).

Frontend (külön terminál, a GamerGear mappában): `npm install` majd `npm run dev` → http://localhost:5173
(a `npm run server` / json-server már nem kell).

## Végpontok
| Végpont | Jogosultság |
|---|---|
| GET /api/products | nyilvános |
| GET /api/products/{id} | nyilvános |
| POST/PUT/DELETE /api/products | ADMIN |
| POST /api/auth/register, /api/auth/login | nyilvános |
| GET /api/user, /api/user/{id}, PUT /api/user/{id}/role, DELETE /api/user/{id} | ADMIN |

Szűrés (a frontend szűrőihez): `GET /api/products?search=&category=&brand=&minPrice=&maxPrice=&sort=price-asc|price-desc|name-asc`

Regisztráció után mindenki GUEST. Admin jogosultsághoz Swaggerben jelentkezz be az admin fiókkal, a tokent az Authorize ablakba másold (Bearer nélkül).


## Rendelések kezelése

A rendelésekhez az `Orders` és `OrderItems` táblákat az új
`20261213140000_AddOrders` EF Core migráció hozza létre. Az API indulásakor
a meglévő `Database.MigrateAsync()` automatikusan alkalmazza az új migrációt.

- `POST /api/orders`: rendelés leadása bejelentkezett felhasználóként.
- `GET /api/orders/my`: saját rendelések lekérése.
- `GET /api/orders`: összes rendelés lekérése admin jogosultsággal.
- `PUT /api/orders/{id}/status`: rendelési állapot módosítása admin jogosultsággal.

A rendelés tételeinek neve és ára a leadás pillanatában kerül elmentésre.
A végösszeget a backend számolja a termékadatbázis alapján, nem a frontendtől
érkező ár alapján. Az állapotok sorrendje: `Processing` → `Shipped` → `Delivered`.
