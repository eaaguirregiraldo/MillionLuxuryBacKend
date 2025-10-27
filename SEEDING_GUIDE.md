# 🚀 GUÍA COMPLETA: MongoDB + Faker Seeding para Million Luxury

---

## 📋 Tabla de Contenidos

1. [Paso 1: Instalar MongoDB](#paso-1-instalar-mongodb)
2. [Paso 2: Verificar la Instalación](#paso-2-verificar-la-instalación)
3. [Paso 3: Entender las Colecciones](#paso-3-entender-las-colecciones)
4. [Paso 4: Ejecutar el Seeder](#paso-4-ejecutar-el-seeder)
5. [Paso 5: Verificar los Datos](#paso-5-verificar-los-datos)
6. [Consultas Útiles](#consultas-útiles)

---

## ✅ PASO 1: INSTALAR MONGODB

### En macOS con Homebrew

```bash
# 1.1 Agregar el tap de MongoDB a Homebrew
brew tap mongodb/brew

# 1.2 Instalar MongoDB Community Edition
brew install mongodb-community

# 1.3 Iniciar el servicio
brew services start mongodb-community

# 1.4 Verificar que está corriendo
brew services list
# Deberías ver: mongodb-community started
```

### Verificación rápida

```bash
# Ver versión instalada
mongosh --version
```

---

## ✅ PASO 2: VERIFICAR LA INSTALACIÓN

```bash
# Conectar al servidor MongoDB
mongosh

# Deberías ver el prompt:
# test>

# Ver bases de datos existentes
show dbs

# Salir
exit
```

---

## ✅ PASO 3: ENTENDER LAS COLECCIONES

### 🗄️ **Estructura: 2 Colecciones Principales**

#### **Colección 1: `Owners` (Propietarios)**

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `_id` | ObjectId | ID único |
| `name` | String | Nombre del propietario |
| `address` | String | Dirección |
| `photo` | String | URL de foto |
| `birthday` | Date | Fecha de nacimiento |
| `createdAt` | Date | Fecha de creación |
| `updatedAt` | Date | Última actualización |

**Ejemplo de documento:**
```json
{
  "_id": ObjectId("507f1f77bcf86cd799439011"),
  "name": "John Alejandra Medina",
  "address": "234 Scenic Drive Apt 901 San Francisco CA 94108",
  "photo": "https://picsum.photos/400/400?random=1",
  "birthday": ISODate("1985-03-22"),
  "createdAt": ISODate("2024-10-25T15:30:00Z"),
  "updatedAt": ISODate("2024-10-25T15:30:00Z")
}
```

**Cantidad de documentos:** 15 propietarios

---

#### **Colección 2: `Properties` (Propiedades)**

| Campo | Tipo | Descripción |
|-------|------|-------------|
| `_id` | ObjectId | ID único |
| `name` | String | Nombre de la propiedad |
| `address` | String | Dirección |
| `price` | Decimal128 | Precio en dólares |
| `codeInternal` | String | Código único interno |
| `year` | Number | Año de construcción |
| `ownerId` | ObjectId | Referencia al propietario |
| `images` | Array | Array de imágenes (embebidas) |
| `traces` | Array | Array de transacciones (embebidas) |
| `createdAt` | Date | Fecha de creación |
| `updatedAt` | Date | Última actualización |

**Ejemplo de documento completo:**
```json
{
  "_id": ObjectId("507f1f77bcf86cd799439012"),
  "name": "34 Vintage Store",
  "address": "369 Route 1 Suite 123 New York NY 10007",
  "price": NumberDecimal("1234567.89"),
  "codeInternal": "ABCDEFGHIJ",
  "year": 2018,
  "ownerId": ObjectId("507f1f77bcf86cd799439011"),
  
  "images": [
    {
      "_id": ObjectId("507f1f77bcf86cd799439013"),
      "propertyId": ObjectId("507f1f77bcf86cd799439012"),
      "file": "https://picsum.photos/1024/768?random=1",
      "enabled": true,
      "createdAt": ISODate("2024-10-25T15:30:00Z")
    },
    {
      "_id": ObjectId("507f1f77bcf86cd799439014"),
      "propertyId": ObjectId("507f1f77bcf86cd799439012"),
      "file": "https://picsum.photos/1024/768?random=2",
      "enabled": false,
      "createdAt": ISODate("2024-10-25T15:30:00Z")
    },
    {
      "_id": ObjectId("507f1f77bcf86cd799439015"),
      "propertyId": ObjectId("507f1f77bcf86cd799439012"),
      "file": "https://picsum.photos/1024/768?random=3",
      "enabled": false,
      "createdAt": ISODate("2024-10-25T15:30:00Z")
    }
  ],
  
  "traces": [
    {
      "_id": ObjectId("507f1f77bcf86cd799439016"),
      "dateSale": ISODate("2023-05-10"),
      "name": "Initial Sale",
      "value": NumberDecimal("1234567.89"),
      "tax": NumberDecimal("123456.79"),
      "propertyId": ObjectId("507f1f77bcf86cd799439012"),
      "createdAt": ISODate("2023-05-10T00:00:00Z")
    },
    {
      "_id": ObjectId("507f1f77bcf86cd799439017"),
      "dateSale": ISODate("2023-08-15"),
      "name": "Transfer Fee",
      "value": NumberDecimal("50000.00"),
      "tax": NumberDecimal("5000.00"),
      "propertyId": ObjectId("507f1f77bcf86cd799439012"),
      "createdAt": ISODate("2023-08-15T00:00:00Z")
    },
    // ... 3 más (5 total por propiedad)
  ],
  
  "createdAt": ISODate("2024-10-25T15:30:00Z"),
  "updatedAt": ISODate("2024-10-25T15:30:00Z")
}
```

**Cantidad de documentos:** 50 propiedades
- **Imágenes:** 50 propiedades × 3 imágenes = **150 imágenes totales**
- **Transacciones:** 50 propiedades × 5 transacciones = **250 transacciones totales**

---

### 📊 Resumen de Estructura

```
MillionLuxury (Base de datos)
├── Owners (Colección)
│   ├── 15 documentos
│   └── Datos: nombre, dirección, foto, cumpleaños
│
└── Properties (Colección)
    ├── 50 documentos
    ├── 150 imágenes embebidas (3 por propiedad)
    └── 250 transacciones embebidas (5 por propiedad)

TOTAL: 65 documentos principales + 400 documentos embebidos
```

---

## ✅ PASO 4: EJECUTAR EL SEEDER

### ¿Qué es el Seeder?

El Seeder es un programa que **genera datos aleatorios realistas** usando la librería **Faker** y los inserta automáticamente en MongoDB.

**Datos que genera:**
- ✅ 15 propietarios con nombres, direcciones y fotos reales
- ✅ 50 propiedades con precios aleatorios ($50,000 - $5,000,000)
- ✅ 150 imágenes de propiedades (URLs de Picsum)
- ✅ 250 transacciones históricas por propiedad

### Comando para Ejecutar

```bash
# Navegar al directorio del proyecto
cd /Users/eaaguirregiraldo/MillionLuxuryBackend

# Ejecutar el Seeder
dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj
```

### ✨ Resultado Esperado

```
✓ Inserted 15 owners
✓ Inserted 50 properties with images and traces

✓ Database seeding completed successfully!
✓ Total Owners: 15
✓ Total Properties: 50
✓ Total Images: 150
✓ Total Traces: 250
```

---

## ✅ PASO 5: VERIFICAR LOS DATOS

### 5.1 Conectar a MongoDB

```bash
# Conectar al cliente
mongosh

# Seleccionar la BD
use MillionLuxury

# Deberías ver: switched to db MillionLuxury
```

### 5.2 Ver Colecciones

```javascript
// Mostrar todas las colecciones
show collections

// Resultado:
// Properties
// Owners
```

### 5.3 Contar Documentos

```javascript
// Contar propietarios
db.Owners.countDocuments()
// Resultado: 15

// Contar propiedades
db.Properties.countDocuments()
// Resultado: 50
```

### 5.4 Ver un Documento Completo

```javascript
// Ver un propietario
db.Owners.findOne()

// Ver una propiedad con sus imágenes y transacciones
db.Properties.findOne()
```

---

## 🔍 CONSULTAS ÚTILES

### Búsquedas Básicas

```javascript
// 1. Ver todas las propiedades
db.Properties.find()

// 2. Ver solo las primeras 5
db.Properties.find().limit(5)

// 3. Ver propiedades por rango de precio
db.Properties.find({
  price: { $gte: 500000, $lte: 1000000 }
}).pretty()

// 4. Buscar propiedad por nombre (búsqueda parcial, case-insensitive)
db.Properties.find({
  name: { $regex: "Luxury", $options: "i" }
})

// 5. Ver propiedades de un propietario específico
db.Properties.find({
  ownerId: ObjectId("507f1f77bcf86cd799439011")
})
```

### Búsquedas Avanzadas

```javascript
// 6. Ver solo propiedades con imagen habilitada
db.Properties.find({
  "images.enabled": true
})

// 7. Contar imágenes habilitadas
db.Properties.aggregate([
  { $unwind: "$images" },
  { $match: { "images.enabled": true } },
  { $count: "enabledImages" }
])

// 8. Ver estadísticas de precios
db.Properties.aggregate([
  {
    $group: {
      _id: null,
      avgPrice: { $avg: "$price" },
      minPrice: { $min: "$price" },
      maxPrice: { $max: "$price" },
      totalProperties: { $sum: 1 }
    }
  }
])

// Resultado:
// {
//   "_id": null,
//   "avgPrice": 2576543.21,
//   "minPrice": 51234.56,
//   "maxPrice": 4987654.32,
//   "totalProperties": 50
// }

// 9. Propiedades ordenadas por precio (descendente)
db.Properties.find().sort({ price: -1 }).limit(10)

// 10. Ver propietarios ordenados alfabéticamente
db.Owners.find().sort({ name: 1 })
```

---

## 📈 ESTADÍSTICAS GLOBALES

```bash
mongosh MillionLuxury << EOF
console.log('╔════════════════════════════════════════╗');
console.log('║  MILLION LUXURY - ESTADÍSTICAS        ║');
console.log('╚════════════════════════════════════════╝');
console.log('Propietarios:', db.Owners.countDocuments());
console.log('Propiedades:', db.Properties.countDocuments());

// Precio promedio
var avgPrice = db.Properties.aggregate([
  { $group: { _id: null, avg: { $avg: "$price" } } }
]).toArray()[0].avg;
console.log('Precio promedio:', '$' + avgPrice.toFixed(2));

// Precio mínimo y máximo
var priceStats = db.Properties.aggregate([
  { $group: { 
    _id: null, 
    min: { $min: "$price" },
    max: { $max: "$price" }
  } }
]).toArray()[0];
console.log('Rango de precios: $' + priceStats.min + ' - $' + priceStats.max);

// Total de imágenes (aproximado)
console.log('Imágenes totales: ~150');
console.log('Transacciones totales: ~250');
console.log('╚════════════════════════════════════════╝');
EOF
```

---

## 🛠️ COMANDOS DE MANTENIMIENTO

```javascript
// Resetear la BD (CUIDADO: elimina todo)
db.dropDatabase()

// Eliminar solo Owners
db.Owners.drop()

// Eliminar solo Properties
db.Properties.drop()

// Ver espacio utilizado
db.Properties.stats()

// Ver índices
db.Properties.getIndexes()

// Crear índice en precio
db.Properties.createIndex({ price: 1 })

// Crear índice en nombre
db.Properties.createIndex({ name: "text" })

// Salir de MongoDB
exit
```

---

## ✅ CHECKLIST FINAL

- [ ] MongoDB instalado en `/usr/local/var/mongodb/`
- [ ] Servicio MongoDB corriendo (`brew services list`)
- [ ] Seeder ejecutado correctamente
- [ ] 15 propietarios en la BD
- [ ] 50 propiedades en la BD
- [ ] 150 imágenes embebidas
- [ ] 250 transacciones embebidas
- [ ] API lista para consultar (`dotnet run` en `src/MillionLuxury.API`)

---

## 🚀 PRÓXIMO PASO

Una vez verificado todo, puedes:

1. **Iniciar la API:**
   ```bash
   cd src/MillionLuxury.API
   dotnet run
   ```

2. **Acceder a Swagger:**
   ```
   http://localhost:5000/swagger
   ```

3. **Hacer consultas GET:**
   ```
   GET http://localhost:5000/api/properties
   GET http://localhost:5000/api/properties?minPrice=100000&maxPrice=500000
   GET http://localhost:5000/api/owners
   ```

---

## 📞 TROUBLESHOOTING

| Problema | Solución |
|----------|----------|
| `Error: connect ECONNREFUSED` | MongoDB no está corriendo. Ejecuta `brew services start mongodb-community` |
| `Database not found` | Ejecuta el seeder para crear la BD |
| `Port 27017 already in use` | Otro proceso usa el puerto. Reinicia: `brew services restart mongodb-community` |
| `mongosh: command not found` | MongoDB no está instalado o no en PATH |
