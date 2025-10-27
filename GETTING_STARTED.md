# Instrucciones de Ejecución - Million Luxury Backend

## 🎯 Inicio Rápido (5 minutos)

### 1️⃣ Prerequisitos
```bash
# Verificar versiones instaladas
dotnet --version      # Debe ser 8.0 o superior
mongo --version       # MongoDB debe estar instalado
```

### 2️⃣ Iniciar MongoDB

**macOS:**
```bash
brew services start mongodb-community
```

**Windows:** MongoDB se inicia automáticamente si está configurado como servicio

**Verificar conexión:**
```bash
mongosh
# En el prompt de mongo
> exit
```

### 3️⃣ Clonar/Descargar proyecto

```bash
# Si está en ZIP, extraerlo
unzip MillionLuxuryBackend.zip
cd MillionLuxuryBackend

# Si es desde Git
git clone <repository-url>
cd MillionLuxuryBackend
```

### 4️⃣ Restaurar paquetes
```bash
dotnet restore
```

### 5️⃣ Popular base de datos con datos fake

```bash
cd src/MillionLuxury.Seeder
dotnet run
```

**Salida esperada:**
```
✓ Inserted 15 owners
✓ Inserted 50 properties with images and traces
✓ Database seeding completed successfully!
✓ Total Owners: 15
✓ Total Properties: 50
✓ Total Images: 150
✓ Total Traces: 250
```

### 6️⃣ Ejecutar la API

```bash
cd ../MillionLuxury.API
dotnet run
```

**Salida esperada:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7076
      Now listening on: http://localhost:5164
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### 7️⃣ Acceder a la API

- **Swagger UI:** https://localhost:7076/swagger/index.html
- **API Base URL:** https://localhost:7076
- **Health Check:** https://localhost:7076/health (si está implementado)

---

## 🧪 Ejecutar Pruebas

```bash
# Desde la raíz del proyecto
dotnet test

# O específicamente
dotnet test tests/MillionLuxury.Tests/MillionLuxury.Tests.csproj -v normal
```

---

## 🔧 Troubleshooting

### ❌ "MongoDB connection refused"

```bash
# Verificar que MongoDB está corriendo
brew services list

# Si no está corriendo:
brew services start mongodb-community

# Reiniciar MongoDB
brew services restart mongodb-community

# Ver logs
tail -f /usr/local/var/log/mongodb/mongo.log
```

### ❌ "Port already in use"

La API intenta usar `7076` (HTTPS) y `5164` (HTTP).

```bash
# Encontrar proceso usando puerto 7076
lsof -i :7076

# Matar proceso (si es necesario)
kill -9 <PID>

# O cambiar puerto en launchSettings.json
```

### ❌ "dotnet: command not found"

```bash
# Verificar instalación de .NET
dotnet --version

# Si no está instalado, descargar desde:
# https://dotnet.microsoft.com/download/dotnet/8.0
```

### ❌ Build fails

```bash
# Limpiar caché
dotnet clean

# Restaurar paquetes
dotnet restore

# Compilar
dotnet build

# Si aún falla, ver errores detallados
dotnet build -v diagnostic
```

---

## 📊 Verificar Datos en MongoDB

```bash
# Conectar a MongoDB
mongosh

# Seleccionar base de datos
use MillionLuxury

# Ver propietarios
db.Owners.countDocuments()
db.Owners.findOne()

# Ver propiedades
db.Properties.countDocuments()
db.Properties.findOne()

# Buscar propiedades por rango de precio
db.Properties.find({ price: { $gte: 100000, $lte: 500000 } }).count()
```

---

## 🧹 Limpiar Base de Datos

```bash
mongosh

use MillionLuxury

# Eliminar todas las colecciones
db.Owners.drop()
db.Properties.drop()

# Verificar que están vacías
show collections
```

Luego ejecutar el seeder nuevamente.

---

## 📦 Estructura de Archivos

```
MillionLuxuryBackend/
├── src/
│   ├── MillionLuxury.Domain/           # Entidades
│   ├── MillionLuxury.Application/      # DTOs e Interfaces
│   ├── MillionLuxury.Infrastructure/   # Repositories y Services
│   ├── MillionLuxury.API/              # Controllers
│   │   ├── appsettings.json
│   │   └── Program.cs
│   └── MillionLuxury.Seeder/           # Generador de datos
├── tests/
│   └── MillionLuxury.Tests/            # Pruebas unitarias
├── README.md
├── API_DOCUMENTATION.md
├── MONGODB_SETUP.md
└── MillionLuxury.sln
```

---

## ⚙️ Configuración Personalizada

Editar `src/MillionLuxury.API/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "MongoDB": "mongodb://localhost:27017"  // Cambiar si es necesario
  },
  "MongoDbDatabaseName": "MillionLuxury"
}
```

---

## 🚀 Despliegue

### Local Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
EXPOSE 7076
ENTRYPOINT ["dotnet", "MillionLuxury.API.dll"]
```

```bash
docker build -t millionluxury-api .
docker run -p 7076:7076 millionluxury-api
```

---

## 📝 Comandos Útiles

```bash
# Ver versión de .NET
dotnet --version

# Listar SDKs instalados
dotnet --list-sdks

# Crear nuevo proyecto
dotnet new webapi -n MyProject

# Agregar paquete NuGet
dotnet add package MongoDB.Driver

# Actualizar paquetes
dotnet nuget update

# Formatear código
dotnet format

# Ejecutar en modo watch (hot reload)
dotnet watch run
```

---

## 📞 Soporte

Para problemas o preguntas: crios@millionluxury.com

---

## ✅ Checklist de Verificación

- [ ] .NET 8 SDK instalado
- [ ] MongoDB instalado y corriendo
- [ ] Proyecto descargado
- [ ] `dotnet restore` ejecutado
- [ ] Seeder ejecutado exitosamente
- [ ] API ejecutándose en localhost:7076
- [ ] Swagger accesible
- [ ] Datos visibles en MongoDB

¡Listo para desarrollar! 🎉
