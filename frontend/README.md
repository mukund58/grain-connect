Since you're working with a frontend teammate, the **API contract is more important than the implementation**. If you define the contract first, your frontend and backend can be developed independently.

I would organize the project like this:

```text
Backend (.NET)

Presentation
    Endpoints/
Application
Domain
Infrastructure

Frontend (React)

src/
 ├── api/
 ├── pages/
 ├── components/
 ├── hooks/
 ├── types/
 ├── layouts/
 └── routes/
```

---

# Base URL

```http
/api/v1
```

Authentication

```
Authorization: Bearer <JWT>
```

---

# Roles

```
ADMIN
FARMER
BUYER
WAREHOUSE_MANAGER
MARKET_OFFICER
```

---

# Frontend Pages

```
Login

Register

Dashboard

My Listings

Marketplace

Auction Details

Create Listing

Warehouse

Contracts

Invoices

Payments

Reports

Profile

Notifications

Admin Panel
```

---

# Dashboard

## Cards

```
Today's Revenue

Active Auctions

Total Listings

Pending Approvals

Warehouse Capacity

Completed Sales
```

API

```
GET /dashboard
```

Response

```json
{
  "activeListings": 12,
  "runningAuctions": 5,
  "completedSales": 18,
  "pendingApprovals": 3,
  "monthlyRevenue": 325000,
  "warehouseUsage": 72
}
```

---

# Authentication Module

## Login

```
POST /auth/login
```

Request

```json
{
  "email":"farmer@gmail.com",
  "password":"password"
}
```

Response

```json
{
  "token":"JWT",
  "refreshToken":"xxxxx",
  "user":{
      "id":1,
      "name":"Mukesh Patel",
      "role":"FARMER"
  }
}
```

---

## Register Farmer

```
POST /auth/register/farmer
```

---

## Register Buyer

```
POST /auth/register/buyer
```

---

## Current User

```
GET /auth/me
```

---

# Grain Categories

```
GET /categories
```

Response

```json
[
{
"id":1,
"name":"Wheat"
},
{
"id":2,
"name":"Rice"
}
]
```

---

# Farmer Module

## Dashboard

```
GET /farmer/dashboard
```

---

## My Listings

```
GET /farmer/listings
```

Supports

```
?page=1

&pageSize=10

&status=PUBLISHED

&search=wheat
```

---

## Create Listing

```
POST /listings
```

Request

```json
{
  "categoryId":1,
  "title":"Premium Wheat",
  "quantity":500,
  "unit":"Kg",
  "basePrice":2450,
  "auctionEnd":"2026-07-10T18:00:00",
  "warehouseId":2
}
```

Response

```json
{
"id":52
}
```

---

## Listing Details

```
GET /listings/{id}
```

Response

```json
{
"id":52,
"title":"Premium Wheat",
"status":"PUBLISHED",
"inspection":{
},
"auction":{
}
}
```

---

## Update Listing

```
PUT /listings/{id}
```

---

## Delete Listing

```
DELETE /listings/{id}
```

(Soft Delete)

---

# Upload Images

```
POST /listings/{id}/images
```

multipart/form-data

Response

```json
[
{
"id":1,
"url":"..."
}
]
```

---

# Marketplace

```
GET /marketplace
```

Supports

```
search

category

district

state

minPrice

maxPrice

grade

sort

page
```

Example

```
GET /marketplace?category=wheat&grade=A&page=1
```

---

# Listing Details

```
GET /marketplace/{listingId}
```

Response

```json
{
"title":"Premium Wheat",
"farmer":"Mukesh",
"quantity":450,
"grade":"A",
"highestBid":2600,
"auctionEnd":"..."
}
```

---

# Auction

## Details

```
GET /auctions/{id}
```

Response

```json
{
"id":20,
"highestBid":2650,
"minimumIncrement":20,
"remainingTime":"02:12:45"
}
```

---

## Bid History

```
GET /auctions/{id}/bids
```

---

## Place Bid

```
POST /auctions/{id}/bids
```

Request

```json
{
"amount":2700
}
```

Response

```json
{
"success":true
}
```

---

## SignalR

Hub

```
/auctionHub
```

Events

```
BidPlaced

AuctionClosed

AuctionStarted

WinnerSelected
```

---

# Warehouse

```
GET /warehouses
```

---

```
GET /warehouses/{id}
```

---

Reserve Warehouse

```
POST /warehouses/{id}/reserve
```

---

Inspection

```
POST /inspection
```

Request

```json
{
"listingId":1,
"grade":"A",
"moisture":11,
"purity":98
}
```

---

# Contract

```
GET /contracts
```

---

```
GET /contracts/{id}
```

---

Approve

```
POST /contracts/{id}/approve
```

---

Reject

```
POST /contracts/{id}/reject
```

---

Download PDF

```
GET /contracts/{id}/pdf
```

---

# Invoice

```
GET /invoices
```

---

```
GET /invoices/{id}
```

---

Generate

```
POST /invoices
```

---

PDF

```
GET /invoices/{id}/pdf
```

---

Email

```
POST /invoices/{id}/email
```

---

# Payment

```
GET /payments
```

---

Payment Details

```
GET /payments/{id}
```

---

Complete Payment

```
POST /payments/{id}/complete
```

---

# Notifications

```
GET /notifications
```

---

Mark Read

```
PATCH /notifications/{id}
```

---

# Reports

Farmer

```
GET /reports/farmer
```

Buyer

```
GET /reports/buyer
```

Admin

```
GET /reports/admin
```

Export

```
GET /reports/export?format=pdf
```

---

# Activity Logs

```
GET /activities
```

Filters

```
?entity=LISTING

?entity=PAYMENT

?entity=AUCTION
```

---

# Admin

Users

```
GET /admin/users
```

Approve Farmer

```
PATCH /admin/users/{id}/approve
```

Block User

```
PATCH /admin/users/{id}/block
```

Categories

```
GET /admin/categories

POST /admin/categories

PUT /admin/categories/{id}

DELETE /admin/categories/{id}
```

---

# Response Standard

Every API should return the same envelope.

Success

```json
{
  "success": true,
  "message": "Listing created successfully.",
  "data": {
    "id": 52
  },
  "errors": null
}
```

Validation Error

```json
{
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "quantity": [
      "Quantity must be greater than zero."
    ],
    "basePrice": [
      "Base price is required."
    ]
  }
}
```

Server Error

```json
{
  "success": false,
  "message": "An unexpected error occurred.",
  "data": null,
  "errors": null
}
```

---

# Frontend Folder Structure (React + TypeScript)

```text
src/
│
├── api/
│   ├── auth.ts
│   ├── dashboard.ts
│   ├── listings.ts
│   ├── marketplace.ts
│   ├── auctions.ts
│   ├── warehouse.ts
│   ├── contracts.ts
│   ├── invoices.ts
│   ├── payments.ts
│   ├── reports.ts
│   ├── notifications.ts
│   └── admin.ts
│
├── components/
│   ├── common/
│   ├── forms/
│   ├── cards/
│   ├── tables/
│   ├── charts/
│   ├── modals/
│   └── auction/
│
├── pages/
│   ├── auth/
│   ├── dashboard/
│   ├── marketplace/
│   ├── listings/
│   ├── warehouse/
│   ├── contracts/
│   ├── invoices/
│   ├── reports/
│   └── admin/
│
├── hooks/
├── types/
├── services/
├── routes/
├── layouts/
└── utils/
```

## Recommendation for frontend

Since you're working in a team, create an **OpenAPI (Swagger) specification** from your backend. Your frontend teammate can then generate TypeScript API clients and types automatically, eliminating most integration bugs caused by mismatched request/response models. This is how many professional teams keep frontend and backend in sync.

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...
      // Enable lint rules for React
      reactX.configs['recommended-typescript'],
      // Enable lint rules for React DOM
      reactDom.configs.recommended,
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])
```
