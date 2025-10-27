# API Documentation - Million Luxury Backend

## Base URL
```
https://localhost:7076
```

## Authentication
No requiere autenticación (v1.0)

## Response Format
Todas las respuestas usan JSON

---

## Endpoints

### 📦 Properties

#### GET /api/properties
Obtiene una lista paginada de propiedades con filtros opcionales.

**Query Parameters:**
| Parámetro | Tipo | Default | Descripción |
|-----------|------|---------|-------------|
| name | string | null | Búsqueda parcial en el nombre |
| address | string | null | Búsqueda parcial en la dirección |
| minPrice | decimal | null | Precio mínimo |
| maxPrice | decimal | null | Precio máximo |
| page | int | 1 | Número de página |
| pageSize | int | 10 | Elementos por página |

**Ejemplo de Request:**
```bash
GET /api/properties?name=Luxury&minPrice=100000&maxPrice=500000&page=1&pageSize=10
```

**Response (200 OK):**
```json
{
  "items": [
    {
      "id": "507f1f77bcf86cd799439011",
      "name": "123 Luxury Property",
      "address": "123 Main St, New York, NY 10001",
      "price": 250000,
      "codeInternal": "LUX-2024-001",
      "year": 2023,
      "ownerId": "507f1f77bcf86cd799439012",
      "image": {
        "id": "507f1f77bcf86cd799439013",
        "file": "https://picsum.photos/1024/768",
        "enabled": true
      },
      "createdAt": "2024-01-15T10:30:00Z",
      "updatedAt": "2024-01-15T10:30:00Z"
    }
  ],
  "total": 45,
  "page": 1,
  "pageSize": 10,
  "totalPages": 5
}
```

**Response (400 Bad Request):**
```json
{
  "message": "Invalid filter parameters"
}
```

---

#### GET /api/properties/{id}
Obtiene una propiedad específica por su ID.

**Path Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | string | ID de la propiedad (MongoDB ObjectId) |

**Ejemplo de Request:**
```bash
GET /api/properties/507f1f77bcf86cd799439011
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439011",
  "name": "123 Luxury Property",
  "address": "123 Main St, New York, NY 10001",
  "price": 250000,
  "codeInternal": "LUX-2024-001",
  "year": 2023,
  "ownerId": "507f1f77bcf86cd799439012",
  "image": {
    "id": "507f1f77bcf86cd799439013",
    "file": "https://picsum.photos/1024/768",
    "enabled": true
  },
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Property not found"
}
```

---

#### DELETE /api/properties/{id}
Elimina una propiedad.

**Path Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | string | ID de la propiedad |

**Ejemplo de Request:**
```bash
DELETE /api/properties/507f1f77bcf86cd799439011
```

**Response (204 No Content):**
```
(sin cuerpo)
```

**Response (404 Not Found):**
```json
{
  "message": "Property not found"
}
```

---

### 👤 Owners

#### GET /api/owners
Obtiene la lista de todos los propietarios.

**Ejemplo de Request:**
```bash
GET /api/owners
```

**Response (200 OK):**
```json
[
  {
    "id": "507f1f77bcf86cd799439012",
    "name": "John Doe",
    "address": "456 Oak Ave, Los Angeles, CA 90001",
    "photo": "https://picsum.photos/400/400",
    "birthday": "1980-05-15T00:00:00Z",
    "createdAt": "2024-01-10T08:00:00Z"
  },
  {
    "id": "507f1f77bcf86cd799439013",
    "name": "Jane Smith",
    "address": "789 Pine St, Chicago, IL 60601",
    "photo": "https://picsum.photos/400/400",
    "birthday": "1985-03-20T00:00:00Z",
    "createdAt": "2024-01-11T09:15:00Z"
  }
]
```

---

#### GET /api/owners/{id}
Obtiene un propietario específico.

**Path Parameters:**
| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| id | string | ID del propietario |

**Ejemplo de Request:**
```bash
GET /api/owners/507f1f77bcf86cd799439012
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439012",
  "name": "John Doe",
  "address": "456 Oak Ave, Los Angeles, CA 90001",
  "photo": "https://picsum.photos/400/400",
  "birthday": "1980-05-15T00:00:00Z",
  "createdAt": "2024-01-10T08:00:00Z"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Owner not found"
}
```

---

## Error Responses

### 400 Bad Request
```json
{
  "message": "Invalid request parameters"
}
```

### 404 Not Found
```json
{
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while processing your request"
}
```

---

## Examples con cURL

### Obtener propiedades con filtros
```bash
curl -X GET "https://localhost:7076/api/properties?name=Luxury&minPrice=100000&maxPrice=500000&page=1&pageSize=10" \
  -H "accept: application/json"
```

### Obtener propiedad por ID
```bash
curl -X GET "https://localhost:7076/api/properties/507f1f77bcf86cd799439011" \
  -H "accept: application/json"
```

### Eliminar propiedad
```bash
curl -X DELETE "https://localhost:7076/api/properties/507f1f77bcf86cd799439011" \
  -H "accept: */*"
```

### Obtener todos los propietarios
```bash
curl -X GET "https://localhost:7076/api/owners" \
  -H "accept: application/json"
```

### Obtener propietario por ID
```bash
curl -X GET "https://localhost:7076/api/owners/507f1f77bcf86cd799439012" \
  -H "accept: application/json"
```

---

## Rate Limiting
No está implementado en v1.0

## Versionado
API v1.0

---

## Notas

- Los ObjectIds de MongoDB se devuelven como strings en JSON
- Las fechas se devuelven en formato ISO 8601 UTC
- Solo la primera imagen habilitada de cada propiedad se retorna
- La paginación comienza en página 1
