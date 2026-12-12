# Microservicios E-Commerce (.NET 8)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-8.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?logo=swagger&logoColor=black)

Backend de E-Commerce desarrollado en **.NET 8** bajo una arquitectura de **Microservicios** y **Clean Architecture**, compuesto por tres APIs independientes con comunicación sincrónica vía HTTP y patrón **Database-per-Service**.

---

## Arquitectura

Cada microservicio está desacoplado en 4 capas (**Domain**, **Application**, **Infrastructure** y **Api**) y cuenta con su propia base de datos en SQL Server:

```mermaid
flowchart LR
    Client["Cliente / Swagger"] --> CustomerAPI["Customer.Api<br/>:7103"]
    Client --> ProductAPI["Product.Api<br/>:7174"]
    Client --> OrderAPI["Order.Api<br/>:7046"]

    OrderAPI -- "HTTP (valida cliente)" --> CustomerAPI
    OrderAPI -- "HTTP (consulta y descuenta stock)" --> ProductAPI

    CustomerAPI --> CustomerDB[("CustomerDB")]
    ProductAPI --> ProductDB[("ProductDB")]
    OrderAPI --> OrderDB[("OrderDB")]
```

### Flujo al crear una orden (`POST /api/order`)
1. `Order.Api` valida el request con **FluentValidation**.
2. Consulta a `Customer.Api` mediante `HttpClient` tipado (`ICustomerService`) para verificar la existencia del cliente.
3. Para cada ítem solicitado, consulta a `Product.Api` (`IProductService`), verifica disponibilidad de stock, calcula subtotales y total, y **actualiza el stock** del producto vía HTTP.
4. Persiste el agregado `Order` junto con sus `OrderItem` en `OrderDB`.

---

## Tecnologías y Patrones Aplicados

- **Framework:** .NET 8 / ASP.NET Core Web API
- **Arquitectura:** Microservicios + Clean Architecture + Database-per-Service
- **Patrones de diseño:** Repository Pattern, Casos de Uso (Use Cases), Aggregate Root (`Order`), DTOs y Dependency Injection
- **Persistencia:** Entity Framework Core 8 + SQL Server (Code First con Migrations)
- **Validaciones:** FluentValidation
- **Mapeo de objetos:** AutoMapper
- **Logging estructurado:** Serilog (salida por consola y archivos rotativos diarios en `Logs/`)
- **Manejo global de errores:** `ExceptionMiddleware` personalizado en cada servicio
- **Documentación interactiva:** Swagger / Swashbuckle (OpenAPI)

---

## Microservicios y Puertos

| Microservicio | Base de datos | URL HTTPS (Swagger) | URL HTTP | Responsabilidad |
|---|---|---|---|---|
| **Customer.Api** | `CustomerDB` | `https://localhost:7103/swagger` | `http://localhost:5229` | Gestión CRUD de clientes |
| **Product.api** | `ProductDB` | `https://localhost:7174/swagger` | `http://localhost:5050` | Gestión CRUD de productos y stock |
| **Order.Api** | `OrderDB` | `https://localhost:7046/swagger` | `http://localhost:5284` | Creación y consulta de órdenes con integración entre servicios |

---

## Endpoints Principales

### Customer.Api (`/api/customer`)
| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/customer` | Lista todos los clientes |
| `GET` | `/api/customer/{id}` | Obtiene un cliente por ID |
| `POST` | `/api/customer` | Crea un nuevo cliente |
| `PUT` | `/api/customer/{id}` | Actualiza un cliente existente |
| `DELETE` | `/api/customer/{id}` | Elimina un cliente |

### Product.Api (`/api/product`)
| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/product` | Lista todos los productos |
| `GET` | `/api/product/{id}` | Obtiene un producto por ID |
| `POST` | `/api/product` | Crea un nuevo producto |
| `PUT` | `/api/product/{id}` | Actualiza un producto (incluyendo stock) |
| `DELETE` | `/api/product/{id}` | Elimina un producto |

### Order.Api (`/api/order`)
| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/order` | Lista todas las órdenes con sus ítems |
| `GET` | `/api/order/{id}` | Obtiene una orden por ID |
| `POST` | `/api/order` | Crea una orden validando cliente y actualizando stock de productos |

#### Ejemplo de payload para `POST /api/order`
```json
{
  "customerId": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

---

## Estructura de la Solución

```text
TPFinalWebServidor/
├── Customer.Api / Customer.Application / Customer.Domain / Customer.Infrastructure
├── Product.api  / Product.Application  / Product.Domain  / Product.Infrastructure
├── Order.Api    / Order.Application    / Order.Domain    / Order.Infrastructure
└── TPFinalWebServidor.slnx
```

---

## Cómo ejecutarlo localmente

### Requisitos previos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) o instancia compatible de SQL Server

### 1. Clonar el repositorio
```bash
git clone https://github.com/Noelia-Sanabria/Microservicios-Ecommerce-DotNet.git
cd Microservicios-Ecommerce-DotNet
```

### 2. Aplicar las migraciones de cada microservicio
```bash
dotnet ef database update --project Customer.Infrastructure --startup-project Customer.Api
dotnet ef database update --project Product.Infrastructure --startup-project Product.api
dotnet ef database update --project Order.Infrastructure --startup-project Order.Api
```

### 3. Ejecutar los 3 microservicios en simultáneo
Desde **Visual Studio**, configurá inicio múltiple (*Multiple Startup Projects*) seleccionando `Customer.Api`, `Product.api` y `Order.Api` con perfil `https`.

O bien desde tres terminales separadas:
```bash
dotnet run --project Customer.Api --launch-profile https
dotnet run --project Product.api --launch-profile https
dotnet run --project Order.Api --launch-profile https
```

Luego abrí Swagger en cada servicio para probar los endpoints y el flujo completo de creación de órdenes.

---

## Autora

**Noelia Sanabria** — [GitHub](https://github.com/Noelia-Sanabria)
