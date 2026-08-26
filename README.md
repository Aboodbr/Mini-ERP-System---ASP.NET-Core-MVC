# 🏢 Mini ERP System — ASP.NET Core MVC

![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core%20MVC-blue)
![C#](https://img.shields.io/badge/Language-C%23-purple)
![EF Core](https://img.shields.io/badge/ORM-Entity%20Framework%20Core-green)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)
![Architecture](https://img.shields.io/badge/Architecture-Repository%20%2B%20Unit%20of%20Work-orange)
![Identity](https://img.shields.io/badge/Security-ASP.NET%20Identity-blue)

A business-oriented **ERP system built with C# and ASP.NET Core MVC**, designed to manage core commercial operations including sales, purchases, inventory, returns, users, roles, and automated system auditing.

The system focuses on maintaining consistency between different business modules and ensuring that related operations are processed safely using **Entity Framework Core, Repository Pattern, Unit of Work, and database transactions**.

---

## 📌 Project Overview

The system provides an integrated workflow for managing the main commercial activities of a business.

For example, when a purchase invoice is created:

```text
Purchase Invoice
       │
       ├──► Increase Inventory Stock
       │
       ├──► Update Product Cost
       │
       └──► Update Supplier Balance
```

Similarly, when a sales invoice is created:

```text
Sales Invoice
       │
       ├──► Decrease Inventory Stock
       │
       ├──► Calculate Invoice Total
       │
       └──► Update Customer Balance
```

Related operations are handled within a **database transaction** to maintain data consistency.

---

# 🚀 Key Features

## 1. 🛒 Sales Management

* Create and manage sales invoices.
* Add multiple products to an invoice.
* Automatic invoice total calculation.
* Automatic inventory deduction.
* Customer balance updates.
* Sales invoice details and history.
* Server-side validation.
* Pagination for large datasets.

---

## 2. ↩️ Sales Returns

* Create sales return transactions.
* Restore returned quantities to inventory.
* Update customer balances.
* Track returned products and quantities.
* Maintain consistency between sales and inventory records.

---

## 3. 📦 Purchase Management

* Create and manage purchase invoices.
* Add multiple products to purchase invoices.
* Automatically increase inventory quantities.
* Update product cost prices.
* Update supplier balances.
* Track purchase history.

---

## 4. ↩️ Purchase Returns

* Process purchase return transactions.
* Automatically deduct returned quantities from inventory.
* Update supplier balances.
* Maintain accurate purchase records.

---

# 📊 Inventory & Stock Control

The inventory module provides real-time tracking of product quantities and pricing.

### Features

* Product management.
* Product categorization.
* Stock quantity tracking.
* Cost price management.
* Selling price management.
* Low-stock monitoring.
* Automatic stock updates through sales, purchases, and returns.

### Stock Flow

```text
Purchase
   │
   ▼
Increase Stock
   │
   ▼
Inventory

Inventory
   │
   ▼
Sale
   │
   ▼
Decrease Stock
```

---

# 🔐 Authentication & Role-Based Authorization

The system uses **ASP.NET Core Identity** for authentication and authorization.

### Available Roles

* `Admin`
* `Sales`
* `Purchases`
* `Storekeeper`

Each role has access only to the operations required for its responsibilities.

### Authorization Examples

```text
Admin
 ├── Users
 ├── Roles
 ├── Products
 ├── Sales
 ├── Purchases
 └── Reports

Sales
 └── Sales & Sales Returns

Purchases
 └── Purchases & Purchase Returns

Storekeeper
 └── Inventory & Products
```

The UI also dynamically displays navigation items and actions based on the authenticated user's permissions.

---

# 🧾 Automated Audit Logging

A centralized audit logging mechanism was implemented by extending the EF Core `SaveChangesAsync` workflow.

The system automatically tracks:

* `Create`
* `Update`
* `Delete`

For updates and deletes, the system records the relevant **old and new values** in JSON format.

### Example

```json
{
  "ProductName": {
    "OldValue": "Product A",
    "NewValue": "Product B"
  },
  "SellingPrice": {
    "OldValue": 100,
    "NewValue": 120
  }
}
```

Each audit record can contain information such as:

```text
User
Action
Entity
Entity ID
Old Values
New Values
Timestamp
```

This provides centralized system tracking without requiring separate audit logic inside every controller.

---

# 🔄 Database Transactions

Business operations that affect multiple entities are processed using database transactions.

For example, creating a purchase invoice may involve:

```text
BEGIN TRANSACTION
      │
      ├── Create Purchase Invoice
      ├── Create Invoice Items
      ├── Increase Product Stock
      ├── Update Supplier Balance
      │
      └── Commit
```

If an error occurs:

```text
ROLLBACK
```

This prevents partially completed business operations and helps maintain database consistency.

---

# 🏗️ Architecture

The project follows a layered approach using **Repository Pattern and Unit of Work** to separate data access from application logic.

### High-Level Architecture

```text
┌─────────────────────────────┐
│        Razor Views          │
│       Bootstrap / jQuery    │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│        Controllers          │
│   HTTP Requests / Responses │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│          Services           │
│      Business Logic         │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│ Repository + Unit of Work   │
│        Data Access          │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│       Entity Framework      │
│            Core             │
└──────────────┬──────────────┘
               │
┌──────────────▼──────────────┐
│         SQL Server          │
└─────────────────────────────┘
```

---

# 📁 Project Structure

```text
Mini-ERP/
│
├── Controllers/
│   ├── ProductsController.cs
│   ├── SalesInvoicesController.cs
│   ├── SalesReturnsController.cs
│   ├── PurchaseInvoicesController.cs
│   ├── PurchaseReturnsController.cs
│   └── ...
│
├── Services/
│   ├── SalesInvoiceService.cs
│   ├── SalesReturnService.cs
│   ├── PurchaseInvoiceService.cs
│   └── ...
│
├── Repositories/
│   ├── GenericRepository.cs
│   ├── UnitOfWork.cs
│   └── ...
│
├── Models/
│   ├── Product.cs
│   ├── Customer.cs
│   ├── Supplier.cs
│   ├── SaleInvoice.cs
│   ├── SaleInvoiceItem.cs
│   └── ...
│
├── ViewModels/
│   └── ...
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── ...
│
├── Views/
│   ├── Products/
│   ├── SalesInvoices/
│   ├── SalesReturns/
│   ├── PurchaseInvoices/
│   └── ...
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
└── Program.cs
```

---

# 🛠️ Technical Stack

### Backend

* **C#**
* **ASP.NET Core MVC**
* **Entity Framework Core**
* **ASP.NET Core Identity**

### Database

* **Microsoft SQL Server**
* **EF Core Code First**
* Database Migrations

### Frontend

* **Razor Views**
* **Bootstrap 5**
* **JavaScript**
* **jQuery**
* AJAX where applicable

### Architecture & Patterns

* Repository Pattern
* Unit of Work
* Service Layer
* Dependency Injection
* Separation of Concerns

---

# 💡 Engineering Highlights

### 🔹 Separation of Concerns

Controllers are mainly responsible for handling HTTP requests and responses, while business logic is separated into services.

```text
Controller
    │
    ▼
Service
    │
    ▼
Repository
    │
    ▼
Database
```

---

### 🔹 Server-Side Validation

Incoming data is validated before business operations are executed.

```text
Request
   │
   ▼
Model Binding
   │
   ▼
Validation
   │
   ├── Invalid → Return Validation Errors
   │
   ▼
Business Logic
```

---

### 🔹 Dynamic Model Binding

ViewModels and explicit binding techniques are used where necessary to control which properties are accepted from client requests and to avoid unnecessary `ModelState` validation issues.

---

### 🔹 Reusable UI Components

The UI is organized using:

* Layouts
* Partial Views
* Reusable Razor components
* Bootstrap components

This reduces duplication and keeps the interface consistent.

---

### 🔹 Async Database Operations

Database operations use asynchronous APIs where appropriate to avoid unnecessary blocking during I/O operations.

Examples include:

```csharp
await repository.GetAllAsync();
await unitOfWork.SaveAsync();
```

---

# 📸 Screenshots

> Add screenshots of the main system screens here.

Recommended screenshots:

* Dashboard
* Products / Inventory
* Sales Invoice
* Purchase Invoice
* Sales Returns
* Purchase Returns
* User & Role Management
* Audit Logs

Example:

```text
docs/
├── dashboard.png
├── sales-invoice.png
├── purchase-invoice.png
├── inventory.png
├── users-roles.png
└── audit-logs.png
```

Then add them to the README:

```markdown
## 📸 Screenshots

### Dashboard

![Dashboard](docs/dashboard.png)

### Sales Invoice

![Sales Invoice](docs/sales-invoice.png)

### Inventory

![Inventory](docs/inventory.png)

### Audit Logs

![Audit Logs](docs/audit-logs.png)
```

---

# ⚙️ Getting Started

## Prerequisites

Make sure you have installed:

* .NET SDK
* SQL Server
* Visual Studio 2022 or another compatible IDE

---

## Installation

### 1. Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
```

### 2. Navigate to the project

```bash
cd Mini-ERP
```

### 3. Configure the database connection

Update the connection string in:

```text
appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=MiniERP;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### 4. Apply EF Core migrations

```bash
dotnet ef database update
```

### 5. Run the application

```bash
dotnet run
```

Or run the project directly using Visual Studio.

---

# 🔑 Default Roles

After setting up the application, the system can be configured with the following roles:

```text
Admin
Sales
Purchases
Storekeeper
```

> Configure your own users and passwords locally. Do not commit real credentials or production connection strings to GitHub.

---

# 🎯 Main Business Flow

The core idea of the system is keeping the different ERP modules connected.

```text
                  ┌──────────────┐
                  │   Purchase   │
                  │   Invoice    │
                  └──────┬───────┘
                         │
              ┌──────────┴──────────┐
              ▼                     ▼
        Increase Stock       Supplier Balance
              │
              ▼
        ┌─────────────┐
        │  Inventory  │
        └──────┬──────┘
               │
               ▼
        ┌─────────────┐
        │     Sale    │
        │   Invoice   │
        └──────┬──────┘
               │
       ┌───────┴────────┐
       ▼                ▼
Decrease Stock    Customer Balance
```

Returns work in the opposite direction to maintain accurate inventory and account balances.

---

# 🚧 Future Improvements

Potential future enhancements include:

* Advanced financial reports.
* Trial Balance.
* Balance Sheet.
* Income Statement.
* General Ledger.
* More detailed inventory reports.
* Export reports to Excel/PDF.
* Dashboard analytics.
* Advanced filtering and search.
* Notification system.
* More granular permission management.

---

# 👨‍💻 Developed By

**Abdulrahman Ahmed Mohammed**

**Software Engineer | Backend Developer**

### Technologies

`C#` · `ASP.NET Core MVC` · `Entity Framework Core` · `SQL Server` · `ASP.NET Identity` · `Bootstrap` · `jQuery`

---

## ⭐ Project Goals

This project was developed to practice and demonstrate real-world backend development concepts including:

* Business logic design
* Database relationships
* Transaction management
* Authentication & Authorization
* Role-Based Access Control
* Repository Pattern
* Unit of Work
* Service Layer
* Entity Framework Core
* Automated auditing
* Separation of concerns
* Building integrated business workflows
