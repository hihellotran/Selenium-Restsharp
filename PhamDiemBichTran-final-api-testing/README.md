# DemoQA API Automation Testing

## Overview

This project is an API Automation Testing Framework developed using:

* C#
* NUnit
* RestSharp
* FluentAssertions
* Newtonsoft.Json
* ExtentReports

The framework is designed following the project structure:

```text
Core/
Services/
Tests/
Resources/
```

The automation covers the following DemoQA APIs:

* GET /Account/v1/User/{userId}
* POST /BookStore/v1/Books
* DELETE /BookStore/v1/Book
* PUT /BookStore/v1/Books/{isbn}

---

## Project Structure

```text
TestDemo.APITests
│
├── Core
│   ├── API
│   ├── Reports
│   └── Utilities
│
├── Services
│   ├── Models
│   │   ├── Requests
│   │   ├── Responses
│   │   └── TestData
│   └── Services
│
├── Resources
│   ├── Schema
│   └── TestData
│       ├── PositiveCase
│       └── NegativeCase
│
└── Tests
    ├── AccountTests
    └── BookStoreTests
```

---

## Test Coverage

### Account APIs

#### Generate Token

* Verify status code
* Verify response body

#### Get User

Positive:

* Verify status code
* Verify userId
* Verify username
* Verify books collection

Negative:

* Invalid UserId

---

### BookStore APIs

#### Add Book

Positive:

* Verify status code
* Verify response body
* Verify added book exists in user collection

Negative:

* Invalid Token

#### Delete Book

Positive:

* Verify status code
* Verify deleted book no longer exists in user collection

Negative:

* Invalid ISBN
* Invalid Token

#### Replace Book

Positive:

* Verify status code
* Verify response body
* Validate JSON Schema

Negative:

* Invalid ISBN
* Invalid Token

---

## JSON Schema Validation

Schema files are stored in:

```text
Resources/Schema
```

Implemented schemas:

* BookSchema.json
* UserSchema.json
* TokenSchema.json

Schema validation is implemented using:

```csharp
JsonSchemaValidator
```

---

## Configuration

Application configuration:

```json
{
  "AppSettings": {
    "BaseUrl": "https://demoqa.com"
  }
}
```

File location:

```text
appsettings.json
```

---

## Running Tests

Run all tests:

```bash
dotnet test
```

Run a specific test:

```bash
dotnet test --filter "GetUserSuccessfully"
```

---

## Test Report

Extent Report is generated automatically after execution.

Report location:

```text
Reports/TestExecutionReport.html
```

Open the generated HTML file in a browser to view detailed execution results.

---

## Design Principles

* Page-independent API framework
* Service Layer pattern
* Reusable API Client
* Centralized Configuration
* JSON-based Test Data
* Schema Validation
* Extent Report Integration
* Fluent Assertions
* Clean Code & Naming Convention
