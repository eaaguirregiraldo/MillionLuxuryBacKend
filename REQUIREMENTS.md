# Requisitos del Sistema - Million Luxury Backend

## 📋 Requisitos Mínimos

### Software Requerido

| Componente | Versión | Descargar |
|-----------|---------|----------|
| .NET SDK | 8.0+ | https://dotnet.microsoft.com/download/dotnet/8.0 |
| MongoDB | 6.0+ | https://www.mongodb.com/try/download/community |
| Git | 2.0+ | https://git-scm.com/download |

### Hardware Recomendado

- **CPU**: 2+ núcleos
- **RAM**: 4GB mínimo, 8GB recomendado
- **Almacenamiento**: 2GB libres (incluye datos seeder)
- **Conexión**: Internet para instalar paquetes

---

## 🖥️ Instalación por Sistema Operativo

### macOS

#### 1. .NET 8
```bash
# Con Homebrew
brew install dotnet-sdk-8

# O descargar directamente desde:
# https://dotnet.microsoft.com/download/dotnet/8.0
```

#### 2. MongoDB
```bash
# Con Homebrew
brew tap mongodb/brew
brew install mongodb-community@7.0

# Iniciar automáticamente
brew services start mongodb-community

# Verificar
mongosh --version
```

#### 3. Git (probablemente ya instalado)
```bash
git --version
```

---

### Windows 10/11

#### 1. .NET 8
1. Descargar instalador desde https://dotnet.microsoft.com/download/dotnet/8.0
2. Ejecutar archivo `.exe`
3. Seguir asistente de instalación
4. Verificar: `dotnet --version`

#### 2. MongoDB
1. Descargar desde https://www.mongodb.com/try/download/community
2. Ejecutar instalador `.msi`
3. Seleccionar "Install MongoDB as a Service"
4. MongoDB se iniciará automáticamente en Port 27017

#### 3. MongoDB Tools (Opcional)
```powershell
# Con Chocolatey
choco install mongodb-cli-tools

# O descargar: https://www.mongodb.com/try/download/database-tools
```

---

### Linux (Ubuntu 20.04+)

#### 1. .NET 8
```bash
# Agregar repositorio Microsoft
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Instalar
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

#### 2. MongoDB
```bash
# Importar clave
wget -qO - https://www.mongodb.org/static/pgp/server-7.0.asc | sudo apt-key add -

# Agregar repositorio
echo "deb [ arch=amd64,arm64 ] https://repo.mongodb.org/apt/ubuntu jammy/mongodb-org/7.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-7.0.list

# Instalar
sudo apt-get update
sudo apt-get install -y mongodb-org

# Iniciar
sudo systemctl start mongod
sudo systemctl enable mongod
```

---

## ✅ Verificación de Instalación

### Verificar .NET
```bash
dotnet --version
# Output: 8.0.x o superior
```

### Verificar MongoDB
```bash
mongosh --version
# Output: x.x.x
```

### Verificar conexión MongoDB
```bash
mongosh
# En el prompt
> show databases
> exit
```

### Clonar proyecto y restore
```bash
git clone <repository-url>
cd MillionLuxuryBackend

dotnet restore
# Debe descargar todos los paquetes
```

---

## 🚀 Guía de Instalación Rápida

### macOS
```bash
# 1. Instalar herramientas
brew install dotnet-sdk-8
brew tap mongodb/brew
brew install mongodb-community@7.0

# 2. Iniciar MongoDB
brew services start mongodb-community

# 3. Clonar y ejecutar
git clone <repo>
cd MillionLuxuryBackend
dotnet restore

# 4. Seeder
cd src/MillionLuxury.Seeder
dotnet run

# 5. API
cd ../MillionLuxury.API
dotnet run
```

### Windows
```powershell
# 1. Instalar .NET desde: https://dotnet.microsoft.com/download/dotnet/8.0
# 2. Instalar MongoDB desde: https://www.mongodb.com/try/download/community
#    - Marcar "Install MongoDB as a Service"
#    - Reiniciar

# 3. Clonar y ejecutar (PowerShell)
git clone <repo>
cd MillionLuxuryBackend
dotnet restore

# 4. Seeder
cd src/MillionLuxury.Seeder
dotnet run

# 5. API
cd ../MillionLuxury.API
dotnet run
```

### Linux (Ubuntu)
```bash
# Ver instrucciones arriba

# Luego:
git clone <repo>
cd MillionLuxuryBackend
dotnet restore

# 4. Seeder
cd src/MillionLuxury.Seeder
dotnet run

# 5. API
cd ../MillionLuxury.API
dotnet run
```

---

## 📦 Paquetes NuGet (Se instalan automáticamente)

| Paquete | Versión | Propósito |
|---------|---------|----------|
| MongoDB.Driver | 2.23.1 | Driver oficial de MongoDB |
| Bogus | 35.3.0 | Generador de datos fake |
| NUnit | 4.1.0 | Framework de testing |
| Moq | 4.20.69 | Mocking library |
| Swashbuckle.AspNetCore | 6.4.6 | Swagger/OpenAPI |
| Microsoft.AspNetCore.OpenApi | 8.0.0 | OpenAPI support |

Instalación automática con `dotnet restore`

---

## 🔧 Puertos Utilizados

| Servicio | Puerto | Protocolo |
|----------|--------|-----------|
| API HTTPS | 7076 | HTTPS |
| API HTTP | 5164 | HTTP |
| MongoDB | 27017 | TCP |
| Swagger | 7076/swagger | HTTPS |

---

## 🐛 Troubleshooting Instalación

### .NET no se instala
- Descargar versión correcta para tu SO desde https://dotnet.microsoft.com/download/dotnet/8.0
- En macOS: `brew install dotnet-sdk-8`
- En Windows: Ejecutar como administrador

### MongoDB no inicia
```bash
# macOS
brew services restart mongodb-community

# Linux
sudo systemctl restart mongod

# Windows: Verificar servicio en Servicios
# Inicio > servicios.msc > MongoDB
```

### Puerto 27017 ocupado
```bash
# Encontrar proceso
sudo lsof -i :27017

# Matar proceso
kill -9 <PID>
```

### dotnet restore falla
```bash
# Limpiar caché NuGet
rm -rf ~/.nuget/packages
dotnet nuget locals all --clear

# Reintentar
dotnet restore --verbose
```

---

## 📚 Documentación Útil

- [.NET 8 Docs](https://learn.microsoft.com/en-us/dotnet/)
- [MongoDB Manual](https://docs.mongodb.com/manual/)
- [Mongosh Documentation](https://docs.mongodb.com/mongodb-shell/)
- [MongoDB Driver for C#](https://www.mongodb.com/docs/drivers/csharp/)

---

## 💡 Notas Importantes

1. **MongoDB debe estar corriendo** antes de iniciar la API
2. **Puerto 27017** debe estar disponible
3. **Firewall** debe permitir MongoDB (generalmente local)
4. **Primer build** descargará muchos paquetes (~200MB)

---

## ✨ Una vez completada la instalación

```bash
# Verificar que todo funciona
dotnet build

# Ejecutar tests
dotnet test

# Ejecutar seeder
cd src/MillionLuxury.Seeder && dotnet run

# Iniciar API
cd ../MillionLuxury.API && dotnet run

# Acceder a
https://localhost:7076/swagger/index.html
```

---

**¿Necesitas ayuda?** Contacta a: crios@millionluxury.com
