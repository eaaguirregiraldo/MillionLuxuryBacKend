#!/bin/bash

# Million Luxury Backend - Setup Script
# Ejecutar este script para configurar el proyecto

set -e

echo "╔════════════════════════════════════════════════════════════════╗"
echo "║     Million Luxury Backend - Configuración Automática         ║"
echo "╚════════════════════════════════════════════════════════════════╝"
echo ""

# Check .NET
echo "🔍 Verificando .NET 8..."
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 8 no está instalado"
    echo "📥 Descargar desde: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
else
    DOTNET_VERSION=$(dotnet --version)
    echo "✅ .NET $DOTNET_VERSION encontrado"
fi

# Check MongoDB
echo ""
echo "🔍 Verificando MongoDB..."
if ! command -v mongosh &> /dev/null; then
    echo "⚠️  MongoDB no se encuentra en PATH, intenta iniciar manualmente:"
    echo "   brew services start mongodb-community"
else
    echo "✅ MongoDB encontrado"
fi

# Restore packages
echo ""
echo "📦 Restaurando paquetes NuGet..."
dotnet restore
echo "✅ Paquetes restaurados"

# Build solution
echo ""
echo "🔨 Compilando solución..."
dotnet build
echo "✅ Compilación exitosa"

# Run tests
echo ""
echo "🧪 Ejecutando pruebas unitarias..."
dotnet test --no-build -v minimal
echo "✅ Pruebas completadas"

echo ""
echo "╔════════════════════════════════════════════════════════════════╗"
echo "║           ✅ Configuración completada exitosamente            ║"
echo "╚════════════════════════════════════════════════════════════════╝"
echo ""
echo "📋 Próximos pasos:"
echo "   1. Inicia MongoDB: brew services start mongodb-community"
echo "   2. Ejecuta el seeder: cd src/MillionLuxury.Seeder && dotnet run"
echo "   3. Inicia la API: cd src/MillionLuxury.API && dotnet run"
echo "   4. Accede a Swagger: https://localhost:7076/swagger/index.html"
echo ""
echo "📖 Documentación:"
echo "   - README.md - Guía completa"
echo "   - GETTING_STARTED.md - Inicio rápido"
echo "   - API_DOCUMENTATION.md - Referencia de endpoints"
echo ""
