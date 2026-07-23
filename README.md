<div align="center">

# 🔐 MVC Authentication Demo

### Secure User Authentication System using ASP.NET Core MVC (.NET 8)

A modern Authentication System built with **ASP.NET Core MVC**, **Entity Framework Core**, **SQL Server**, **Cookie Authentication**, **BCrypt Password Hashing**, **Profile Image Upload**, and **Serilog Logging**.

---

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-.NET_8-purple?style=for-the-badge)
![C#](https://img.shields.io/badge/C%23-Language-blue?style=for-the-badge)
![Entity Framework](https://img.shields.io/badge/EF_Core-ORM-green?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-red?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-blueviolet?style=for-the-badge)
![Serilog](https://img.shields.io/badge/Serilog-Logging-orange?style=for-the-badge)

</div>

---

# 📖 About The Project

This project is a complete **Authentication System** developed using **ASP.NET Core MVC (.NET 8)** following a **Service Layer Architecture**.

It demonstrates how modern authentication is implemented in enterprise applications including:

- User Registration
- Secure Login
- Password Hashing
- Cookie Authentication
- Authorization
- Profile Image Upload
- Logging
- SQL Server Integration

The main objective of this project is to learn industry-standard authentication techniques while following clean architecture principles.

---

# ✨ Features

✅ User Registration

✅ User Login

✅ BCrypt Password Hashing

✅ Cookie Authentication

✅ User Authorization

✅ Profile Image Upload

✅ User Profile Page

✅ Logout

✅ SQL Server Integration

✅ Entity Framework Core

✅ Dependency Injection

✅ Service Layer Architecture

✅ Serilog Logging

✅ Model Validation

✅ TempData Success Notifications

---

# 🏗 System Architecture

```text
                        Browser
                           │
                           ▼
                 ASP.NET Core MVC
                           │
          ┌────────────────┴──────────────┐
          │                               │
          ▼                               ▼
     Controllers                    Razor Views
          │
          ▼
      Service Layer
          │
          ▼
 Entity Framework Core
          │
          ▼
      SQL Server
```

---

# 🔄 Authentication Flow

```text
Register User
      │
      ▼
Validate Input
      │
      ▼
Hash Password (BCrypt)
      │
      ▼
Save User
      │
      ▼
Redirect to Login
      │
      ▼
User Login
      │
      ▼
Verify Password
      │
      ▼
Cookie Authentication
      │
      ▼
User Profile
```

---

# 📂 Project Structure

```text
MVCAuthenticationDemo
│
├── Controllers
│     ├── AccountController.cs
│     └── HomeController.cs
│
├── Data
│     └── ApplicationDbContext.cs
│
├── Models
│     ├── User.cs
│     └── ErrorViewModel.cs
│
├── ViewModels
│     ├── LoginViewModel.cs
│     ├── RegisterViewModel.cs
│     └── UserProfileViewModel.cs
│
├── Services
│     ├── Interfaces
│     │      └── UserInterface.cs
│     │
│     └── ServiceLayer
│            └── UserService.cs
│
├── Views
│
├── wwwroot
│      └── ProfileImages
│
├── Program.cs
│
├── appsettings.json
│
└── README.md
```

---

# 📚 Folder Explanation

| Folder | Description |
|----------|-------------|
| Controllers | Handles all HTTP Requests |
| Models | Database Entity Models |
| ViewModels | Data transfer between Views and Controllers |
| Data | Entity Framework DbContext |
| Services | Business Logic |
| Interfaces | Service Contracts |
| Views | Razor UI Pages |
| wwwroot | Static Files & Uploaded Images |
| ProfileImages | Stores Uploaded Profile Pictures |

---

# 🔐 Security Features

- BCrypt Password Hashing
- Cookie Authentication
- Authorization
- Server-side Validation
- Secure Profile Image Upload
- Dependency Injection
- Serilog Logging

---

# 🛠 Technologies Used

| Technology | Purpose |
|------------|---------|
| ASP.NET Core MVC (.NET 8) | Web Framework |
| C# | Programming Language |
| Entity Framework Core | ORM |
| SQL Server | Database |
| Bootstrap 5 | UI Framework |
| Razor Views | Frontend |
| BCrypt.Net | Password Hashing |
| Cookie Authentication | User Authentication |
| Serilog | Logging |

---

# 📸 Screenshots

Create a folder named **Screenshots** inside the project.

```text
Screenshots
│
├── Home.png
├── Register.png
├── Login.png
├── UserProfile.png
├── Database.png
└── Logs.png
```




## 📝 Registration

```md
![Register](Screenshots/Register.png)
```

---

## 🔑 Login

```md
![Login](Screenshots/Login.png)
```

---

## 👤 User Profile

```md
![User Profile](Screenshots/UserProfile.png)
```

---

## 🗄 SQL Server Database

```md
![Database](Screenshots/Database.png)
```

---



# 🗄 Database

The application stores user information securely.

## User Table

| Field |
|-------|
| Id |
| Name |
| Email |
| PasswordHash |
| ProfileImage |

Passwords are **never stored as plain text**.

---

# 📝 Logging

Serilog records important application events such as:

- User Registration
- Login Success
- Login Failure
- Invalid Password
- Exceptions

Logs are written into

```
Logs/log-yyyyMMdd.txt
```

---

# ⚙ Installation

Clone Repository

```bash
git clone https://github.com/YourUsername/MVCAuthenticationDemo.git
```

Open in Visual Studio

Update Connection String

```json
appsettings.json
```

Run

```
Update-Database
```

Press

```
F5
```

---

# 🚀 Future Improvements

- Email Verification

- Forgot Password

- Google OAuth Login

- Role-Based Authorization

- Admin Dashboard

- JWT Authentication

- Audit Logging

- Two-Factor Authentication

---

# 👨‍💻 Author

**Shajan J Jacob**
---


<div align="center">

## Thank You ❤️

</div>