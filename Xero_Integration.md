# Xero Integration Documentation

## Table of Contents

* Overview
* Architecture
* Base URLs
* Xero App Setup & OAuth 2.0
* Contacts API
* Invoices API
* Payments API
* Endpoint Summary
* Common Errors
* Constants Reference

---

## 1. Overview

This document describes the complete Xero accounting integration built for the ECommerce Platform.

### Key Features

* OAuth 2.0 Authentication (Authorization Code Flow)
* Contact creation/retrieval per account owner
* Automatic invoice creation on successful payment
* Invoice marked as paid using PayPal reference
* Invoice voided on payment failure
* Automatic token refresh handling

---

## 2. Architecture

The integration follows a clean separation of concerns:

### Components

**XeroHttpClient**

* Handles all HTTP communication
* Manages headers, tokens, and base URLs

**XeroService**

* Handles business logic
* Manages contacts, invoices, payments, and token lifecycle

---

## 3. Base URLs

| Purpose          | URL                                     |
| ---------------- | --------------------------------------- |
| Accounting API   | https://api.xero.com/api.xro/2.0        |
| Identity / Token | https://identity.xero.com/connect/token |
| Connections      | https://api.xero.com/connections        |

---

## 4. Xero App Setup & OAuth 2.0

### 4.1 App Configuration

1. Go to: https://developer.xero.com/app/manage
2. Create a new app (Web App)
3. Add Redirect URI
4. Copy Client ID & Secret

### appsettings.json

```json
"Xero": {
  "ClientId": "YOUR_CLIENT_ID",
  "ClientSecret": "YOUR_CLIENT_SECRET",
  "RedirectUri": "https://yourdomain.com/xero/callback",
  "PaymentAccountCode": "459"
}
```

---

### 4.2 OAuth Flow

1. User clicks "Connect to Xero"
2. Redirect to Xero login
3. Xero returns `code`
4. Exchange code for tokens
5. Store tokens & tenant ID

---

### Token Exchange API

**POST** https://identity.xero.com/connect/token

```text
grant_type=authorization_code
&code=AUTH_CODE
&redirect_uri=YOUR_REDIRECT_URI
```

---

## 5. Contacts API

### Key Rule

Invoices are always created under the **account owner's email**.

---

### Get Contacts

**GET** `/Contacts`

---

### Create Contact

**POST** `/Contacts`

```json
{
  "Contacts": [
    {
      "Name": "owner@example.com",
      "EmailAddress": "owner@example.com"
    }
  ]
}
```

---

## 6. Invoices API

### Create Invoice

**POST** `/Invoices`

```json
{
  "Invoices": [
    {
      "Type": "ACCREC",
      "Status": "AUTHORISED",
      "CurrencyCode": "INR",
      "LineItems": [
        {
          "Description": "Product",
          "Quantity": 2,
          "UnitAmount": 100,
          "AccountCode": "200"
        }
      ]
    }
  ]
}
```

---

### Void Invoice (Payment Failed)

```json
{
  "Invoices": [
    {
      "InvoiceID": "xxx",
      "Status": "VOIDED"
    }
  ]
}
```

⚠️ Use **VOIDED**, not CANCELLED

---

## 7. Payments API

### Mark Invoice as Paid

**POST** `/Payments`

```json
{
  "Payments": [
    {
      "Invoice": { "InvoiceID": "xxx" },
      "Account": { "Code": "459" },
      "Amount": 100,
      "Reference": "PAYPAL_CAPTURE_ID"
    }
  ]
}
```

---

## 8. Endpoint Summary

| Method | Endpoint       | Purpose        |
| ------ | -------------- | -------------- |
| POST   | /connect/token | Get tokens     |
| GET    | /connections   | Get tenant ID  |
| GET    | /Contacts      | Get contacts   |
| POST   | /Contacts      | Create contact |
| POST   | /Invoices      | Create invoice |
| POST   | /Payments      | Mark paid      |
| POST   | /Invoices/{id} | Void invoice   |

---

## 9. Common Errors

| Error                    | Fix                    |
| ------------------------ | ---------------------- |
| Account code 200 invalid | Check SalesAccountCode |
| Account code 459 invalid | Check BankAccountCode  |
| Currency not enabled     | Enable in Xero         |
| Cannot void invoice      | Must be AUTHORISED     |

---

## 10. Constants

| Name                   | Value      |
| ---------------------- | ---------- |
| InvoiceType            | ACCREC     |
| InvoiceStatus          | AUTHORISED |
| InvoiceStatusCancelled | VOIDED     |
| BankAccountCode        | 459        |
| SalesAccountCode       | 200        |
| Currency               | INR        |

---

## 11. Flow Summary

User → PayPal Payment → Success
→ Create Contact → Create Invoice → Mark Paid → Xero

Failure Flow:
User → Payment Failed → Void Invoice

---

## Conclusion

This integration ensures:

* Accurate accounting records
* Automated invoice lifecycle
* Clean error handling
* Scalable architecture
