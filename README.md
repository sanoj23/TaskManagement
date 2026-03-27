
## Overview

This project is a **Task Management Web Application** developed using **ASP.NET Core MVC and Web API principles**.
It allows users to create, manage, and track tasks efficiently while demonstrating **reusability, modular design, and scalability**.

The application is designed not just as a simple system, but as a **reusable foundation** that can be extended for larger systems such as team collaboration tools or enterprise task tracking platforms.

---

## 🛠️ Technology Stack

### Frontend

* ASP.NET Core MVC (Razor Views)
* HTML5, CSS3
* Bootstrap 5
* JavaScript (for interactivity)

### Backend

* ASP.NET Core MVC Controllers
* ASP.NET Web API (RESTful endpoints)
* Entity Framework Core

### Database

* MySQL (via Pomelo Entity Framework Provider)

---

## System Architecture

The application follows the **MVC (Model-View-Controller)** architecture:

* **Model** → Represents data and database structure
* **View** → Handles UI and user interaction
* **Controller** → Processes logic and connects Model & View

Additionally, a **Web API layer** is implemented to support:

* Reusability across different platforms
* Decoupled frontend/backend architecture

---

## Key Features

* Create, Read, Update, Delete (CRUD) Tasks
* Search functionality (real-time filtering)
* Status filtering (Pending / Completed)
* Dark mode toggle
* Form validation (required fields & constraints)
* Modern UI with responsive design

---

## Reusability

The application is designed with reusability in mind:

* Partial Views (e.g., `_TaskRow.cshtml`) for reusable UI components
* Shared layout for consistent structure
* Modular architecture for easy maintenance
* API endpoints reusable across different applications

---

## API-First Design

The backend includes RESTful API endpoints:

* `GET /api/tasks` → Retrieve all tasks
* `GET /api/tasks/{id}` → Retrieve a task
* `POST /api/tasks` → Create a task
* `PUT /api/tasks/{id}` → Update a task
* `DELETE /api/tasks/{id}` → Delete a task

This allows:

* Integration with mobile apps
* Future frontend frameworks (React, Angular)
* External system usage

---

## Scalability & Extensibility

The system is designed to scale and evolve:

* Easy addition of new features (e.g., categories, notifications)
* Supports future authentication systems
* Modular components reduce impact of changes
* API enables multi-platform expansion

---

## Challenges & Solutions

| Challenge                  | Solution                                        |
| -------------------------- | ----------------------------------------------- |
| Database connection errors | Configured MySQL with proper connection strings |
| View routing issues        | Ensured correct MVC folder structure            |
| Reusability implementation | Used Partial Views for modular UI               |
| UI consistency             | Applied shared layout and CSS design            |

---

