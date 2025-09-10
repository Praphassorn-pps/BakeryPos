
# Bakery POS & Reservation System

A small full-stack web application for a bakery shop.

## Features
- POS-like product management
- Customer order and reservation system
- Authentication (Login / Register)
- CRUD for all entities

---

## Tech Stack

### Backend
- ASP.NET Core Web API
- Entity Framework Core (Npgsql)
- PostgreSQL 17
- JWT Authentication (Role-based)
- Layers: Controllers, Models, DbContext, Repositories

### Frontend
- Next.js 14 (TypeScript)
- Tailwind CSS
- Axios for API calls
- JWT stored in localStorage

### Database
- PostgreSQL 17
- Database: `bakery_pos`

---

## Getting Started

### Prerequisites
- Docker & Docker Compose
- Node.js (for frontend dev)
- .NET 8 SDK (for backend dev)

### Setup & Run (Recommended: Docker Compose)

1. Clone this repo
2. Run:
   ```sh
   docker-compose up --build
   ```
3. Access:
   - Backend API: http://localhost:5000
   - Frontend: http://localhost:3000
   - PostgreSQL: localhost:5432

### Manual Development

#### Backend
- Go to `backend/`
- Run migrations:
  ```sh
  dotnet ef database update
  ```
- Run API:
  ```sh
  dotnet run
  ```

#### Frontend
- Go to `frontend/`
- Install dependencies:
  ```sh
  npm install
  ```
- Run Next.js:
  ```sh
  npm run dev
  ```

---

## Entity Overview

### User
- Id, Username, PasswordHash, Role, CreatedAt
- Roles: Admin, Customer
- Default Admin: `admin / password123`

### Product
- Id, Name, Description, Price, Category, ImageUrl, CreatedAt
- Validation: Price > 0, Name required

### Order
- Id, OrderNumber, CustomerId, TotalPrice, Status, CreatedAt
- TotalPrice auto-calculated from OrderItems

### OrderItem
- Id, OrderId, ProductId, Quantity, Price

### Reservation
- Id, CustomerName, Phone, ProductId, Quantity, PickupDate, Status, CreatedAt

---

## API Endpoints

### AuthController
- `POST /api/auth/register` → Register new Customer
- `POST /api/auth/login` → Login with JWT

### ProductsController
- CRUD Products (Admin only for Create/Update/Delete)

### OrdersController
- CRUD Orders (Admin & Customer)
- Auto-handle OrderItems

### ReservationsController
- CRUD Reservations
- Customer can create reservation
- Admin can approve/update status

---

## UI Pages
- `/login` → Login form
- `/register` → Register new Customer
- `/dashboard` (Admin only) → Summary of sales, orders, reservations
- `/products` → List, Add, Edit, Delete products
- `/orders` → List customer orders, view details, update status
- `/reservations` → Customer: create new reservation, see status; Admin: approve/reject

---

## Theme
- Modern bakery POS style
- Soft pastel colors (cream, pink, brown)
- Friendly look with bakery images

---

## License
MIT
>>>>>>> e82157e (Initial commit: BakeryPOS project)
