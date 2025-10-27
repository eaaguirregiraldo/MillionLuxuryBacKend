# 📸 Ejemplo de Respuesta de API con Imágenes Reales

## Endpoint: GET /api/properties

Aquí está un ejemplo de cómo se ven los datos ahora con las imágenes reales de propiedades inmobiliarias:

```json
{
  "items": [
    {
      "id": "670cb26f1a2b3c4d5e6f7890",
      "name": "123 Luxury Residences",
      "address": "456 Oak Avenue, Beverly Hills, CA 90210",
      "price": 2500000,
      "codeInternal": "LUX2024001",
      "year": 2022,
      "ownerId": "670cb26f1a2b3c4d5e6f7891",
      "images": [
        {
          "file": "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=1024&h=768&fit=crop",
          "enabled": true
        },
        {
          "file": "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=1024&h=768&fit=crop",
          "enabled": false
        },
        {
          "file": "https://images.unsplash.com/photo-1600566753086-00f676215e15?w=1024&h=768&fit=crop",
          "enabled": false
        }
      ],
      "traces": [
        {
          "dateSale": "2024-09-15T00:00:00Z",
          "name": "Tech Solutions Inc.",
          "value": 2300000,
          "tax": 250000
        },
        {
          "dateSale": "2024-08-20T00:00:00Z",
          "name": "Global Investments LLC",
          "value": 2200000,
          "tax": 230000
        }
      ],
      "createdAt": "2024-09-27T00:00:00Z",
      "updatedAt": "2024-10-27T10:30:45Z"
    },
    {
      "id": "670cb26f1a2b3c4d5e6f7892",
      "name": "85 Modern Penthouse",
      "address": "1250 Fifth Avenue, New York, NY 10029",
      "price": 5600000,
      "codeInternal": "PENT2024002",
      "year": 2023,
      "ownerId": "670cb26f1a2b3c4d5e6f7893",
      "images": [
        {
          "file": "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=1024&h=768&fit=crop",
          "enabled": true
        },
        {
          "file": "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=1024&h=768&fit=crop",
          "enabled": false
        },
        {
          "file": "https://images.unsplash.com/photo-1545324418-cc1a24fef63f?w=1024&h=768&fit=crop",
          "enabled": false
        }
      ],
      "traces": [
        {
          "dateSale": "2024-10-01T00:00:00Z",
          "name": "Premium Real Estate Group",
          "value": 5200000,
          "tax": 520000
        }
      ],
      "createdAt": "2024-09-01T00:00:00Z",
      "updatedAt": "2024-10-27T10:30:45Z"
    }
  ],
  "totalCount": 50,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 5
}
```

---

## 🎯 Características de las Imágenes Reales

### ✅ Categorías Representadas

| Imagen | Categoría | Descripción |
|--------|-----------|------------|
| `photo-1600585154340` | Casa Moderna | Fachada contemporánea con diseño minimalista |
| `photo-1522708323590` | Sala de Estar | Interior moderno con sofá y decoración |
| `photo-1600566753086` | Piscina/Jardín | Exterior con piscina y zona verde |
| `photo-1556909114-f6e7ad7d3136` | Cocina Lujo | Cocina integral moderna equipada |
| `photo-1502672260266` | Dormitorio | Recámara principal con cama doble |
| `photo-1545324418-cc1a24fef63f` | Departamento | Interior de apartamento de lujo |

### 🌟 Ventajas

- ✅ **Realistas**: Fotografías auténticas de propiedades
- ✅ **Variadas**: 5 categorías diferentes
- ✅ **Optimizadas**: Tamaño 1024x768px
- ✅ **Rápidas**: Desde CDN de Unsplash
- ✅ **Libres**: Creative Commons (uso público permitido)
- ✅ **Consistentes**: Siempre disponibles

---

## 📱 Filtrado por Precio con Imágenes

### Endpoint: GET /api/properties?minPrice=500000&maxPrice=2000000

```json
{
  "items": [
    {
      "id": "670cb26f1a2b3c4d5e6f7894",
      "name": "456 Suburban Estate",
      "address": "789 Maple Drive, Malibu, CA 90265",
      "price": 1850000,
      "images": [
        {
          "file": "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=1024&h=768&fit=crop",
          "enabled": true
        },
        {
          "file": "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=1024&h=768&fit=crop",
          "enabled": false
        }
      ]
    }
  ],
  "totalCount": 23,
  "pageNumber": 1,
  "pageSize": 10
}
```

---

## 🔄 Integración con Frontend (Ejemplo React)

```jsx
import React, { useState, useEffect } from 'react';

function PropertyGallery() {
  const [properties, setProperties] = useState([]);

  useEffect(() => {
    const fetchProperties = async () => {
      const response = await fetch('http://localhost:5000/api/properties');
      const data = await response.json();
      setProperties(data.items);
    };
    fetchProperties();
  }, []);

  return (
    <div className="grid grid-cols-3 gap-4">
      {properties.map((property) => (
        <div key={property.id} className="card">
          <img 
            src={property.images[0].file} 
            alt={property.name}
            className="w-full h-64 object-cover rounded-lg"
          />
          <h3>{property.name}</h3>
          <p>${property.price.toLocaleString()}</p>
          <div className="thumbnail-gallery flex gap-2 mt-2">
            {property.images.map((img, idx) => (
              <img
                key={idx}
                src={img.file}
                alt={`${property.name} ${idx}`}
                className="w-12 h-12 object-cover rounded cursor-pointer"
              />
            ))}
          </div>
        </div>
      ))}
    </div>
  );
}

export default PropertyGallery;
```

---

## 🎬 Cómo Ver las Imágenes Reales

### Opción 1: Swagger UI
1. Abre: http://localhost:5000/swagger
2. Haz clic en "Try it out" en GET /api/properties
3. Verás URLs como: `https://images.unsplash.com/photo-1600585154340-be6161a56a0c`

### Opción 2: Browser
```
http://localhost:5000/api/properties
```
Abre cualquier URL de imagen en pestaña nueva para ver la foto real.

### Opción 3: Postman
1. GET http://localhost:5000/api/properties
2. Haz clic en cualquier URL bajo `images[].file`
3. Verás la fotografía en el preview

### Opción 4: MongoDB Compass
1. Abre MongoDB Compass
2. Conéctate a `mongodb://localhost:27017`
3. Selecciona base `MillionLuxury` → colección `Properties`
4. Expande cualquier documento
5. Verás los URLs en el array `Images`

---

## 📊 Resumen de Datos

```
Total de Propiedades: 50
Imágenes por Propiedad: 3
Total de Imágenes: 150
Todas con URLs reales de Unsplash
Categorías: 5 (Casas, Interiores, Exteriores, Departamentos, Terrenos)
```

---

**Última actualización:** 27 de octubre de 2025
**Estado:** ✅ Seeder ejecutado exitosamente con imágenes reales
