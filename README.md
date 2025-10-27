# Million Luxury Backend API

Aplicación backend construida con .NET 8, MongoDB y arquitectura limpia para gestionar una plataforma de bienes raíces.

## 📋 Requisitos Previos

- **.NET 8 SDK** - [Descargar](https://dotnet.microsoft.com/download/dotnet/8.0)
- **MongoDB** - [Descargar e instalar](https://www.mongodb.com/try/download/community)
- **Git** (opcional)

## 🚀 Instalación

### 1. MongoDB Setup

#### macOS (usando Homebrew)
```bash
brew tap mongodb/brew
brew install mongodb-community
brew services start mongodb-community
```

#### Verificar instalación
```bash
mongo --version
```

#### Conectar a MongoDB
```bash
mongosh
```

### 2. Clonar el Proyecto

```bash
git clone <repository-url>
cd MillionLuxuryBackend
```

### 3. Restaurar Dependencias

```bash
dotnet restore
```

### 4. Ejecutar el Seeder (Llenar DB con datos fake)

```bash
cd src/MillionLuxury.Seeder
dotnet run
```

Esto creará:
- 15 Propietarios
- 50 Propiedades
- 150+ Imágenes de propiedades
- 250+ Trazas de transacciones

### 5. Ejecutar la Aplicación

```bash
cd src/MillionLuxury.API
dotnet run
```

La API estará disponible en: `https://localhost:7076`

## 📚 Documentación de API

Una vez que la aplicación esté ejecutándose, accede a **Swagger** en:
```
https://localhost:7076/swagger/index.html
```

### Endpoints Principales

#### Propiedades
- `GET /api/properties` - Obtener propiedades con filtros
- `GET /api/properties/{id}` - Obtener propiedad por ID
- `DELETE /api/properties/{id}` - Eliminar propiedad

**Parámetros de filtrado:**
```
name: string (búsqueda parcial)
address: string (búsqueda parcial)
minPrice: decimal
maxPrice: decimal
page: int (default: 1)
pageSize: int (default: 10)
```

**Ejemplo:**
```bash
GET /api/properties?name=Luxury&minPrice=100000&maxPrice=500000&page=1&pageSize=10
```

#### Propietarios
- `GET /api/owners` - Obtener todos los propietarios
- `GET /api/owners/{id}` - Obtener propietario por ID

## 🏗️ Arquitectura del Proyecto

```
src/
├── MillionLuxury.Domain          # Entidades y ValueObjects
│   ├── Entities/
│   │   ├── Owner.cs
│   │   ├── Property.cs
│   │   ├── PropertyImage.cs
│   │   └── PropertyTrace.cs
│   └── ValueObjects/
│       └── ObjectId.cs
│
├── MillionLuxury.Application     # DTOs e Interfaces
│   ├── DTOs/
│   │   ├── OwnerDto.cs
│   │   ├── PropertyDto.cs
│   │   ├── PropertyFilterDto.cs
│   │   ├── PropertyImageDto.cs
│   │   └── PaginatedResultDto.cs
│   └── Interfaces/
│       ├── IPropertyService.cs
│       └── IOwnerService.cs
│
├── MillionLuxury.Infrastructure  # Repositories y Services
│   ├── Data/
│   │   └── MongoDbContext.cs
│   ├── Repositories/
│   │   ├── IPropertyRepository.cs
│   │   ├── PropertyRepository.cs
│   │   ├── IOwnerRepository.cs
│   │   └── OwnerRepository.cs
│   └── Services/
│       ├── PropertyService.cs
│       └── OwnerService.cs
│
├── MillionLuxury.API             # Controllers y configuración
│   ├── Controllers/
│   │   ├── PropertiesController.cs
│   │   └── OwnersController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── MillionLuxury.Seeder         # Generador de datos fake
│   └── Program.cs
│
tests/
└── MillionLuxury.Tests          # Pruebas unitarias NUnit
```

## 🧪 Ejecutar Pruebas Unitarias

```bash
dotnet test
```

O específicamente:
```bash
dotnet test tests/MillionLuxury.Tests/MillionLuxury.Tests.csproj
```

## ⚙️ Configuración

Editar `src/MillionLuxury.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MongoDB": "mongodb://localhost:27017"
  },
  "MongoDbDatabaseName": "MillionLuxury"
}
```

## 🗄️ Backup de Base de Datos

### Crear Backup
```bash
mongodump --db MillionLuxury --out ./backup
```

### Restaurar Backup
```bash
mongorestore --db MillionLuxury ./backup/MillionLuxury
```

## 📊 Estructura de Datos MongoDB

### Colección: Owners
```json
{
  "_id": ObjectId,
  "name": "string",
  "address": "string",
  "photo": "string (URL)",
  "birthday": Date,
  "createdAt": Date,
  "updatedAt": Date
}
```

### Colección: Properties
```json
{
  "_id": ObjectId,
  "name": "string",
  "address": "string",
  "price": decimal,
  "codeInternal": "string",
  "year": int,
  "ownerId": ObjectId,
  "images": [
    {
      "_id": ObjectId,
      "propertyId": ObjectId,
      "file": "string (URL)",
      "enabled": boolean,
      "createdAt": Date
    }
  ],
  "traces": [
    {
      "_id": ObjectId,
      "dateSale": Date,
      "name": "string",
      "value": decimal,
      "tax": decimal,
      "propertyId": ObjectId,
      "createdAt": Date
    }
  ],
  "createdAt": Date,
  "updatedAt": Date
}
```

## 🔧 Troubleshooting

### MongoDB no conecta
```bash
# Verificar que MongoDB está corriendo
brew services list

# Iniciar MongoDB
brew services start mongodb-community

# Conectar con mongo shell
mongosh
```

### Error de puertos
- API: `7076` (HTTPS), `5164` (HTTP)
- MongoDB: `27017` (default)

### Limpiar caché de build
```bash
dotnet clean
dotnet restore
dotnet build
```

## 📦 Dependencias Principales

- **MongoDB.Driver 2.23.1** - Cliente de MongoDB
- **Bogus 35.3.0** - Generador de datos fake
- **NUnit 4.1.0** - Framework de pruebas
- **Moq 4.20.69** - Mock library para tests

## 📝 Notas Importantes

- Las imágenes se generan como URLs de Picsum (placeholder)
- Solo la primera imagen de cada propiedad está habilitada
- Los datos se generan con seed fijo (123456) para reproducibilidad
- CORS habilitado para todas las peticiones

## 📧 Contacto

Para acceso: crios@millionluxury.com

## 📄 Licencia

Proyecto privado - Million Luxury 2025
