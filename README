# 📊 Sistema ETL - Análisis de Opiniones

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-CC2927?style=flat-square&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green.svg?style=flat-square)](LICENSE)
[![Status](https://img.shields.io/badge/Status-Production_Ready-success?style=flat-square)]()

> Sistema completo de **ETL** (Extract, Transform, Load) para análisis de opiniones de clientes con **Data Warehouse dimensional** y **API REST**.

---

## 🎯 **Descripción del Proyecto**

Sistema empresarial que implementa un proceso ETL completo para extraer, transformar y cargar opiniones de clientes desde múltiples fuentes hacia un Data Warehouse dimensional. Expone los datos mediante una API REST para consumo en herramientas de visualización como Power BI.

### **Características Principales**

✅ **Worker Service** automatizado que ejecuta ETL cada 1 hora  
✅ **3 fuentes de datos**: CSV, Base de Datos, API/Redes Sociales  
✅ **Data Warehouse** con modelo dimensional (Star Schema)  
✅ **API REST** con 7 endpoints para consulta de datos  
✅ **Clean Architecture** con separación de responsabilidades  
✅ **Logging profesional** con Serilog  

---

## 🏗️ **Arquitectura**

### **Clean Architecture - 4 Capas**

```
┌─────────────────────────────────────────────────┐
│  PRESENTATION LAYER                             │
│  ├─ AnalisisOpiniones.WksLoadDwh (Worker)       │
│  └─ AnalisiOpiones.Api (REST API)               │
└─────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────┐
│  PERSISTENCE LAYER                              │
│  ├─ CsvExtractor                                │
│  ├─ DatabaseExtractor                           │
│  ├─ SocialMediaExtractor                        │
│  └─ DwhLoader                                   │
└─────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────┐
│  APPLICATION LAYER                              │
│  └─ IExtractor<T> (Interface)                   │
└─────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────┐
│  DOMAIN LAYER                                   │
│  ├─ OpinioneCsv, OpinionDb, OpinionApi          │
│  ├─ Dim_* (Dimensiones)                         │
│  └─ Fact_Opiniones                              │
└─────────────────────────────────────────────────┘
```

### **Flujo de Datos**

```
┌──────────────┐
│   CSV Files  │────┐
└──────────────┘    │
                    ↓
┌──────────────┐    ┌─────────────┐    ┌──────────────┐    ┌──────────────┐
│  Database    │───→│ Worker ETL  │───→│ Data Warehouse│───→│   API REST   │
│  (Encuestas) │    │  Service    │    │ (Star Schema) │    │  (Swagger)   │
└──────────────┘    └─────────────┘    └──────────────┘    └──────────────┘
                    ↑                                              ↓
┌──────────────┐    │                                        ┌──────────────┐
│ Comentarios  │────┘                                        │  Power BI    │
│   Sociales   │                                             │    Excel     │
└──────────────┘                                             │   Tableau    │
                                                             └──────────────┘
```

---

## 🚀 **Tecnologías Utilizadas**

| Categoría | Tecnología | Versión | Propósito |
|-----------|-----------|---------|-----------|
| **Runtime** | .NET | 8.0 | Framework principal |
| **Base de Datos** | SQL Server | 2019+ | Almacenamiento OLTP y OLAP |
| **ORM** | Dapper | 2.1.35 | Acceso a datos de alto rendimiento |
| **CSV** | CsvHelper | 30.0.1 | Procesamiento de archivos CSV |
| **Logging** | Serilog | 3.1.1 | Registro estructurado de eventos |
| **API** | ASP.NET Core | 8.0 | API REST |
| **Documentación API** | Swagger/OpenAPI | 6.5.0 | Documentación interactiva |
| **DI Container** | Microsoft.Extensions.DI | 8.0 | Inyección de dependencias |

---

## 📊 **Modelo de Datos**

### **Data Warehouse - Star Schema**

```
                    ┌─────────────┐
                    │ Dim_Tiempo  │
                    │  (284 reg)  │
                    └─────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
┌───────────────┐  ┌──────────────┐  ┌──────────────┐
│ Dim_Producto  │  │     FACT     │  │ Dim_Cliente  │
│  (403 reg)    │──│  Opiniones   │──│  (530 reg)   │
└───────────────┘  │  (836 reg)   │  └──────────────┘
                   └──────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
┌───────────────┐  ┌──────────────┐  ┌──────────────┐
│  Dim_Fuente   │  │              │  │Dim_Clasific. │
│   (5 reg)     │  │              │  │   (6 reg)    │
└───────────────┘  └──────────────┘  └──────────────┘
```

### **Métricas del Proyecto**

- 📈 **836 opiniones** procesadas
- 🎯 **Promedio satisfacción**: 3.15 / 5.00
- 😊 **Opiniones positivas**: 283 (33.85%)
- 😐 **Opiniones neutras**: 327 (39.11%)
- 😞 **Opiniones negativas**: 226 (27.03%)
- 📦 **403 productos** únicos
- 👥 **530 clientes** únicos
- 📅 **13 meses** de datos (Sep 2024 - Sep 2025)

---

## 📁 **Estructura del Proyecto**

```
AnalisiOpiniones/
│
├── AnalisiOpiniones.Domain/           # Entidades de dominio
│   ├── Entities/
│   │   ├── Csv/
│   │   │   └── OpinioneCsv.cs
│   │   ├── Db/
│   │   │   └── OpinionDb.cs
│   │   ├── Api/
│   │   │   └── OpinionApi.cs
│   │   └── DataWareHouse/
│   │       ├── Dim_Tiempo.cs
│   │       ├── Dim_Producto.cs
│   │       ├── Dim_Cliente.cs
│   │       ├── Dim_Fuente.cs
│   │       ├── Dim_Clasificacion.cs
│   │       └── Fact_Opiniones.cs
│   └── AnalisiOpiniones.Domain.csproj
│
├── AnalisiOpiniones.Application/      # Interfaces y contratos
│   ├── Interfaces/
│   │   └── IExtractor.cs
│   └── AnalisiOpiniones.Application.csproj
│
├── AnalisiOpniones.Persistence/       # Implementaciones
│   ├── CvExtractors/
│   │   └── CsvExtractor.cs
│   ├── DbExtractors/
│   │   └── DatabaseExtractor.cs
│   ├── SocialExtractors/
│   │   └── SocialMediaExtractor.cs
│   └── DataLoader/
│       └── DwhLoader.cs
│
├── AnalisisOpiniones.WksLoadDwh/      # Worker Service ETL
│   ├── Worker.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── AnalisiOpiones.Api/                # API REST
│   ├── Controllers/
│   │   └── OpinionesController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── README.md
├── .gitignore
└── AnalisiOpiniones.sln
```

---

## 🔧 **Instalación y Configuración**

### **Prerrequisitos**

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server 2019+](https://www.microsoft.com/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

### **1. Clonar el Repositorio**

```bash
git clone https://github.com/eudyyuniorramires/analisis-opiniones-etl.git
cd analisis-opiniones-etl
```

### **2. Configurar Base de Datos**

Ejecutar scripts SQL en orden:

```sql
-- 1. Crear base de datos OLTP
CREATE DATABASE Sistema_Analisis;

-- 2. Crear tablas de origen (ver /Database/OLTP/)
USE Sistema_Analisis;
-- Ejecutar scripts de creación de tablas

-- 3. Crear base de datos OLAP (Data Warehouse)
CREATE DATABASE OpinionAnalyticsDWH;

-- 4. Crear modelo dimensional (ver /Database/OLAP/)
USE OpinionAnalyticsDWH;
-- Ejecutar scripts de dimensiones y hechos
```

### **3. Configurar Connection Strings**

**Worker Service:** `AnalisisOpiniones.WksLoadDwh/appsettings.json`

```json
{
  "DataSources": {
    "CsvPath": "C:/Data/opiniones.csv",
    "DatabaseConnection": "Server=localhost;Database=Sistema_Analisis;Integrated Security=true;TrustServerCertificate=true;"
  },
  "DataWarehouse": {
    "ConnectionString": "Server=localhost;Database=OpinionAnalyticsDWH;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

**API REST:** `AnalisiOpiones.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DataWarehouse": "Server=localhost;Database=OpinionAnalyticsDWH;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### **4. Restaurar Paquetes**

```bash
dotnet restore
```

### **5. Compilar Solución**

```bash
dotnet build
```

---

## ▶️ **Ejecución**

### **Opción 1: Worker Service (ETL)**

```bash
cd AnalisisOpiniones.WksLoadDwh
dotnet run
```

**Salida esperada:**

```
[03:51:58 INF] ====== INICIANDO PROCESO ETL ======
[03:51:58 INF] FASE 1: EXTRACCIÓN
[03:51:59 INF] Se extrajeron 500 opiniones de la tabla Encuestas
[03:51:59 INF] Se extrajeron 336 comentarios de redes sociales
[03:51:59 INF] FASE 2 y 3: TRANSFORMACIÓN Y CARGA
[03:52:01 INF] Carga al Data Warehouse completada. Total: 836 opiniones
[03:52:01 INF] ====== PROCESO ETL COMPLETADO EXITOSAMENTE ======
[03:52:01 INF] Próxima ejecución en 1 hora...
```

### **Opción 2: API REST**

```bash
cd AnalisiOpiones.Api
dotnet run
```

Abrir navegador en: `http://localhost:5299/swagger`

---

## 📡 **Endpoints API**

### **Base URL:** `http://localhost:5299`

| Método | Endpoint | Descripción | Ejemplo |
|--------|----------|-------------|---------|
| `GET` | `/api/opiniones` | Todas las opiniones (836) | [Ver](#) |
| `GET` | `/api/opiniones/{id}` | Opinión por ID | `/api/opiniones/835` |
| `GET` | `/api/opiniones/estadisticas` | Estadísticas generales | [Ver ejemplo](#estadísticas) |
| `GET` | `/api/opiniones/por-fuente/{fuente}` | Filtrar por fuente | `/api/opiniones/por-fuente/encuestas` |
| `GET` | `/api/opiniones/por-sentimiento/{sentimiento}` | Filtrar por sentimiento | `/api/opiniones/por-sentimiento/positivo` |
| `GET` | `/api/opiniones/top-productos?top=10` | Top N productos | `/api/opiniones/top-productos?top=5` |
| `GET` | `/api/opiniones/por-mes` | Distribución mensual | [Ver ejemplo](#por-mes) |

### **Ejemplos de Respuesta**

#### **Estadísticas**

**Request:**
```bash
GET http://localhost:5299/api/opiniones/estadisticas
```

**Response:**
```json
{
  "success": true,
  "data": {
    "totalOpiniones": 836,
    "promedioSatisfaccion": 3.15,
    "positivas": 283,
    "neutras": 327,
    "negativas": 226,
    "fechaInicio": "2024-09-01",
    "fechaFin": "2025-09-12",
    "totalProductos": 403,
    "totalClientes": 530
  },
  "timestamp": "2025-11-07T03:52:15Z"
}
```

#### **Por Mes**

**Request:**
```bash
GET http://localhost:5299/api/opiniones/por-mes
```

**Response:**
```json
{
  "success": true,
  "total": 13,
  "data": [
    {
      "año": 2025,
      "mes": 7,
      "nombreMes": "julio",
      "totalOpiniones": 160,
      "promedioSatisfaccion": 3.36,
      "positivas": 58,
      "neutras": 67,
      "negativas": 35
    },
    ...
  ]
}
```

---

## 🔌 **Integración con Power BI**

### **Pasos para conectar:**

1. Abrir **Power BI Desktop**
2. **Obtener datos** → **Web**
3. URL: `http://localhost:5299/api/opiniones`
4. **Cargar** datos
5. Crear visualizaciones

### **Endpoints recomendados para dashboards:**

- **KPIs generales**: `/api/opiniones/estadisticas`
- **Tendencia temporal**: `/api/opiniones/por-mes`
- **Análisis de productos**: `/api/opiniones/top-productos?top=20`
- **Sentimiento**: `/api/opiniones/por-sentimiento/{positivo|neutral|negativo}`

---

## 🧪 **Testing**

### **Probar con cURL**

```bash
# Estadísticas
curl http://localhost:5299/api/opiniones/estadisticas

# Top 5 productos
curl http://localhost:5299/api/opiniones/top-productos?top=5

# Opiniones positivas
curl http://localhost:5299/api/opiniones/por-sentimiento/positivo
```

### **Probar con PowerShell**

```powershell
# Estadísticas
Invoke-RestMethod -Uri "http://localhost:5299/api/opiniones/estadisticas" -Method Get | ConvertTo-Json

# Todas las opiniones
Invoke-RestMethod -Uri "http://localhost:5299/api/opiniones" -Method Get | ConvertTo-Json -Depth 5
```

---

## 📈 **Atributos de Calidad**

### **Rendimiento**

- ✅ Procesamiento paralelo con `Task.WhenAll()`
- ✅ Operaciones asíncronas (async/await)
- ✅ Dapper para queries de alto rendimiento
- ✅ **Resultado:** 836 opiniones en ~2 segundos

### **Escalabilidad**

- ✅ Interfaz genérica `IExtractor<T>`
- ✅ Inyección de dependencias
- ✅ Configuración externalizada
- ✅ **Agregar nueva fuente:** Solo implementar interfaz

### **Seguridad**

- ✅ Credenciales en `appsettings.json`
- ✅ User Secrets para Development
- ✅ Sin credenciales hardcoded
- ⚠️ Recomendado: Azure Key Vault para producción

### **Mantenibilidad**

- ✅ Clean Architecture (4 capas)
- ✅ SOLID Principles
- ✅ Separation of Concerns
- ✅ Logging estructurado con Serilog

---

## 📚 **Documentación Adicional**

- [Diagrama de Arquitectura](docs/architecture-diagram.png)
- [Modelo de Datos](docs/data-model.md)
- [Guía de Contribución](CONTRIBUTING.md)
- [Changelog](CHANGELOG.md)

---

## 🤝 **Contribuciones**

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crear branch para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push al branch (`git push origin feature/AmazingFeature`)
5. Abrir Pull Request

---

## 📝 **Licencia**

Este proyecto está bajo la Licencia MIT. Ver archivo [LICENSE](LICENSE) para más detalles.

---

## 👨‍💻 **Autor**

**Eudy Yunior Ramires**

- GitHub: [@eudyyuniorramires](https://github.com/eudyyuniorramires)
- Email: eudyyuniorramires@example.com
- LinkedIn: [linkedin.com/in/eudyyuniorramires](https://linkedin.com/in/eudyyuniorramires)

---

## 🙏 **Agradecimientos**

- [.NET Foundation](https://dotnetfoundation.org/)
- [Dapper](https://github.com/DapperLib/Dapper)
- [Serilog](https://serilog.net/)
- [CsvHelper](https://joshclose.github.io/CsvHelper/)

---

## 📊 **Estadísticas del Proyecto**

![GitHub repo size](https://img.shields.io/github/repo-size/eudyyuniorramires/analisis-opiniones-etl?style=flat-square)
![GitHub last commit](https://img.shields.io/github/last-commit/eudyyuniorramires/analisis-opiniones-etl?style=flat-square)
![GitHub stars](https://img.shields.io/github/stars/eudyyuniorramires/analisis-opiniones-etl?style=social)

---

<div align="center">

**⭐ Si este proyecto te fue útil, considera darle una estrella ⭐**

Made with ❤️ by [Eudy Yunior Ramires](https://github.com/eudyyuniorramires)

</div>
