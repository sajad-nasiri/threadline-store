# THREADLINE — Full-stack streetwear store

THREADLINE is a demo full-stack store built with Next.js 15, React 19, ASP.NET Core 8 (Clean Architecture), EF Core and PostgreSQL. Checkout is simulated; no real payment is processed.

## Features

- Public storefront, product list/detail and category pages load the catalog from PostgreSQL through the API.
- Eight sample products are seeded into the database when the database is first created.
- Admin dashboard is protected by JWT role authorization. Admin can create/edit/deactivate products and update order status; changes are saved to PostgreSQL and the public catalog refreshes.
- Customer registration stores a password hash and immediately returns a JWT. The frontend stores the token and redirects directly to `/account` — no second login step.
- Login, profile read/update, authenticated checkout, and customer-specific order history.
- Order prices are calculated by the backend from current database product prices; the frontend cannot set its own price.
- Cart is kept in browser localStorage; user profile, products, and orders are stored in PostgreSQL.

## Requirements

- Node.js 20+
- .NET 8 SDK
- Docker Desktop / Docker Engine

## First-time setup

### 1. Start PostgreSQL

From the project root:

```bash
docker compose up -d postgres
```

### 2. Start the backend

```bash
cd backend
dotnet restore Threadline.sln
dotnet run --project src/Threadline.Api
```

- API: http://localhost:5080
- Swagger: http://localhost:5080/swagger

On first startup, EF Core `EnsureCreated` creates the schema, seeds the eight products, and creates the demo administrator if it does not already exist.

### 3. Start the frontend

In a second terminal:

```bash
cd frontend
cp .env.example .env.local
npm install
npm run dev
```

Open http://localhost:3000

## Demo administrator

- Email: `admin@threadline.local`
- Password: `Admin123!`

Open `/login` and sign in. The app routes the administrator to `/admin`. Change these credentials and the JWT signing key before any deployment. They are development-only defaults.

## Main API routes

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET | `/api/products` | Public | Active product catalog |
| POST | `/api/auth/register` | Public | Create account and return JWT |
| POST | `/api/auth/login` | Public | Login and return JWT |
| GET / PUT | `/api/auth/me` | Customer/Admin | Read/update own profile |
| POST | `/api/orders` | Customer | Create order; server calculates prices |
| GET | `/api/orders/mine` | Customer | Own order history |
| GET | `/api/orders` | Admin | All orders |
| PATCH | `/api/orders/{id}/status` | Admin | Update order status |
| GET / POST | `/api/admin/products` | Admin | List/create products |
| PUT / DELETE | `/api/admin/products/{id}` | Admin | Edit/deactivate product |

## Important database note when upgrading an older starter database

This project uses `EnsureCreated` for a quick local prototype, not EF Core migrations. `EnsureCreated` does **not** modify an existing database schema. If you already ran an older THREADLINE version against the same PostgreSQL volume, its old tables will not be upgraded automatically.

For a disposable local development database only, you can recreate the Docker volume so the new schema and seed data are created:

```bash
docker compose down -v
docker compose up -d postgres
```

**Warning:** `docker compose down -v` permanently deletes the PostgreSQL data in that Docker volume, including any orders/accounts you want to keep. Back up first. If you need to preserve existing data, do not run that command; create and apply proper EF Core migrations for your existing database before starting this version.

## Before production

This is a learning/demo project, not production-ready commerce software. Add EF Core migrations, secret management, HTTPS, secure HttpOnly cookie-based token handling/refresh-token rotation, email verification, password reset, rate limiting, inventory reservation, shipping/tax rules, audit logging, and a real payment provider. Replace demo credentials and signing key. Configure allowed frontend origins for your deployment.
