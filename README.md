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
- **Service Layer:** `IStripePaymentService` / `StripePaymentService` for payment logic.
- **Checkout Flow:** Payment is processed and confirmed via Stripe *before* the order is saved to the database.
- **Success / Cancel / Failure:** Handled with logging (OrderController + Seq).
- **Card declined:** Stripe sends `payment_intent.payment_failed` to our **webhook**; we log it so it appears in **Seq** (see Webhook setup below).
- **Data Security:** API keys and webhook secret via User Secrets.

### 🟢 Part D: GitHub Actions CI
- Workflow defined in `.github/workflows/ci.yml`.
- Job **build** runs on `ubuntu-latest` and:
  - Sets up **.NET 10.0**.
  - Restores dependencies for `SportsSln.sln`.
  - Builds in **Release** configuration.
  - Runs tests with `dotnet test` and writes a `test_results.trx` report.
- Uses `dorny/test-reporter@v1` to publish a **“.NET Tests”** check run with detailed test results.
- CI runs on **every push** and **every pull request** on any branch (not just `main`).
- Job has `checks: write` permission so the test report can create GitHub Checks.

Part D : Implemented

---

## 🏗 How to Run Locally

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB
- https://datalust.co/seq

### 2. Stripe Configuration (Security)
DO NOT hardcode keys in `appsettings.json`. Instead, use **User Secrets** from the `SportsStore` project:
```bash


dotnet user-secrets init
dotnet user-secrets set "Stripe:PublishableKey" "your_pk_test_..."
dotnet user-secrets set "Stripe:SecretKey" "your_sk_test_..."
```

### 3. Stripe Webhook + Decline Logging to Seq
When a card is **declined** on Stripe’s page, Stripe notifies our app via a **webhook** at `POST /webhooks/stripe`. We log that event so it appears in **Seq**.

1. **Run the app (Development, port 5000)**
   ```bash
   dotnet run --project SportsStore
   ```

2. **Start Stripe CLI webhook forwarding**
   ```bash
   stripe listen --forward-to http://localhost:5000/webhooks/stripe
   ```
   The CLI will print a **webhook signing secret** (`whsec_...`).

3. **Development convenience – skip signature verification**
   - `appsettings.Development.json` contains:
     ```json
     "Stripe": {
       "SkipWebhookSignatureVerification": true
     }
     ```
   - In Development this means:
     - Webhook requests always return **200 OK** (no 400/500 because of secret mismatch).
     - The raw JSON payload is parsed and important events are logged to Seq:
       - `payment_intent.payment_failed` →  
         `Stripe card declined / payment failed (dev). PaymentIntentId: ..., ErrorCode: ..., ErrorMessage: ...`
       - `charge.failed` →  
         `Stripe charge failed (dev, e.g. card declined). ChargeId: ..., FailureCode: ..., FailureMessage: ...`
       - `checkout.session.expired` →  
         `Stripe checkout session expired (dev). SessionId: ...`

4. **Proper signature verification (optional, production-style)**
   - Set `"SkipWebhookSignatureVerification": false` in `appsettings.Development.json`.
   - Keep Stripe CLI running:
     ```bash
     stripe listen --forward-to http://localhost:5000/webhooks/stripe
     ```
   - Copy the `whsec_...` value printed by Stripe CLI and configure it:
     ```bash
     dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..."
     ```
   - Now the webhook uses Stripe’s official signature verification; invalid signatures will be rejected.

   ```bash
   stripe listen --forward-to https://localhost:7XXX/webhooks/stripe
   ```
   (Replace port with your app’s HTTPS port.) The CLI will print a **webhook signing secret** (`whsec_...`).

5. **Decline test card**
   - Use card `4000 0000 0000 0002` at checkout.
   - Stripe marks the payment as failed and sends `payment_intent.payment_failed` / `charge.failed` to our webhook.
   - Our app logs the decline so it appears in **Seq** as described above.

### 4. Build & Run (manual)
```bash
dotnet restore
dotnet build
dotnet run --project SportsStore
```

---

## 📊 Seq Logging

- Serilog is configured to send logs to **Seq** via the `Seq` sink in `appsettings.json`:
  - Default URL: `http://localhost:5341`
- To use Seq:
  1. Install Seq from `https://datalust.co/seq`.
  2. Run the Seq service and open the UI in your browser.
  3. Start the SportsStore app and exercise:
     - Normal browsing, checkout, order completion.
     - Stripe success and decline flows.
  4. In Seq you should see:
     - Application startup / shutdown logs.
     - `OrderController` checkout + payment success logs.
     - Stripe webhook logs for:
       - `payment_intent.payment_failed` / `charge.failed` (card declined).
       - `checkout.session.expired`.

### 💳 Test Cards

- **Successful payment:** `4242 4242 4242 4242`
- **Card declined:** `4000 0000 0000 0002`
