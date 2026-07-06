# ECommerce

I built this project — a full-stack e-commerce platform with a .NET 9 Web API backend and a React + TypeScript frontend.

## Tech Stack

**Backend:** ASP.NET Core 9, Entity Framework Core, PostgreSQL, Auth0 (JWT), AutoMapper, Swagger

**Frontend:** React 18, TypeScript, Vite, Tailwind CSS, React Router, React Three Fiber (3D), Framer Motion, Auth0 React SDK, React Hook Form + Zod, Playwright

## Features

- Role-based authorization (Admin, Seller, Customer, OrderManager, CustomerSupport)
- Hierarchical product catalog (18 main categories, subcategories, leaf categories)
- Shopping cart management & checkout flow
- Order management with status tracking
- Address management
- User profiles & role selection
- Auth0 authentication with JWT bearer tokens
- Seller dashboard (products, orders, revenue, low-stock alerts)
- Swagger/OpenAPI documentation
- E2E testing with Playwright

## Docker (Quick Start for Reviewers)

Get the entire stack running with a single command — no manual setup required.

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Setup

1. **Create `frontend/.env`** (the frontend build will fail without it):

   ```env
   VITE_AUTH0_DOMAIN=your-domain.auth0.com
   VITE_AUTH0_CLIENT_ID=your-client-id
   VITE_AUTH0_AUDIENCE=https://your-api-audience
   VITE_API_BASE_URL=http://localhost:8080
   ```

2. **Build and start all services:**

   ```bash
   docker compose up --build
   ```

3. **Access the application:**

   | Service     | URL                                |
   | ----------- | ---------------------------------- |
   | Frontend    | http://localhost                   |
   | Backend API | http://localhost:8080              |
   | Swagger UI  | http://localhost:8080/swagger      |
   | PostgreSQL  | localhost:5432 (postgres/postgres) |

### ⚠️ Authentication Note

The UI will load and you can browse the landing page, but **login requires valid Auth0 credentials**. To enable full functionality:

- **Option 1 (recommended):** Create a free [Auth0](https://auth0.com/) account, set up an Application and API, then update `frontend/.env` and `docker-compose.yml` with your own Domain, Client ID, and Audience.
- **Option 2:** If you have existing Auth0 credentials, update the environment files and rebuild: `docker compose up --build`.

### Troubleshooting

- **Frontend shows blank page or API errors:** Ensure `frontend/.env` exists with all four variables (the example above works as a placeholder, but Auth0 values must be valid for login).
- **Port conflicts:** If ports 80, 8080, or 5432 are in use, update the `ports:` mapping in `docker-compose.yml`.
- **Rebuild after changes:** Run `docker compose up --build` to rebuild images after modifying `.env` or configuration files.

## Prerequisites (Manual Setup)

- .NET 9 SDK
- Node.js 18+
- PostgreSQL
- Auth0 account

## Getting Started

### Backend

```sh
cd ECommerce
dotnet restore
# Update appsettings.json with your PostgreSQL connection string and Auth0 settings
dotnet ef database update
dotnet run
```

Swagger UI is available at the root URL in development mode.

### Frontend

```sh
cd frontend
npm install
# Copy .env.example to .env and configure Auth0 + API URL
npm run dev
```

### Tests

```sh
npm test              # headless Playwright
npm run test:headed   # headed Playwright
```

## Project Structure

```
ECommerce/
├── ECommerce/           # .NET 9 Web API
│   ├── Controllers/     # Address, Cart, Category, Order, Product, Profile, User
│   ├── Data/            # EF Core DbContext, migrations, seed data
│   ├── Model/           # Entities, DTOs, enums (OrderStatus, PaymentMethod, UserRole)
│   ├── Services/        # Business logic layer
│   └── Authorization/   # Role & resource-based policy handlers
├── frontend/            # React + TypeScript SPA
│   ├── src/
│   │   ├── components/  # UI components (Layout, Landing, shared)
│   │   ├── contexts/    # Cart, Theme, UserProfile providers
│   │   ├── hooks/       # Auth, cart, addresses, orders, etc.
│   │   ├── pages/       # All route pages
│   │   ├── schemas/     # Zod validation schemas
│   │   ├── services/    # API client & service modules
│   │   ├── types/       # TypeScript interfaces
│   │   └── styles/      # Global CSS
│   └── e2e/             # Playwright end-to-end tests
└── landing-page.png     # Landing page preview
```
