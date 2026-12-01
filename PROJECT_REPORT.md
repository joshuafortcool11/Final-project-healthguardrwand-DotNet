# HealthGuard Rwanda - Project Report

## Student Information
- **Student name:** Iradukunda Joshua
- **Student ID:** 27967
- **Group:** 
- **Project title:** HealthGuard Rwanda - Community Health Insurance Enrollment System
- **Database name:** `healthguard_rwanda`

## 1. Problem Description and Objectives
Community health insurance (Mutuelle de Santé) enrollment in Rwanda involves citizens, enrollment officers, sectors, household categories, enrollments, and coverage verifications. Manual tracking causes delays, duplicate records, and poor visibility into coverage status.

**Objective:** Build a database-driven ASP.NET Core MVC web application to manage citizens and enrollment records with validation, persistent storage, and CRUD operations.

**Intended users:** Enrollment officers and health administration staff.

## 2. Database Design
Relational MySQL database managed through EF Core (Pomelo). Main tables/entities:
- `citizen` (PK: `id`, unique `national_id`, first/last name, phone, village)
- `enrollment_officer` (PK: `id`, email, sector FK)
- `sector` (PK: `id`, sector number, name)
- `household_category` (PK: `id`, name)
- `enrollment` (PK: `id`, FK citizen_id, FK enrollment_officer_id, enrollment_date, status, coverage_year, premium)
- `coverage_verification` (PK: `id`, FK enrollment_id, health center, remarks, dependents, verified_date)

Relationships: Enrollment belongs to Citizen and EnrollmentOfficer; Officer belongs to Sector and has many HouseholdCategories; CoverageVerification belongs to Enrollment.

## 3. Application Features
- **Dashboard/Home:** Project summary and seed-data action.
- **Navigation:** Layout menu for Dashboard, Citizens, Enrollments, DB Test.
- **Citizens CRUD:** Create, list, edit, delete citizen records with validation and confirmation.
- **Enrollments:** Create/list/update status/delete enrollments; business-rule feedback from service layer.
- **DB connectivity test:** `/Database/TestConnection` verifies database connection.
- **Validation:** Required fields, ranges/formats, ModelState messages, TempData success/error feedback.

## 4. Testing
- `dotnet build HealthGuardRwanda.slnx` - successful.
- Manual test cases: valid citizen create/edit/delete; invalid/missing required fields; enrollment creation with valid citizen/officer; status update; delete confirmation; DB connection test; seeded data persistence after restart.

## 5. Technologies
- ASP.NET Core MVC (.NET 10), C#, Razor Views
- EF Core + Pomelo.EntityFrameworkCore.MySql
- MySQL/MariaDB (`healthguard_rwanda`)
