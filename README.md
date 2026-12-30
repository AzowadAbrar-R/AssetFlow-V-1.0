# AssetFlow – Asset and Equipment Checkout System

**AssetFlow** is a C# Windows Forms desktop application developed to manage institutional equipment and physical assets in universities, laboratories, offices, and studios. It provides a centralized platform for managing equipment inventory, borrowing requests, equipment issuing, returns, damage reporting, procurement demands, and maintenance operations.

## Project Overview

Managing equipment manually through registers, spreadsheets, or separate records can create difficulties in tracking equipment availability, identifying borrowers, monitoring return dates, and maintaining equipment conditions.

AssetFlow addresses these challenges through a centralized desktop-based management system. It connects a C# Windows Forms application with Microsoft SQL Server using ADO.NET to organize equipment information and manage the equipment checkout process.

The system provides separate dashboards and functionalities for four user roles: System Administrator, Equipment Officer, Borrower, and Maintenance Technician.

## Project Objectives

- Centralize equipment and physical asset information.
- Maintain equipment categories, models, locations, and individual asset records.
- Allow borrowers to browse and search available equipment.
- Manage equipment borrowing requests and approval processes.
- Track equipment reservations, issuing, and returns.
- Monitor equipment availability and physical conditions.
- Maintain borrowing history and overdue equipment records.
- Support equipment damage reporting and maintenance operations.
- Manage equipment demands and procurement requests.
- Provide role-based dashboards and access permissions.
- Maintain database integrity and organized information management.

## User Roles and Features

### 1. System Administrator

The System Administrator manages user accounts, staff permissions, and overall system administration.

- Login and Logout.
- Access the Administrator Dashboard.
- Review staff registration requests.
- Approve or reject staff registration requests.
- Create staff accounts.
- Assign Equipment Officer and Maintenance Technician roles.
- Manage existing user accounts.
- Update user information and assigned roles.
- Activate or deactivate user accounts.
- View equipment inventory.
- Review procurement demands.
- Approve or reject procurement requests.

### 2. Equipment Officer

The Equipment Officer manages equipment inventory, borrowing operations, returns, procurement demands, and maintenance verification.

- Access the Equipment Officer Dashboard.
- Register and manage equipment information.
- Monitor available, reserved, issued, and under-maintenance assets.
- Search and filter equipment inventory.
- View individual asset information and locations.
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
- Update equipment status after maintenance verification.

### 3. Borrower

The Borrower can browse equipment, submit borrowing requests, manage borrowed equipment, and report problems.

- Create a Borrower account.
- Login and Logout.
- Access the Borrower Dashboard.
- Browse the Equipment Catalogue.
- Search and filter equipment.
- View equipment details and availability.
- Add equipment to the shopping cart.
- Submit borrowing requests.
- Provide borrowing purposes and requested dates.
- View pending, approved, and rejected requests.
- View currently borrowed equipment.
- Check equipment collection and due dates.
- View borrowing history.
- Submit equipment return requests.
- Report damaged equipment.
- View equipment demands.
- Submit demands for new or unavailable equipment.

### 4. Maintenance Technician

The Maintenance Technician handles assigned equipment repair and maintenance operations.

- Login and Logout.
- Access the Technician Dashboard.
- View assigned maintenance tickets.
- Search and filter maintenance tickets.
- View equipment and asset information.
- Start assigned maintenance work.
- Record equipment diagnosis.
- Enter repair details.
- Record replaced parts.
- Save maintenance progress.
- Record equipment testing results.
- Add testing notes.
- Mark equipment as Repaired or Unrepairable.
- Record maintenance handover information.
- View completed maintenance records.
- View maintenance history.

## Main System Modules

| Module | Description |
|---|---|
| Authentication | User Login, Signup and Role-Based Access |
| User Management | Manage user accounts and roles |
| Staff Registration | Review and approve staff registration requests |
| Equipment Catalogue | Browse, search and filter equipment |
| Equipment Inventory | Track physical assets and availability |
| Shopping Cart | Select equipment before submitting requests |
| Borrow Requests | Submit, review, approve and reject requests |
| Equipment Reservation | Reserve available physical assets |
| Equipment Issuing | Issue equipment and record transactions |
| Return Management | Receive and inspect returned equipment |
| Damage Reporting | Record and manage equipment damage reports |
| Equipment Demands | Manage requests for new or unavailable equipment |
| Procurement Management | Create and review procurement demands |
| Maintenance Management | Assign and monitor equipment repair work |
| Technician Management | Track assigned maintenance tickets and repair records |
| Notifications | Store workflow-related notifications |
| Dashboards | Display operational statistics and summaries |

## System Workflow

1. Users log in and access their respective dashboards according to their assigned roles.
2. Borrowers browse the equipment catalogue and add required equipment to their cart.
3. Borrowers submit borrowing requests with the necessary information.
4. Equipment Officers review requests and check equipment availability.
5. Approved requests proceed to asset reservation and equipment issuing.
6. Equipment Officers record the issued assets, borrower information, issue dates, and due dates.
7. Borrowers monitor their borrowed equipment and submit return requests when finished.
8. Equipment Officers receive returned equipment and inspect its physical condition.
9. Damaged equipment can be assigned to the maintenance workflow.
10. Maintenance Technicians record diagnosis, repair progress, replaced parts, and testing results.
11. Equipment Officers verify maintenance outcomes and update equipment availability.
12. Equipment demands can be reviewed and referred for procurement when additional equipment is required.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| Windows Forms | Desktop graphical user interface |
| .NET Framework 4.7.2 | Application framework |
| ADO.NET | Database connectivity and data operations |
| Microsoft SQL Server | Relational database management |
| SQL | Database queries and operations |
| Visual Studio | Development, debugging and testing |

## Database Design

AssetFlow uses Microsoft SQL Server as its relational database.

The database stores and manages information related to the following entities:

- **Users and Roles:** User accounts, staff information, and assigned roles.
- **Staff Registration Requests:** Staff registration and approval information.
- **Categories and Equipment:** Equipment types and their general information.
- **Assets and Locations:** Individual physical units, asset codes, conditions, and locations.
- **Cart Items:** Equipment selected by borrowers before request submission.
- **Borrow Requests and Request Items:** Borrowing request information and requested quantities.
- **Borrow Transactions and Transaction Items:** Equipment issuing and return records.
- **Asset Reservations:** Reserved physical equipment.
- **Equipment Demands:** Requests for new or unavailable equipment.
- **Procurement Demands:** Procurement-related information.
- **Damage Reports:** Equipment damage information.
- **Maintenance Tickets and Maintenance Records:** Repair assignments, diagnosis, repair details, testing, and handover information.
- **Notifications:** Messages related to system activities.
- **Activity Logs:** Records of relevant system activities.

The database uses primary keys, foreign keys, constraints, and relational relationships to maintain data integrity and consistency.

## Project Structure

The repository is organized into a Visual Studio solution, a Windows Forms project, a SQL Server database script, and an application screenshots folder.

```text
p-GitHub/
│
├── .gitattributes
├── .gitignore
├── README.md
├── AssetFlowDB-review.sql
├── p.slnx
│
├── Screenshots/
│   ├── README.md
│   ├── login.webp
│   ├── signup.webp
│   ├── administrator-dashboard.webp
│   ├── staff-registration-requests.webp
│   ├── manage-users.webp
│   ├── create-user.webp
│   ├── admin-equipment-demands.webp
│   ├── equipment-officer-dashboard.webp
│   ├── manage-equipment.webp
│   ├── equipment-inventory.webp
│   ├── borrow-requests.webp
│   ├── issue-equipment.webp
│   ├── return-equipment.webp
│   └── officer-equipment-demands.webp
│
└── p/
    ├── p.csproj
    ├── Program.cs
    ├── App.config
    │
    ├── Login.cs
    ├── Signup.cs
    ├── AdminDashboard.cs
    ├── StaffRequests.cs
    ├── ManageUsers.cs
    ├── CreateUser.cs
    ├── EditUser.cs
    │
    ├── EquipmentOfficerDashboard.cs
    ├── ManageEquipment.cs
    ├── AddEquipment.cs
    ├── EditEquipment.cs
    ├── EquipmentInventory.cs
    ├── EquipmentCatalogue.cs
    ├── EquipmentDemands.cs
    ├── EquipmentOfficerEquipmentDemands.cs
    │
    ├── MyCart.cs
    ├── BorrowerDashboard.cs
    ├── BorrowerRequests.cs
    ├── MyRequests.cs
    ├── MyBorrowedEquipment.cs
    ├── BorrowingHistory.cs
    ├── BorrowerEquipmentDemands.cs
    ├── SubmitEquipmentDemand.cs
    │
    ├── IssueEquipment.cs
    ├── ReturnEquipment.cs
    ├── ReturnsDamageReports.cs
    ├── DamageReport.cs
    │
    ├── OfficerMaintenance.cs
    ├── CreateMaintenanceTicket.cs
    ├── TechnicianDashboard.cs
    ├── AssignedTickets.cs
    ├── OngoingMaintenance.cs
    ├── CompletedMaintenance.cs
    ├── MaintenanceHistory.cs
    ├── Maintenance.cs
    ├── SubmitProcurementDemand.cs
    │
    ├── Properties/
    │   ├── AssemblyInfo.cs
    │   ├── Resources.Designer.cs
    │   ├── Resources.resx
    │   ├── Settings.Designer.cs
    │   └── Settings.settings
    │
    ├── Resources/
    │   └── adminlogo.png
    │
    ├── image/
    │   ├── Logo.png
    │   ├── adminlogo.png
    │   ├── icon.ico
    │   └── signup.jpeg
    │
    ├── icon.ico
    │
    └── *.Designer.cs / *.resx
        (Windows Forms Designer and resource files)
```

**Note:** The Windows Forms source files, Designer files, and resource files are maintained directly inside the main `p/` project directory. They are not separated into individual module folders.

## Application Screenshots

The following screenshots demonstrate the graphical user interface and major functionalities of AssetFlow.

### 1. Authentication

<p align="center">
  <img src="Screenshots/login.webp" width="420" alt="AssetFlow Login Screen">
  <img src="Screenshots/signup.webp" width="420" alt="AssetFlow Signup Screen">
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

## Installation and Setup

### Prerequisites

Make sure the following software is installed:

- Windows Operating System
- Visual Studio with .NET Framework 4.7.2 development support
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Setup Instructions

**Step 1: Clone the Repository**

```bash
git clone https://github.com/AzowadAbrar-R/p-GitHub.git
```

**Step 2: Set Up the Database**

1. Open SQL Server Management Studio.
2. Open `AssetFlowDB-review.sql`.
3. Review the database file paths in the script and adjust them for your SQL Server environment if necessary.
4. Execute the SQL script to create the `AssetFlowDB` database.

**Step 3: Open the Application**

1. Open the downloaded project folder.
2. Open `p.slnx` or `p/p.csproj` in Visual Studio.
3. Allow Visual Studio to load the project.

**Step 4: Configure Database Connectivity**

1. Review the database connection strings in the application source files.
2. Update the SQL Server instance and authentication settings according to your local environment.
3. Make sure all application forms connect to the same `AssetFlowDB` database.

**Step 5: Build and Run**

1. Select the appropriate build configuration.
2. Build the solution.
3. Run the application.

**Important:** Database connection settings are environment-dependent. Never publish real database passwords, private credentials, or sensitive connection information to GitHub.

## Current Development Status

AssetFlow is an academic project developed for the Object Oriented Programming 2 course.

The repository contains the main application structure, Windows Forms interfaces, database script, and several implemented operational workflows.

Some standalone form operations in the current source snapshot still require implementation or completion. These include:

- Add Equipment database operation.
- Edit Equipment database operation.
- Submit Equipment Demand operation.
- Create Maintenance Ticket operation.
- Submit Procurement Demand operation.
- Separate Damage Report form functionality.

Related functionality may already exist in other forms, such as equipment demand viewing and borrower damage reporting.

The project can be further improved by completing these operations, centralizing database configuration, and strengthening application security.

## Academic Information

- **Institution:** American International University–Bangladesh (AIUB)
- **Department:** Computer Science
- **Course:** CSC2210 – Object Oriented Programming 2
- **Semester:** Fall 2026–2027
- **Group:** 03

---

**AssetFlow – Making Equipment and Asset Management More Organized and Efficient.**
