# Webshop REST API

[![CI](https://github.com/guennilena/webshop-restfull-api-swagger/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/guennilena/webshop-restfull-api-swagger/actions/workflows/ci.yml)

A sample RESTful Web API for a simple webshop domain, implemented with ASP.NET Core. The project demonstrates clean API design, proper use of HTTP semantics, and typical backend workflows such as cart handling and order processing.

The focus of this project is **API design and backend logic**, not frontend rendering.

---

## Features

### Domain Model
- **Product**
  - Name
  - Price
  - Stock quantity
- **Cart**
  - User reference
  - Items currently in the cart
- **Order**
  - User reference
  - Order date
  - Total amount
- **OrderItem**
  - Product reference
  - Quantity
  - Purchase price at order time

---

### REST API Design
- Resource-oriented endpoints:
  - `GET /products`
  - `POST /carts/{cartId}/items`
  - `POST /orders`
  - `GET /orders/{orderId}/items`
- Clear separation of:
  - Path parameters (resource identification)
  - Query parameters (filtering and pagination)

---

### HTTP Methods & Status Codes
- Proper usage of HTTP verbs:
  - `GET`, `POST`, `PUT`, `PATCH`, `DELETE`
- Meaningful HTTP status codes:
  - `200 OK`
  - `201 Created`
  - `400 Bad Request`
  - `401 Unauthorized`
  - `403 Forbidden`
  - `404 Not Found`
  - `500 Internal Server Error`

---

### Order Processing & Persistence
- Create orders based on the current shopping cart
- Persist order items with:
  - Quantity
  - Price at the time of purchase
- Update product stock levels
- Calculate and store order totals

---

### API Documentation & Testing
- OpenAPI / Swagger documentation
- Manual endpoint testing using Postman or similar tools
- Explicit handling and testing of error cases

---

## Technology Stack
- ASP.NET Core Web API
- REST / HTTP
- OpenAPI (Swagger)
- Git-based workflow

---

## CI/CD

This project uses GitHub Actions for CI and CD.

- CI builds, tests, and publishes a reusable artifact
- CD is implemented as a separate job
- Deployments to the `dev` environment are protected by approval rules

---

## Purpose
This project serves as a practical demonstration of RESTful API design and backend
application structure and is intended as a reference or portfolio project.

## Possible Extensions
- Authentication and authorization
- Pagination and filtering
- Persistence using a relational database
- Integration tests

