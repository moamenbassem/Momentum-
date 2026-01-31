# Momentum | Enterprise Task & Infrastructure Manager
Momentum is a high-performance Project Management System built with ASP.NET Core 8.0 MVC. It is designed for administrators who need a clean, high-contrast interface to oversee complex infrastructure projects and team task assignments while maintaining strict data integrity.

## 🚀 Key Technical Features
🛠️ Fail-Safe Data Integrity (The "Fallback" Logic)
One of the core challenges in relational databases is handling "orphaned" data when a user is deleted.

The Solution: I engineered a custom reassignment workflow using Entity Framework Core. When a user is removed from the system, the application automatically detects their active workload and re-routes those tasks to a "System Administrator" fallback account. This prevents Foreign Key conflicts and ensures 100% data continuity.

🔐 Advanced Identity & Security
Custom Identity: Extended the default ASP.NET Identity model to include custom properties like FullName.

RBAC (Role-Based Access Control): Secured administrative routes using [Authorize(Roles = "Admin")] to ensure only authorized users can manage projects and reassign tasks.

Claims Integration: Implemented custom claims to display user-specific data globally across the UI.

🎨 High-Contrast Professional UI
Designed a custom Black & White minimalist theme using Bootstrap 5.

Focused on accessibility and clarity by using high-contrast status badges (Yellow for "In Progress", etc.) and a structured grid layout for project tracking.

## 💻 Tech Stack
Backend: C# / ASP.NET Core MVC

Database: SQL Server / Entity Framework Core (Code First)

Identity: ASP.NET Core Identity

Frontend: Razor Pages / Bootstrap 5 / JavaScript

## 📂 Project Structure
Unit of Work Pattern: Implemented a clean repository pattern to decouple the database logic from the controllers.

Cascading UI: Built dynamic views for Project-to-Task navigation, allowing admins to drill down into specific project requirements.
