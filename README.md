# EcommerceApi (ASP.NET Core Web API + MySQL + MCP)

A layered **ASP.NET Core Web API** e-commerce backend backed by **MySQL** (`app_db`) via **Entity Framework Core**, featuring API versioning (`/api/v1`), Swagger/OpenAPI documentation, JWT authentication with role-based access control, dynamic product querying/pagination, shopping cart management, and a built-in **Model Context Protocol (MCP)** server (`/mcp`) for AI tool integration.

---

## Tech Stack

- **Framework:** ASP.NET Core Web API (.NET 8 / .NET 9)
- **Database & ORM:** MySQL (`app_db`) + Pomelo Entity Framework Core for MySQL
- **Authentication:** JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) with Role-Based Access Control (`admin`, `customer`)
- **API Documentation:** Swagger / Swashbuckle (`/swagger`)
- **AI / Agent Integration:** Model Context Protocol (`ModelContextProtocol.AspNetCore`) over Streamable HTTP (`/mcp`)
- **Hosting:** Kestrel (local development) & IIS (`AspNetCoreModuleV2` in-process hosting)

---

## Project Architecture

The solution follows a clean, layered architecture separating HTTP transport, MCP tools, business logic, data access, and persistence:

```text
EcommerceApi/
├── Controllers/
│   └── V1/
│       ├── AuthController.cs       # Registration & login endpoints
│       ├── ProductsController.cs   # Catalog browsing, filtering & admin CRUD
│       └── CartController.cs       # Authenticated user shopping cart endpoints
├── DTOs/
│   ├── Auth/                       # Register, login, and token response DTOs
│   ├── Common/                     # ApiResponse<T> wrapper & PagedResult<T>
│   ├── Products/                   # ProductQueryDto, CreateProductDto, ProductResponseDto
│   └── Cart/                       # AddToCartDto, UpdateCartItemDto, CartResponseDto
├── Entities/
│   ├── User.cs                     # Maps to `users`
│   ├── Product.cs                  # Maps to `products`
│   └── CartItem.cs                 # Maps to `cart_items`
├── Data/
│   └── AppDbContext.cs             # EF Core DbContext & MySQL fluent mappings
├── Mcp/
│   ├── ProductTools.cs             # MCP tools for catalog search, lookup & creation
│   └── CartTools.cs                # Authenticated MCP tools for cart operations
├── Middlewares/
│   └── GlobalExceptionMiddleware.cs # Centralized exception-to-JSON error handling
├── Repositories/                   # Data access abstractions & EF Core implementations
├── Services/                       # Business logic, JWT issuance & password hashing
├── appsettings.json                # Database connection string & JWT configuration
└── Program.cs                      # DI container, AuthN/AuthZ, Swagger & MCP mapping
```

---

## Prerequisites

- [.NET 8.0 or .NET 9.0 SDK](https://dotnet.microsoft.com/download)
- **MySQL Server 8.0+** and MySQL Workbench (or CLI)
- *(Optional)* **Node.js / npx** to run `@modelcontextprotocol/inspector` for testing `/mcp`
- *(Optional for Windows deployment)* **IIS** with the **ASP.NET Core Runtime & Hosting Bundle**

---

## Database Setup (`app_db`)

Create the database and tables in MySQL Workbench (or via EF Core migrations):

```sql
CREATE DATABASE IF NOT EXISTS app_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE app_db;

CREATE TABLE IF NOT EXISTS users (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'customer',
    status TINYINT(1) NOT NULL DEFAULT 1,
    created_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS products (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    title VARCHAR(255) NOT NULL,
    price DECIMAL(10, 2) NOT NULL,
    description TEXT NOT NULL,
    category VARCHAR(100) NOT NULL,
    image VARCHAR(500) NOT NULL,
    stock INT UNSIGNED NOT NULL DEFAULT 0,
    rating_rate DECIMAL(3, 2) NOT NULL DEFAULT 0.00,
    rating_count INT UNSIGNED NOT NULL DEFAULT 0,
    created_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    INDEX idx_products_category (category)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS cart_items (
    id INT UNSIGNED NOT NULL AUTO_INCREMENT,
    user_id INT UNSIGNED NOT NULL,
    product_id INT UNSIGNED NOT NULL,
    quantity INT UNSIGNED NOT NULL DEFAULT 1,
    created_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    updated_at DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (id),
    UNIQUE KEY uq_cart_items_user_product (user_id, product_id),
    CONSTRAINT fk_cart_items_user
        FOREIGN KEY (user_id) REFERENCES users (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_cart_items_product
        FOREIGN KEY (product_id) REFERENCES products (id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;
```

---

## Configuration (`appsettings.json`)

Configure your MySQL connection string and JWT settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=app_db;User=root;Password=YOUR_PASSWORD;"
  },
  "Jwt": {
    "Key": "REPLACE_WITH_A_STRONG_SECRET_KEY_AT_LEAST_32_CHARS",
    "Issuer": "EcommerceApi",
    "Audience": "EcommerceApiClients",
    "ExpiresInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> **Note:** Do not include X DevAPI options such as `xpoprovider` in `DefaultConnection`; `MySqlConnector` uses standard TCP parameters (`Server`, `Port`, `Database`, `User`, `Password`).

---

## Running Locally

1. Restore dependencies and build the project:
   ```bash
   dotnet restore
   dotnet build
   ```
2. Start the API:
   ```bash
   dotnet run --urls http://localhost:5140
   ```
3. Open **Swagger UI** in your browser:
   ```text
   http://localhost:5140/swagger
   ```

---

## REST API Endpoints (`/api/v1`)

### Authentication (`/api/v1/auth`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/register` | Public | Register a new customer account |
| `POST` | `/api/v1/auth/login` | Public | Authenticate and receive a JWT Bearer token |

### Products (`/api/v1/products`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/products` | Public | List products with category, search, price range, sort, and pagination filters |
| `GET` | `/api/v1/products/{id}` | Public | Retrieve single product details by ID |
| `POST` | `/api/v1/products` | `admin` role | Create a new product in the catalog |

### Cart (`/api/v1/cart`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/cart` | Authenticated | Fetch all items in the current user's cart |
| `POST` | `/api/v1/cart` | Authenticated | Add a product to the cart or increment quantity |
| `PUT` / `PATCH` | `/api/v1/cart/{id}` | Authenticated | Update the quantity of an existing cart item |
| `DELETE` | `/api/v1/cart/{id}` | Authenticated | Remove an item from the cart |

> **Using Protected Endpoints in Swagger:** Log in via `POST /api/v1/auth/login`, copy the returned JWT token, click **Authorize** in Swagger UI, and enter `Bearer <your_token>`.

---

## Model Context Protocol (MCP) Integration

The API exposes a Streamable HTTP MCP endpoint at **`/mcp`** (`app.MapMcp("/mcp")`) powered by `ModelContextProtocol.AspNetCore`, delegating directly to `IProductService` and `ICartService`.

### Available MCP Tools
- **`ProductTools`**
  - `SearchProducts` — Filter, sort, and paginate products by category, keyword, and price range.
  - `GetProductById` — Fetch full details and stock availability for a product ID.
  - `CreateProduct` — Create a catalog item (requires an authenticated `admin` JWT).
- **`CartTools`** *(requires authenticated user JWT)*
  - `GetMyCart` — View items in the authenticated user's cart.
  - `AddToCart` — Add a product and quantity to the user's cart.
  - `UpdateCartItemQuantity` — Modify the quantity of an existing cart item.
  - `RemoveFromCart` — Remove an item from the user's cart.

### Testing `/mcp` with MCP Inspector
1. Start the API (`dotnet run --urls http://localhost:5140`).
2. Launch MCP Inspector:
   ```bash
   npx @modelcontextprotocol/inspector
   ```
3. In Inspector, choose **Streamable HTTP**, connect to `http://localhost:5140/mcp`, and optionally add `Authorization: Bearer <your_jwt_token>` under **Authentication / Custom Headers** to test user cart or admin tools.

### Configuring `.vscode/mcp.json`
To register the local MCP server in VS Code:

```json
{
  "servers": {
    "ecommerce-api": {
      "type": "http",
      "url": "http://localhost:5140/mcp",
      "headers": {
        "Authorization": "Bearer YOUR_JWT_TOKEN_HERE"
      }
    }
  }
}
```

---

## Deploying to IIS (Windows)

1. **Install the .NET Hosting Bundle:** Install the ASP.NET Core Runtime & Hosting Bundle matching your target .NET version, then restart IIS:
   ```bash
   net stop was /y && net start w3svc
   ```
2. **Publish the Release Build:**
   ```bash
   dotnet publish -c Release -o C:\inetpub\EcommerceApi
   ```
3. **Configure IIS Application Pool:**
   - Open **IIS Manager (`inetmgr`)** → **Application Pools** → **Add Application Pool**.
   - Set **.NET CLR version** to **No Managed Code** and **Managed pipeline mode** to **Integrated**.
4. **Create Website & Permissions:**
   - Point the site's **Physical path** to `C:\inetpub\EcommerceApi` and assign the new application pool.
   - Grant **Read & execute** permissions on `C:\inetpub\EcommerceApi` to `IIS_IUSRS` and `IIS AppPool\<YourPoolName>`.
   - Ensure `appsettings.Production.json` has valid `ConnectionStrings:DefaultConnection` and `Jwt` settings.
