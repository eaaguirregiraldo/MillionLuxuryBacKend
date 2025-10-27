# 🚀 INICIO RÁPIDO - Million Luxury Backend

**Tiempo estimado: 5 minutos**

---

## ✅ Requisitos Mínimos

- **.NET 8 SDK** → https://dotnet.microsoft.com/download/dotnet/8.0
- **MongoDB** → https://www.mongodb.com/try/download/community

---

## 🎯 Paso 1: Verificar Instalación

```bash
# Verificar .NET
dotnet --version
# Output: 8.0.x o superior ✅

# Verificar MongoDB
mongosh --version
# Output: version number ✅
```

---

## 🎯 Paso 2: Iniciar MongoDB

### macOS
```bash
brew services start mongodb-community
```

### Windows
MongoDB se inicia automáticamente (si se instaló como servicio)

### Linux
```bash
sudo systemctl start mongod
```

---

## 🎯 Paso 3: Restaurar Dependencias

```bash
cd /Users/eaaguirregiraldo/MillionLuxuryBackend
dotnet restore
```

---

## 🎯 Paso 4: Generar Datos Fake (Seeder)

```bash
cd src/MillionLuxury.Seeder
dotnet run
```

**Resultado esperado:**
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

## 🎯 Paso 5: Ejecutar API

```bash
cd ../MillionLuxury.API
dotnet run
```

**Salida esperada:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7076
      Now listening on: http://localhost:5164
```

---

## 🎯 Paso 6: Acceder a API

**Swagger UI (Documentación interactiva):**
```
https://localhost:7076/swagger/index.html
```

**Endpoints básicos:**
```bash
# Obtener propiedades
curl https://localhost:7076/api/properties

# Con filtros
curl "https://localhost:7076/api/properties?minPrice=100000&maxPrice=500000"

# Obtener propietarios
curl https://localhost:7076/api/owners
```

---

## 🧪 Ejecutar Pruebas

```bash
cd /Users/eaaguirregiraldo/MillionLuxuryBackend
dotnet test
```

---

## 📚 Documentación Disponible

| Documento | Propósito |
|-----------|----------|
| **README.md** | Guía completa en español |
| **GETTING_STARTED.md** | Tutorial detallado paso a paso |
| **API_DOCUMENTATION.md** | Referencia de todos los endpoints |
| **MONGODB_SETUP.md** | Configuración MongoDB por SO |
| **REQUIREMENTS.md** | Requisitos del sistema |
| **PROJECT_SUMMARY.md** | Resumen arquitectura |
| **DELIVERABLES.md** | Lista completa de entregables |

---

## 🔍 Verificar Datos en MongoDB

```bash
# Conectar
mongosh

# Seleccionar BD
> use MillionLuxury

# Ver propiedades
> db.Properties.count()
50

# Ver propietarios
> db.Owners.count()
15

# Ver una propiedad
> db.Properties.findOne()
```

---

## ⚡ Comandos Útiles

```bash
# Build
dotnet build

# Tests
dotnet test

# Clean
dotnet clean

# Limpiar BD
mongosh
use MillionLuxury
db.Properties.drop()
db.Owners.drop()
```

---

## 🎨 API Endpoints

### GET /api/properties
Listar propiedades con filtros
```bash
/api/properties?name=Luxury&minPrice=100000&maxPrice=500000&page=1&pageSize=10
```

### GET /api/properties/{id}
Obtener detalles de propiedad

### DELETE /api/properties/{id}
Eliminar propiedad

### GET /api/owners
Listar todos los propietarios

### GET /api/owners/{id}
Obtener detalles del propietario

---

## 💡 Notas Importantes

✅ MongoDB debe estar corriendo antes de iniciar API
✅ Primera ejecución descargará paquetes (~200MB)
✅ Datos de seeder son reproducibles (seed: 123456)
✅ Solo primera imagen de cada propiedad está habilitada
✅ CORS habilitado para consumo desde frontend

---

## 🆘 Troubleshooting Rápido

### "MongoDB connection refused"
```bash
brew services restart mongodb-community
```

### "Port 7076 already in use"
```bash
lsof -i :7076
kill -9 <PID>
```

### "dotnet: command not found"
Instalar .NET 8 desde https://dotnet.microsoft.com/download/dotnet/8.0

### Build fails
```bash
dotnet clean
dotnet restore
dotnet build
```

---

## 📞 Contacto

**Email:** crios@millionluxury.com

---

## ✨ Stack Completo

```
✅ Backend: .NET 8
✅ BD: MongoDB
✅ API: REST + Swagger
✅ Testing: NUnit + Moq
✅ Seeding: Bogus (50 propiedades)
✅ Arquitectura: Clean Architecture
```

---

**¡Ya está todo listo! Accede a https://localhost:7076/swagger/index.html 🎉**
