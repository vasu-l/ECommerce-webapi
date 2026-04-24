# 🛒 ECommerce Web API

A robust backend e-commerce application built using **.NET Web API**, featuring complete order management, payment integration, and accounting synchronization with **PayPal** and **Xero**.

---

## 🚀 Features

### 👤 User & Authentication
- User Registration & Login
- JWT-based Authentication
- Role-based access (User, Admin, Platform Admin)

### 🛍️ Product Management
- Add / Update / Delete Products
- Product listing with filters
- Wishlist functionality

### 🛒 Cart & Orders
- Add to Cart / Remove from Cart
- Checkout flow
- Order & Transaction tracking

### 💳 Payment Integration (PayPal)
- PayPal REST API integration
- Order creation & capture
- Success / Cancel flow handling
- Webhook support for payment confirmation

### 📊 Accounting Integration (Xero)
- OAuth 2.0 authentication with Xero
- Invoice creation after successful payment
- Auto-mark invoices as **Paid**
- Multi-currency support

### 🛠️ Admin Features
- Admin role request & approval system
- Platform admin controls
- Transaction monitoring

---

## 🏗️ Project Architecture

```text
ECommerce
 ├── Controllers       → API endpoints
 ├── Services          → Business logic
 ├── Repository        → Data access layer
 ├── Data              → DB context & models
 ├── Middleware        → Exception handling
 └── DTOs              → Request/Response models

 🔄 Application Flow
🛒 Order Flow
User adds products to cart
Initiates checkout
Payment order created via PayPal
User completes payment
Payment captured and verified
Transaction stored in DB

PayPal Integration Flow
Create PayPal Order
Redirect user to PayPal
Handle success/cancel response
Capture payment using orderId
Update transaction status

📊 Xero Integration Flow
User authorizes via OAuth
Access token stored securely
After successful payment:
Create invoice in Xero
Mark invoice as Paid
Maintain sync between system and Xero

⚙️ Tech Stack
Backend: .NET Web API
Database: SQL Server (Entity Framework Core)
Authentication: JWT
Payment Gateway: PayPal REST API
Accounting: Xero API
Architecture: Repository Pattern + Unit of Work

🔐 Environment Setup

Update appsettings.json:

{
  "Jwt": {
    "Key": "your-secret-key"
  },
  "PayPal": {
    "ClientId": "your-client-id",
    "Secret": "your-secret"
  },
  "Xero": {
    "ClientId": "your-client-id",
    "ClientSecret": "your-secret",
    "RedirectUri": "your-redirect-url"
  }
}

▶️ Running the Application
dotnet restore
dotnet build
dotnet run

📌 API Endpoints (Sample)
Feature	Endpoint
Auth	/api/auth/login
Products	/api/product
Cart	/api/cart
Payment	/api/payment
Transactions	/api/transaction
Xero	/api/xero

🧪 Testing
Use Swagger UI for API testing
Validate payment flow using PayPal sandbox
Verify invoice creation in Xero sandbox

📈 Future Enhancements
Add frontend (React/Angular)
Implement caching (Redis)
Add logging (Serilog)
Improve performance & scalability

👨‍💻 Author
Developed as part of backend assignment to demonstrate:
API design
Integration handling
Clean architecture
Real-world payment & accounting workflows