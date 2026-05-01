# Adv DBMS Project (WinForms C# + SQL Server)

## 📌 Project Description
This is a Windows Forms application developed in C# using Visual Studio.  
It is connected to SQL Server and performs CRUD operations using stored procedures, Functions and Triggers.

---

## ⚙️ Technologies Used
- C# (Windows Forms)
- SQL Server
- ADO.NET
- Visual Studio

---

## 🧩 Features
- Login System
- Dashboard Navigation
- Manage Owners
- Manage Properties
- Manage Tenants
- Manage Agreements
- Manage Payments
- Stored Procedure based database operations

---

## 🗄️ Database Setup
1. Create database in SQL Server:
   - Name: `Project1`

2. Run the provided `Database.sql` file to create:
   - Tables
   - Constraints
   - Stored Procedures
   - Functions
   - Triggers

3. Update connection string in `App.config`:
```xml
Server=.\SQLEXPRESS;Database=Project1;Trusted_Connection=True;