# Panzió foglalási rendszer

## A program célja

A program egy panzió szállásfoglalási rendszerének REST API-ja. Lehetővé teszi a szobatípusok, szobák, vendégek, foglalások és értékelések kezelését, a szabad szobák keresését, valamint különböző statisztikák lekérdezését.

## Felhasznált technológiák

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger

## Az alkalmazás elindítása

1. Nyissa meg a projekt mappáját terminálban.
2. Állítsa vissza a szükséges csomagokat:

   ```bash
   dotnet restore
   ```

3. Ha még nincs telepítve az Entity Framework parancssori eszköze:

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.12
   ```

4. Hozza létre vagy frissítse az adatbázist a migrációk alapján:

   ```bash
   dotnet ef database update
   ```

5. Indítsa el az alkalmazást:

   ```bash
   dotnet run
   ```

6. Nyissa meg a terminálban megjelenő címet a böngészőben, és egészítse ki `/swagger` végződéssel. Például:

   ```text
   https://localhost:7141/swagger
   ```

A Swagger felületen megtekinthetők és kipróbálhatók az API végpontjai.

## Adatbázis

Az alkalmazás SQLite adatbázist használ. Az adatbázis szerkezete Entity Framework Core Code First migrációkkal jön létre. 

A projekt kezdeti adatokat is tartalmaz, amelyek segítségével a funkciók kipróbálhatók.

Kezdeti adatok:
- 3 db szobatípust
- 8 db szobát
- 5 db vendéget
- 10 db foglalást 
- 6 db értékelést

## Végpontok

Az összes API-végpont az `/api` útvonal alatt érhető el.
 
| Művelet | Sikeres válasz |
|---|---|
| Lekérdezés | `200 OK` |
| Létrehozás | `201 Created` |
| Módosítás, törlés | `204 No Content` |
 
| Hiba | Válasz |
|---|---|
| Hibás kérés | `400 Bad Request` |
| Nem található erőforrás | `404 Not Found` |
| Ütközés | `409 Conflict` |
 
---
 
## Szobatípusok — `/api/RoomTypes`
 
| Metódus | Végpont | Leírás |
|---|---|---|
| `GET` | `/api/RoomTypes` | Szobatípusok lekérése |
| `GET` | `/api/RoomTypes/{id}` | Egy szobatípus lekérése |
| `POST` | `/api/RoomTypes` | Szobatípus létrehozása |
| `PUT` | `/api/RoomTypes/{id}` | Szobatípus módosítása |
| `DELETE` | `/api/RoomTypes/{id}` | Szobatípus törlése |
 
**Lapozási paraméterek:** `page`, `pageSize`
 
```http
GET /api/RoomTypes?page=1&pageSize=10
GET /api/RoomTypes/1
```
 
**Létrehozás (`POST`) – példa törzs:**
 
```json
{
  "name": "Családi szoba",
  "capacity": 4,
  "pricePerNight": 60000,
  "description": "Négy fő számára alkalmas szoba."
}
```
 
>  A szobatípus csak akkor törölhető, ha nem tartozik hozzá szoba.
 
---
 
## Szobák — `/api/Room`
 
| Metódus | Végpont | Leírás |
|---|---|---|
| `GET` | `/api/Room` | Szobák lekérése |
| `GET` | `/api/Room/available` | Szabad szobák lekérése |
| `GET` | `/api/Room/{id}` | Egy szoba lekérése |
| `POST` | `/api/Room` | Szoba létrehozása |
| `PUT` | `/api/Room/{id}` | Szoba módosítása |
| `DELETE` | `/api/Room/{id}` | Szoba törlése |
 
### Szobák lekérése
 
| Típus | Paraméterek |
|---|---|
| Lapozás | `page`, `pageSize` |
| Szűrés | `floor`, `roomTypeId`, `isActive` |
| Rendezés | `sortBy` = `number` \| `floor` \| `capacity` \| `price` |
| Irány | `descending` = `true` \| `false` |
 
```http
GET /api/Room?page=1&pageSize=10&sortBy=price&descending=true
GET /api/Room?floor=2&roomTypeId=1&isActive=true
```
 
### Szabad szobák lekérése
 
| Paraméter | Kötelező | Leírás |
|---|:---:|---|
| `checkIn` | ✅ | Érkezés dátuma |
| `checkOut` | ✅ | Távozás dátuma |
| `guests` | ✅ | Vendégek száma (1–10) |
| `page`, `pageSize` | ❌ | Lapozás |
| `sortBy` | ❌ | `number`, `floor`, `capacity` |
| `descending` | ❌ | Rendezési irány |
 
```http
GET /api/Room/available?checkIn=2026-12-20&checkOut=2026-12-23&guests=2
```
 
> A `checkIn` dátumnak korábbinak kell lennie, mint a `checkOut` dátumnak.
 
### Szoba létrehozása
 
```json
{
  "number": 101,
  "floor": 1,
  "roomTypeId": 1,
  "isActive": true
}
```
 
>  A szoba nem törölhető, ha foglalás tartozik hozzá.
 
---
 
##  Vendégek — `/api/Guest`
 
| Metódus | Végpont | Leírás |
|---|---|---|
| `GET` | `/api/Guest` | Vendégek lekérése |
| `GET` | `/api/Guest/{id}` | Egy vendég lekérése |
| `POST` | `/api/Guest` | Vendég létrehozása |
| `PUT` | `/api/Guest/{id}` | Vendég módosítása |
| `DELETE` | `/api/Guest/{id}` | Vendég törlése |
 
| Típus | Paraméterek |
|---|---|
| Lapozás | `page`, `pageSize` |
| Rendezés | `sortBy` = `Name` \| `RegisteredAt` |
| Irány | `descending` = `true` \| `false` |
 
```http
GET /api/Guest?page=1&pageSize=10&sortBy=Name&descending=false
```
 
**Létrehozás (`POST`) – példa törzs:**
 
```json
{
  "name": "Kiss János",
  "email": "kiss.janos@example.com",
  "phone": "36301234567"
}
```
 
>  A módosítás (`PUT`) verziószámot használ az egyidejű módosítások kezelésére.
>
>  A vendég nem törölhető, ha foglalás tartozik hozzá.
 
---
 
## Foglalások — `/api/Booking`
 
| Metódus | Végpont | Leírás |
|---|---|---|
| `GET` | `/api/Booking` | Foglalások lekérése |
| `GET` | `/api/Booking/{id}` | Egy foglalás lekérése |
| `POST` | `/api/Booking` | Foglalás létrehozása |
| `PUT` | `/api/Booking/{id}` | Foglalás módosítása |
| `PATCH` | `/api/Booking/{id}/status` | Foglalás státuszának módosítása |
| `DELETE` | `/api/Booking/{id}` | Foglalás törlése |
 
### Foglalások lekérése
 
| Típus | Paraméterek |
|---|---|
| Szűrés | `bookingStatus`, `guestId`, `dateFrom`, `dateTo` |
| Rendezés | `sortBy` = `Price` \| `CheckIn` \| `CheckOut` \| `CreatedAt` |
| Irány | `descending` = `true` \| `false` |
| Lapozás | `page`, `pageSize` |
 
```http
GET /api/Booking?page=1&pageSize=10&sortBy=Price&descending=true
GET /api/Booking?guestId=1&dateFrom=2026-12-01&dateTo=2027-01-01
```
 
### Foglalás létrehozása
 
```json
{
  "guestId": 1,
  "roomId": 1,
  "checkIn": "2026-12-20",
  "checkOut": "2026-12-23",
  "numberOfGuests": 2
}
```
 
A rendszer ellenőrzi a vendéget, a szobát, a dátumtartományt, a férőhelyet és az esetleges foglalási ütközéseket.
 
### Foglalás módosítása
 
A módosítás során a foglalás dátumai és a vendégek száma módosítható. A rendszer újraszámolja a teljes árat.
 
### Foglalás státuszának módosítása
 
```json
{
  "status": "Confirmed"
}
```
 
> A foglalás törlésekor a hozzá tartozó értékelés is törölhető.
 
---
 
## Értékelések — `/api/Review`
 
| Metódus | Végpont | Leírás |
|---|---|---|
| `GET` | `/api/Review` | Értékelések lekérése |
| `GET` | `/api/Review/{id}` | Egy értékelés lekérése |
| `POST` | `/api/Review` | Értékelés létrehozása |
| `PUT` | `/api/Review/{id}` | Értékelés módosítása |
| `DELETE` | `/api/Review/{id}` | Értékelés törlése |
 
| Típus | Paraméterek |
|---|---|
| Szűrés | `guestId`, `rating` |
| Rendezés | `sortBy` = `Rating` \| `CreatedAt` |
| Irány | `descending` = `true` \| `false` |
| Lapozás | `page`, `pageSize` |
 
```http
GET /api/Review?page=1&pageSize=10&sortBy=Rating&descending=true
GET /api/Review?guestId=1&rating=5
```
 
**Létrehozás (`POST`) – példa törzs:**
 
```json
{
  "bookingId": 1,
  "rating": 5,
  "comment": "Tiszta szoba és kedves személyzet."
}
```
 
> Egy foglaláshoz csak egy értékelés tartozhat.
 
**Módosítás (`PUT`) – példa törzs:**
 
```json
{
  "rating": 4,
  "comment": "Összességében jó szállás volt.",
  "version": 1
}
```
 
 A módosítás verziószámot használ az ütköző módosítások felismerésére.
 
---
 
## Válaszstátuszok
 
| Státuszkód | Jelentés |
|---|---|
| `200 OK` | Sikeres lekérdezés vagy művelet |
| `201 Created` | Sikeres létrehozás |
| `204 No Content` | Sikeres módosítás vagy törlés |
| `400 Bad Request` | Hibás vagy érvénytelen kérés |
| `404 Not Found` | A keresett erőforrás nem található |
| `409 Conflict` | Ütközés, például már létező e-mail-cím vagy foglalási ütközés |
| `500 Internal Server Error` | Nem kezelt szerveroldali hiba |
 
---
 
## Swagger
 
A végpontok Swagger felületen is elérhetők:
 
<https://localhost:7141/swagger>

## Fontosabb üzleti szabályok

- A szobaszám egyedi.
- Minden szobához létező szobatípusnak kell tartoznia.
- Csak aktív szoba foglalható.
- A foglalás vendégszáma nem haladhatja meg a szobatípus kapacitását.
- Ugyanarra a szobára azonos időszakban nem lehet két nem lemondott foglalás.
- A lemondott foglalás nem akadályozza a szoba elérhetőségét.
- A foglalás ára az éjszakák száma és az éjszakánkénti ár alapján számítódik.
- A foglalás állapota csak engedélyezett sorrendben változhat; kijelentkezni csak bejelentkezés után lehet.
- Foglalást lemondani csak az érkezési nap előtt lehet.
- Értékelés csak lezárult foglaláshoz adható, és egy foglaláshoz legfeljebb egy értékelés tartozhat.

## Törlési viselkedés

A kapcsolódó rekordok törlését a rendszer megakadályozza, hogy a foglalási előzmények és a hozzájuk tartozó adatok megmaradjanak. Foglalással rendelkező szobát nem törlünk, hanem inaktívvá tehetünk. Szobákkal rendelkező szobatípus sem törölhető.

## Tesztelés

A `PanzioProjekt2026/PanzioProjekt2026.http` fájl reprodukálható sikeres és hibás kéréseket tartalmaz. A teszteléshez:

1. Frissítse az adatbázist a migrációkkal, majd indítsa el az alkalmazást a fenti lépések szerint.
2. Nyissa meg a `.http` fájlt Riderben vagy más, HTTP Clientet támogató JetBrains IDE-ben.
3. Ellenőrizze, hogy a fájl elején lévő `baseUrl` megegyezik az alkalmazás címével (alapértelmezésben `http://localhost:5003`).
4. Futtassa a kéréseket sorban, vagy használja a fájl melletti „Run All Requests” műveletet. A tesztek ellenőrzik a válaszok HTTP-státuszkódját is.

A fájl létrehoz, majd a végén töröl tesztadatokat. Ha futtatás közben megszakad, a részben létrehozott tesztadatokat szükség esetén kézzel törölje. A Swagger (`/swagger`) szintén használható az egyes végpontok kézi kipróbálására.
