# Instrucciones de Desarrollo - Million Luxury Backend

## 🎯 Visión General del Proyecto

Aplicación backend .NET 8 con MongoDB para gestionar un sistema de bienes raíces. Implementa arquitectura limpia, servicios con repositorios, DTOs bien definidos y pruebas unitarias con NUnit.

## 🏗️ Arquitectura

- **Domain**: Entidades y ValueObjects (Owner, Property, PropertyImage, PropertyTrace)
- **Application**: DTOs, interfaces de servicios (IPropertyService, IOwnerService)
- **Infrastructure**: Repositorios MongoDB, implementaciones de servicios
- **API**: Controladores REST con Swagger
- **Tests**: Pruebas unitarias con NUnit y Moq

## 🚀 Comandos Principales

### Desarrollo
```bash
# Restaurar dependencias
dotnet restore

# Compilar proyecto
dotnet build

# Ejecutar tests
dotnet test

# Ejecutar API
cd src/MillionLuxury.API && dotnet run

# Generar datos fake
cd src/MillionLuxury.Seeder && dotnet run
```

### MongoDB
```bash
# Iniciar MongoDB
brew services start mongodb-community

# Conectar shell
mongosh

# Ver propiedades en DB
db.Properties.countDocuments()
db.Owners.countDocuments()
```

## 📚 Archivos Importantes

- `README.md` - Documentación completa en español
- `GETTING_STARTED.md` - Guía rápida de inicio
- `MONGODB_SETUP.md` - Configuración de MongoDB por OS
- `API_DOCUMENTATION.md` - Referencia de endpoints
- `src/MillionLuxury.API/appsettings.json` - Configuración de conexión

## ✅ Próximos Pasos

1. ✓ Configuración inicial completada
2. ✓ Estructura de carpetas creada
3. ✓ Entidades y DTOs definidos
4. ✓ Repositorios e interfaces implementados
5. ✓ Controllers REST creados
6. ✓ Seeder con Faker configurado
7. ✓ Tests unitarios básicos incluidos
8. Pendiente: Frontend React/Next.js

## 🔧 Stack Tecnológico

- **.NET 8.0**
- **C# 12**
- **MongoDB Driver 2.23.1**
- **Bogus 35.3.0** (Faker)
- **NUnit 4.1.0**
- **Moq 4.20.69**
- **Swagger/OpenAPI**

## 📝 Guías de Uso

### Agregar Nueva Entidad
1. Crear en `Domain/Entities/`
2. Crear DTO en `Application/DTOs/`
3. Crear repositorio en `Infrastructure/Repositories/`
4. Crear interfaz de servicio en `Application/Interfaces/`
5. Implementar servicio en `Infrastructure/Services/`
6. Agregar controller en `API/Controllers/`

### Actualizar Seeder
Editar `src/MillionLuxury.Seeder/Program.cs` para ajustar cantidad de datos o campos generados.

### Ejecutar Pruebas Específicas
```bash
dotnet test tests/MillionLuxury.Tests/MillionLuxury.Tests.csproj
```

## 🐛 Troubleshooting Común

- **MongoDB no conecta**: `brew services restart mongodb-community`
- **Puerto ocupado**: Cambiar en `launchSettings.json`
- **Build fails**: `dotnet clean && dotnet restore`

## 📞 Contacto

Soporte: crios@millionluxury.com
