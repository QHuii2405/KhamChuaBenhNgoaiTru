# Outpatient Clinic Management System (Hệ Thống Quản Lý Khám Chữa Bệnh Ngoại Trú)

## 📖 Overview
A comprehensive web-based Outpatient Clinic Management System built with **.NET 10** and **React**. The project follows **Clean Architecture** principles to ensure high maintainability, testability, and a clear separation of concerns.

## 🚀 Technologies & Architecture

### Backend
- **Framework:** C# 13, .NET 10, ASP.NET Core Web API
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, Web)
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **Security:** JWT Authentication

### Frontend
- **Framework:** React, Vite
- **UI Library:** Bootstrap / React-Bootstrap
- **Data Visualization:** Recharts
- **HTTP Client:** Axios
- **Other Tools:** qrcode.react (for Medical QR codes)

### Infrastructure
- **Containerization:** Docker & Docker Compose (for SQL Server environment)

## 🏗️ Project Structure
```text
QL_KCB_CleanArch/
├── QL_KCB.Domain/         # Enterprise logic, Entities, Enums
├── QL_KCB.Application/    # Business logic, Interfaces, DTOs, Services
├── QL_KCB.Infrastructure/ # Data access, EF Core, Repositories, External services
├── QL_KCB.Web/            # ASP.NET Core API Controllers, Authentication, Setup
├── ql_kcb_frontend/       # React SPA
└── docker-compose.yml     # Docker configuration for SQL Server
```

## ✨ Key Features
1. **Patient Management:** Register patients, generate Medical QR codes, and track histories.
2. **Medical Examination:** Doctor workflows, screening, diagnosing, and lab test results (Cận lâm sàng).
3. **Pharmacy & Inventory:** Manage medicines stock, prescribe medications, and track inventory.
4. **Billing & Cashier:** Process invoices, medical receipts, and generate PDF invoices.
5. **Admin & Roles:** Manage staff (doctors, receptionists, pharmacists) with JWT role-based access.

## 🛠️ How to Run Locally

### 1. Start the Database
The project uses Docker for the SQL Server database. Run the following command in the root folder:
```bash
docker-compose up -d
```

### 2. Run the Backend API
Update the connection string in `appsettings.json` if necessary, navigate to the Web API project, and run it:
```bash
cd QL_KCB.Web
dotnet run
```
The API will be available at `https://localhost:<port>`.

### 3. Run the Frontend
Open a new terminal, navigate to the frontend folder, install dependencies, and start the development server:
```bash
cd ql_kcb_frontend
npm install
npm run dev
```

## 📝 License
This project is developed as a technical project/thesis.
