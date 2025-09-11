# OTP Banking System

A secure, user friendly, time-bound **One-Time Password (OTP) system** for a banking application, built with **.NET 8** for the backend and **React + Vite** for the frontend.

---

## Features

- Secure OTP generation with HMAC-SHA256  
- Time-bound OTPs with automatic expiry  
- User-friendly web interface  
- Clear error handling for invalid or expired OTPs  
- Unit-tests for the backend (services + controllers)

---

## Setup & Installation

### Backend

```bash
cd otp-backend/OtpProject
dotnet restore
dotnet build
dotnet run
```

Runs on https://localhost:7000 by default.

### Frontend

```bash
cd otp-frontend
npm install
npm run dev
```

Runs on https://localhost:5173 by default.

### Configuration

OTP expiry and secret key in appsettings.json:

```json
{
  "OtpExpirySeconds": 30,
  "OtpSecretKey": "DefaultSecretKey123!@#"
}
```

For production, set the environment variable OtpSecretKey that will overwrite the default key set in appsettings.json.

### Testing

```bash
cd otp-backend/OtpProject.Tests
dotnet test
```

Tests cover OTP generation, validation, and controller endpoints.

### Usage

1. Start backend and frontend
2. Enter a User ID → click Generate OTP
3. OTP appears in a toast message
4. Enter OTP and user ID → click Validate OTP

![OTP Form Screenshot](./assets/valid-otp-ss.png)
