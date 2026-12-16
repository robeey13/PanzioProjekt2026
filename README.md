# Panzió foglalási rendszer

## A program célja

A program egy panzió szállásfoglalási rendszerének REST API-ja. Lehetővé teszi a szobatípusok és szobák kezelését, a szabad szobák keresését, valamint különböző statisztikák lekérdezését. A vendégek, foglalások és értékelések kezelését a projekt másik része valósítja meg.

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

### Statisztikák

- `GET /api/Statistics/room-types/occupancy` – foglalások száma és foglaltsági százalék szobatípusonként, megadott időszakra
- `GET /api/Statistics/revenue` – lezárt foglalások bevétele és függő foglalások összege, megadott időszakra
- `GET /api/Statistics/room-ratings` – szobánkénti átlagos értékelés
- `GET /api/Statistics/top-guests` – a legtöbb foglalással rendelkező vendégek listája

A statisztikai végpontok a szükséges adatokat az adatbázisból kérdezik le és összesítik.

### Vendégek, foglalások és értékelések

A vendégek, foglalások és értékelések végpontjait a projekt Swagger-felületén lehet megtekinteni. A pontos útvonalakat a végleges controllernevek és útvonalbeállítások alapján kell felsorolni.

## Fontosabb üzleti szabályok

- A szobaszám egyedi.
- Minden szobához létező szobatípusnak kell tartoznia.
- Csak aktív szoba foglalható.
- A foglalás vendégszáma nem haladhatja meg a szobatípus kapacitását.
- Ugyanarra a szobára azonos időszakban nem lehet két nem lemondott foglalás.
- A lemondott foglalás nem akadályozza a szoba elérhetőségét.
- A foglalás ára az éjszakák száma és az éjszakánkénti ár alapján számítódik.
- Értékelés csak lezárult foglaláshoz adható, és egy foglaláshoz legfeljebb egy értékelés tartozhat.

## Törlési viselkedés

A kapcsolódó rekordok törlését a rendszer megakadályozza, hogy a foglalási előzmények és a hozzájuk tartozó adatok megmaradjanak. Foglalással rendelkező szobát nem törlünk, hanem inaktívvá tehetünk. Szobákkal rendelkező szobatípus sem törölhető.

## Tesztelés

Az API végpontjai a Swagger felületén tesztelhetők. A Swaggerben a sikeres és hibás kérések is kipróbálhatók. A végpontok által fogadott paraméterek és adatformátumok az egyes műveleteknél láthatók.
