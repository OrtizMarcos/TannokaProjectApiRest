# API REST - Conversión de Fechas

Este proyecto es una API REST desarrollada en C# que retorna fechas en distintos formatos.

## Estructura del Proyecto

- **Servicio**: Biblioteca de clases que contiene la lógica de conversión de fechas
  - `Conversiones/FechaService.cs`: Servicio con métodos para convertir fechas
- **WebApi**: Aplicación REST API que expone los endpoints
  - `Controllers/FechaController.cs`: Controlador que utiliza el servicio

## Requisitos Previos

- .NET 6.0 SDK o superior

## Cómo Ejecutar el Proyecto

### Desde la Terminal/CMD
1. Navega a la carpeta WebApi:
   ```
   cd WebApi
   ```
2. Ejecuta el proyecto:
   ```
   dotnet run
   ```

### Desde Visual Studio
1. Abre el archivo `TannokaProjectApiRest.sln` en Visual Studio
2. Establece `WebApi` como proyecto de inicio
3. Presiona F5

## Acceder a la API

Una vez ejecutado, la API estará disponible en:

- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: http://localhost:5000/swagger

## Endpoints Disponibles

- `GET /api/fecha` - Obtiene todas las fechas en distintos formatos
- `GET /api/fecha/corta` - Fecha en formato corto (dd/MM/yyyy)
- `GET /api/fecha/larga` - Fecha en formato largo
- `GET /api/fecha/iso` - Fecha en formato ISO (yyyy-MM-dd)
- `GET /api/fecha/completa` - Fecha completa con hora
- `GET /api/fecha/rfc1123` - Fecha en formato RFC 1123
- `GET /api/fecha/unix` - Fecha en formato Unix timestamp
- `POST /api/fecha/convertir` - Convierte una fecha específica a distintos formatos

## Ejemplo de Uso

```bash
# Obtener todas las fechas
curl http://localhost:5000/api/fecha

# Obtener fecha corta
curl http://localhost:5000/api/fecha/corta

# Convertir una fecha específica
curl -X POST http://localhost:5000/api/fecha/convertir \
  -H "Content-Type: application/json" \
  -d "2024-12-25T10:30:00"
```

