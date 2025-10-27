# 🚀 GUÍA: Configurar Ambiente .NET + MongoDB + Seeder

## ✅ PASO 1: Instalar .NET 8 SDK

### Opción A: Instalador oficial (Recomendado)

1. Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0
2. Descarga el archivo `dotnet-sdk-8.0.x-osx-x64.pkg`
3. Doble clic para instalar
4. Sigue el asistente

### Opción B: Via Homebrew (después de instalar Homebrew)

```bash
brew tap homebrew/cask
brew install --cask dotnet-sdk
```

### Verificar instalación

```bash
dotnet --version
# Deberías ver: 8.0.x
```

---

## ✅ PASO 2: Verificar MongoDB

```bash
# Ver si MongoDB está corriendo
brew services list

# Debería mostrar:
# mongodb-community     started   /usr/local/opt/mongodb-community

# Si no está corriendo:
brew services start mongodb-community
```

---

## ✅ PASO 3: Construir el Proyecto

```bash
cd /Users/eaaguirregiraldo/MillionLuxuryBackend

# Restaurar dependencias
dotnet restore

# Compilar todo
dotnet build
```

---

## ✅ PASO 4: Ejecutar el Seeder

```bash
cd /Users/eaaguirregiraldo/MillionLuxuryBackend

# Ejecutar Seeder con Faker
dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj
```

### Resultado esperado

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

## ✅ PASO 5: Ver datos en MongoDB Compass

1. Abre **MongoDB Compass** (que ya tienes instalado)
2. Conéctate a: `mongodb://localhost:27017`
3. Deberías ver la BD: `MillionLuxury`
4. Colecciones:
   - `Owners` (15 documentos)
   - `Properties` (50 documentos con imágenes y transacciones embebidas)

---

## ✅ PASO 6: Iniciar la API

```bash
cd /Users/eaaguirregiraldo/MillionLuxuryBackend

dotnet run --project src/MillionLuxury.API/MillionLuxury.API.csproj
```

### Acceder a Swagger

```
http://localhost:5000/swagger
```

### Hacer consultas

```bash
# Ver todas las propiedades
curl http://localhost:5000/api/properties

# Filtrar por precio
curl "http://localhost:5000/api/properties?minPrice=100000&maxPrice=500000"

# Ver propietarios
curl http://localhost:5000/api/properties
```

---

## 🔗 Comandos Rápidos

```bash
# Restaurar dependencias
dotnet restore

# Compilar proyecto
dotnet build

# Ejecutar tests
dotnet test

# Ejecutar Seeder
dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj

# Ejecutar API
dotnet run --project src/MillionLuxury.API/MillionLuxury.API.csproj

# Limpiar compilaciones
dotnet clean
```

---

## ❌ Troubleshooting

### "dotnet: command not found"
- .NET 8 SDK no está instalado
- Descarga desde: https://dotnet.microsoft.com/download/dotnet/8.0

### "Connection refused"
- MongoDB no está corriendo
- Ejecuta: `brew services start mongodb-community`

### "Build failed"
- Elimina carpetas `bin` y `obj`:
  ```bash
  dotnet clean
  dotnet restore
  dotnet build
  ```

---

## 📋 Resumen

| Componente | Estado | Comando |
|-----------|--------|---------|
| .NET 8 SDK | ✅ Requerido | Descargar desde https://dotnet.microsoft.com |
| Homebrew | ❌ No encontrado | Instalar desde https://brew.sh |
| MongoDB | ✅ Instalado | `brew services list` |
| Compass | ✅ Disponible | `mongodb://localhost:27017` |
| Seeder | ✅ Listo | `dotnet run --project src/MillionLuxury.Seeder/MillionLuxury.Seeder.csproj` |
| API | ✅ Listo | `dotnet run --project src/MillionLuxury.API/MillionLuxury.API.csproj` |

---

## 🎯 Próximos Pasos

1. ✅ Instala .NET 8 SDK
2. ✅ Verifica MongoDB
3. ✅ Ejecuta `dotnet build`
4. ✅ Ejecuta el Seeder
5. ✅ Ver datos en Compass
6. ✅ Inicia la API
7. ✅ Accede a Swagger en http://localhost:5000/swagger
