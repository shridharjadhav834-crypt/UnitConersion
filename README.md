# Unit Conversion API

## Overview

Unit Conversion API is a RESTful ASP.NET Core Web API that converts values between different units of measurement.

Supported conversion categories:

* Length

  * Meter (m)
  * Feet (ft)

* Weight / Mass

  * Kilogram (kg)
  * Pound (lb)

* Temperature

  * Celsius (c)
  * Fahrenheit (f)

The solution follows Clean Architecture principles and is designed to be easily extended with additional units and conversion categories.

---

## Technologies Used

* .NET 8
* ASP.NET Core Web API
* Swagger / OpenAPI
* xUnit
* Clean Architecture

---

## Project Structure

```text
src
│
├── UnitConversion.API
├── UnitConversion.Application
├── UnitConversion.Domain
└── UnitConversion.Infrastructure

tests
│
└── UnitConversion.Tests
```

---

## How to Run

### Clone Repository

```bash
git clone <repository-url>
cd UnitConversionApi
```

### Restore Packages

```bash
dotnet restore
```

### Build Solution

```bash
dotnet build
```

### Run Tests

```bash
dotnet test
```

### Run API

```bash
dotnet run --project src/UnitConversion.API
```

---

## Swagger

After running the application, open:

```text
https://localhost:5001/swagger
```

or

```text
http://localhost:5000/swagger
```

depending on your launch configuration.

---

## Sample Requests

### Meter to Feet

Request

```json
{
  "value": 10,
  "from": "m",
  "to": "ft"
}
```

Response

```json
{
  "succeeded": true,
  "data": {
    "originalValue": 10,
    "from": "m",
    "to": "ft",
    "convertedValue": 32.8084
  }
}
```

---

### Celsius to Fahrenheit

Request

```json
{
  "value": 100,
  "from": "c",
  "to": "f"
}
```

Response

```json
{
  "succeeded": true,
  "data": {
    "originalValue": 100,
    "from": "c",
    "to": "f",
    "convertedValue": 212
  }
}
```

---

## Design Decisions

* Units are stored in an in-memory registry for simplicity.
* Conversion logic is isolated in the Application layer.
* Infrastructure layer provides unit definitions.
* API layer is responsible only for HTTP concerns.
* The design can be extended to support database-backed unit configuration in the future.

---

## Future Improvements

* Database storage for unit definitions
* Caching
* Logging
* Global exception handling middleware
* FluentValidation
* Docker support
* CI/CD pipeline

---
