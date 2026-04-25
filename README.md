# Order Processing System

A robust, event-driven Order and Inventory Management System built with .NET 9, EF Core, and Wolverine.

## 🚀 Setup Instructions

### Prerequisites
- **.NET 9 SDK**
- **PostgreSQL** instance running locally or accessible via network.

### Steps
1. **Clone the repository** (if not already done).
2. **Configure Database**:
   - Open `src/Api/appsettings.json`.
   - Update the `DefaultConnection` string with your PostgreSQL credentials.
3. **Restore & Build**:
   ```bash
   dotnet restore
   dotnet build
   ```
4. **Database Migrations**:
   The system is configured to run migrations automatically on startup.
5. **Run the Application**:
   ```bash
   dotnet run --project src/Api
   ```
6. **Access Swagger**:
   Once running, navigate to `https://localhost:5001/swagger` (or the port shown in your terminal) to explore the API.

---

## 🧐 Assumptions
- **PostgreSQL**: The system assumes a PostgreSQL database for both application data and Wolverine's message persistence.
- **Auto-Seeding**: On first run, the system will seed 40 products and 10 orders automatically if the database is empty. This can be configured in `appsettings.json`.
- **Identity**: For simplicity in this simulation, user identity is not enforced at the endpoint level, but the architecture supports it.

---

## 🏗️ Architecture Decisions

### 1. Wolverine-HTTP (Vertical Slices)
Instead of traditional controllers, we use **Wolverine-HTTP**. This allows for extremely thin endpoints that simply delegate to a command/query bus. It reduces boilerplate and makes the "Vertical Slice" architecture easier to maintain.

### 2. Event-Driven Workflow
The system uses an asynchronous background workflow for order processing:
- **Order -> Payment -> Confirmation -> Notification**
Events like `OrderPlacedEvent` and `PaymentProcessedEvent` drive the state transitions, making the system resilient and scalable.

### 3. Wolverine Persistence (Transactional Outbox)
We configured **Wolverine PostgreSQL persistence**. This implements the Transactional Outbox pattern, ensuring that messages are never lost and are only processed if the database transaction successfully commits.

### 4. Simplified Data Access
We use **Entity Framework Core** directly inside Wolverine handlers. While "Clean Architecture" often promotes a Repository pattern, we've opted for a more modern approach where the DbContext is injected directly into handlers for performance and clarity. This avoids abstraction overhead and **reduces the memory footprint** by not loading multiple repository classes into memory, relying instead on Wolverine's `[Transactional]` attribute for unit-of-work management.

---

## ⚖️ Trade-offs

---

## 🧪 Endpoint Test Cases

### 1. Product Management
**Scenario:** Launching a new premium electronics line.

#### Create a High-End Laptop
- **Endpoint:** `POST /products`
- **Payload:**
```json
{
  "sku": "LAP-X1-CARBON",
  "name": "ThinkPad X1 Carbon Gen 11",
  "stockQuantity": 50,
  "reorderLevel": 5,
  "price": 1499.99
}
```

#### Create a Budget Mouse
- **Endpoint:** `POST /products`
- **Payload:**
```json
{
  "sku": "MSE-OPT-001",
  "name": "Optical Wired Mouse",
  "stockQuantity": 200,
  "reorderLevel": 20,
  "price": 15.50
}
```

### 2. Inventory Scenarios
**Scenario:** Managing stock levels for the laptop created above (replace `{productId}` with the ID from the response).

#### Stock Replenishment (New Shipment Arrived)
- **Endpoint:** `POST /api/inventory/{productId}/replenish`
- **Payload:**
```json
{ "quantity": 25 }
```

#### Manual Adjustment (Damaged Unit Found)
- **Endpoint:** `PUT /api/inventory/{productId}/adjust`
- **Payload:**
```json
{ 
  "newQuantity": 74, 
  "reason": "Found 1 damaged unit during monthly audit" 
}
```

#### Reserve Stock (Pending Corporate Quote)
- **Endpoint:** `POST /api/inventory/{productId}/reserve`
- **Payload:**
```json
{ "quantity": 10 }
```

### 3. Order Processing & Payment Simulation
**Scenario:** Testing the $200 threshold rule we implemented.

#### Successful Order (Over $200)
- **Goal:** Triggers the "Paid" workflow because total > $200.
- **Endpoint:** `POST /orders`
- **Payload:**
```json
{
  "items": [
    {
      "productId": "{laptop-id}",
      "quantity": 1
    }
  ]
}
```
- **Expected Result:** Order status moves to `Paid` automatically via the background event handler.

#### Failed Payment (Under $200)
- **Goal:** Triggers the "Cancelled" workflow because total < $200.
- **Endpoint:** `POST /orders`
- **Payload:**
```json
{
  "items": [
    {
      "productId": "{mouse-id}",
      "quantity": 2
    }
  ]
}
```
- **Expected Result:** Order status moves to `Cancelled` because the payment simulation fails for amounts under $200.

### 4. Auditing & Reports

#### List All Products
- **Endpoint:** `GET /products`
- **Goal:** Verify stock quantities and current prices across the catalog.

#### List All Orders
- **Endpoint:** `GET /orders`
- **Goal:** Check which orders were successful (`Paid`) and which were rejected by the payment simulation (`Cancelled`).

---

## 🛠️ Key Features
- **$200 Payment Rule**: Simulation logic where payments $\le$ $200 fail and orders are cancelled, while payments > $200 succeed.
- **Automated Seeding**: Configurable seeding via `SeedSettings` in `appsettings.json`.
- **Wolverine Mediator**: All endpoints use the bus pattern (`InvokeAsync`) to decouple the HTTP layer from business logic.
