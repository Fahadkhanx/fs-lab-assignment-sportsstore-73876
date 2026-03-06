# SportsStore Modernization Project

## 👤 Student Details
- **Full Name:** Shah Fahad
- **Student ID:** 73876

---

## 🚀 Overview
This project is a modernize version of the SportsStore application, upgraded to **.NET 10.0**. It includes structured logging with **Serilog**, secure payment processing with **Stripe**, and an automated CI pipeline using **GitHub Actions**.

## 🛠 Features & Updates

### 🟢 Part A: .NET 10 Upgrade
- Upgraded project targeting from `net6.0` to `net10.0`.
- All NuGet dependencies updated to version `10.0.0` or latest compatible versions (EF Core, Identity, etc.).
- Verified solution stability and resolved cross-version dependencies.
Part A : Implemented 

### 🟢 Part B: Serilog Integration
- Integrated **Serilog.AspNetCore** for structured logging.
- Configured logging via `appsettings.json`.
- **Sinks:**
    - **Console:** Colored logs for development.
    - **File:** Daily rolling JSON formatted logs in `Logs/` directory.
- **Structured Properties:** Logged startup events, checkout attempts, order creation success, and unhandled exceptions.

Part B : Implemented 

### 🟢 Part C: Stripe Payment Integration
- Integrated official **Stripe.net SDK**.
- Implemented **Stripe Elements** in the frontend for secure card capture.
- **Service Layer:** Created `StripeService` for clean separation of payment logic.
- **Checkout Flow:** Payment is processed and confirmed via Stripe *before* the order is saved to the database.
- **Data Security:** API keys are handled via Configuration/User Secrets.

### 🟡 Part D: GitHub Actions CI
- Created workflow in `.github/workflows/ci.yml`.
- Automatically restores dependencies, builds the solution, and runs tests.
- Triggers on push to `main` and all pull requests.
- Includes automated test reporting.

---

## 🏗 How to Run Locally

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB
- https://datalust.co/seq

### 2. Stripe Configuration (Security)
DO NOT hardcode keys in `appsettings.json`. Instead, use **User Secrets**:
```bash


dotnet user-secrets init
dotnet user-secrets set "Stripe:PublishableKey" "your_pk_test_..."
dotnet user-secrets set "Stripe:SecretKey" "your_sk_test_..."
```

### 3. Build & Run
```bash
dotnet restore
dotnet build
dotnet run --project SportsStore
```

---

Seq sink: http://localhost:5341 default Seq URL

Working  Card  4242 4242 4242 4242
not working card 4000 0000 0000 0002
