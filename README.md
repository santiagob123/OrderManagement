# OrderManagement API

Un proyecto de demostración que aplica patrones avanzados de arquitectura en .NET para construir un sistema escalable, mantenible y desacoplado, diseñado para el procesamiento y gestión de órdenes.

## Arquitectura

El proyecto sigue los principios de **Clean Architecture**, dividiendo la solución en 4 capas principales:

1. **OrderManagement.Domain**: Entidades con un **Rich Domain Model**. Las entidades (como `Order`) protegen su propio estado y despachan *Domain Events* (`OrderCreatedEvent`).
2. **OrderManagement.Application**: Casos de uso de la aplicación implementando **CQRS** con **MediatR**. Los *Commands* manejan las escrituras validando a través de Pipeline Behaviors (FluentValidation), y los *Queries* devuelven DTOs ligeros.
3. **OrderManagement.Infrastructure**: Implementación técnica. Incluye **EF Core** para escrituras seguras, **Dapper** para lecturas rápidas, y abstracciones proxy (`CachedOrderRepository`) para caché. Además de un Bus en memoria manejado por **MassTransit**.
4. **OrderManagement.API**: Puntos de entrada REST (`Swagger`) y GraphQL (`HotChocolate`). Configuración de DI y Middlewares.

### Diagrama General
*Controller/GraphQL → MediatR Command → Handlers → EF Core (Save) → Domain Events → MassTransit Bus → Consumer → External Notification*

## Decisiones Técnicas y Trade-offs

- **CQRS (Command Query Responsibility Segregation)**: Se separaron las lecturas (Dapper + DTOs) de las escrituras (EF Core + Entidades). 
  - *Trade-off*: Mayor cantidad de código y modelos duplicados (DTO vs Entity), pero ofrece un rendimiento excelente evitando problemas de *N+1* y *over-fetching*.
- **Domain Events y Messaging**: Al crear una orden, no enviamos emails sincrónicamente. La entidad registra un evento de dominio, que se intercepta en `SaveChangesAsync`, y luego es publicado un *Integration Event* por MassTransit.
  - *Trade-off*: Eventual consistency en los reportes o notificaciones secundarias, a favor de que el caso de uso central ("crear orden") no falle si el servidor de correo se cae.
- **Patrones Creacionales y de Intercepción**:
  - *Proxy Pattern*: El repositorio `CachedOrderRepository` envuelve transparentemente al repositorio real añadiendo un TTL de 5 min en memoria para optimizar llamadas repetitivas `GetById`.
  - *Chain of Responsibility*: Middleware validando reglas de negocio antes de tocar la DB, como aprobaciones obligatorias para órdenes mayores a $10,000.

## Endpoints y Herramientas

### REST API
Contiene Versionamiento Semántico (`v1`, `v2`) y *Health Checks*.
- `GET /health` : Estado del API y Base de Datos (SQLite).
- `GET /api/v1/orders` : Consulta estándar de órdenes.
- `GET /api/v2/orders` : Consulta versión 2.0 que envuelve la respuesta con metadata adicional (count, timestamps).

### GraphQL API
Permite flexibilidad en consultas de cara al Frontend con *HotChocolate*:
- Funcionalidades: **Filtering** y **Sorting** automáticos expuestos en el esquema.
- Endpoint: `http://localhost:5073/graphql`

## Cómo ejecutar localmente

1. Clona el repositorio.
2. Restaura los paquetes y dependencias ejecutando:
   ```bash
   dotnet restore OrderManagement.slnx
   ```
3. Compila el proyecto:
   ```bash
   dotnet build OrderManagement.slnx
   ```
4. Ejecuta el host del API web:
   ```bash
   cd OrderManagement.API
   dotnet run --launch-profile http
   ```
5. Navega a `http://localhost:5073/swagger/index.html` para explorar mediante Swagger UI.
