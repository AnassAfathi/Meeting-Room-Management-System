# Besprechungsraum Management System

A web-based meeting room reservation system developed as my final project for the **German IHK apprenticeship (Fachinformatiker für Anwendungsentwicklung)**.

The application allows employees to reserve meeting rooms, prevents double bookings through conflict detection, and provides administrators with management functions for rooms and reservations.

---

## Features

### Authentication & Authorization
- User registration and login
- JWT-based authentication
- Role-based authorization (Admin / User)
- Password hashing with Argon2id

### Room Management (Admin)
- Create meeting rooms
- Update room information
- Activate / Deactivate rooms
- Soft delete rooms
- View all available rooms

### Reservation Management
- Create reservations
- Update reservations
- Cancel own reservations
- View own reservations
- Administrator can view all reservations

### Reservation Validation
- Prevents overlapping reservations
- Checks room availability before creating or updating a reservation

---

## Technologies

### Backend
- ASP.NET Core 8 Web API
- C#
- Entity Framework Core 8
- PostgreSQL
- Docker
- JWT Authentication
- AutoMapper

### Frontend
- ASP.NET Core MVC
- Razor Views
- Bootstrap 5
- JavaScript
- HTML5
- CSS3

### Development Tools
- Visual Studio 2022
- Postman
- Swagger
- Git
- GitHub

---

## Project Structure

```
BesprechungsraumManagementSystem
│
├── Controllers
├── DTOs
├── Entities
├── Services
├── Repositories
├── Data
├── Migrations
├── Views
├── wwwroot
├── Program.cs
└── appsettings.json
```

---

## Database

Main entities:

- Users
- Roles
- UserRoles
- Rooms
- Reservations
- MaintenanceWindows

Entity Framework Core is used for database access and migrations.

---

## API Endpoints

### Authentication

| Method | Endpoint |
|---------|----------|
| POST | /api/auth/register |
| POST | /api/auth/login |

### Rooms

| Method | Endpoint |
|---------|----------|
| GET | /api/rooms |
| GET | /api/rooms/{id} |
| POST | /api/rooms |
| PUT | /api/rooms/{id} |
| PUT | /api/rooms/{id}/activate |
| PUT | /api/rooms/{id}/deactivate |
| DELETE | /api/rooms/{id} |

### Reservations

| Method | Endpoint |
|---------|----------|
| GET | /api/reservations |
| GET | /api/reservations/my |
| POST | /api/reservations |
| PUT | /api/reservations/{id} |
| DELETE | /api/reservations/{id} |

---

## Security

- JWT Bearer Authentication
- Role-based authorization
- Argon2id password hashing
- Salt generated for every password
- Secure password verification
- Input validation
- Soft delete for rooms

---

## Conflict Detection

Before a reservation is created or updated, the system checks if another reservation already exists during the requested time period.

```
NewStart < ExistingEnd
AND
NewEnd > ExistingStart
```

If this condition is true, the reservation is rejected.

---

## Getting Started

### Clone the repository

```bash
git clone https://github.com/YourUsername/BesprechungsraumManagementSystem.git
```

### Navigate to the project

```bash
cd BesprechungsraumManagementSystem
```

### Restore packages

```bash
dotnet restore
```

### Apply migrations

```bash
dotnet ef database update
```

### Run the application

```bash
dotnet run
```

The application will be available at

```
https://localhost:5001
```

or

```
http://localhost:5000
```

depending on your launch profile.

---

## Future Improvements

- Email notifications
- Calendar integration
- Search and filter reservations
- Export reservations to PDF
- Recurring reservations
- Dashboard statistics

---

## Author

**Anass Afathi**

Final Project for the German IHK Apprenticeship

**Fachinformatiker für Anwendungsentwicklung**

2026

---

## License

This project was created for educational purposes as part of the German IHK final examination.
