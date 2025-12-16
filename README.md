
# SSAB LIA – API (ASP.NET Core Web API)

Detta projekt är ett ASP.NET Core Web API för lagerhantering.
Klienten (Razor Pages-appen) anropar detta API för att lista och uppdatera `lager`, `slots`, `produkttyper` och `produkter`.
API:t loggar även händelser (EventHistory) och audit (AuditLog).






# Kort sammanfattning

>  ASP.NET Core Web API (.NET)
>  Entity Framework Core (SQL Server)
>  Datamodeller: `Warehouse`, `WarehouseSlot`, `ProductType`, `Product`, `EventHistory`, `AuditLog`
>  “Managers” (tunn service-/repo-lager) + DTO:er för säkra API-svar
>  Swagger/OpenAPI aktiverat i Development
>  Mjuka raderingar via IsDeleted på flera entiteter






# Arkitektur och flöde

API:t exponerar Controllers som delegerar till Managers (enkla tjänster med EF Core):


`1: Program.cs`
* Läser connection string ConnectionStrings:MyConnection.

* Registrerar DbContext (Models.MyDbContext).

* Registrerar Managers: ProductTypeManager, WarehouseManager, WarehouseSlotManager, ProductManager, EventHistoryManager.

* Aktiverar Controllers + Swagger (i Development).


`2: Controllers (HTTP-lager)`
* WarehouseController, WarehouseSlotController, ProductController, ProductTypeController (+ EventHistoryController för ev. framtida endpoints).

* Mapper/förenklar data till/från DTO.


`3: Managers (data/affärslogik)`

* Pratar med MyDbContext och sköter CRUD, projektioner till DTO samt historikloggning.


`4: MyDbContext + Models` 
* EF Core modeller, relationer och DbSet<>.


`5: Swagger`
* Ger interaktiv dokumentation/test i browsern.







# Katalogstruktur 

`Controllers/`
  EventHistoryController.cs
  ProductController.cs
  ProductTypeController.cs
  WarehouseController.cs
  WarehouseSlotController.cs


`Data/`
  AuditLogManager.cs
  EventHistoryManager.cs
  ProductManager.cs
  ProductTypeManager.cs
  WarehouseManager.cs
  WarehouseSlotManager.cs


`Dto/`
  CreateProductDTO.cs
  CreateProductTypeDTO.cs
  ProductDTO.cs
  ProductTypeDTO.cs
  ToRemoveDto.cs
  WarehouseDto.cs
  WarehouseSlotDto.cs


`Models/`
  AuditLog.cs
  EventHistory.cs (+ enum EntityType, ActionType)
  MyDbContext.cs
  Product.cs
  ProductType.cs
  Warehouse.cs
  WarehouseSlot.cs


`Migrations/`
  EF-migrationer


`Program.cs`
`appsettings.json`
`launchSettings.json`
`SSAB LIA API.http (lokala testanrop)`






# Konfiguration

appsettings.json:

`{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "MyConnection": "Server=.\\SQLEXPRESS; Database=SSABLIAStorage ; Trusted_Connection=True; Encrypt=false"
  }
}
`




# Databaskontexter

Models.MyDbContext exponerar:

* DbSet<ProductType> ProductTypes

* DbSet<Warehouse> Warehouses

* DbSet<WarehouseSlot> WarehouseSlots

* DbSet<Product> Products

* DbSet<EventHistory> EventHistorys

* DbSet<AuditLog> AuditLogs


Relationer (utdrag):

- Warehouse 1..* WarehouseSlots

- WarehouseSlot 1..* Product

- Product *..1 ProductType


Flera entiteter har soft delete via IsDeleted





# Tjänstelager (Managers)

`ProductTypeManager`

- GetProductTypesAsync() → IEnumerable<ProductTypeDTO> (inkl. produkter)

- GetProductTypeByIdAsync(id) → ProductTypeDTO

- CreateProductTypeAsync(dto) → ProductTypeDTO

- DeleteProductType(id) → bool (sätter IsDeleted = true)



`ProductManager`

- GetProductsAsync() → IEnumerable<ProductDTO>

- GetProductByIdAsync(id) → ProductDTO?

- CreateProductAsync(CreateProductDTO dto) → skapar N produkter baserat på Quantity → List<ProductDTO>

- DeleteProduct(id) → bool (soft delete)

- ChangeProductTypeAsync(productId, newProductTypeId) → bool



`WarehouseManager`

- GetWarehouses() → lista entiteter (råa Warehouse)

- GetWarehouseAsync(id) → Warehouse?

- GetWarehouseStackAsync() → List<WarehouseDto> (inkl. slots + ProductCount)

- AddWarehouse(Warehouse, userId) → lägger även EventHistory (Create)

- UpdateWarehouseAsync(Warehouse, userId) → uppdaterar namn/kapacitet/slots + EventHistory (Rename/Resize/Create)

- RemoveWarehouse(ToRemoveDto) → tar bort lagret + dess slots, skriver historik (Delete)



`WarehouseSlotManager`

- GetWarehouseSlots() → entiteter

- GetWarehouseSlotAsync(id) → entitet

- GetWarehouseSlotsAsync() → List<WarehouseSlotDto> (inkl. ProductCount)

- AddWarehouseSlot(WarehouseSlot)

- RemoveSlotsAsync(ToRemoveDto) → tar bort slots, skriver historik (Delete)




`EventHistoryManager / AuditLogManager`

- Enkla “append-only” loggar: CreateHistoryNew, CreateHistoryEdit, LogAction(...).






# Controllers & endpoints

Bas-route: api/{Controller}


`ProductController`
GET    /api/product                  // lista produkter (DTO)
GET    /api/product/{id}             // produkt detaljer (DTO)
POST   /api/product                  // skapa 1..N produkter
DELETE /api/product/{id}             // soft delete produkt
PUT    /api/product/{id}/change-type // byt ProductType



`Create payload (POST /api/product)`
{
  "name": "Coil A-123",
  "dateArrived": "2025-09-20T10:00:00Z",
  "productTypeId": "GUID-HÄR",
  "warehouseSlotId": "GUID-ELLER-NULL",
  "quantity": 5
}



`ProductTypeController`
GET    /api/producttype              // lista produkt-typer (DTO med produkter)
GET    /api/producttype/{id}         // produkt-typ detaljer
POST   /api/producttype              // skapa produkt-typ
DELETE /api/producttype/{id}         // soft delete produkt-typ



`Create payload:`
{
  "name": "Hot Rolled",
  "description": "Hot rolled coil"
}



`WarehouseController`
GET    /api/warehouse                // lista alla lager (entiteter)
GET    /api/warehouse/stack          // lager + slots + productCount (DTO)
GET    /api/warehouse/{id}           // lagret (entitet)
POST   /api/warehouse                // skapa lager (+ slots)
POST   /api/warehouse/update         // uppdatera lager (namn/kap/slots)
POST   /api/warehouse/removewarehouse// ta bort lager



`Create payload (POST /api/warehouse) — WarehouseDto`
{
  "name": "Warehouse A",
  "slotKap": 100,
  "userId": "user-123",
  "warehouseSlots": [
    { "slotName": "A-01", "slotSize": 10, "productCount": 0 },
    { "slotName": "A-02", "slotSize": 8,  "productCount": 0 }
  ]
}



`Update payload (POST /api/warehouse/update) — WarehouseDto`
{
  "id": "GUID-FÖR-LAGRET",
  "name": "Warehouse A (renamed)",
  "slotKap": 120,
  "userId": "user-123",
  "warehouseSlots": [
    { "id":"GUID-SLOT-1", "slotName":"A-01", "slotSize":12, "productCount":0 },
    { "id":"GUID-SLOT-2", "slotName":"A-02", "slotSize":8,  "productCount":0 },
    { "id":"00000000-0000-0000-0000-000000000000", "slotName":"A-03", "slotSize":6, "productCount":0 }
  ]
}

- Notera: I WarehouseManager.UpdateWarehouseAsync behandlas existerande slots (match på Id) samt nyskapade 
(saknar/nya id → får ett nytt Guid). Händelser loggas via EventHistoryManager.




`Remove payload (POST /api/warehouse/removewarehouse) — ToRemoveDto`
{
  "entityId": ["GUID-FÖR-LAGRET"],
  "userId": "user-123"
}



`WarehouseSlotController`
GET    /api/warehouseslot            // lista slots (entiteter)
GET    /api/warehouseslot/dto        // lista slots (DTO)
GET    /api/warehouseslot/{id}       // slot (entitet)
POST   /api/warehouseslot            // skapa slot (entitet)
POST   /api/warehouseslot/removeslots// ta bort flera slots



`Create payload (POST /api/warehouseslot) — entiteten direkt:`
{
  "id": "00000000-0000-0000-0000-000000000000",
  "slotName": "B-01",
  "slotSize": 10,
  "warehouseId": "GUID-FÖR-LAGER",
  "isDeleted": false
}



`Remove payload (POST /api/warehouseslot/removeslots) — ToRemoveDto`
{ "entityId": ["GUID-SLOT-1","GUID-SLOT-2"], "userId":"user-123" }






# Swagger (OpenAPI)

I Development är Swagger aktiverat:

- Starta projektet -> hamna på `/swagger` (se `launchSettings.json`).

- Testa endpoints direkt i webbläsaren.





# Kör lokalt

1. Applicera migrationer (om ni använder EF Core migrations)
dotnet ef database update

2. Kör
dotnet run

-> lyssnar enligt launchSettings (ex: https://localhost:7295)





# Statuskoder (generellt)

- 200 OK: Lyckade GET/PUT/POST som returnerar data

- 201 Created: (används ej explicit i dagens controllers; ni använder 200 OK)

- 204 No Content: Vid lyckad DELETE

- 404 Not Found: När resursen saknas

- 400 Bad Request: Ogiltig payload (lägg gärna på ModelState-kontroller framöver)






*Senast uppdaterad: 2025-10-01*

