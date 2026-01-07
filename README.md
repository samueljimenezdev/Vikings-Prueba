# Vikings Valhalla API

API RESTful para gestión de vikingos y su entrada al Valhalla.

## Arquitectura

### Arquitectura en Capas
- **Capa de Presentación**: Controllers (VikingsController) - Maneja requests HTTP, validación, respuestas
- **Capa de Negocio**: Services (VikingsService) - Lógica de clasificación, cálculo de puntajes, reglas de negocio
- **Capa de Datos**: Repository (VikingsRepository) - Operaciones CRUD, almacenamiento en memoria

### Principios Aplicados
- **SOLID**: Separación de responsabilidades, inyección de dependencias
- **DRY**: Código reutilizable, métodos comunes
- **KISS**: Implementación simple y directa
- **Clean Code**: Nombres descriptivos, comentarios útiles

### Puntos de Entrada
- **Base URL**: `http://localhost:5169`
- **Swagger UI**: `http://localhost:5169/swagger/index.html` (para documentación interactiva)
- **Health Check**: Implementado básico en el controlador

## Modelo Viking

```csharp
{
  "id": 1,
  "nombre": "string",
  "numeroBatallasGanadas": 0,
  "aniosServicio": 0,
  "sacrificiosADioses": false,
  "hazañaEspecial": false,
  "armaFavorita": "string",
  "nivelHonor": 0, // 0=Bajo, 1=Medio, 2=Alto
  "causaMuerteGloriosa": "string",
  "categoria": "string", // Calculado
  "puntajeTotal": 0, // Calculado
  "aprobado": false // Calculado
}
```

## Clasificación de Vikingos

**Fórmula de Puntaje:**
```
PuntajeTotal = NumeroBatallasGanadas * 2 + (AniosServicio * 5) + (SacrificiosADioses ? 50 : 0) + (HazañaEspecial ? 100 : 0)
```

**Categorías:**
- **Campeón del Valhalla**: PuntajeTotal > 300 y NumeroBatallasGanadas > 80 (✓ Aprobado)
- **Héroe Legendario**: 200 ≤ PuntajeTotal ≤ 300 y SacrificiosADioses = true (✓ Aprobado)
- **Guerrero Valiente**: 100 ≤ PuntajeTotal ≤ 200 y NumeroBatallasGanadas ≥ 30
- **Veterano Valeroso**: AniosServicio ≥ 20 o HazañaEspecial = true
- **Destino Desconocido**: No cumple ninguna condición

## Endpoints

### GET /api/vikings
Obtiene todos los vikingos con clasificación calculada.

### GET /api/vikings/{id}
Obtiene un vikingo específico por ID.

### POST /api/vikings
Crea un nuevo vikingo.

**Body ejemplo:**
```json
{
  "nombre": "Ragnar Lothbrok",
  "numeroBatallasGanadas": 95,
  "aniosServicio": 25,
  "sacrificiosADioses": true,
  "hazañaEspecial": true,
  "armaFavorita": "Hacha",
  "nivelHonor": 2,
  "causaMuerteGloriosa": "Batalla en campo abierto"
}
```

### PUT /api/vikings/{id}
Actualiza un vikingo existente.

### DELETE /api/vikings/{id}
Elimina un vikingo.

## Datos de Prueba

La API incluye 5 vikingos precargados:
1. Ragnar Lothbrok - Campeón del Valhalla
2. Lagertha - Héroe Legendario
3. Bjorn Ironside - Guerrero Valiente
4. Floki - Veterano Valeroso
5. Rollo - Destino Desconocido

## Ejecutar el Proyecto
### Prerrequisitos
- .NET 10 SDK
- Puerto 5169 disponible

### Instrucciones de Uso
1. **Clonar/Descargar** el proyecto
2. **Navegar** al directorio `VikingsValhalla`
3. **Ejecutar** `dotnet run`
4. **Verificar** que la API responde en `http://localhost:5169/api/vikings`
5. **Probar** con Postman o navegador

### Configuración
- **Puerto**: Configurado en `Properties/launchSettings.json`
- **CORS**: Habilitado para `http://localhost:5066` (frontend)
- **Logging**: Configurado para mostrar mensajes de aprobación
```bash
dotnet run
```

La API estará disponible en: `https://localhost:5001`

## Probar con Postman

Importa la colección `VikingsValhalla.postman_collection.json` en Postman. Incluye ejemplos para:
- Obtener todos los vikingos
- Obtener vikingo por ID
- Crear vikingos en cada categoría
- Actualizar vikingo
- Eliminar vikingo

## Configuración y Despliegue

### Variables de Entorno
- **ASPNETCORE_ENVIRONMENT**: Development/Production
- **ASPNETCORE_URLS**: URLs de escucha (por defecto http://localhost:5169)

### CORS
Configurado para permitir requests desde `http://localhost:5066` (frontend).
En producción, actualizar las URLs permitidas.

### Logging
- **Aprobaciones**: Mensajes especiales cuando un vikingo es aprobado
- **Errores**: Capturados con try-catch en todas las capas
- **Niveles**: Information, Warning, Error

### Despliegue
```bash
dotnet publish -c Release
```
Desplegar los archivos publicados en IIS, Azure, o contenedor.

## Mensaje Especial

Cuando un vikingo tiene `Aprobado = true`, se registra en logs:
```
¡{Nombre} está listo para el banquete en Valhalla! Categoría: {Categoria}
```