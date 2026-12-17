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

### Végpontok rövid áttekintése

- `api/RoomTypes`: szobatípusok listázása, lekérdezése, létrehozása, módosítása és törlése.
- `api/Room`: szobák listázása szűréssel, rendezéssel és lapozással; szabad szobák keresése az `available` útvonalon; CRUD-műveletek.
- `api/Guest`: vendégek listázása, lekérdezése, létrehozása, módosítása és törlése.
- `api/Booking`: foglalások szűrt, rendezett és lapozott listája; CRUD-műveletek; állapotváltás a `/{id}/status` útvonalon.
- `api/Review`: értékelések szűrt, rendezett és lapozott listája; lekérdezés, létrehozás, módosítás és törlés.
- `api/Statistics`: szobatípusonkénti foglaltság, időszakos bevétel, szobánkénti átlagos értékelés és legtöbbet foglaló vendégek.

A részletes paraméterek és DTO-k a Swagger felületén (`/swagger`) tekinthetők meg.

A Booking, Guest és Review módosító kérései `Version` mezőt igényelnek. A kliens a GET-válaszban kapott aktuális verziót küldje vissza; elavult verzió esetén az API `409 Conflict` választ ad.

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
