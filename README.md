# AssetFlow – Asset and Equipment Checkout System

**AssetFlow** is a C# Windows Forms desktop application designed to manage institutional equipment and physical assets in universities, laboratories, offices, and studios. It provides a centralized platform for equipment inventory, borrowing requests, equipment issuing, returns, damage reporting, procurement, and maintenance management.

## Project Overview

Managing equipment manually through registers and spreadsheets can lead to inaccurate inventory records, difficulty tracking equipment availability, delayed returns, and poor maintenance tracking.

AssetFlow addresses these challenges through a centralized desktop-based management system. It connects a C# Windows Forms application with Microsoft SQL Server using ADO.NET to organize equipment information and manage the complete equipment checkout workflow.

## Project Objectives

- Centralize equipment and physical asset information.
- Maintain equipment categories, models, locations, and individual asset records.
- Allow borrowers to browse and search available equipment.
- Manage equipment borrowing requests and approvals.
- Track equipment reservations, issuing, and returns.
- Monitor equipment availability and physical conditions.
- Maintain borrowing history and overdue records.
- Support equipment damage reporting and maintenance operations.
- Manage equipment demands and procurement requests.
- Provide role-based dashboards and access permissions.

## User Roles and Features

### 1. System Administrator

- Login and Logout.
- Administrator Dashboard.
- Review staff registration requests.
- Approve or reject staff registration.
- Create staff accounts.
- Assign user roles.
- Manage existing user accounts.
- Update user information and roles.
- Activate or deactivate accounts.
- View equipment inventory.
- Review procurement demands.
- Approve or reject procurement requests.

### 2. Equipment Officer

- Equipment Officer Dashboard.
- Manage equipment inventory.
- Monitor available, issued, and under-maintenance assets.
- Search and filter equipment.
- Review borrowing requests.
- Approve or reject borrowing requests.
- Reserve available physical assets.
- Issue equipment to borrowers.
- Record issue dates and due dates.
- Receive returned equipment.
- Inspect returned equipment conditions.
- Review equipment demands.
- Check equipment availability.
- Notify borrowers about equipment availability.
- Create procurement demands.
- Assign maintenance technicians.
- Verify completed maintenance work.

### 3. Borrower

- User Registration and Login.
- Borrower Dashboard.
- Browse Equipment Catalogue.
- Search and filter equipment.
- View equipment details and availability.
- Add equipment to shopping cart.
- Submit borrowing requests.
- Provide borrowing purposes and requested dates.
- View request status.
- View currently borrowed equipment.
- Check equipment due dates.
- View borrowing history.
- Submit equipment return requests.
- Report damaged equipment.
- Submit demands for new or unavailable equipment.

### 4. Maintenance Technician

- Technician Dashboard.
- View assigned maintenance tickets.
- Search and filter maintenance tickets.
- View equipment and asset information.
- Start assigned maintenance work.
- Record equipment diagnosis.
- Enter repair details.
- Record replaced parts.
- Save maintenance progress.
- Record testing results and notes.
- Mark equipment as Repaired or Unrepairable.
- Record maintenance handover information.
- View completed maintenance.
- View maintenance history.

## Main System Modules

| Module | Description |
|---|---|
| Authentication | Login, Signup and Role-Based Access |
| User Management | Manage user accounts and roles |
| Staff Registration | Review staff registration requests |
| Equipment Catalogue | Browse and search equipment |
| Equipment Inventory | Track physical assets and availability |
| Shopping Cart | Select equipment before requesting |
| Borrow Requests | Submit, approve and reject requests |
| Equipment Issuing | Reserve and issue equipment |
| Return Management | Receive and inspect returned equipment |
| Damage Reporting | Record equipment damage |
| Equipment Demands | Manage new equipment requirements |
| Procurement Management | Manage procurement demands |
| Maintenance Management | Track equipment repair operations |
| Technician Management | Manage assigned maintenance tickets |
| Notifications | Workflow-related notifications |
| Dashboards | Display operational statistics |

## System Workflow

1. Users log in and access their respective dashboards according to their roles.
2. Borrowers browse the equipment catalogue and add required equipment to their cart.
3. Borrowers submit borrowing requests with the necessary information.
4. Equipment Officers review requests and check equipment availability.
5. Approved requests proceed to asset reservation and equipment issuing.
6. Borrowers use the equipment and submit return requests.
7. Equipment Officers receive returned equipment and inspect its condition.
8. Damaged equipment can be assigned to the maintenance workflow.
9. Maintenance Technicians record diagnosis, repair progress, and testing results.
10. Equipment Officers verify maintenance outcomes and update equipment availability.
11. Equipment demands can be reviewed and referred for procurement when additional equipment is required.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main Programming Language |
| Windows Forms | Desktop Graphical User Interface |
| .NET Framework 4.7.2 | Application Framework |
| ADO.NET | Database Connectivity |
| Microsoft SQL Server | Relational Database Management |
| SQL | Database Queries and Operations |
| Visual Studio | Development and Debugging |

## Database Design

AssetFlow uses Microsoft SQL Server as its relational database.

The database manages information related to:

- Users and Roles
- Categories and Equipment
- Assets and Locations
- Cart Items
- Borrow Requests and Request Items
- Borrow Transactions and Transaction Items
- Asset Reservations
- Equipment Demands
- Procurement Demands
- Damage Reports
- Maintenance Tickets and Records
- Notifications
- Activity Logs
- Staff Registration Requests

The database design uses primary keys, foreign keys, constraints, and relational relationships to maintain data integrity.

## Project Structure

```text
AssetFlow/
│
├── p.slnx
├── AssetFlowDB-review.sql
│
└── p/
    ├── p.csproj
    ├── Program.cs
    ├── App.config
    │
    ├── Login.cs
    ├── Signup.cs
    ├── AdminDashboard.cs
    ├── EquipmentOfficerDashboard.cs
    ├── BorrowerDashboard.cs
    ├── TechnicianDashboard.cs
    │
    ├── Equipment Management Forms
    ├── Borrowing and Return Forms
    ├── Maintenance Forms
    ├── User Management Forms
    │
    ├── Properties/
    ├── Resources/
    └── image/
```

## Installation and Setup

### Requirements

- Windows Operating System
- Visual Studio
- .NET Framework 4.7.2
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Setup Instructions

1. Clone or download this repository.
2. Install the required development tools.
3. Open `AssetFlowDB-review.sql` in SQL Server Management Studio.
4. Review the database file paths and configure them for your SQL Server environment.
5. Execute the SQL script to create the database.
6. Open `p.slnx` or `p/p.csproj` in Visual Studio.
7. Configure the database connection strings to match your SQL Server instance.
8. Make sure all application forms connect to the same database.
9. Build and run the application.

**Note:** Database connection settings may differ between development environments. Update the connection strings before running the application on another computer. Never publish real database passwords or credentials.

## Current Development Status

AssetFlow is an academic project developed for the Object Oriented Programming 2 course.

The repository includes the main application modules and their Windows Forms interfaces. Some standalone form operations, including equipment creation/editing, borrower equipment demand submission, maintenance ticket creation, and the separate damage report form, still require implementation or completion in the current source snapshot.

## Academic Information

- **Institution:** American International University–Bangladesh (AIUB)
- **Department:** Computer Science
- **Course:** CSC2210 – Object Oriented Programming 2
- **Semester:** Fall 2026–2027
- **Group:** 03

---

**AssetFlow – Making Equipment and Asset Management More Organized and Efficient.**

## Application Screenshots

The following screenshots demonstrate the graphical user interface and major functionalities of AssetFlow.

### 1. Authentication

<p align="center">
  <img src="Screenshots/login.webp" width="420" alt="Login Screen">
  <img src="Screenshots/signup.webp" width="420" alt="Signup Screen">
</p>

### 2. Administrator Dashboard and Management

<p align="center">
  <img src="Screenshots/administrator-dashboard.webp" width="420" alt="Administrator Dashboard">
  <img src="Screenshots/staff-registration-requests.webp" width="420" alt="Staff Registration Requests">
</p>

<p align="center">
  <img src="Screenshots/manage-users.webp" width="420" alt="Manage Users">
  <img src="Screenshots/create-user.webp" width="420" alt="Create User">
</p>

<p align="center">
  <img src="Screenshots/admin-equipment-demands.webp" width="420" alt="Administrator Equipment Demands">
</p>

### 3. Equipment Officer Dashboard and Management

<p align="center">
  <img src="Screenshots/equipment-officer-dashboard.webp" width="420" alt="Equipment Officer Dashboard">
  <img src="Screenshots/manage-equipment.webp" width="420" alt="Manage Equipment">
</p>

<p align="center">
  <img src="Screenshots/equipment-inventory.webp" width="420" alt="Equipment Inventory">
  <img src="Screenshots/borrow-requests.webp" width="420" alt="Borrow Requests">
</p>

<p align="center">
  <img src="Screenshots/issue-equipment.webp" width="420" alt="Issue Equipment">
  <img src="Screenshots/return-equipment.webp" width="420" alt="Return Equipment">
</p>

<p align="center">
  <img src="Screenshots/officer-equipment-demands.webp" width="420" alt="Equipment Officer Demands">
</p>
