# MongoDB Setup Guide for Million Luxury

## 🔧 Instalación de MongoDB

### macOS

#### Opción 1: Homebrew (Recomendado)
```bash
# 1. Instalar MongoDB Community
brew tap mongodb/brew
brew install mongodb-community

# 2. Iniciar el servicio
brew services start mongodb-community

# 3. Verificar estado
brew services list
```

#### Opción 2: Docker
```bash
# Crear y ejecutar contenedor
docker run --name mongodb -d -p 27017:27017 -v mongodb_data:/data/db mongo:latest

# Para iniciar el contenedor después
docker start mongodb
```

### Windows

#### Opción 1: Instalador oficial
1. Descargar desde: https://www.mongodb.com/try/download/community
2. Ejecutar instalador (.msi)
3. Seleccionar "Install MongoDB as a Service"
4. MongoDB se iniciará automáticamente

#### Opción 2: Chocolatey
```powershell
choco install mongodb
```

### Linux (Ubuntu/Debian)
```bash
# Importar clave GPG
wget -qO - https://www.mongodb.org/static/pgp/server-7.0.asc | sudo apt-key add -

# Agregar repositorio
echo "deb [ arch=amd64,arm64 ] https://repo.mongodb.org/apt/ubuntu focal/mongodb-org/7.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-7.0.list

# Instalar
sudo apt-get update
sudo apt-get install -y mongodb-org

# Iniciar servicio
sudo systemctl start mongod
sudo systemctl enable mongod
```

## 🚀 Verificar Instalación

```bash
# Ver versión
mongo --version
# o
mongosh --version

# Conectar a la base de datos
mongosh

# En el shell de MongoDB
> show dbs
> exit
```

## 🔗 Conexión desde .NET

### Connection String
```
mongodb://localhost:27017
```

### Para MongoDB Atlas (Cloud)
```
mongodb+srv://username:password@cluster.mongodb.net/?retryWrites=true&w=majority
```

## 💾 Gestión de Bases de Datos

### Crear/Ver Bases de Datos
```bash
mongosh

# Ver bases de datos existentes
> show dbs

# Conectar a una base de datos (se crea automáticamente)
> use MillionLuxury

# Ver colecciones
> show collections

# Ver documentos
> db.Owners.find()
> db.Properties.find()
```

### Realizar Backup
```bash
# Backup completo
mongodump --out ./backup

# Backup de una base de datos específica
mongodump --db MillionLuxury --out ./backup
```

### Restaurar Backup
```bash
# Restaurar todo
mongorestore ./backup

# Restaurar base de datos específica
mongorestore --db MillionLuxury ./backup/MillionLuxury
```

## 📊 Queries Útiles en MongoDB

```javascript
// Conectar
mongosh

// Ver propiedades por rango de precio
db.Properties.find({ price: { $gte: 100000, $lte: 500000 } })

// Búsqueda por nombre (case-insensitive)
db.Properties.find({ name: /luxury/i })

// Contar propiedades
db.Properties.countDocuments()

// Contar propietarios
db.Owners.countDocuments()

// Eliminar una propiedad
db.Properties.deleteOne({ _id: ObjectId("...") })

// Actualizar una propiedad
db.Properties.updateOne(
  { _id: ObjectId("...") },
  { $set: { price: 250000 } }
)

// Crear índice en precio para mejor performance
db.Properties.createIndex({ price: 1 })

// Crear índice en nombre para búsquedas
db.Properties.createIndex({ name: "text" })
```

## ⚡ Optimización

### Crear Índices
```bash
mongosh MillionLuxury

# Índice en precio
db.Properties.createIndex({ price: 1 })

# Índice en nombre
db.Properties.createIndex({ name: 1 })

# Índice en dirección
db.Properties.createIndex({ address: 1 })

# Índice compuesto
db.Properties.createIndex({ price: 1, createdAt: -1 })

# Ver índices
db.Properties.getIndexes()
```

## 🐛 Troubleshooting

### MongoDB no se conecta
```bash
# Verificar que el servicio está corriendo
brew services list

# Reiniciar MongoDB
brew services restart mongodb-community

# Ver logs
tail -f /usr/local/var/log/mongodb/mongo.log
```

### Puertos ocupados
MongoDB usa puerto `27017` por defecto.

Para cambiar el puerto:
```bash
mongod --port 27018
```

### Reset de datos
```bash
mongosh

# Eliminar toda la base de datos
db.dropDatabase()

# O solo colecciones específicas
db.Owners.drop()
db.Properties.drop()
```

## 📚 Recursos

- [MongoDB Docs](https://docs.mongodb.com/)
- [MongoDB Compass](https://www.mongodb.com/products/compass) - GUI para MongoDB
- [Mongosh Documentation](https://docs.mongodb.com/mongodb-shell/)

## 💡 Datos de Prueba

Una vez MongoDB está corriendo, ejecutar:

```bash
cd src/MillionLuxury.Seeder
dotnet run
```

Esto poblará la base de datos con:
- 15 propietarios
- 50 propiedades
- 150+ imágenes
- 250+ trazas de transacciones
