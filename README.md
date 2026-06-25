This is exactly how an architect would design it before writing code. Since this is for a **.NET internship project**, I'd use a design that's close to enterprise software rather than overengineering it.

---

# Project

**GrainConnect – Smart Agricultural Marketplace & Trading ERP**

---

# User Roles (5)

| Role              | Responsibilities                                        |
| ----------------- | ------------------------------------------------------- |
| Admin             | Manage system, users, categories, reports               |
| Farmer            | List grains, manage inventory, accept bids              |
| Buyer             | Browse grains, place bids, purchase                     |
| Warehouse Manager | Inspect quality, manage storage, dispatch               |
| Market Officer    | Verify listings, approve transactions, resolve disputes |

---

# Complete Workflow

```text
Register
        │
        ▼
Login
        │
        ▼
Farmer Creates Grain Listing
        │
        ▼
Warehouse Inspection
        │
        ▼
Listing Published
        │
        ▼
Buyers Place Bids
        │
        ▼
Auction Ends
        │
        ▼
Farmer Accepts Winner
        │
        ▼
Market Officer Approval
        │
        ▼
Sale Contract
        │
        ▼
Invoice Generation
        │
        ▼
Payment
        │
        ▼
Warehouse Dispatch
        │
        ▼
Delivery
        │
        ▼
Transaction Completed
```

---

# Core Entities

```text
User
Role
FarmerProfile
BuyerProfile

GrainCategory
GrainListing
GrainImage

Warehouse
WarehouseStock

QualityInspection

Auction
Bid

Contract

Invoice

Payment

Shipment

Notification

ActivityLog
```

---

# Database Relationships

## User

```text
User
-----
Id (PK)

RoleId (FK)

1 User
|
|----1 FarmerProfile

OR

|----1 BuyerProfile
```

Relationship

```
User → Role

Many to One
```

```
User → FarmerProfile

One to One
```

```
User → BuyerProfile

One to One
```

---

## Grain Listing

```
Farmer

1

↓

Many

GrainListing
```

One farmer

↓

many listings

---

## Grain Category

```
Category

1

↓

Many

Grain Listing
```

---

## Grain Images

```
Grain Listing

1

↓

Many

Images
```

---

## Warehouse

```
Warehouse

1

↓

Many

Warehouse Stocks
```

---

## Quality Inspection

```
Grain Listing

1

↓

1

Inspection
```

One inspection per listing.

---

## Auction

```
Grain Listing

1

↓

1

Auction
```

Each listing has one auction.

---

## Bid

```
Auction

1

↓

Many

Bids
```

---

## Buyer

```
Buyer

1

↓

Many

Bids
```

---

## Contract

```
Winning Bid

1

↓

1

Contract
```

---

## Invoice

```
Contract

1

↓

1

Invoice
```

---

## Payment

```
Invoice

1

↓

1

Payment
```

---

## Shipment

```
Contract

1

↓

1

Shipment
```

---

## Activity Log

```
User

1

↓

Many

ActivityLog
```

---

# ER Diagram

```text
Role
 │
 │1
 ▼
User
 │
 ├──────────────┐
 │              │
 ▼              ▼
Farmer      Buyer
 │
 │1
 ▼
GrainListing
 │
 ├───────┐
 │       │
 ▼       ▼
Image   Inspection
 │
 ▼
Auction
 │
 ▼
Bid
 │
 ▼
Contract
 │
 ├─────┐
 ▼     ▼
Invoice Shipment
 │
 ▼
Payment
```

---

# Primary Keys

Every table

```
Id BIGINT
```

Use

```
Identity
```

or

```
UUID
```

I'd use

```
BIGINT Identity
```

for PostgreSQL.

---

# Foreign Keys

Example

```
GrainListing

FarmerId

→ Users(Id)
```

```
Bid

AuctionId

→ Auction(Id)
```

```
Bid

BuyerId

→ User(Id)
```

etc.

---

# Cascade Rules

## User

Never delete users.

```
ON DELETE RESTRICT
```

---

## Farmer

Deleting farmer

↓

Never delete listings.

```
RESTRICT
```

---

## Grain Listing

Deleting listing

↓

Delete

* Images

* Auction

Use

```
CASCADE
```

---

Auction

↓

Delete

```
Bid

CASCADE
```

Only before auction starts.

After auction starts

↓

Disallow deletion.

---

Contract

↓

Invoice

↓

Payment

Never cascade delete.

Use

```
RESTRICT
```

---

Activity Log

Never delete automatically.

---

# Soft Delete

Most business data should never be physically deleted.

Add these columns:

```sql
IsDeleted BOOLEAN DEFAULT FALSE

DeletedAt TIMESTAMP NULL

DeletedBy BIGINT NULL
```

Use soft delete for:

* Users
* Farmers
* Buyers
* Listings
* Warehouses

Don't use soft delete for:

* Bids
* Payments
* Activity Logs

Those are historical records.

---

# Constraints

## User

Email

```
UNIQUE
```

Phone

```
UNIQUE
```

---

## Warehouse

Capacity

```
CHECK

Capacity > 0
```

---

## Grain Listing

Quantity

```
CHECK

Quantity > 0
```

Price

```
CHECK

Price > 0
```

---

## Bid

```
BidAmount > CurrentHighestBid
```

Business rule (enforced in application logic).

---

## Auction

```
StartTime

<

EndTime
```

---

## Payment

Status

Enum

```
Pending

Success

Failed

Refunded
```

---

## Invoice

InvoiceNumber

Unique.

---

# Indexes

Users

```
Email

UNIQUE INDEX
```

---

Listing

```
CategoryId

INDEX
```

---

Listing

```
FarmerId

INDEX
```

---

Listing

```
Status

INDEX
```

---

Auction

```
Status

INDEX
```

---

Bid

```
AuctionId

BuyerId
```

Composite index

```
(AuctionId, BuyerId)
```

---

Payment

```
InvoiceId

UNIQUE INDEX
```

---

Contract

```
BidId

UNIQUE INDEX
```

---

Activity Log

```
(UserId, CreatedAt)
```

Composite index

---

# Transactions (Database)

These operations should be wrapped in a single database transaction.

### Register Farmer

```
Create User
↓

Create Farmer Profile

Commit
```

---

### Create Listing

```
Insert Listing

↓

Insert Images

↓

Create Auction

Commit
```

---

### Accept Winning Bid

```
Close Auction

↓

Mark Winning Bid

↓

Create Contract

↓

Generate Invoice

↓

Create Payment

Commit
```

---

### Payment Success

```
Update Payment

↓

Update Invoice

↓

Create Shipment

↓

Activity Log

Commit
```

---

# Enums

### UserRole

```text
ADMIN

FARMER

BUYER

WAREHOUSE_MANAGER

MARKET_OFFICER
```

### ListingStatus

```text
Draft
PendingInspection
Published
AuctionRunning
AuctionClosed
Sold
Cancelled
```

### AuctionStatus

```text
Scheduled
Running
Completed
Cancelled
```

### BidStatus

```text
Active
Winning
Lost
Withdrawn
```

### ContractStatus

```text
Pending
Approved
Signed
Cancelled
```

### PaymentStatus

```text
Pending
Paid
Failed
Refunded
```

### ShipmentStatus

```text
Preparing
InTransit
Delivered
Cancelled
```

---

## My one architectural suggestion

I would **avoid putting `Farmer` and `Buyer` in separate tables unless they have domain-specific fields**. A cleaner design is:

* `Users` (authentication)
* `Roles`
* `UserRoles` (optional if supporting multiple roles per user)
* `FarmerProfile` (only if farmers need extra information like farm size, land records)
* `BuyerProfile` (only if buyers need company/GST details)

This keeps authentication centralized, makes role management easier, and follows patterns commonly used in enterprise ASP.NET Core applications. It also scales well if, for example, a warehouse manager later becomes an admin without duplicating user records.

