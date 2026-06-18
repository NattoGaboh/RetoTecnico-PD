#  Reto Técnico PD - Books API

##  Descripción del proyecto

Este proyecto es una **REST API en .NET 8** para un reto técnico la gestión de libros, implementada como parte de un reto técnico.
Incluye operaciones CRUD básicas, filtros, arquitectura en capas, pruebas unitarias y despliegue en contenedor Docker hacia Azure.

---

##  Tecnologías utilizadas

* .NET 8
* ASP.NET Core Web API
* C#
* Docker
* Azure Container Registry (ACR)
* Azure Container Apps / App Service
* xUnit (Testing)
* Moq (Mocking)
* FluentAssertions

---

##  Arquitectura

Se implementó una arquitectura en **3 capas**:

```
Controller → Service → Repository
```

### Capas:

* **Controller**

  * Expone los endpoints REST
  * Maneja códigos HTTP (200, 201, 404, 204)

* **Service**

  * Contiene la lógica de negocio
  * Maneja validaciones y reglas de aplicación
  * Define interfaces para desacoplamiento

* **Repository**

  * Acceso a datos
  * Implementación InMemory para simplificar el MVP
  * Preparado para reemplazo por DB real (SQL / NoSQL)

---

##  Entidad principal: Book

```csharp
Id (Guid, autogenerado)
Title (string)
Author (string)
Description (string)
Status (enum)
```

### Status Enum:

* Available
* Borrowed
* Lost

---

##  Endpoints disponibles

###  Crear libro

```
POST /books
```

### 📄 Obtener todos los libros

```
GET /books
```

#### Filtros disponibles:

```
GET /books?author=xxx&status=Available
```

---

###  Obtener libro por ID

```
GET /books/{id}
```

---

###  Actualizar libro (parcial)

```
PATCH /books/{id}
```

---

##  Pruebas unitarias

Se implementaron tests usando **xUnit + Moq**.

### Casos cubiertos:

* ✔ Crear libro exitosamente
* ✔ Obtener libro por ID
* ✔ Caso no encontrado (404 - null handling)
* ✔ Actualización de libro exitosa
* ✔ Validación de caso negativo en update

### Ejecución:

```bash
dotnet test
```

---

##  Docker

### Build de imagen

```bash
docker build -t books-api .
```

### Ejecución local

```bash
docker run -p 8080:8080 books-api
```

---

##  Despliegue en Azure

### Flujo de despliegue:

1. Build de imagen Docker
2. Tag de imagen para Azure Container Registry (ACR)
3. Push a ACR
4. Deploy en Azure Container Apps / App Service

### Comandos utilizados:

```bash
az login

az acr login --name <acr-name>

docker tag books-api <acr-name>.azurecr.io/books-api:v1

docker push <acr-name>.azurecr.io/books-api:v1
```

### Deploy:

```bash
az containerapp up \
  --name books-api \
  --resource-group <rg> \
  --environment <env> \
  --image <acr-name>.azurecr.io/books-api:v1 \
  --target-port 8080 \
  --ingress external
```

---

##  Posibles mejoras

* Migrar InMemory → SQL Server / PostgreSQL
* Agregar autenticación JWT
* Implementar logging (Serilog)
* Validaciones con FluentValidation
* Swagger/OpenAPI mejorado
* CI/CD con GitHub Actions

---

##  Autor

Renato Vilquiniche
