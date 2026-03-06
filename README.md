# Servicio de Conversión de Divisas

## Descripción

Este proyecto implementa una API REST en **.NET 8** que permite consultar transacciones y convertir sus importes a **EUR** utilizando tipos de cambio definidos en archivos JSON.

El sistema está estructurado siguiendo una arquitectura por capas para separar responsabilidades y facilitar el mantenimiento.

---

## Arquitectura

La solución se divide en cuatro proyectos:

### Dominio
Contiene las entidades del negocio y las interfaces principales.

- Entidades
  - `Transaccion`
  - `TipoCambio`
- Interfaces
  - `IRepositorioTransacciones`
  - `IRepositorioTiposCambio`
  - `IConvertidorDivisas`
- Excepciones de dominio

### Aplicación
Contiene la lógica de aplicación y los casos de uso.

- DTOs de transferencia
- Servicio principal:
  - `ServicioTransacciones`

### Infraestructura
Implementa el acceso a datos y servicios concretos.

- Lectura de JSON
- Implementación de repositorios
- Convertidor de divisas

### API
Proyecto ASP.NET Core que expone los endpoints REST.

---

## Endpoints disponibles

### Obtener todas las transacciones
