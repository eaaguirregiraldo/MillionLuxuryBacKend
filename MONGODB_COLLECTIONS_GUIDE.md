# 📚 Guía Detallada de Colecciones MongoDB - Million Luxury

## 🎯 Visión General

MongoDB es una base de datos **NoSQL orientada a documentos**. En nuestro proyecto, se crean **2 colecciones principales**:

1. **Owners** (Propietarios)
2. **Properties** (Propiedades)

Las propiedades contienen **documentos embebidos** (anidados) de imágenes y transacciones.

---

## 📊 Arquitectura de Datos

```
Base de Datos: MillionLuxury
│
├─ Colección: Owners (15 documentos)
│  ├─ _id
│  ├─ Name
│  ├─ Address
│  ├─ Photo
│  ├─ Birthday
│  ├─ CreatedAt
│  └─ UpdatedAt
│
└─ Colección: Properties (50 documentos)
   ├─ _id
   ├─ Name
   ├─ Address
   ├─ Price
   ├─ CodeInternal
   ├─ Year
   ├─ OwnerId (referencia a Owner._id)
   ├─ Images (array embebido - 3 por propiedad)
   │  ├─ _id
   │  ├─ PropertyId
   │  ├─ File
   │  ├─ Enabled
   │  └─ CreatedAt
   ├─ Traces (array embebido - 5 por propiedad)
   │  ├─ _id
   │  ├─ DateSale
   │  ├─ Name
   │  ├─ Value
   │  ├─ Tax
   │  ├─ PropertyId
   │  └─ CreatedAt
   ├─ CreatedAt
   └─ UpdatedAt
```

---

## 🔍 COLECCIÓN 1: Owners (Propietarios)

### Estructura de Documento

```json
{
  "_id": ObjectId("507f1f77bcf86cd799439011"),
  "Name": "John Doe",
  "Address": "123 Main Street, New York, NY 10001",
  "Photo": "https://picsum.photos/1024/768?random=1",
  "Birthday": ISODate("1985-06-15"),
  "CreatedAt": ISODate("2024-10-20T10:30:00Z"),
  "UpdatedAt": ISODate("2024-10-25T15:45:00Z")
}
```

### Campos Explicados

| Campo | Tipo | Descripción | Ejemplo |
|-------|------|-------------|---------|
| `_id` | ObjectId | Identificador único generado por MongoDB | `507f1f77bcf86cd799439011` |
| `Name` | String | Nombre completo del propietario | "John Doe" |
| `Address` | String | Dirección completa | "123 Main St, NY 10001" |
| `Photo` | String | URL de foto de perfil (Faker/Picsum) | `https://picsum.photos/...` |
| `Birthday` | DateTime | Fecha de nacimiento | 1985-06-15 |
| `CreatedAt` | DateTime | Cuándo se creó el registro | 2024-10-20T10:30:00Z |
| `UpdatedAt` | DateTime | Última actualización | 2024-10-25T15:45:00Z |

### Cantidad de Datos

- **Total de documentos:** 15
- **Tamaño aproximado:** ~2-3 KB por documento
- **Total colección:** ~30-45 KB

### Consultas Comunes en MongoDB

```javascript
// Ver todos los propietarios
db.Owners.find()

// Buscar propietario por nombre
db.Owners.findOne({ Name: "John Doe" })

// Buscar por ID
db.Owners.findOne({ _id: ObjectId("507f1f77bcf86cd799439011") })

// Contar total
db.Owners.countDocuments()

// Ver solo nombres
db.Owners.find({}, { Name: 1, Address: 1 })

// Ordenar por fecha creación
db.Owners.find().sort({ CreatedAt: -1 }).limit(5)
```

---

## 🏠 COLECCIÓN 2: Properties (Propiedades)

### Estructura Principal

```json
{
  "_id": ObjectId("607f1f77bcf86cd799439012"),
  "Name": "Downtown Luxury Penthouse",
  "Address": "456 Park Avenue, Manhattan, NY 10022",
  "Price": 2500000.50,
  "CodeInternal": "MAN-LUX-001",
  "Year": 2020,
  "OwnerId": ObjectId("507f1f77bcf86cd799439011"),
  "Images": [
    {
      "_id": ObjectId("607f1f77bcf86cd799439013"),
      "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
      "File": "https://picsum.photos/1024/768?random=2",
      "Enabled": true,
      "CreatedAt": ISODate("2024-01-15T09:00:00Z")
    },
    {
      "_id": ObjectId("607f1f77bcf86cd799439014"),
      "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
      "File": "https://picsum.photos/1024/768?random=3",
      "Enabled": false,
      "CreatedAt": ISODate("2024-01-15T09:05:00Z")
    },
    {
      "_id": ObjectId("607f1f77bcf86cd799439015"),
      "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
      "File": "https://picsum.photos/1024/768?random=4",
      "Enabled": false,
      "CreatedAt": ISODate("2024-01-15T09:10:00Z")
    }
  ],
  "Traces": [
    {
      "_id": ObjectId("607f1f77bcf86cd799439016"),
      "DateSale": ISODate("2023-06-01T00:00:00Z"),
      "Name": "Acme Real Estate Corp",
      "Value": 2400000.00,
      "Tax": 240000.00,
      "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
      "CreatedAt": ISODate("2024-10-25T12:00:00Z")
    },
    {
      "_id": ObjectId("607f1f77bcf86cd799439017"),
      "DateSale": ISODate("2022-03-15T00:00:00Z"),
      "Name": "Prime Properties LLC",
      "Value": 2200000.00,
      "Tax": 220000.00,
      "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
      "CreatedAt": ISODate("2024-10-25T12:00:00Z")
    }
  ],
  "CreatedAt": ISODate("2024-01-01T10:00:00Z"),
  "UpdatedAt": ISODate("2024-10-25T14:20:00Z")
}
```

### Campos Principales

| Campo | Tipo | Descripción | Ejemplo |
|-------|------|-------------|---------|
| `_id` | ObjectId | ID único de la propiedad | `607f1f77bcf86cd799439012` |
| `Name` | String | Nombre de la propiedad | "Downtown Luxury Penthouse" |
| `Address` | String | Dirección completa | "456 Park Ave, Manhattan" |
| `Price` | Decimal | Precio en dólares | 2500000.50 |
| `CodeInternal` | String | Código interno único | "MAN-LUX-001" |
| `Year` | Int | Año de construcción | 2020 |
| `OwnerId` | ObjectId | **Referencia** al propietario | `507f1f77bcf86cd799439011` |
| `Images` | Array | Array embebido de imágenes | [3 imágenes] |
| `Traces` | Array | Array embebido de transacciones | [5 transacciones] |
| `CreatedAt` | DateTime | Fecha de creación | 2024-01-01T10:00:00Z |
| `UpdatedAt` | DateTime | Última actualización | 2024-10-25T14:20:00Z |

---

## 🖼️ SUBDOCUMENTO: PropertyImage (Imágenes Embebidas)

### Estructura

```json
{
  "_id": ObjectId("607f1f77bcf86cd799439013"),
  "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
  "File": "https://picsum.photos/1024/768?random=2",
  "Enabled": true,
  "CreatedAt": ISODate("2024-01-15T09:00:00Z")
}
```

### Explicación

| Campo | Significado |
|-------|-------------|
| `_id` | ID único de la imagen |
| `PropertyId` | A qué propiedad pertenece |
| `File` | URL de la imagen (Faker genera URLs reales) |
| `Enabled` | Solo 1 imagen por propiedad está `true`, las demás `false` |
| `CreatedAt` | Cuándo se subió la imagen |

### Cantidad de Datos

- **Por cada propiedad:** 3 imágenes
- **Total propiedades:** 50
- **Total imágenes:** 50 × 3 = **150 imágenes embebidas**
- **Tamaño por imagen:** ~300-400 bytes
- **Total embebido en Properties:** ~45-60 KB

---

## 📋 SUBDOCUMENTO: PropertyTrace (Historial de Transacciones)

### Estructura

```json
{
  "_id": ObjectId("607f1f77bcf86cd799439016"),
  "DateSale": ISODate("2023-06-01T00:00:00Z"),
  "Name": "Acme Real Estate Corp",
  "Value": 2400000.00,
  "Tax": 240000.00,
  "PropertyId": ObjectId("607f1f77bcf86cd799439012"),
  "CreatedAt": ISODate("2024-10-25T12:00:00Z")
}
```

### Explicación

| Campo | Significado | Ejemplo |
|-------|-------------|---------|
| `_id` | ID único de la transacción | ObjectId(...) |
| `DateSale` | Fecha de la venta histórica | 2023-06-01 |
| `Name` | Nombre de la compañía que compró | "Acme Real Estate Corp" |
| `Value` | Valor de la venta | 2,400,000.00 |
| `Tax` | Impuestos pagados (10% del value) | 240,000.00 |
| `PropertyId` | A qué propiedad pertenece | `607f1f77bcf86cd799439012` |
| `CreatedAt` | Cuándo se registró esta transacción | 2024-10-25T12:00:00Z |

### Cantidad de Datos

- **Por cada propiedad:** 5 transacciones
- **Total propiedades:** 50
- **Total transacciones:** 50 × 5 = **250 transacciones embebidas**
- **Tamaño por transacción:** ~200-300 bytes
- **Total embebido en Properties:** ~50-75 KB

---

## 🔗 RELACIONES: Owners ↔ Properties

### Referencia por ID

```
Owners Colección:
{
  "_id": ObjectId("507f1f77bcf86cd799439011"),
  "Name": "John Doe",
  ...
}

Properties Colección:
{
  "_id": ObjectId("607f1f77bcf86cd799439012"),
  "Name": "Downtown Penthouse",
  "OwnerId": ObjectId("507f1f77bcf86cd799439011"),  ← REFERENCIA
  ...
}
```

### Consulta: Obtener todas las propiedades de un propietario

```javascript
// 1. Encontrar el propietario
db.Owners.findOne({ Name: "John Doe" })  // Retorna _id: 507f1f77bcf86cd799439011

// 2. Encontrar sus propiedades usando OwnerId
db.Properties.find({ OwnerId: ObjectId("507f1f77bcf86cd799439011") })

// O en una sola consulta con $lookup (JOIN en NoSQL):
db.Properties.aggregate([
  {
    $lookup: {
      from: "Owners",
      localField: "OwnerId",
      foreignField: "_id",
      as: "OwnerInfo"
    }
  },
  {
    $match: { "OwnerInfo.Name": "John Doe" }
  }
])
```

---

## 📊 RESUMEN DE DATOS GENERADOS

### Totales Insertados por el Seeder

```
Database: MillionLuxury
├─ Colección: Owners
│  └─ 15 documentos principales
│
└─ Colección: Properties
   ├─ 50 documentos principales
   ├─ 150 documentos embebidos (Images)
   └─ 250 documentos embebidos (Traces)

TOTAL: 65 documentos principales + 400 subdocumentos
```

### Tamaño Aproximado

| Colección | Documentos | Tamaño Aprox | Total |
|-----------|-----------|--------------|-------|
| Owners | 15 | 2-3 KB | 30-45 KB |
| Properties (main) | 50 | 1-2 KB | 50-100 KB |
| Properties (Images) | 150 | 300-400 B | 45-60 KB |
| Properties (Traces) | 250 | 200-300 B | 50-75 KB |
| **TOTAL** | **465** | - | **~200 KB** |

---

## 💾 DOCUMENTOS EMBEBIDOS vs. COLECCIONES SEPARADAS

### ¿Por qué Images y Traces están embebidos en Properties?

**Opción A: Embebidos (Lo que hacemos) ✅**
```javascript
// Un documento Properties contiene:
{
  _id: ObjectId(...),
  Name: "Penthouse",
  Images: [ {_id, File, Enabled}, {...}, {...} ],  // 3 documentos
  Traces: [ {_id, DateSale, Value}, {...}, {...}, {...}, {...} ]  // 5 documentos
}
```

**Ventajas:**
- ✅ Una sola consulta obtiene propiedad + imágenes + transacciones
- ✅ No necesitas hacer JOINs
- ✅ Atomicidad: todo se actualiza junto
- ✅ Mejor performance para datos relacionados

**Opción B: Colecciones separadas ❌**
```javascript
// Separaría en 3 colecciones:
db.Properties.find()     // Propiedades
db.PropertyImages.find() // Imágenes (con PropertyId)
db.PropertyTraces.find() // Transacciones (con PropertyId)
```

**Desventajas:**
- ❌ Necesitas 3 consultas para obtener todo
- ❌ Requiere JOINs complejos
- ❌ Menos eficiente

**Conclusión:** Embebir es la opción NoSQL correcta para datos estrechamente relacionados.

---

## 🔍 CONSULTAS PRÁCTICAS EN MONGODB

### 1. Ver TODAS las colecciones y su tamaño

```javascript
// En MongoDB Shell o Compass
show dbs                           // Ver todas las BD
use MillionLuxury                  // Usar nuestra BD
show collections                   // Ver colecciones
db.Owners.stats()                  // Estadísticas
db.Properties.stats()              // Estadísticas
```

### 2. Obtener una propiedad con su propietario

```javascript
db.Properties.aggregate([
  {
    $lookup: {
      from: "Owners",
      localField: "OwnerId",
      foreignField: "_id",
      as: "Owner"
    }
  },
  { $limit: 1 },
  { $project: {
      Name: 1,
      Price: 1,
      "Owner.Name": 1,
      "Owner.Address": 1,
      "Images": { $size: "$Images" },
      "Traces": { $size: "$Traces" }
    }
  }
])
```

**Resultado:**
```json
{
  "_id": ObjectId(...),
  "Name": "Downtown Penthouse",
  "Price": 2500000.50,
  "Owner": [
    {
      "Name": "John Doe",
      "Address": "123 Main St"
    }
  ],
  "Images": 3,
  "Traces": 5
}
```

### 3. Buscar propiedades por precio

```javascript
// Propiedades entre $100K y $500K
db.Properties.find({
  Price: { $gte: 100000, $lte: 500000 }
}).pretty()

// Top 5 propiedades más caras
db.Properties.find().sort({ Price: -1 }).limit(5)

// Promedio de precio
db.Properties.aggregate([
  {
    $group: {
      _id: null,
      averagePrice: { $avg: "$Price" },
      maxPrice: { $max: "$Price" },
      minPrice: { $min: "$Price" }
    }
  }
])
```

### 4. Buscar imagen habilitada de una propiedad

```javascript
// Obtener solo la imagen habilitada de cada propiedad
db.Properties.find(
  {},
  {
    Name: 1,
    Price: 1,
    Images: {
      $filter: {
        input: "$Images",
        as: "img",
        cond: { $eq: ["$$img.Enabled", true] }
      }
    }
  }
)
```

### 5. Obtener transacciones por rango de fechas

```javascript
// Transacciones del último año
db.Properties.find({
  "Traces.DateSale": {
    $gte: new Date(ISODate().getTime() - 365*24*60*60*1000)
  }
})

// Sumar impuestos pagados en todas las transacciones
db.Properties.aggregate([
  { $unwind: "$Traces" },
  {
    $group: {
      _id: null,
      totalTax: { $sum: "$Traces.Tax" },
      totalValue: { $sum: "$Traces.Value" }
    }
  }
])
```

---

## 🎯 DESDE LA APLICACIÓN .NET

### Cómo se mapea en C#

```csharp
// El driver de MongoDB convierte automáticamente:

// BSON (MongoDB)
{
  "_id": ObjectId(...),
  "Name": "Downtown Penthouse",
  "Price": 2500000.50,
  "Images": [
    { "_id": ObjectId(...), "File": "...", "Enabled": true },
    { "_id": ObjectId(...), "File": "...", "Enabled": false }
  ]
}

// ↓ SE MAPEA AUTOMÁTICAMENTE A ↓

// C# Objects
new Property
{
  Id = new BsonObjectId(ObjectId.Parse("...")),
  Name = "Downtown Penthouse",
  Price = 2500000.50m,
  Images = new List<PropertyImage>
  {
    new PropertyImage { Id = ..., File = "...", Enabled = true },
    new PropertyImage { Id = ..., File = "...", Enabled = false }
  }
}
```

### Consultas desde .NET

```csharp
var client = new MongoClient("mongodb://localhost:27017");
var database = client.GetDatabase("MillionLuxury");
var properties = database.GetCollection<Property>("Properties");

// Obtener todas las propiedades
var all = await properties.Find(_ => true).ToListAsync();

// Buscar por precio
var expensive = await properties
  .Find(p => p.Price > 1000000)
  .ToListAsync();

// Con filtro complejo
var filter = Builders<Property>.Filter.And(
  Builders<Property>.Filter.Gte(p => p.Price, 100000),
  Builders<Property>.Filter.Lte(p => p.Price, 500000),
  Builders<Property>.Filter.Regex(p => p.Address, new BsonRegularExpression("Manhattan", "i"))
);

var results = await properties.Find(filter).ToListAsync();
```

---

## 📈 ESTRUCTURA DE CARPETAS EN MONGODB COMPASS

Cuando abres MongoDB Compass y te conectas a `mongodb://localhost:27017`:

```
localhost:27017 (Servidor)
├─ admin
├─ config
├─ local
└─ MillionLuxury ← NUESTRA BD
   ├─ Owners (15 documentos) 
   │  └─ Documentos con: _id, Name, Address, Photo, Birthday...
   └─ Properties (50 documentos)
      └─ Documentos con: _id, Name, Price, OwnerId, Images[], Traces[]...
```

---

## 🚀 PRÓXIMOS PASOS

1. **Ejecutar Seeder:**
   ```bash
   dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj
   ```

2. **Ver datos en Compass:**
   - Conéctate a `mongodb://localhost:27017`
   - Selecciona `MillionLuxury`
   - Expande `Owners` y `Properties`

3. **Probar API:**
   - `GET http://localhost:5000/api/properties`
   - Ve cómo la API retorna propiedades con sus imágenes y transacciones

4. **Hacer consultas:**
   - Usa la consola de Compass para escribir queries MongoDB
   - Filtra, ordena, agrega datos

---

## 💡 RESUMEN

| Concepto | Descripción |
|----------|------------|
| **Colección** | Equivalente a tabla SQL - contiene documentos |
| **Documento** | Equivalente a registro SQL - JSON con campos |
| **ObjectId** | ID único generado por MongoDB (12 bytes) |
| **Embebido** | Subdocumento anidado dentro de otro documento |
| **Referencia** | Campo que contiene el ID de otro documento |
| **BSON** | Formato binario de JSON que usa MongoDB |
| **Denormalización** | MongoDB permite duplicar datos (Images en Property) |
| **NoSQL** | No tiene esquema rígido (flexible) |

¡Ya entiendes cómo funciona el almacenamiento de datos en Million Luxury! 🎉
