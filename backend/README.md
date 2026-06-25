For a team project, the **backend should also have a structured development plan**, just like the frontend. This prevents conflicts and makes parallel development much easier.

---

# Backend Tech Stack

* ASP.NET Core 9 Minimal API
* Entity Framework Core
* PostgreSQL
* JWT Authentication
* FluentValidation
* Serilog
* AutoMapper (optional)
* SignalR
* QuestPDF (PDF)
* MailKit (Email)
* Docker
* xUnit + FluentAssertions

---

# Folder Structure

```text
src/

GrainConnect.Api
│
├── Endpoints
│   ├── AuthEndpoints.cs
│   ├── FarmerEndpoints.cs
│   ├── BuyerEndpoints.cs
│   ├── ListingEndpoints.cs
│   ├── AuctionEndpoints.cs
│   ├── BidEndpoints.cs
│   ├── WarehouseEndpoints.cs
│   ├── ContractEndpoints.cs
│   ├── InvoiceEndpoints.cs
│   ├── PaymentEndpoints.cs
│   ├── ReportEndpoints.cs
│   └── AdminEndpoints.cs
│
├── Middleware
│
├── Extensions
│
├── SignalR
│
└── Program.cs

GrainConnect.Application

├── Services
├── Interfaces
├── DTOs
├── Validators
├── Exceptions
└── Mapping

GrainConnect.Domain

├── Entities
├── Enums
├── Common
└── Interfaces

GrainConnect.Infrastructure

├── Data
├── Configurations
├── Repositories
├── Identity
├── Email
├── Pdf
└── Storage

GrainConnect.Tests
```

---

# Backend Development Order

## Phase 1

Authentication

* Register
* Login
* Refresh Token
* JWT
* Roles
* Authorization

API

```http
POST /auth/register
POST /auth/login
POST /auth/refresh
GET /auth/me
```

---

## Phase 2

Admin Module

* Users
* Roles
* Categories

API

```http
GET /admin/users

GET /admin/categories

POST /admin/categories

PUT /admin/categories

DELETE /admin/categories
```

---

## Phase 3

Farmer Module

Tables

```text
Users

FarmerProfiles
```

API

```http
GET /farmers/me

PUT /farmers/profile

GET /farmers/dashboard
```

---

## Phase 4

Buyer Module

Tables

```text
BuyerProfiles
```

API

```http
GET /buyers/me

PUT /buyers/profile
```

---

## Phase 5

Listing Module

Tables

```text
Listings

ListingImages

Categories
```

API

```http
POST /listings

GET /listings

GET /listings/{id}

PUT /listings/{id}

DELETE /listings/{id}
```

---

## Phase 6

Warehouse

Tables

```text
Warehouse

WarehouseStock
```

API

```http
GET /warehouses

POST /warehouses

POST /warehouses/{id}/reserve
```

---

## Phase 7

Inspection

Table

```text
Inspection
```

API

```http
POST /inspection

GET /inspection/{listingId}
```

---

## Phase 8

Auction

Tables

```text
Auction

Bid
```

API

```http
POST /auction

GET /auction/{id}

POST /auction/{id}/start

POST /auction/{id}/close
```

---

## Phase 9

Bid

API

```http
POST /auction/{id}/bid

GET /auction/{id}/bids
```

SignalR

```text
BidPlaced

BidUpdated

AuctionClosed

WinnerSelected
```

---

## Phase 10

Contract

Tables

```text
Contract
```

API

```http
GET /contracts

GET /contracts/{id}

POST /contracts/{id}/approve
```

---

## Phase 11

Invoice

Tables

```text
Invoice
```

API

```http
POST /invoice

GET /invoice

GET /invoice/{id}

GET /invoice/{id}/pdf
```

---

## Phase 12

Payment

Tables

```text
Payment
```

API

```http
POST /payments/{id}/pay

GET /payments

GET /payments/{id}
```

---

## Phase 13

Shipment

Tables

```text
Shipment
```

API

```http
POST /shipment

GET /shipment/{id}

PATCH /shipment/{id}
```

---

## Phase 14

Reports

API

```http
GET /reports/dashboard

GET /reports/farmer

GET /reports/buyer

GET /reports/admin
```

---

# Backend Services

```text
AuthService

FarmerService

BuyerService

ListingService

AuctionService

BidService

WarehouseService

InspectionService

ContractService

InvoiceService

PaymentService

ShipmentService

NotificationService

ReportService

AdminService
```

---

# Repository Layer

```text
UserRepository

FarmerRepository

BuyerRepository

ListingRepository

AuctionRepository

BidRepository

WarehouseRepository

InvoiceRepository

PaymentRepository

ContractRepository
```

---

# Middleware

```text
Exception Middleware

JWT Middleware

Request Logging

Rate Limiting

Response Compression

CORS
```

---

# Background Jobs

```text
Auction Expiry

Email Sending

Notification Sending

Invoice Generation

Cleanup Expired Tokens
```

You can use **Hangfire** or **Quartz.NET**.

---

# Caching

Redis

Cache

```text
Categories

Dashboard

Marketplace

Reports
```

---

# SignalR Hub

```text
AuctionHub

Methods

JoinAuction

LeaveAuction

ReceiveBid

ReceiveWinner
```

---

# API Version

```http
/api/v1
```

Future

```http
/api/v2
```

---

# DTO Naming

```text
CreateListingRequest

UpdateListingRequest

ListingResponse

AuctionResponse

CreateBidRequest

InvoiceResponse

PaymentResponse
```

---

# Response Wrapper

```json
{
  "success": true,
  "message": "Success",
  "data": {}
}
```

---

# Development Milestones

### Sprint 1

* Authentication
* Roles
* Categories
* User Profile

---

### Sprint 2

* Farmer
* Buyer
* Listing
* Images

---

### Sprint 3

* Warehouse
* Inspection
* Marketplace

---

### Sprint 4

* Auction
* SignalR
* Bidding

---

### Sprint 5

* Contract
* Invoice
* PDF
* Email

---

### Sprint 6

* Payment
* Shipment
* Reports
* Notifications



## (Core Domain)

* Authentication & JWT
* User & Role Management
* Farmer & Buyer Profiles
* Grain Listings
* Categories
* Warehouse
* Quality Inspection
* Database Design
* Entity Framework Migrations

---

## (Business Workflow)

* Auctions
* SignalR
* Bidding
* Contract Generation
* Invoice & PDF
* Payments
* Email Notifications
* Reports & Analytics
* Background Jobs

---

# API Integration Rules

To keep frontend and backend in sync, agree on these rules before coding:

1. **Never change an API response without discussion.**
2. **Use Swagger/OpenAPI** so the frontend always has the latest API documentation.
3. **Use consistent HTTP status codes**:

   * `200 OK` – Success
   * `201 Created` – Resource created
   * `204 No Content` – Successful delete/update with no body
   * `400 Bad Request` – Validation error
   * `401 Unauthorized` – Invalid or missing token
   * `403 Forbidden` – Authenticated but insufficient permissions
   * `404 Not Found` – Resource doesn't exist
   * `409 Conflict` – Business rule conflict (e.g., bid lower than current highest)
4. **Version APIs** (`/api/v1`) from day one.
5. **Keep request/response DTOs separate from EF entities** to avoid exposing database models directly.

This structure is very close to how enterprise ASP.NET Core projects are organized while remaining manageable for a student internship project.

