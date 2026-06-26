<div align="center">

# 🐟 AquaFarm

### Smart Aquaculture Management System

**A full-stack web application for modern fish farm operations — monitor water quality, manage stock, schedule feeding, track revenue, and receive real-time alerts, all in one place.**

[![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=flat&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular_17-DD0031?style=flat&logo=angular&logoColor=white)](https://angular.io/)
[![MongoDB](https://img.shields.io/badge/MongoDB-47A248?style=flat&logo=mongodb&logoColor=white)](https://www.mongodb.com/)
[![SignalR](https://img.shields.io/badge/SignalR-Real--time-blue?style=flat)](https://dotnet.microsoft.com/apps/aspnet/signalr)

</div>

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Tech Stack](#-tech-stack)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Backend Setup](#1-backend-setup-net-10)
  - [Frontend Setup](#2-frontend-setup-angular-17)
- [Testing the App](#-testing-the-app)
- [Future Roadmap](#-future-roadmap)
- [Author](#-author)

---

## 🌊 Overview

AquaFarm digitizes the day-to-day operations of aquaculture farms. Farm operators get a real-time dashboard for water quality monitoring, automated disease alerts, stock tracking, and financial analytics — replacing manual logs with a secure, role-based web interface.

---

## ✨ Features

| Feature | Description |
|---|---|
| 🔐 **Auth & Roles** | JWT-based login, BCrypt hashing, OTP passwordless flow via Gmail SMTP. Admin & Viewer roles with strict data isolation. |
| 📊 **Dashboard** | Monthly revenue bar charts, stock distribution pie charts, and average FCR (Feed Conversion Ratio) tracking. |
| 💧 **Water Quality Alerts** | Monitors pH, dissolved oxygen, temperature, and ammonia. Triggers email + real-time in-app alerts (SignalR) on critical readings. |
| 🐠 **Stock & Pond Management** | Full CRUD for Ponds, Fish Stock, Feeding Schedules, Disease Alerts, and Catch/Revenue records. |
| 👥 **Multi-User Access** | Viewers link to an Admin's account to view and resolve data — without delete privileges. |

---

## 💻 Tech Stack

**Frontend**
- Angular 17 (Standalone Components) · TypeScript · RxJS
- Custom CSS with ocean-themed UI

**Backend**
- .NET 10 Web API · C#
- SignalR (real-time WebSockets)
- MailKit (SMTP email)
- JWT Bearer Authentication

**Database**
- MongoDB (NoSQL) · MongoDB.Driver for .NET

---

## 🚀 Getting Started

### Prerequisites

Make sure you have the following installed:

- [Node.js](https://nodejs.org/) v18+
- [Angular CLI](https://angular.io/cli) — `npm install -g @angular/cli`
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [MongoDB](https://www.mongodb.com/try/download/community) running on `localhost:27017`, or a MongoDB Atlas cluster
- A Gmail account with **2-Step Verification** enabled and a generated [App Password](https://myaccount.google.com/apppasswords)

### Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/AquaFarm.git
cd AquaFarm
```

---

### 1. Backend Setup (.NET 10)

```bash
cd backend
```

Open `appsettings.json` and fill in your configuration. **Never commit real secrets to Git** — use environment variables or [.NET Secret Manager](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) for production.

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "AquaFarm"
  },
  "Jwt": {
    "Key": "YOUR_SUPER_SECRET_JWT_KEY_MIN_32_CHARS",
    "Issuer": "AquaFarmApi",
    "Audience": "AquaFarmClient"
  },
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "SenderEmail": "your.email@gmail.com",
    "AppPassword": "your_16_letter_app_password_no_spaces"
  }
}
```

Then restore packages and run:

```bash
dotnet restore
dotnet run
```

> API runs at `http://localhost:5223`  
> Swagger docs at `http://localhost:5223/swagger`

---

### 2. Frontend Setup (Angular 17)

Open a new terminal:

```bash
cd frontend
npm install
ng serve
```

> App runs at `http://localhost:4200`

---

## 🧪 Testing the App

Work through these steps to verify everything is wired up correctly:

1. **Register an Admin** — Go to `http://localhost:4200/login`, switch to the Register tab, select the **Admin** role, and create your account.

2. **Test OTP login** — Log out and use **Login with OTP** to confirm Gmail SMTP is configured correctly.

3. **Test data isolation** — Log in as Admin and create a Pond. Log out, register a **Viewer** account, and enter your Admin's email in the "Linked Admin Email" field. The Viewer should see the Pond but have no Delete button.

4. **Trigger a water quality alert** — Create a Water Quality record with pH `5` or Dissolved Oxygen `1`. You should receive a real-time SignalR warning in the app and an email alert.

---

## 🔮 Future Roadmap

- **IoT Integration** — Automatic sensor data ingestion for water quality parameters
- **AI Predictions** — Feeding recommendations based on FCR trends and historical growth
- **Mobile App** — Native field app using Ionic/Capacitor
- **Cloud Deployment** — CI/CD pipeline to Azure/Render (backend) and Vercel (frontend)

---

## 👨‍💻 Author

**Chaitanya Kandula**  
B.Tech in Electronics and Communication Engineering · Full Stack Developer (.NET & Angular)
