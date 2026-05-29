# Perfume Store — E-Commerce Platform

A full-stack ASP.NET Core MVC e-commerce application for a luxury perfume boutique. Built with clean layered architecture, bilingual support (Arabic/English with full RTL), role-based authentication, and an admin dashboard.

## ✨ Features

### Customer
- Browse perfumes with advanced search & filtering (by category, gender, brand)
- Add to cart (session-based, works for guests)
- Secure checkout with shipping details
- Order history & tracking
- Bilingual UI (Arabic ↔ English) with one-click toggle and full RTL support

### Admin
- Dashboard with key metrics (revenue, orders, customers, products)
- Full product CRUD with image upload
- Order management with status workflow (Pending → Processing → Shipped → Delivered)
- Role-protected routes

## 🛠️ Tech Stack

- **Framework:** ASP.NET Core 8 (MVC)
- **ORM:** Entity Framework Core 8 (Code-First, Migrations)
- **Database:** SQL Server LocalDB
- **Auth:** ASP.NET Identity (roles, cookies)
- **Frontend:** Razor Views, Bootstrap 5, custom CSS (Playfair Display + Jost)
- **Localization:** IStringLocalizer + .resx resources

## 🏛️ Architecture

Layered architecture (within a single project, organized by namespace):
**Design patterns used:** Repository, Unit of Work, Dependency Injection, ViewModel/DTO separation, Service Layer.
PerfumeStore/
├── Models/              # Domain entities & enums
├── Data/                # DbContext, Repositories, Migrations, Seeder
│   └── Repositories/    # Repository Pattern + Unit of Work
├── Services/            # Business logic
│   ├── Interfaces/
│   └── Implementations/
├── ViewModels/          # DTOs for views
├── Controllers/
├── Views/
├── Resources/           # AR/EN .resx files
└── wwwroot/             # Static assets

## 🔐 Security Highlights

- CSRF protection (`[ValidateAntiForgeryToken]` on all POST endpoints)
- Role-based authorization (`[Authorize(Roles = "Admin")]`)
- IDOR prevention (orders are checked against the authenticated user)
- Server-side price validation (cart prices re-validated from DB at checkout)
- Safe file uploads (extension whitelist, size limit, random filenames)
- Database transactions for order creation + stock decrement
- Open-redirect prevention (`Url.IsLocalUrl`)

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider
- SQL Server LocalDB (comes with Visual Studio)

### Setup
```bash
git clone https://github.com/AboodAbualrub03/PerfumeStore.git
cd PerfumeStore
dotnet restore
dotnet run
```

The app will:
1. Apply migrations automatically on startup
2. Seed default roles (`Admin`, `Customer`)
3. Seed an admin user and sample categories/products

### Default Admin Credentials
Email:    admin@perfumestore.com
Password: Admin@123


## 📸 Screenshots

### Home — Luxury Hero
![Home Page](docs/screenshots/home.png)

### Product Collection
![Products](docs/screenshots/products.png)

### Shopping Cart
![Cart](docs/screenshots/cart.png)

### Admin Dashboard
![Admin Dashboard](docs/screenshots/dashboard.png)

## 📝 License

MIT — feel free to use this as reference for your own projects.

---

Built by **Abood Abualrub** — [LinkedIn](https://www.linkedin.com/in/abdelrahman-abualrub-a66482304/)