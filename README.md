# Fargo Spa & Wellness

An ASP.NET Core Blazor web application for spa management, featuring appointment booking, staff scheduling, and role-based access control with SQL Server integration.

## Demo

[![Demo Video](assets/demo-thumbnail.png)](https://youtu.be/XRLSmR4kl9I)

*Click the image above to watch the full demo*

## Features

- **Appointment Management**: Interactive calendar booking with real-time availability
- **Staff Scheduling**: Complete weekly schedule management for spa employees
- **Role-Based Access**: Distinct interfaces for guests, clients, staff, and administrators
- **Service Management**: CRUD operations for spa services with pricing and duration
- **User Authentication**: ASP.NET Core Identity with secure registration and login
- **Real-Time Filtering**: Search and filter appointments, schedules, and services

## Tech Stack

- ASP.NET Core 9.0 with Blazor Server
- SQL Server LocalDB with Entity Framework Core
- ASP.NET Core Identity
- Bootstrap 5.3

## Database

The system manages 5 interconnected tables with proper foreign key relationships for data integrity.

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- SQL Server LocalDB

### Setup

1. Clone the repository
2. Restore dependencies:
```bash
dotnet restore
```
3. Update the database:
```bash
dotnet ef database update
```
4. Run the application:
```bash
dotnet run
```
5. Navigate to `https://localhost:7281`

### Test Accounts

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@test.com | Test123! |
| Staff | staff@test.com | Test123! |
| Client | registered@test.com | Test123! |

## Usage

**For Clients:**
- Browse services and pricing
- Book appointments with calendar interface
- Manage personal bookings

**For Staff:**
- View daily/weekly schedules
- Mark appointments complete
- Update availability

**For Admins:**
- Manage users and employees
- Configure services and pricing
- View analytics and reports

## Project Structure

```
src/
├── Components/Pages/      # Blazor pages and components
├── Data/                  # DbContext and migrations
├── Models/                # Domain entities
└── wwwroot/              # Static assets
```

## Team

Collaborative team project for Modern Software Development at North Dakota State University.
