# 🎨 Diagramas Interactivos - MongoDB Collections

## 📊 Diagrama 1: Flujo de Datos del Seeder

```
┌─────────────────────────────────────────────────────────────────┐
│                    SEEDER EXECUTION FLOW                        │
└─────────────────────────────────────────────────────────────────┘

1. CONEXIÓN A MONGODB
   ┌──────────────────────┐
   │ MongoClient: Active  │
   │ Database: MillionLux │
   │ Connection: ✓ OK     │
   └──────────────────────┘
            │
            ▼

2. PREPARACIÓN
   ┌──────────────────────────────────┐
   │ Drop Existing Collections         │
   │ Owners → ❌ Eliminada             │
   │ Properties → ❌ Eliminada         │
   └──────────────────────────────────┘
            │
            ▼

3. GENERACIÓN CON FAKER
   
   ┌─────────────────────┐
   │  FAKER: Owners      │
   ├─────────────────────┤
   │ • FullName          │  ──┐
   │ • Address           │    │  Genera
   │ • Photo (Picsum)    │    │  15 Owners
   │ • Birthday          │  ──┘
   │ • CreatedAt/Updated │
   └─────────────────────┘
           │
           ▼
   
   ┌─────────────────────┐
   │  FAKER: Properties  │
   ├─────────────────────┤
   │ • Name              │
   │ • Address           │  ──┐
   │ • Price ($50k-$5M)  │    │  Genera 50
   │ • CodeInternal      │    │  Properties
   │ • Year (1980-2024)  │    │  c/u con:
   │ • OwnerId (Ref)     │  ──┘  • 3 Images
   │ • Images (3 c/u)    │       • 5 Traces
   │ • Traces (5 c/u)    │
   └─────────────────────┘
           │
           ▼

4. INSERCIÓN EN MONGODB
   
   ┌─────────────────────────────────────┐
   │  INSERT Owners                      │
   │  InsertMany(15 documentos)          │
   │  ✓ 15 owners inserted               │
   └─────────────────────────────────────┘
           │
           ▼
   
   ┌─────────────────────────────────────┐
   │  INSERT Properties                  │
   │  InsertMany(50 documentos completos)│
   │  ✓ 50 properties inserted            │
   │  ✓ 150 images (embebidas)            │
   │  ✓ 250 traces (embebidas)            │
   └─────────────────────────────────────┘
           │
           ▼

5. RESUMEN FINAL
   ┌──────────────────────────────────────┐
   │ ✓ Database seeding completed!        │
   │ ✓ Total Owners: 15                   │
   │ ✓ Total Properties: 50               │
   │ ✓ Total Images: 150                  │
   │ ✓ Total Traces: 250                  │
   └──────────────────────────────────────┘
```

---

## 🔗 Diagrama 2: Relación Owners ↔ Properties

```
┌────────────────────────────────────────────────────────────────────┐
│                    COLECCIÓN OWNERS (15 docs)                      │
├────────────────────────────────────────────────────────────────────┤
│                                                                    │
│  Owner #1                    Owner #2                   Owner #3   │
│  ┌──────────────┐            ┌──────────────┐          ┌─────────┐ │
│  │ _id: A1      │            │ _id: A2      │          │ _id: A3 │ │
│  │ Name: Maria  │            │ Name: Carlos │          │Name: Jo │ │
│  │ Address:...  │            │ Address:...  │          │Addr:..  │ │
│  └──────────────┘            └──────────────┘          └─────────┘ │
│       ▲                           ▲                         ▲       │
│       │                           │                         │       │
│   Ref=A1                      Ref=A2                    Ref=A3      │
│       │                           │                         │       │
└───────┼───────────────────────────┼─────────────────────────┼────────┘
        │                           │                         │
        │                           │                         │
        │ REFERENCIAS DESDE ↓        │ REFERENCIAS DESDE ↓     │
        │                           │                         │
┌───────┴───────────────────────────┴─────────────────────────┴──────┐
│               COLECCIÓN PROPERTIES (50 documentos)                  │
├───────────────────────────────────────────────────────────────────┤
│                                                                    │
│  Property #1              Property #2          Property #3        │
│  ┌─────────────────────┐ ┌──────────────────┐ ┌──────────────┐   │
│  │ _id: P1             │ │ _id: P2          │ │ _id: P3      │   │
│  │ Name: Sunset View   │ │ Name: Ocean Front│ │ Name: Desert │   │
│  │ Price: 3,500,000    │ │ Price: 2,800,000 │ │ Price: 1.5M  │   │
│  │ OwnerId: A1 ─────┐  │ │ OwnerId: A2 ──┐ │ │ OwnerId: A1 │   │
│  │ (Referencia a     │  │ │ (Ref. a María)  │ │ (Ref. a Jo) │   │
│  │  Maria Garcia)    │  │ │                  │ │              │   │
│  │                   │  │ │                  │ │              │   │
│  │ ▼ Images [3]      │  │ │ ▼ Images [3]     │ │ ▼ Images[3] │   │
│  │ • img_1 (enabled) │  │ │ • img_1 (en)     │ │ • img_1 (en)│   │
│  │ • img_2 (dis.)    │  │ │ • img_2 (dis.)   │ │ • img_2(di) │   │
│  │ • img_3 (dis.)    │  │ │ • img_3 (dis.)   │ │ • img_3(di) │   │
│  │                   │  │ │                  │ │              │   │
│  │ ▼ Traces [5]      │  │ │ ▼ Traces [5]     │ │ ▼ Traces[5] │   │
│  │ • trace_1 (2023)  │  │ │ • trace_1 (2023) │ │ • trace_1   │   │
│  │ • trace_2 (2022)  │  │ │ • trace_2 (2021) │ │ • trace_2   │   │
│  │ • trace_3 (2021)  │  │ │ • trace_3 (2020) │ │ • trace_3   │   │
│  │ • trace_4 (2020)  │  │ │ • trace_4 (2019) │ │ • trace_4   │   │
│  │ • trace_5 (2019)  │  │ │ • trace_5 (2018) │ │ • trace_5   │   │
│  └─────────────────────┘ │ └──────────────────┘ │ └──────────────┘   │
│                           │                      │                 │
│         ... 47 más documentos Properties ...     │                 │
│                                                  │                 │
└─────────────────────────────────────────────────┴─────────────────┘
```

---

## 📦 Diagrama 3: Estructura Interna de un Documento Property

```
┌─────────────────────────────────────────────────────────────┐
│           DOCUMENTO PROPERTY COMPLETO                       │
└─────────────────────────────────────────────────────────────┘

Property {
  
  ┌─── IDENTIFICADORES ───┐
  │ _id: ObjectId(...)     │  ← ID único del documento
  │ OwnerId: ObjectId(...) │  ← Referencia al dueño
  └────────────────────────┘
  
  ┌─── INFORMACIÓN BÁSICA ────┐
  │ Name: "Sunset View"        │
  │ Address: "1000 Beverly..." │
  │ CodeInternal: "BH-001"     │
  └─────────────────────────────┘
  
  ┌─── VALORES FINANCIEROS ───┐
  │ Price: 3,500,000.00        │
  │ Year: 2015                 │
  └────────────────────────────┘
  
  ┌─ IMAGES ARRAY (3 elementos) ─┐
  │                               │
  │ Images: [                     │
  │                               │
  │   ┌─ Image[0] (ENABLED) ─┐  │
  │   │ _id: ObjectId(...)   │  │
  │   │ PropertyId: ...      │  │
  │   │ File: URL            │  │
  │   │ Enabled: TRUE ✓      │  │
  │   │ CreatedAt: 2024-01   │  │
  │   └──────────────────────┘  │
  │                               │
  │   ┌─ Image[1] (disabled) ─┐ │
  │   │ _id: ObjectId(...)    │ │
  │   │ PropertyId: ...       │ │
  │   │ File: URL             │ │
  │   │ Enabled: FALSE ✗      │ │
  │   │ CreatedAt: 2024-01    │ │
  │   └───────────────────────┘ │
  │                               │
  │   ┌─ Image[2] (disabled) ─┐ │
  │   │ _id: ObjectId(...)    │ │
  │   │ PropertyId: ...       │ │
  │   │ File: URL             │ │
  │   │ Enabled: FALSE ✗      │ │
  │   │ CreatedAt: 2024-01    │ │
  │   └───────────────────────┘ │
  │                               │
  │ ]                             │
  └───────────────────────────────┘
  
  ┌─ TRACES ARRAY (5 elementos) ───┐
  │                                 │
  │ Traces: [                       │
  │                                 │
  │   ┌─ Trace[0] ──────────────┐  │
  │   │ _id: ObjectId(...)      │  │
  │   │ DateSale: 2023-06-15    │  │
  │   │ Name: "Luxury RE Grp"   │  │
  │   │ Value: 3,400,000.00     │  │
  │   │ Tax: 340,000.00 (10%)   │  │
  │   │ PropertyId: ...         │  │
  │   │ CreatedAt: 2024-10      │  │
  │   └─────────────────────────┘  │
  │                                 │
  │   ┌─ Trace[1] ──────────────┐  │
  │   │ _id: ObjectId(...)      │  │
  │   │ DateSale: 2022-12-01    │  │
  │   │ Name: "Premier Props"   │  │
  │   │ Value: 3,200,000.00     │  │
  │   │ Tax: 320,000.00         │  │
  │   │ PropertyId: ...         │  │
  │   │ CreatedAt: 2024-10      │  │
  │   └─────────────────────────┘  │
  │                                 │
  │   ... 3 más Traces ...          │
  │                                 │
  │ ]                               │
  └─────────────────────────────────┘
  
  ┌─── AUDITORÍA ───┐
  │ CreatedAt: ...  │
  │ UpdatedAt: ...  │
  └──────────────────┘
}
```

---

## 📈 Diagrama 4: Volumen de Datos

```
┌─────────────────────────────────────────────────────────────┐
│           DISTRIBUCIÓN DE DOCUMENTOS                        │
└─────────────────────────────────────────────────────────────┘

                    DOCUMENTOS PRINCIPALES
                    
    Owners              Properties
    ┌─────┐             ┌──────────┐
    │15   │             │50        │
    │docs │             │docs      │
    └─────┘             └──────────┘
                              │
                    ┌─────────┼─────────┐
                    │         │         │
          ┌─────────┘         │         └──────────┐
          │                   │                     │
      150 Images          250 Traces           Metadata
      (3×50)              (5×50)


┌─────────────────────────────────────────────────────────────┐
│              DISTRIBUCIÓN DE TAMAÑO                         │
└─────────────────────────────────────────────────────────────┘

Total: ~200 KB

│
├─ Owners:                    2.7 KB  ████▎
│
├─ Properties (main):        122 KB  ███████████████████████████░
│
├─ Images (embebidas):        45 KB  █████████░
│
└─ Traces (embebidas):        60 KB  ██████████░


┌─────────────────────────────────────────────────────────────┐
│           CONTEO TOTAL DE DOCUMENTOS                        │
└─────────────────────────────────────────────────────────────┘

  Owners           15      ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░
  
  Properties       50      ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░
  
  Images          150      ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░
  
  Traces          250      ░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░░
  
  
  TOTAL:          465      documentos
```

---

## 🔄 Diagrama 5: Flujo de una Consulta (Query Flow)

```
┌────────────────────────────────────────────────────────────────┐
│  USUARIO HACE PETICIÓN A LA API                               │
└────────────────────────────────────────────────────────────────┘

GET http://localhost:5000/api/properties?minPrice=100000&maxPrice=500000

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  PROPERTIESCONTROLLER (API LAYER)                             │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  GetProperties(minPrice, maxPrice)                            │
│  └─ Crea PropertyFilterDto                                    │
│     { MinPrice: 100000, MaxPrice: 500000 }                    │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  PROPERTYSERVICE (APPLICATION/BUSINESS LOGIC LAYER)           │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  GetPropertiesAsync(filter)                                   │
│  └─ Llama al repositorio                                      │
│     _repository.GetPropertiesAsync(...)                       │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  PROPERTYREPOSITORY (INFRASTRUCTURE/DATA LAYER)               │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  GetPropertiesAsync(name, address, minPrice, maxPrice, ...)  │
│  └─ Construye filtro MongoDB:                                │
│     {                                                         │
│       Price: { $gte: 100000, $lte: 500000 }                  │
│     }                                                         │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  MONGODB DRIVER (C# Driver)                                   │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  collection.Find(filter)                                      │
│  .Sort(by: CreatedAt DESC)                                    │
│  .Skip((page-1)*pageSize)                                     │
│  .Limit(pageSize)                                             │
│  .ToListAsync()                                               │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  MONGODB QUERY ENGINE (En la Base de Datos)                   │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  db.Properties.find({                                         │
│    Price: { $gte: 100000, $lte: 500000 }                     │
│  })                                                            │
│  .sort({ CreatedAt: -1 })                                     │
│  .skip(0)                                                      │
│  .limit(10)                                                    │
│                                                                │
│  ✓ Busca en 50 documentos                                     │
│  ✓ Encuentra coincidencias (ej: 18 properties)                │
│  ✓ Retorna primeros 10                                        │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  RESULTADOS RETORNADOS (BSON → C# Objects)                    │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  List<Property> (10 documentos con sus Images y Traces)       │
│  • Property 1: Sunset View (3,500,000)                       │
│  • Property 2: Ocean Front (2,800,000)                       │
│  • Property 3: Mountain Peak (2,500,000)                     │
│  • Property 4: Downtown Pent (2,400,000)                     │
│  • ... (6 más entre $100K-$500K)                             │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  PROPERTYSERVICE - MAPEA A DTOS                               │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  foreach Property p in results:                               │
│    - Convert BsonObjectId to string                           │
│    - Get first Enabled image (PropertyImageDto)               │
│    - Remove traces (no van en respuesta)                      │
│    - Create PropertyDto                                       │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  RESPUESTA JSON (Enviada al navegador)                        │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  {                                                            │
│    "items": [                                                 │
│      {                                                        │
│        "id": "507f191e...",                                  │
│        "name": "Sunset View",                                │
│        "price": 3500000,                                     │
│        "image": {                                            │
│          "id": "...",                                        │
│          "file": "https://picsum.photos/...",                │
│          "enabled": true                                     │
│        },                                                    │
│        ...                                                   │
│      },                                                      │
│      ... (9 más)                                             │
│    ],                                                         │
│    "total": 18,                                              │
│    "page": 1,                                                │
│    "pageSize": 10                                            │
│  }                                                            │
│                                                                │
└────────────────────────────────────────────────────────────────┘

       │
       ▼

┌────────────────────────────────────────────────────────────────┐
│  ✅ USUARIO VE RESULTADOS EN SWAGGER                          │
└────────────────────────────────────────────────────────────────┘
```

---

## 🎯 Diagrama 6: Tipos de Datos MongoDB

```
┌────────────────────────────────────────────────────┐
│    TIPOS DE DATOS USADOS EN MILLION LUXURY         │
└────────────────────────────────────────────────────┘

ObjectId
├─ 12 bytes únicos
├─ Generado automáticamente por MongoDB
├─ Usado en: _id, OwnerId, PropertyId
└─ Ejemplo: 507f191e810c19729de860ea

String
├─ Texto
├─ Usado en: Name, Address, CodeInternal, Photo
└─ Ejemplo: "Sunset View Mansion"

Decimal
├─ Números con decimales
├─ Usado en: Price, Value, Tax
└─ Ejemplo: 3500000.50

Int32
├─ Números enteros
├─ Usado en: Year
└─ Ejemplo: 2015

Boolean
├─ Verdadero/Falso
├─ Usado en: Enabled
└─ Ejemplo: true/false

DateTime (ISODate)
├─ Fecha y hora ISO 8601
├─ Usado en: CreatedAt, UpdatedAt, DateSale, Birthday
└─ Ejemplo: 2024-10-25T15:45:00Z

Array
├─ Colección de elementos
├─ Usado en: Images[], Traces[]
└─ Ejemplo: [obj1, obj2, obj3]

Document (Embedded)
├─ Documento dentro de otro
├─ Usado en: PropertyImage, PropertyTrace
└─ Ejemplo: { File: "...", Enabled: true }
```

---

## ⚡ Diagrama 7: Rendimiento - Por qué MongoDB es rápido

```
┌─────────────────────────────────────────────────────────────┐
│  COMPARACIÓN: MongoDB vs SQL Relacional                     │
└─────────────────────────────────────────────────────────────┘

CONSULTA: "Dame todas las propiedades con sus imágenes y transacciones"

SQL RELACIONAL (4 JOINs necesarios)
┌──────────────────────────────────────────────────────┐
│ SELECT p.*, i.*, t.*                                 │
│ FROM Properties p                                    │
│ LEFT JOIN PropertyImages i ON p.id = i.property_id   │
│ LEFT JOIN PropertyTraces t ON p.id = t.property_id   │
│ LEFT JOIN Owners o ON p.owner_id = o.id             │
│ WHERE p.price > 100000                              │
│                                                      │
│ ⏱️ Tiempo: ~250-500ms (múltiples operaciones)       │
│ 📊 Complejidad: O(n * m * k) - producto cartesiano │
│ 💾 Memoria: Requiere materializar resultados        │
└──────────────────────────────────────────────────────┘

MONGODB (Embebido - Sin JOINs)
┌──────────────────────────────────────────────────────┐
│ db.Properties.find({                                 │
│   Price: { $gte: 100000 }                           │
│ })                                                   │
│                                                      │
│ ⏱️ Tiempo: ~10-50ms (directo - sin JOINs)           │
│ 📊 Complejidad: O(n) - escaneo lineal simple         │
│ 💾 Memoria: Todo en un documento - eficiente        │
│ ✅ Images y Traces ya están en el documento         │
└──────────────────────────────────────────────────────┘

VENTAJA: MongoDB es 5-10x más rápido ⚡

┌─────────────────────────────────────────────────────────────┐
│  ¿POR QUÉ?                                                   │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  1. DOCUMENTOS DENORMALIZADOS                              │
│     └─ Todo junto = 1 lectura                              │
│                                                             │
│  2. SIN JOINs COMPLEJOS                                     │
│     └─ Evita comparaciones múltiples                        │
│                                                             │
│  3. ÍNDICES OPTIMIZADOS                                     │
│     └─ MongoDB optimiza automáticamente                     │
│                                                             │
│  4. ALMACENAMIENTO EFICIENTE (BSON)                       │
│     └─ Formato binario comprimido                          │
│                                                             │
│  5. ESCALABILIDAD HORIZONTAL                               │
│     └─ Sharding nativo (para datasets grandes)             │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 📚 Leyenda de Símbolos

```
┌─────────────────────────────────────┐
│ SÍMBOLOS USADOS EN DIAGRAMAS        │
├─────────────────────────────────────┤
│ ┌─┐        = Contenedor/Caja       │
│ │ │                                 │
│ └─┘                                 │
│                                     │
│ ▼        = Flujo hacia abajo       │
│ ◄►       = Relación bidireccional  │
│ ─►       = Flujo direccional       │
│          = Conexión                │
│                                     │
│ ✓ ✓      = Completado              │
│ ✗        = No completado           │
│ …        = Más elementos            │
│ [n]      = n elementos              │
│                                     │
│ 📊       = Datos/Estadísticas      │
│ 🔍       = Búsqueda/Query          │
│ ⚡       = Rápido/Performance      │
│ 💾       = Almacenamiento          │
│                                     │
└─────────────────────────────────────┘
```

---

## 🎓 Conclusión

Con estos diagramas ahora entiendes:

✅ Cómo se generan los datos (Seeder)
✅ Cómo se organizan en MongoDB (Colecciones)
✅ Cómo se relacionan Owners y Properties
✅ Qué son los documentos embebidos (Images, Traces)
✅ Cómo fluyen las queries desde API → MongoDB
✅ Por qué MongoDB es más eficiente que SQL para este caso

¡Estás listo para explorar tus datos en MongoDB Compass! 🚀
