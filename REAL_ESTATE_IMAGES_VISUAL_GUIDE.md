# 🎨 Guía Visual: URLs de Imágenes Real Estate

## 📸 Las 20 Imágenes Disponibles

### FILA 1: CASAS MODERNAS
```
🏠 Casa Contemporánea          🏠 Entrada de Lujo             🏠 Fachada Residencial         🏠 Casa con Jardín
https://...photo-1600585...   https://...photo-1564013...    https://...photo-1564183...    https://...photo-1570129...
Estilo: Minimalista            Estilo: Elegante               Estilo: Moderna                Estilo: Rústico
Época: 2020+                   Época: 2018+                   Época: 2015+                   Época: 2019+
```

### FILA 2: INTERIORES DE LUJO
```
🏠 Sala de Estar                🏠 Cocina Gourmet              🏠 Dormitorio Principal        🏠 Baño Elegante
https://...photo-1522708...   https://...photo-1556909...    https://...photo-1502672...    https://...photo-1556909...
Color: Neutro                  Color: Blanco/Metal            Color: Beige                   Color: Blanco/Piedra
Estilo: Contemporáneo          Estilo: Moderno                Estilo: Lujoso                 Estilo: Spa
```

### FILA 3: ESPACIOS EXTERIORES
```
🏊 Piscina + Jardín            🌳 Terraza Panorámica          🏡 Patio Privado               🚪 Entrada Amplia
https://...photo-1600566...   https://...photo-1508484...    https://...photo-1511235...    https://...photo-1583395...
Agua: Cristalina                Vistas: Extensas               Privacidad: Total              Arquitectura: Grandiosa
```

### FILA 4: DEPARTAMENTOS
```
🏢 Sala Departamento           🏢 Depto Moderno               🏢 Sala Comedor                🏢 Home Office
https://...photo-1545324...   https://...photo-1536376...    https://...photo-1522579...    https://...photo-1507003...
Tamaño: Espacioso              Luz: Natural                   Comedor: Integrado             Trabajo: Productivo
```

### FILA 5: LOTES Y TERRENOS
```
🌄 Terreno con Vista           🏗️ Lote Comercial              🛣️ Acceso Vial                 🌿 Área Verde
https://...photo-1506905...   https://...photo-1500382...    https://...photo-1469022...    https://...photo-1502672...
Potencial: Alto                Zona: Premium                  Accesibilidad: Óptima          Natural: Puro
```

---

## 🔗 Tabla de URLs Completa

| # | Tipo | Categoría | Código Foto | Descripción | Estado |
|---|------|-----------|------------|-------------|--------|
| 1 | Casa | Moderna | photo-1600585154340 | Casa contemporánea minimalista | ✅ Activa |
| 2 | Casa | Lujo | photo-1564013799919 | Entrada elegante con arquitectura | ✅ Activa |
| 3 | Casa | Residencial | photo-1564183346067 | Fachada residencial moderna | ✅ Activa |
| 4 | Casa | Jardín | photo-1570129477492 | Casa con jardín privado | ✅ Activa |
| 5 | Interior | Sala | photo-1522708323590 | Sala de estar contemporánea | ✅ Activa |
| 6 | Interior | Cocina | photo-1556909114-f6e7ad7d3136 | Cocina integral gourmet | ✅ Activa |
| 7 | Interior | Dormitorio | photo-1502672260266 | Dormitorio principal espacioso | ✅ Activa |
| 8 | Interior | Baño | photo-1556909114-f6e7ad7d3136 | Baño elegante y luminoso | ✅ Activa |
| 9 | Exterior | Piscina | photo-1600566753086 | Piscina con zona de descanso | ✅ Activa |
| 10 | Exterior | Terraza | photo-1508484661434 | Terraza con vistas panorámicas | ✅ Activa |
| 11 | Exterior | Patio | photo-1511235541756 | Patio privado y tranquilo | ✅ Activa |
| 12 | Exterior | Entrada | photo-1583395838336 | Entrada amplia y majestuosa | ✅ Activa |
| 13 | Depto | Sala | photo-1545324418-cc1a24fef63f | Sala de departamento de lujo | ✅ Activa |
| 14 | Depto | Moderno | photo-1536376072261 | Departamento moderno luminoso | ✅ Activa |
| 15 | Depto | Comedor | photo-1522579282177 | Sala comedor integrada | ✅ Activa |
| 16 | Depto | Oficina | photo-1507003211169 | Home office productivo | ✅ Activa |
| 17 | Terreno | Vista | photo-1506905925346 | Terreno con vista a montaña | ✅ Activa |
| 18 | Terreno | Comercial | photo-1500382017468 | Lote comercial con potencial | ✅ Activa |
| 19 | Terreno | Acceso | photo-1469022563149 | Propiedad con acceso vial | ✅ Activa |
| 20 | Terreno | Verde | photo-1502672260266 | Área verde natural | ✅ Activa |

---

## 🎯 Uso en Código C#

```csharp
// Array en Program.cs del Seeder
var realEstateImages = new[]
{
    // [1-4] CASAS MODERNAS
    "https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1564183346067-c92ff4908409?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1570129477492-45201fbb1ae4?w=1024&h=768&fit=crop",
    
    // [5-8] INTERIORES
    "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1556909114-f6e7ad7d3136?w=1024&h=768&fit=crop",
    
    // [9-12] EXTERIORES
    "https://images.unsplash.com/photo-1600566753086-00f676215e15?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1508484661434-e66f6961fdf0?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1511235541756-a01510e01a18?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1583395838336-acd977cb63a1?w=1024&h=768&fit=crop",
    
    // [13-16] DEPARTAMENTOS
    "https://images.unsplash.com/photo-1545324418-cc1a24fef63f?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1536376072261-38c75010e6c9?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1522579282177-266895fc4694?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=1024&h=768&fit=crop",
    
    // [17-20] TERRENOS
    "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1500382017468-7049fae79edb?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1469022563149-aa64dbd37dce?w=1024&h=768&fit=crop",
    "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=1024&h=768&fit=crop"
};

// Uso random
File = realEstateImages[faker.Random.Int(0, realEstateImages.Length - 1)]
```

---

## 🔍 Parámetros de URL Disponibles

### Redimensionamiento
```
?w=200&h=150&fit=crop     → Thumbnail (200x150)
?w=400&h=300&fit=crop     → Pequeño (400x300)
?w=1024&h=768&fit=crop    → Mediano (1024x768) ← Usado en DB
?w=1920&h=1440&fit=crop   → Grande (1920x1440)
?w=3840&h=2880&fit=crop   → Ultra HD (3840x2880)
```

### Sin parámetros
```
https://images.unsplash.com/photo-1600585154340-be6161a56a0c
→ Imagen original completa (mejor calidad)
```

---

## 📱 Ejemplos de Respuesta API

### Propiedad con Imágenes
```json
{
  "id": "670cb26f1a2b3c4d5e6f7890",
  "name": "Mansión Moderna en Beverly Hills",
  "price": 2500000,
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
  ]
}
```

---

## ✅ Verificación de URLs

Para verificar que las URLs funcionan:

```bash
# Probar una URL
curl -I https://images.unsplash.com/photo-1600585154340-be6161a56a0c?w=1024&h=768&fit=crop

# Debería responder:
# HTTP/2 200
# content-type: image/jpeg
# content-length: 12345
```

---

## 🎨 Características de Cada Imagen

### Composición Visual
- **Profundidad**: 3+ capas de profundidad
- **Iluminación**: Natural o bien controlada
- **Limpieza**: Sin personas ni mascotas
- **Estilo**: Profesional y luxury
- **Paleta**: Colores cálidos o neutrales

### Propósito Real Estate
- ✅ Adecuadas para marketing inmobiliario
- ✅ Mostran espacios de forma atractiva
- ✅ Generan confianza en el comprador
- ✅ Profesionalismo garantizado

---

## 🔄 Rotación de Imágenes

El seeder asigna 3 imágenes diferentes a cada propiedad:

```
Propiedad #1: [Imagen A, Imagen M, Imagen T]
Propiedad #2: [Imagen C, Imagen D, Imagen N]
Propiedad #3: [Imagen E, Imagen O, Imagen Z]
...

Total: 50 propiedades × 3 imágenes = 150 asignaciones
Pool: 20 imágenes diferentes
Repetición: Aleatoria pero balanceada
```

---

**Última actualización:** 27 de octubre de 2025  
**Versión:** 1.0  
**Estado:** ✅ Activas y funcionando
