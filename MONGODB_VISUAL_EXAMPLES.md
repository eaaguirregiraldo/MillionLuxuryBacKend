# 📊 Ejemplos Visuales de Documentos MongoDB

## 🎯 Representación Visual Completa

### ANTES: Estructura Jerárquica (JSON)

```
MillionLuxury (Base de Datos)
│
├── Owners (Colección 1)
│   │
│   ├── Documento 1
│   │   {
│   │     "_id": ObjectId("507f191e810c19729de860ea"),
│   │     "Name": "Maria Garcia",
│   │     "Address": "456 Oak Street, Los Angeles, CA 90001",
│   │     "Photo": "https://picsum.photos/1024/768?random=42",
│   │     "Birthday": ISODate("1980-03-22"),
│   │     "CreatedAt": ISODate("2024-10-20T08:15:00Z"),
│   │     "UpdatedAt": ISODate("2024-10-25T14:30:00Z")
│   │   }
│   │
│   ├── Documento 2
│   │   {
│   │     "_id": ObjectId("507f191e810c19729de860eb"),
│   │     "Name": "Carlos Rodriguez",
│   │     "Address": "789 Maple Avenue, Miami, FL 33101",
│   │     "Photo": "https://picsum.photos/1024/768?random=43",
│   │     "Birthday": ISODate("1975-07-15"),
│   │     "CreatedAt": ISODate("2024-10-19T09:45:00Z"),
│   │     "UpdatedAt": ISODate("2024-10-25T11:20:00Z")
│   │   }
│   │
│   └── ... (15 documentos total)
│
└── Properties (Colección 2)
    │
    ├── Documento 1: Property A
    │   {
    │     "_id": ObjectId("507f191e810c19729de860ec"),
    │     "Name": "Sunset View Mansion",
    │     "Address": "1000 Beverly Hills Drive, Beverly Hills, CA 90210",
    │     "Price": 3500000.00,
    │     "CodeInternal": "BH-SVN-2024",
    │     "Year": 2015,
    │     "OwnerId": ObjectId("507f191e810c19729de860ea"),  [← Ref a Maria]
    │     
    │     "Images": [
    │       {
    │         "_id": ObjectId("507f191e810c19729de860ed"),
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "File": "https://picsum.photos/1024/768?random=100",
    │         "Enabled": true,
    │         "CreatedAt": ISODate("2024-01-10T12:00:00Z")
    │       },
    │       {
    │         "_id": ObjectId("507f191e810c19729de860ee"),
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "File": "https://picsum.photos/1024/768?random=101",
    │         "Enabled": false,
    │         "CreatedAt": ISODate("2024-01-10T12:05:00Z")
    │       },
    │       {
    │         "_id": ObjectId("507f191e810c19729de860ef"),
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "File": "https://picsum.photos/1024/768?random=102",
    │         "Enabled": false,
    │         "CreatedAt": ISODate("2024-01-10T12:10:00Z")
    │       }
    │     ],
    │
    │     "Traces": [
    │       {
    │         "_id": ObjectId("507f191e810c19729de860f0"),
    │         "DateSale": ISODate("2023-06-15T00:00:00Z"),
    │         "Name": "Luxury Real Estate Group",
    │         "Value": 3400000.00,
    │         "Tax": 340000.00,
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "CreatedAt": ISODate("2024-10-25T10:00:00Z")
    │       },
    │       {
    │         "_id": ObjectId("507f191e810c19729de860f1"),
    │         "DateSale": ISODate("2022-12-01T00:00:00Z"),
    │         "Name": "Premier Properties Inc",
    │         "Value": 3200000.00,
    │         "Tax": 320000.00,
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "CreatedAt": ISODate("2024-10-25T10:00:00Z")
    │       },
    │       {
    │         "_id": ObjectId("507f191e810c19729de860f2"),
    │         "DateSale": ISODate("2021-08-20T00:00:00Z"),
    │         "Name": "Elite Realty",
    │         "Value": 3000000.00,
    │         "Tax": 300000.00,
    │         "PropertyId": ObjectId("507f191e810c19729de860ec"),
    │         "CreatedAt": ISODate("2024-10-25T10:00:00Z")
    │       },
    │       ... (5 transacciones totales)
    │     ],
    │
    │     "CreatedAt": ISODate("2024-01-01T08:00:00Z"),
    │     "UpdatedAt": ISODate("2024-10-25T15:45:00Z")
    │   }
    │
    └── ... (50 documentos totales)
```

---

## 🔄 Comparación: MongoDB vs SQL Relacional

### SQL (Relacional)

```sql
-- Tabla: Owners
| ID  | Name            | Address           | Photo        | Birthday   |
|-----|-----------------|-------------------|--------------|------------|
| 1   | Maria Garcia    | 456 Oak St, LA    | photo_url_1  | 1980-03-22 |
| 2   | Carlos R.       | 789 Maple, Miami  | photo_url_2  | 1975-07-15 |

-- Tabla: Properties
| ID  | Name                | Price      | OwnerId |
|-----|---------------------|------------|---------|
| 100 | Sunset View Mansion | 3500000    | 1       |
| 101 | Ocean Front Villa   | 2500000    | 2       |

-- Tabla: PropertyImages
| ID  | PropertyId | File              | Enabled |
|-----|------------|-------------------|---------|
| 200 | 100        | image_url_1       | 1       |
| 201 | 100        | image_url_2       | 0       |
| 202 | 100        | image_url_3       | 0       |

-- Tabla: PropertyTraces
| ID  | PropertyId | DateSale   | Name           | Value  | Tax    |
|-----|------------|------------|----------------|--------|--------|
| 300 | 100        | 2023-06-15 | Luxury RE Grp  | 340K   | 34K    |
| 301 | 100        | 2022-12-01 | Premier Props  | 320K   | 32K    |

-- QUERIES NECESARIAS:
SELECT 
  p.Name, 
  o.Name as OwnerName
FROM Properties p
LEFT JOIN Owners o ON p.OwnerId = o.ID
LEFT JOIN PropertyImages pi ON p.ID = pi.PropertyId
LEFT JOIN PropertyTraces pt ON p.ID = pt.PropertyId
WHERE p.Price > 1000000
```

### MongoDB (NoSQL - Nuestro caso)

```javascript
// UNA SOLA COLECCIÓN: Properties
db.Properties.findOne({
  _id: ObjectId("507f191e810c19729de860ec")
})

// RESULTADO: Todo en un documento
{
  _id: ObjectId("507f191e810c19729de860ec"),
  Name: "Sunset View Mansion",
  Price: 3500000,
  OwnerId: ObjectId("507f191e810c19729de860ea"),
  Images: [
    { File: "...", Enabled: true },
    { File: "...", Enabled: false },
    { File: "...", Enabled: false }
  ],
  Traces: [
    { DateSale: "2023-06-15", Value: 340000, Tax: 34000 },
    { DateSale: "2022-12-01", Value: 320000, Tax: 32000 }
  ]
}

// Para obtener el propietario (si quieres):
db.Properties.aggregate([
  {
    $lookup: {
      from: "Owners",
      localField: "OwnerId",
      foreignField: "_id",
      as: "Owner"
    }
  }
])
```

**Ventaja MongoDB:** 
- ✅ Una sola consulta obtiene TODA la información
- ✅ No necesita 4 JOINs complejos
- ✅ Más rápido para lecturas

---

## 📦 Tamaño Real de los Documentos

### Documento Owner (pequeño)

```json
{
  "_id": ObjectId("507f191e810c19729de860ea"),      // 12 bytes
  "Name": "Maria Garcia",                              // 16 bytes
  "Address": "456 Oak Street, Los Angeles, CA 90001", // 45 bytes
  "Photo": "https://picsum.photos/1024/768?...",     // 50 bytes
  "Birthday": ISODate("1980-03-22"),                  // 8 bytes
  "CreatedAt": ISODate("2024-10-20T08:15:00Z"),      // 8 bytes
  "UpdatedAt": ISODate("2024-10-25T14:30:00Z")       // 8 bytes
}

TOTAL: ~150-200 bytes por documento
15 documentos × 180 bytes = 2,700 bytes = 2.7 KB
```

### Documento Property (grande, con embebidos)

```json
{
  "_id": ObjectId(...),                              // 12 bytes
  "Name": "Sunset View Mansion",                     // 25 bytes
  "Address": "1000 Beverly Hills Drive, ...",        // 45 bytes
  "Price": 3500000.00,                               // 16 bytes (Decimal)
  "CodeInternal": "BH-SVN-2024",                     // 15 bytes
  "Year": 2015,                                       // 4 bytes
  "OwnerId": ObjectId(...),                          // 12 bytes
  
  "Images": [                                         // 3 documentos embebidos
    {                                                 // ~350 bytes cada uno
      "_id": ObjectId(...),
      "PropertyId": ObjectId(...),
      "File": "https://picsum.photos/1024/768?...",
      "Enabled": true,
      "CreatedAt": ISODate(...)
    },
    { ... },
    { ... }
  ],                                                  // 1,050 bytes total
  
  "Traces": [                                         // 5 documentos embebidos
    {                                                 // ~250 bytes cada uno
      "_id": ObjectId(...),
      "DateSale": ISODate(...),
      "Name": "Luxury Real Estate Group",
      "Value": 3400000.00,
      "Tax": 340000.00,
      "PropertyId": ObjectId(...),
      "CreatedAt": ISODate(...)
    },
    { ... },
    { ... },
    { ... },
    { ... }
  ]                                                   // 1,250 bytes total
  
  "CreatedAt": ISODate(...),                          // 8 bytes
  "UpdatedAt": ISODate(...)                           // 8 bytes
}

TOTAL: ~2,400-2,600 bytes por documento (~2.4 KB)
50 documentos × 2,500 bytes = 125,000 bytes = ~122 KB
```

---

## 🎬 Secuencia: Cómo se crean los datos

### Paso 1: Generación con Faker

```csharp
// El Seeder usa Bogus (Faker C#)
var ownerFaker = new Faker<Owner>()
    .RuleFor(o => o.Name, f => f.Person.FullName)      // → "Maria Garcia"
    .RuleFor(o => o.Address, f => f.Address.FullAddress()) // → "456 Oak St, LA"
    .RuleFor(o => o.Photo, f => f.Image.PicsumUrl());  // → URL de foto real

// Genera 15 dueños con datos REALES pero FALSOS
var owners = ownerFaker.Generate(15);

// Cada Owner obtiene un ID único:
// Maria Garcia → ObjectId("507f191e810c19729de860ea")
// Carlos Rodriguez → ObjectId("507f191e810c19729de860eb")
```

### Paso 2: Generación de Propiedades

```csharp
var propertyFaker = new Faker<Property>()
    .RuleFor(p => p.OwnerId, f => 
        owners[f.Random.Int(0, owners.Count - 1)].Id  // ← Asigna dueño aleatorio
    )
    .RuleFor(p => p.Images, (f, p) => 
        GenerateFakeImages(f, p.Id, 3)  // ← Genera 3 imágenes embebidas
    )
    .RuleFor(p => p.Traces, (f, p) => 
        GenerateFakeTraces(f, p.Id, 5)  // ← Genera 5 transacciones embebidas
    );

// Genera 50 propiedades
var properties = propertyFaker.Generate(50);

// Ejemplo resultado:
// Property #1: "Sunset View" → OwnerId = Maria (507f191e810c19729de860ea)
// Property #2: "Ocean Front" → OwnerId = Carlos (507f191e810c19729de860eb)
// Property #3: "Desert Villa" → OwnerId = Maria (507f191e810c19729de860ea)
```

### Paso 3: Inserción en MongoDB

```csharp
// Insertar todos los dueños
await ownersCollection.InsertManyAsync(owners);
// ✓ Inserted 15 owners

// Insertar todas las propiedades (con sus Images y Traces embebidos)
await propertiesCollection.InsertManyAsync(properties);
// ✓ Inserted 50 properties with images and traces
```

---

## 🔍 Ejemplos: Consultando desde MongoDB Compass

### Ejemplo 1: Ver estructura de un Owner

**Compass Query:**
```javascript
// Filtro (vacío = ver todos)
{}

// Proyección (ver estos campos)
{ Name: 1, Address: 1, Birthday: 1 }
```

**Resultado Visualizado:**
```
┌─────────────────────────────────────────────────────────────┐
│ OWNERS (15 documentos)                                      │
├─────────────────────────────────────────────────────────────┤
│ ✓ Maria Garcia                                              │
│   Address: 456 Oak Street, Los Angeles, CA 90001           │
│   Birthday: 1980-03-22                                      │
│                                                             │
│ ✓ Carlos Rodriguez                                          │
│   Address: 789 Maple Avenue, Miami, FL 33101               │
│   Birthday: 1975-07-15                                      │
│                                                             │
│ ✓ John Doe                                                  │
│   Address: 123 Main Street, New York, NY 10001             │
│   Birthday: 1985-06-15                                      │
│                                                             │
│ ... (12 más)                                                │
└─────────────────────────────────────────────────────────────┘
```

### Ejemplo 2: Expandir una Property con sus sub-documentos

**Compass: Haz clic en un documento Properties**

```
┌─────────────────────────────────────────────────────────────┐
│ PROPERTY EXPANDIDO                                          │
├─────────────────────────────────────────────────────────────┤
│ _id: ObjectId(...)                                          │
│ Name: "Sunset View Mansion"                                 │
│ Address: "1000 Beverly Hills Drive, CA 90210"               │
│ Price: 3500000                                              │
│ CodeInternal: "BH-SVN-2024"                                 │
│ Year: 2015                                                  │
│ OwnerId: ObjectId(...) → [Ver Owner]                        │
│ CreatedAt: 2024-01-01T08:00:00Z                             │
│ UpdatedAt: 2024-10-25T15:45:00Z                             │
│                                                             │
│ ▼ Images (Array[3])                                         │
│  ├─ [0] {                                                   │
│  │   _id: ObjectId(...)                                     │
│  │   File: "https://picsum.photos/1024/768?r=100"           │
│  │   Enabled: true   ← Principal                            │
│  │   CreatedAt: 2024-01-10T12:00:00Z                        │
│  │ }                                                         │
│  ├─ [1] {                                                   │
│  │   _id: ObjectId(...)                                     │
│  │   File: "https://picsum.photos/1024/768?r=101"           │
│  │   Enabled: false                                         │
│  │   CreatedAt: 2024-01-10T12:05:00Z                        │
│  │ }                                                         │
│  └─ [2] { ... }                                             │
│                                                             │
│ ▼ Traces (Array[5])                                         │
│  ├─ [0] {                                                   │
│  │   _id: ObjectId(...)                                     │
│  │   DateSale: 2023-06-15                                   │
│  │   Name: "Luxury Real Estate Group"                       │
│  │   Value: 3400000                                         │
│  │   Tax: 340000                                            │
│  │   CreatedAt: 2024-10-25T10:00:00Z                        │
│  │ }                                                         │
│  ├─ [1] { DateSale: 2022-12-01, Name: "Premier...", ... }  │
│  ├─ [2] { ... }                                             │
│  ├─ [3] { ... }                                             │
│  └─ [4] { ... }                                             │
└─────────────────────────────────────────────────────────────┘
```

### Ejemplo 3: Filtrar propiedades caras

**Compass Query:**
```javascript
// Encuentra propiedades con precio mayor a 1,000,000
{ Price: { $gt: 1000000 } }
```

**Resultado:**
```
┌─────────────────────────────────────────────────────────────┐
│ PROPERTIES FILTRADAS (18 documentos coinciden)              │
├─────────────────────────────────────────────────────────────┤
│ ✓ Sunset View Mansion           $3,500,000                 │
│ ✓ Ocean Front Villa             $2,800,000                 │
│ ✓ Mountain Peak Lodge           $2,500,000                 │
│ ✓ Downtown Penthouse            $2,400,000                 │
│ ... (14 más entre $1M y $5M)                                │
└─────────────────────────────────────────────────────────────┘
```

### Ejemplo 4: Aggregation - Estadísticas

**Compass Query (Aggregation):**
```javascript
[
  {
    $group: {
      _id: null,
      totalProperties: { $sum: 1 },
      averagePrice: { $avg: "$Price" },
      maxPrice: { $max: "$Price" },
      minPrice: { $min: "$Price" },
      totalImages: { $sum: { $size: "$Images" } },
      totalTraces: { $sum: { $size: "$Traces" } }
    }
  }
]
```

**Resultado:**
```json
{
  "_id": null,
  "totalProperties": 50,
  "averagePrice": 1850000,
  "maxPrice": 5000000,
  "minPrice": 50000,
  "totalImages": 150,
  "totalTraces": 250
}
```

---

## 📱 Cómo ve la API estos datos

Cuando llamas a la API desde Swagger:

```javascript
// GET http://localhost:5000/api/properties?minPrice=1000000

// RESPUESTA JSON:
{
  "items": [
    {
      "id": "507f191e810c19729de860ec",
      "name": "Sunset View Mansion",
      "address": "1000 Beverly Hills Drive, CA 90210",
      "price": 3500000,
      "codeInternal": "BH-SVN-2024",
      "year": 2015,
      "ownerId": "507f191e810c19729de860ea",
      "image": {
        "id": "507f191e810c19729de860ed",
        "file": "https://picsum.photos/1024/768?random=100",
        "enabled": true
      },
      "createdAt": "2024-01-01T08:00:00Z",
      "updatedAt": "2024-10-25T15:45:00Z"
    },
    { ... }
  ],
  "total": 18,
  "page": 1,
  "pageSize": 10
}
```

**Nota:** La API muestra solo LA PRIMERA imagen habilitada (Enabled=true), no las 3.

---

## 🎓 Resumen Visual Final

```
┌──────────────────────────────────────────────────────────────────┐
│                    MILLION LUXURY MONGODB                        │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│  Base de Datos: "MillionLuxury"                                  │
│  ├─ Colección: "Owners"           → 15 documentos (~3 KB)       │
│  │   └─ {_id, Name, Address, Photo, Birthday, ...}             │
│  │                                                              │
│  └─ Colección: "Properties"        → 50 documentos (~125 KB)    │
│      └─ {_id, Name, Price, OwnerId, ...                        │
│         ├─ Images: Array[3] ~350 bytes c/u                    │
│         └─ Traces: Array[5] ~250 bytes c/u                    │
│                                                                  │
│  ESTADÍSTICAS:                                                   │
│  ├─ Documentos principales: 65                                  │
│  ├─ Subdocumentos: 400                                          │
│  ├─ Tamaño total: ~200 KB                                       │
│  └─ Velocidad: ⚡ Ultra rápida (NoSQL optimizada)             │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

¡Ahora ves exactamente cómo están organizados tus datos! 🎉
