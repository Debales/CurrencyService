Servicio de conversión de divisas

Este proyecto consiste en una pequeña API desarrollada en .NET 8 que permite consultar transacciones y convertir sus importes a euros utilizando un conjunto de tipos de cambio definidos en archivos JSON.

La solución está organizada en varias capas para separar responsabilidades y mantener el código más claro.

Estructura del proyecto

La solución está dividida en cuatro proyectos:

ServicioDivisas.Dominio
Contiene las entidades principales del dominio (Transaccion, TipoCambio), las interfaces de repositorio y las excepciones propias del dominio.

ServicioDivisas.Aplicacion
Incluye los DTOs y el servicio principal que gestiona la lógica de aplicación (ServicioTransacciones).

ServicioDivisas.Infraestructura
Implementa los repositorios que leen los datos desde los archivos JSON y el convertidor de divisas que se encarga de realizar las conversiones entre monedas.

ServicioDivisas.Api
Proyecto ASP.NET Core que expone los endpoints de la API.

Endpoints disponibles

GET /api/Transacciones
Devuelve todas las transacciones cargadas desde el archivo JSON.

GET /api/TiposCambio
Devuelve todos los tipos de cambio disponibles.

GET /api/Transacciones/{sku}/eur
Devuelve las transacciones de un SKU concreto convertidas a EUR junto con el total.

Ejemplo:

GET /api/Transacciones/T20064/eur

Ejecución del proyecto

Desde la carpeta raíz del proyecto:

dotnet build

Después ejecutar la API:

cd ServicioDivisas.Api
dotnet run

La API quedará disponible en una dirección similar a:

http://localhost:5275

Tecnologías utilizadas

.NET 8
ASP.NET Core Web API
LINQ
System.Text.Json