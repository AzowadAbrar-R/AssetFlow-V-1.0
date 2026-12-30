/*
    AssetFlow - Portable Database Setup
    -----------------------------------
    Purpose:
      Creates a NEW AssetFlowDB database, its schema, demo data, views,
      indexes, defaults, foreign keys and check constraints.

    IMPORTANT:
      - Fresh installation only. This is NOT an upgrade/migration script.
      - Do NOT run this script if AssetFlowDB already exists.
      - It does not DROP or overwrite an existing database.
      - SQL Server will choose the local default data and log file locations.
      - The sample people/contact details have been anonymized.
      - Demo account passwords are generated at runtime and shown in the
        final result set. Do not commit or publicly share that result set.
      - The current application stores/compares plaintext passwords. This
        setup is for coursework/demo use only; add salted password hashing
        before production use.

    Recommended environment:
      SQL Server 2016 or later. Run with permission to create databases.
*/

IF DB_ID(N'AssetFlowDB') IS NOT NULL
BEGIN
    THROW 51000, 'AssetFlowDB already exists. This script is for a fresh installation only; no existing database should be overwritten.', 1;
END;
GO

CREATE DATABASE [AssetFlowDB];
GO

USE [AssetFlowDB];
GO

SET NOCOUNT ON;
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[CategoryID] [int] IDENTITY(1,1) NOT NULL,
	[CategoryName] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](250) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[CategoryID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Equipment](
	[EquipmentID] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentName] [nvarchar](100) NOT NULL,
	[CategoryID] [int] NOT NULL,
	[Brand] [nvarchar](100) NULL,
	[Model] [nvarchar](100) NULL,
	[Description] [nvarchar](500) NULL,
	[ImagePath] [nvarchar](500) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[EquipmentID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Assets](
	[AssetID] [int] IDENTITY(1,1) NOT NULL,
	[AssetCode] [nvarchar](30) NOT NULL,
	[EquipmentID] [int] NOT NULL,
	[SerialNumber] [nvarchar](100) NULL,
	[LocationID] [int] NOT NULL,
	[PurchaseDate] [date] NULL,
	[PurchasePrice] [decimal](12, 2) NULL,
	[AssetStatus] [nvarchar](30) NOT NULL,
	[ConditionStatus] [nvarchar](30) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[ProcurementID] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[AssetID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_EquipmentAvailability]
        AS
        SELECT
            E.EquipmentID,
            E.EquipmentName,
            C.CategoryName,
            E.Brand,
            E.Model,
            E.Description,
            E.ImagePath,
            E.IsActive,

            COUNT
            (
                CASE
                    WHEN A.AssetStatus <> 'Retired'
                    THEN A.AssetID
                END
            ) AS TotalStock,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Available'
                    THEN 1 ELSE 0
                END
            ) AS AvailableUnits,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Reserved'
                    THEN 1 ELSE 0
                END
            ) AS ReservedUnits,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Borrowed'
                    THEN 1 ELSE 0
                END
            ) AS BorrowedUnits,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Damaged'
                    THEN 1 ELSE 0
                END
            ) AS DamagedUnits,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Under Maintenance'
                    THEN 1 ELSE 0
                END
            ) AS MaintenanceUnits,

            SUM
            (
                CASE
                    WHEN A.AssetStatus = 'Retired'
                    THEN 1 ELSE 0
                END
            ) AS RetiredUnits

        FROM Equipment E

        INNER JOIN Categories C
            ON E.CategoryID = C.CategoryID

        LEFT JOIN Assets A
            ON E.EquipmentID = A.EquipmentID

        GROUP BY
            E.EquipmentID,
            E.EquipmentName,
            C.CategoryName,
            E.Brand,
            E.Model,
            E.Description,
            E.ImagePath,
            E.IsActive;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Locations](
	[LocationID] [int] IDENTITY(1,1) NOT NULL,
	[LocationName] [nvarchar](100) NOT NULL,
	[LocationType] [nvarchar](30) NOT NULL,
	[RoomNumber] [nvarchar](30) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[LocationID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_AssetDetails]
        AS
        SELECT
            A.AssetID,
            A.AssetCode,
            E.EquipmentID,
            E.EquipmentName,
            C.CategoryName,
            E.Brand,
            E.Model,
            A.SerialNumber,
            L.LocationName,
            L.RoomNumber,
            A.PurchaseDate,
            A.PurchasePrice,
            A.AssetStatus,
            A.ConditionStatus,
            A.ProcurementID,
            A.CreatedAt

        FROM Assets A

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        INNER JOIN Categories C
            ON E.CategoryID = C.CategoryID

        INNER JOIN Locations L
            ON A.LocationID = L.LocationID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Username] [nvarchar](100) NOT NULL,
	[Password] [nvarchar](255) NOT NULL,
	[Email] [nvarchar](100) NULL,
	[Phone] [nvarchar](20) NULL,
	[RoleID] [int] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[UserID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BorrowRequests](
	[RequestID] [int] IDENTITY(1,1) NOT NULL,
	[BorrowerID] [int] NOT NULL,
	[RequestDate] [datetime2](7) NOT NULL,
	[ExpectedBorrowDate] [date] NOT NULL,
	[ExpectedReturnDate] [date] NOT NULL,
	[Purpose] [nvarchar](500) NOT NULL,
	[RequestStatus] [nvarchar](30) NOT NULL,
	[ReviewedBy] [int] NULL,
	[ReviewedAt] [datetime2](7) NULL,
	[ReviewRemarks] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED
(
	[RequestID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BorrowRequestItems](
	[RequestItemID] [int] IDENTITY(1,1) NOT NULL,
	[RequestID] [int] NOT NULL,
	[EquipmentID] [int] NOT NULL,
	[RequestedQuantity] [int] NOT NULL,
	[ApprovedQuantity] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[RequestItemID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_BorrowRequests]
        AS
        SELECT
            BR.RequestID,
            BR.BorrowerID,
            U.FullName AS BorrowerName,
            U.Username,
            BR.RequestDate,
            BR.ExpectedBorrowDate,
            BR.ExpectedReturnDate,
            BR.Purpose,
            BR.RequestStatus,
            BR.ReviewedBy,
            O.FullName AS ReviewedByName,
            BR.ReviewedAt,
            BR.ReviewRemarks,

            ISNULL
            (
                (
                    SELECT SUM(BRI.RequestedQuantity)
                    FROM BorrowRequestItems BRI
                    WHERE BRI.RequestID = BR.RequestID
                ), 0
            ) AS TotalRequestedQuantity,

            ISNULL
            (
                (
                    SELECT SUM(BRI.ApprovedQuantity)
                    FROM BorrowRequestItems BRI
                    WHERE BRI.RequestID = BR.RequestID
                ), 0
            ) AS TotalApprovedQuantity

        FROM BorrowRequests BR

        INNER JOIN Users U
            ON BR.BorrowerID = U.UserID

        LEFT JOIN Users O
            ON BR.ReviewedBy = O.UserID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_BorrowRequestDetails]
        AS
        SELECT
            BR.RequestID,
            BR.BorrowerID,
            U.FullName AS BorrowerName,
            BRI.RequestItemID,
            E.EquipmentID,
            E.EquipmentName,
            E.Model,
            C.CategoryName,
            BRI.RequestedQuantity,
            BRI.ApprovedQuantity,
            BR.RequestDate,
            BR.ExpectedBorrowDate,
            BR.ExpectedReturnDate,
            BR.Purpose,
            BR.RequestStatus

        FROM BorrowRequests BR

        INNER JOIN Users U
            ON BR.BorrowerID = U.UserID

        INNER JOIN BorrowRequestItems BRI
            ON BR.RequestID = BRI.RequestID

        INNER JOIN Equipment E
            ON BRI.EquipmentID = E.EquipmentID

        INNER JOIN Categories C
            ON E.CategoryID = C.CategoryID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BorrowTransactions](
	[TransactionID] [int] IDENTITY(1,1) NOT NULL,
	[RequestID] [int] NOT NULL,
	[IssuedBy] [int] NOT NULL,
	[IssueDate] [datetime2](7) NOT NULL,
	[DueDate] [datetime2](7) NOT NULL,
	[TransactionStatus] [nvarchar](30) NOT NULL,
	[IssueRemarks] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED
(
	[TransactionID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BorrowTransactionItems](
	[TransactionItemID] [int] IDENTITY(1,1) NOT NULL,
	[TransactionID] [int] NOT NULL,
	[RequestItemID] [int] NOT NULL,
	[AssetID] [int] NOT NULL,
	[IssueCondition] [nvarchar](30) NOT NULL,
	[ReturnCondition] [nvarchar](30) NULL,
	[ReturnedAt] [datetime2](7) NULL,
	[ReceivedBy] [int] NULL,
	[ItemStatus] [nvarchar](30) NOT NULL,
	[ReturnRemarks] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED
(
	[TransactionItemID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_ActiveBorrowings]
        AS
        SELECT
            BT.TransactionID,
            BTI.TransactionItemID,
            BR.RequestID,
            BR.BorrowerID,
            U.FullName AS BorrowerName,
            A.AssetID,
            A.AssetCode,
            E.EquipmentName,
            E.Model,
            BT.IssueDate,
            BT.DueDate,
            BTI.IssueCondition,
            BTI.ItemStatus,
            O.FullName AS IssuedByName,

            CASE
                WHEN BT.DueDate < SYSDATETIME()
                THEN 'Overdue'
                ELSE 'Borrowed'
            END AS BorrowingStatus

        FROM BorrowTransactions BT

        INNER JOIN BorrowRequests BR
            ON BT.RequestID = BR.RequestID

        INNER JOIN Users U
            ON BR.BorrowerID = U.UserID

        INNER JOIN Users O
            ON BT.IssuedBy = O.UserID

        INNER JOIN BorrowTransactionItems BTI
            ON BT.TransactionID = BTI.TransactionID

        INNER JOIN Assets A
            ON BTI.AssetID = A.AssetID

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        WHERE BTI.ItemStatus = 'Issued';
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_OverdueBorrowings]
        AS
        SELECT
            TransactionID,
            TransactionItemID,
            RequestID,
            BorrowerID,
            BorrowerName,
            AssetID,
            AssetCode,
            EquipmentName,
            Model,
            IssueDate,
            DueDate,
            IssueCondition,
            ItemStatus,
            IssuedByName,

            DATEDIFF
            (
                DAY,
                DueDate,
                SYSDATETIME()
            ) AS OverdueDays

        FROM dbo.vw_ActiveBorrowings

        WHERE DueDate < SYSDATETIME();
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_BorrowingHistory]
        AS
        SELECT
            BT.TransactionID,
            BTI.TransactionItemID,
            BR.RequestID,
            BR.BorrowerID,
            U.FullName AS BorrowerName,
            A.AssetID,
            A.AssetCode,
            E.EquipmentName,
            E.Model,
            BT.IssueDate,
            BT.DueDate,
            BTI.ReturnedAt,
            BTI.IssueCondition,
            BTI.ReturnCondition,
            BTI.ItemStatus,
            BTI.ReturnRemarks,
            O.FullName AS IssuedByName,
            R.FullName AS ReceivedByName,

            CASE
                WHEN BTI.ItemStatus = 'Returned'
                THEN 'Returned'

                WHEN BT.DueDate < SYSDATETIME()
                THEN 'Overdue'

                ELSE 'Borrowed'
            END AS BorrowingStatus

        FROM BorrowTransactions BT

        INNER JOIN BorrowRequests BR
            ON BT.RequestID = BR.RequestID

        INNER JOIN Users U
            ON BR.BorrowerID = U.UserID

        INNER JOIN Users O
            ON BT.IssuedBy = O.UserID

        INNER JOIN BorrowTransactionItems BTI
            ON BT.TransactionID = BTI.TransactionID

        INNER JOIN Assets A
            ON BTI.AssetID = A.AssetID

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        LEFT JOIN Users R
            ON BTI.ReceivedBy = R.UserID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MaintenanceTickets](
	[TicketID] [int] IDENTITY(1,1) NOT NULL,
	[AssetID] [int] NOT NULL,
	[DamageReportID] [int] NULL,
	[CreatedBy] [int] NOT NULL,
	[AssignedTechnicianID] [int] NULL,
	[ProblemDescription] [nvarchar](1000) NOT NULL,
	[Priority] [nvarchar](20) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[AssignedAt] [datetime2](7) NULL,
	[StartedAt] [datetime2](7) NULL,
	[CompletedAt] [datetime2](7) NULL,
	[TicketStatus] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[TicketID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_MaintenanceTickets]
        AS
        SELECT
            MT.TicketID,
            MT.AssetID,
            A.AssetCode,
            E.EquipmentName,
            E.Model,
            MT.DamageReportID,
            MT.CreatedBy,
            O.FullName AS CreatedByName,
            MT.AssignedTechnicianID,
            T.FullName AS TechnicianName,
            MT.ProblemDescription,
            MT.Priority,
            MT.CreatedAt,
            MT.AssignedAt,
            MT.StartedAt,
            MT.CompletedAt,
            MT.TicketStatus,
            A.AssetStatus,
            A.ConditionStatus

        FROM MaintenanceTickets MT

        INNER JOIN Assets A
            ON MT.AssetID = A.AssetID

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        INNER JOIN Users O
            ON MT.CreatedBy = O.UserID

        LEFT JOIN Users T
            ON MT.AssignedTechnicianID = T.UserID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MaintenanceRecords](
	[RecordID] [int] IDENTITY(1,1) NOT NULL,
	[TicketID] [int] NOT NULL,
	[TechnicianID] [int] NOT NULL,
	[Diagnosis] [nvarchar](1000) NULL,
	[RepairDetails] [nvarchar](1000) NULL,
	[PartsReplaced] [nvarchar](500) NULL,
	[TestingResult] [nvarchar](30) NOT NULL,
	[TestingNotes] [nvarchar](1000) NULL,
	[WorkDate] [date] NOT NULL,
	[HandoverStatus] [nvarchar](30) NOT NULL,
	[HandoverDate] [datetime2](7) NULL,
	[ReceivedBy] [int] NULL,
	[ReceivedAt] [datetime2](7) NULL,
	[UpdatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[RecordID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_MaintenanceHistory]
        AS
        SELECT
            MR.RecordID,
            MT.TicketID,
            MT.AssetID,
            A.AssetCode,
            E.EquipmentName,
            E.Model,
            MR.TechnicianID,
            U.FullName AS TechnicianName,
            MT.ProblemDescription,
            MT.Priority,
            MR.Diagnosis,
            MR.RepairDetails,
            MR.PartsReplaced,
            MR.TestingResult,
            MR.TestingNotes,
            MR.WorkDate,
            MR.HandoverStatus,
            MR.HandoverDate,
            MR.ReceivedAt,
            O.FullName AS ReceivedByName,
            MT.TicketStatus,
            MT.CompletedAt,
            MR.UpdatedAt

        FROM MaintenanceRecords MR

        INNER JOIN MaintenanceTickets MT
            ON MR.TicketID = MT.TicketID

        INNER JOIN Assets A
            ON MT.AssetID = A.AssetID

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        INNER JOIN Users U
            ON MR.TechnicianID = U.UserID

        LEFT JOIN Users O
            ON MR.ReceivedBy = O.UserID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DamageReports](
	[DamageReportID] [int] IDENTITY(1,1) NOT NULL,
	[AssetID] [int] NOT NULL,
	[TransactionItemID] [int] NULL,
	[ReportedBy] [int] NOT NULL,
	[ReportDate] [datetime2](7) NOT NULL,
	[DamageDescription] [nvarchar](1000) NOT NULL,
	[Severity] [nvarchar](30) NOT NULL,
	[ReportStatus] [nvarchar](30) NOT NULL,
	[ReviewedBy] [int] NULL,
	[ReviewedAt] [datetime2](7) NULL,
	[ReviewRemarks] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED
(
	[DamageReportID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_DamageReports]
        AS
        SELECT
            DR.DamageReportID,
            DR.AssetID,
            A.AssetCode,
            E.EquipmentName,
            E.Model,
            DR.TransactionItemID,
            DR.ReportedBy,
            U.FullName AS ReportedByName,
            DR.ReportDate,
            DR.DamageDescription,
            DR.Severity,
            DR.ReportStatus,
            DR.ReviewedBy,
            O.FullName AS ReviewedByName,
            DR.ReviewedAt,
            DR.ReviewRemarks

        FROM DamageReports DR

        INNER JOIN Assets A
            ON DR.AssetID = A.AssetID

        INNER JOIN Equipment E
            ON A.EquipmentID = E.EquipmentID

        INNER JOIN Users U
            ON DR.ReportedBy = U.UserID

        LEFT JOIN Users O
            ON DR.ReviewedBy = O.UserID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EquipmentDemands](
	[DemandID] [int] IDENTITY(1,1) NOT NULL,
	[BorrowerID] [int] NOT NULL,
	[DemandType] [nvarchar](30) NOT NULL,
	[EquipmentID] [int] NULL,
	[EquipmentName] [nvarchar](100) NOT NULL,
	[CategoryID] [int] NOT NULL,
	[EquipmentModel] [nvarchar](100) NULL,
	[RequiredQuantity] [int] NOT NULL,
	[DemandReason] [nvarchar](500) NOT NULL,
	[DemandDate] [datetime2](7) NOT NULL,
	[DemandStatus] [nvarchar](30) NOT NULL,
	[ReviewedBy] [int] NULL,
	[ReviewedAt] [datetime2](7) NULL,
	[ReviewRemarks] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED
(
	[DemandID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_EquipmentDemands]
        AS
        SELECT
            ED.DemandID,
            ED.BorrowerID,
            U.FullName AS BorrowerName,
            ED.DemandType,
            ED.EquipmentID,
            ED.EquipmentName,
            C.CategoryName,
            ED.EquipmentModel,
            ED.RequiredQuantity,
            ED.DemandReason,
            ED.DemandDate,
            ED.DemandStatus,
            ED.ReviewedBy,
            O.FullName AS ReviewedByName,
            ED.ReviewedAt,
            ED.ReviewRemarks,
            ISNULL(V.TotalStock, 0) AS CurrentStock,
            ISNULL(V.AvailableUnits, 0) AS AvailableUnits

        FROM EquipmentDemands ED

        INNER JOIN Users U
            ON ED.BorrowerID = U.UserID

        INNER JOIN Categories C
            ON ED.CategoryID = C.CategoryID

        LEFT JOIN Users O
            ON ED.ReviewedBy = O.UserID

        LEFT JOIN dbo.vw_EquipmentAvailability V
            ON ED.EquipmentID = V.EquipmentID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProcurementDemands](
	[ProcurementID] [int] IDENTITY(1,1) NOT NULL,
	[DemandID] [int] NULL,
	[RequestedBy] [int] NOT NULL,
	[EquipmentID] [int] NULL,
	[EquipmentName] [nvarchar](100) NOT NULL,
	[CategoryID] [int] NOT NULL,
	[EquipmentModel] [nvarchar](100) NOT NULL,
	[DemandType] [nvarchar](30) NOT NULL,
	[RequiredQuantity] [int] NOT NULL,
	[ApprovedQuantity] [int] NOT NULL,
	[FulfilledQuantity] [int] NOT NULL,
	[DemandReason] [nvarchar](500) NOT NULL,
	[SubmittedAt] [datetime2](7) NOT NULL,
	[ProcurementStatus] [nvarchar](30) NOT NULL,
	[ReviewedBy] [int] NULL,
	[ReviewedAt] [datetime2](7) NULL,
	[ReviewRemarks] [nvarchar](500) NULL,
	[FulfilledAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[ProcurementID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_ProcurementDemands]
        AS
        SELECT
            PD.ProcurementID,
            PD.DemandID,
            PD.RequestedBy,
            U.FullName AS RequestedByName,
            PD.EquipmentID,
            PD.EquipmentName,
            C.CategoryName,
            PD.EquipmentModel,
            PD.DemandType,
            PD.RequiredQuantity,
            PD.ApprovedQuantity,
            PD.FulfilledQuantity,
            PD.DemandReason,
            PD.SubmittedAt,
            PD.ProcurementStatus,
            PD.ReviewedBy,
            A.FullName AS ReviewedByName,
            PD.ReviewedAt,
            PD.ReviewRemarks,
            PD.FulfilledAt,
            ISNULL(V.TotalStock, 0) AS CurrentStock,
            ISNULL(V.AvailableUnits, 0) AS AvailableUnits

        FROM ProcurementDemands PD

        INNER JOIN Users U
            ON PD.RequestedBy = U.UserID

        INNER JOIN Categories C
            ON PD.CategoryID = C.CategoryID

        LEFT JOIN Users A
            ON PD.ReviewedBy = A.UserID

        LEFT JOIN dbo.vw_EquipmentAvailability V
            ON PD.EquipmentID = V.EquipmentID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[RoleID] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[RoleID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_UserDetails]
        AS
        SELECT
            U.UserID,
            U.FullName,
            U.Username,
            U.Email,
            U.Phone,
            U.RoleID,
            R.RoleName,
            U.IsActive,
            U.CreatedAt,

            CASE
                WHEN U.IsActive = 1
                THEN 'Active'
                ELSE 'Inactive'
            END AS UserStatus

        FROM Users U

        INNER JOIN Roles R
            ON U.RoleID = R.RoleID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CartItems](
	[CartItemID] [int] IDENTITY(1,1) NOT NULL,
	[BorrowerID] [int] NOT NULL,
	[EquipmentID] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[AddedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[CartItemID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_CartDetails]
        AS
        SELECT
            CI.CartItemID,
            CI.BorrowerID,
            CI.EquipmentID,
            E.EquipmentName,
            E.Model,
            C.CategoryName,
            CI.Quantity,
            CI.AddedAt,
            ISNULL(V.AvailableUnits, 0) AS AvailableUnits

        FROM CartItems CI

        INNER JOIN Equipment E
            ON CI.EquipmentID = E.EquipmentID

        INNER JOIN Categories C
            ON E.CategoryID = C.CategoryID

        LEFT JOIN dbo.vw_EquipmentAvailability V
            ON CI.EquipmentID = V.EquipmentID;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_AdministratorDashboard]
        AS
        SELECT
            (
                SELECT COUNT(*)
                FROM Users
                WHERE IsActive = 1
            ) AS TotalActiveUsers,

            (
                SELECT COUNT(*)
                FROM Equipment
                WHERE IsActive = 1
            ) AS TotalEquipment,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus <> 'Retired'
            ) AS TotalAssets,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus = 'Available'
            ) AS AvailableAssets,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus = 'Borrowed'
            ) AS BorrowedAssets,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus = 'Under Maintenance'
            ) AS MaintenanceAssets,

            (
                SELECT COUNT(*)
                FROM ProcurementDemands
                WHERE ProcurementStatus = 'Pending'
            ) AS PendingProcurementDemands;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_EquipmentOfficerDashboard]
        AS
        SELECT
            (
                SELECT COUNT(*)
                FROM BorrowRequests
                WHERE RequestStatus = 'Pending'
            ) AS PendingRequests,

            (
                SELECT COUNT(*)
                FROM BorrowRequests
                WHERE RequestStatus = 'Approved'
            ) AS ApprovedRequests,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus = 'Available'
            ) AS AvailableAssets,

            (
                SELECT COUNT(*)
                FROM Assets
                WHERE AssetStatus = 'Borrowed'
            ) AS BorrowedAssets,

            (
                SELECT COUNT(*)
                FROM dbo.vw_OverdueBorrowings
            ) AS OverdueAssets,

            (
                SELECT COUNT(*)
                FROM MaintenanceTickets
                WHERE TicketStatus IN
                ('Pending', 'Assigned', 'In Progress')
            ) AS ActiveMaintenanceTickets,

            (
                SELECT COUNT(*)
                FROM EquipmentDemands
                WHERE DemandStatus IN
                ('Submitted', 'Under Review')
            ) AS PendingEquipmentDemands;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_BorrowerDashboard]
        AS
        SELECT
            U.UserID AS BorrowerID,
            U.FullName,

            (
                SELECT COUNT(*)
                FROM BorrowRequests BR
                WHERE BR.BorrowerID = U.UserID
                AND BR.RequestStatus = 'Pending'
            ) AS PendingRequests,

            (
                SELECT COUNT(*)
                FROM BorrowRequests BR
                WHERE BR.BorrowerID = U.UserID
                AND BR.RequestStatus = 'Approved'
            ) AS ApprovedRequests,

            (
                SELECT COUNT(*)
                FROM dbo.vw_ActiveBorrowings AB
                WHERE AB.BorrowerID = U.UserID
            ) AS CurrentlyBorrowed,

            (
                SELECT COUNT(*)
                FROM dbo.vw_OverdueBorrowings OB
                WHERE OB.BorrowerID = U.UserID
            ) AS OverdueEquipment

        FROM Users U

        INNER JOIN Roles R
            ON U.RoleID = R.RoleID

        WHERE R.RoleName = 'Borrower';
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[vw_TechnicianDashboard]
        AS
        SELECT
            U.UserID AS TechnicianID,
            U.FullName,

            (
                SELECT COUNT(*)
                FROM MaintenanceTickets MT
                WHERE MT.AssignedTechnicianID = U.UserID
                AND MT.TicketStatus IN
                ('Pending', 'Assigned', 'In Progress')
            ) AS AssignedTickets,

            (
                SELECT COUNT(*)
                FROM MaintenanceTickets MT
                WHERE MT.AssignedTechnicianID = U.UserID
                AND MT.TicketStatus IN
                ('Pending', 'Assigned')
            ) AS PendingMaintenance,

            (
                SELECT COUNT(*)
                FROM MaintenanceTickets MT
                WHERE MT.AssignedTechnicianID = U.UserID
                AND MT.TicketStatus = 'In Progress'
            ) AS InProgress,

            (
                SELECT COUNT(*)
                FROM MaintenanceTickets MT
                WHERE MT.AssignedTechnicianID = U.UserID
                AND MT.TicketStatus = 'Completed'
            ) AS Completed

        FROM Users U

        INNER JOIN Roles R
            ON U.RoleID = R.RoleID

        WHERE R.RoleName = 'Maintenance Technician';
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ActivityLogs](
	[LogID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[ActionType] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](500) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[LogID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AssetReservations](
	[ReservationID] [int] IDENTITY(1,1) NOT NULL,
	[RequestItemID] [int] NOT NULL,
	[AssetID] [int] NOT NULL,
	[ReservedBy] [int] NOT NULL,
	[ReservedAt] [datetime2](7) NOT NULL,
	[ReservationStatus] [nvarchar](30) NOT NULL,
	[ReleasedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[ReservationID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Notifications](
	[NotificationID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
	[Message] [nvarchar](500) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[IsRead] [bit] NOT NULL,
	[ReadAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED
(
	[NotificationID] ASC
)
)
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StaffRequests](
	[RequestID] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Phone] [nvarchar](20) NOT NULL,
	[RoleID] [int] NOT NULL,
	[RequestDate] [datetime2](7) NULL,
	[RequestStatus] [nvarchar](20) NULL,
	[ReviewedBy] [int] NULL,
	[ReviewedAt] [datetime2](7) NULL,
	[UserID] [int] NULL,
PRIMARY KEY CLUSTERED
(
	[RequestID] ASC
)
)
GO
SET IDENTITY_INSERT [dbo].[AssetReservations] ON

INSERT [dbo].[AssetReservations] ([ReservationID], [RequestItemID], [AssetID], [ReservedBy], [ReservedAt], [ReservationStatus], [ReleasedAt]) VALUES (1, 1, 1, 1002, CAST(N'2026-12-20T23:28:37.2237721' AS DateTime2), N'Issued', NULL)
INSERT [dbo].[AssetReservations] ([ReservationID], [RequestItemID], [AssetID], [ReservedBy], [ReservedAt], [ReservationStatus], [ReleasedAt]) VALUES (2, 2, 6, 1002, CAST(N'2026-12-20T23:28:37.2237721' AS DateTime2), N'Issued', NULL)
SET IDENTITY_INSERT [dbo].[AssetReservations] OFF
GO
SET IDENTITY_INSERT [dbo].[Assets] ON

INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (1, N'AST-001', 1, N'SN-1001', 1, CAST(N'2026-01-10' AS Date), CAST(65000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (2, N'AST-002', 1, N'SN-1002', 1, CAST(N'2026-01-10' AS Date), CAST(65000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (3, N'AST-003', 1, N'SN-1003', 1, CAST(N'2026-01-10' AS Date), CAST(65000.00 AS Decimal(12, 2)), N'Under Maintenance', N'Damaged', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (4, N'AST-004', 2, N'SN-1004', 1, CAST(N'2026-02-15' AS Date), CAST(45000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (5, N'AST-005', 2, N'SN-1005', 1, CAST(N'2026-02-15' AS Date), CAST(45000.00 AS Decimal(12, 2)), N'Available', N'Fair', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (6, N'AST-006', 3, N'SN-1006', 2, CAST(N'2026-03-10' AS Date), CAST(1500.00 AS Decimal(12, 2)), N'Borrowed', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (7, N'AST-007', 3, N'SN-1007', 2, CAST(N'2026-03-10' AS Date), CAST(1500.00 AS Decimal(12, 2)), N'Damaged', N'Damaged', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (8, N'AST-019', 3, N'SN-1019', 2, CAST(N'2026-11-15' AS Date), CAST(1500.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (9, N'AST-008', 4, N'SN-1008', 2, CAST(N'2026-04-12' AS Date), CAST(850.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (10, N'AST-009', 4, N'SN-1009', 2, CAST(N'2026-04-12' AS Date), CAST(850.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (11, N'AST-018', 4, N'SN-1018', 2, CAST(N'2026-11-10' AS Date), CAST(850.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (12, N'AST-010', 5, N'SN-1010', 2, CAST(N'2026-05-20' AS Date), CAST(55000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (13, N'AST-011', 5, N'SN-1011', 2, CAST(N'2026-05-20' AS Date), CAST(55000.00 AS Decimal(12, 2)), N'Under Maintenance', N'Damaged', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (14, N'AST-012', 6, N'SN-1012', 2, CAST(N'2026-06-15' AS Date), CAST(12000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (15, N'AST-013', 7, N'SN-1013', 4, CAST(N'2026-07-10' AS Date), CAST(48000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (16, N'AST-020', 7, N'SN-1020', 4, CAST(N'2026-12-10' AS Date), CAST(48000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (17, N'AST-014', 8, N'SN-1014', 5, CAST(N'2026-08-15' AS Date), CAST(52000.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (18, N'AST-015', 9, N'SN-1015', 3, CAST(N'2026-09-12' AS Date), CAST(3500.00 AS Decimal(12, 2)), N'Available', N'Good', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (19, N'AST-016', 10, N'SN-1016', 4, CAST(N'2026-10-10' AS Date), CAST(18000.00 AS Decimal(12, 2)), N'Available', N'Fair', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (20, N'AST-017', 10, N'SN-1017', 4, CAST(N'2026-10-10' AS Date), CAST(18000.00 AS Decimal(12, 2)), N'Under Maintenance', N'Damaged', CAST(N'2026-12-20T21:24:07.5719953' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (21, N'MNT-TEST-001', 1, NULL, 1, NULL, NULL, N'Under Maintenance', N'Damaged', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (22, N'MNT-TEST-002', 3, NULL, 1, NULL, NULL, N'Under Maintenance', N'Damaged', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (23, N'MNT-TEST-003', 5, NULL, 1, NULL, NULL, N'Under Maintenance', N'Damaged', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (24, N'MNT-TEST-004', 1, NULL, 1, NULL, NULL, N'Under Maintenance', N'Damaged', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (25, N'MNT-TEST-005', 3, NULL, 1, NULL, NULL, N'Under Maintenance', N'Damaged', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
INSERT [dbo].[Assets] ([AssetID], [AssetCode], [EquipmentID], [SerialNumber], [LocationID], [PurchaseDate], [PurchasePrice], [AssetStatus], [ConditionStatus], [CreatedAt], [ProcurementID]) VALUES (26, N'MNT-TEST-006', 5, NULL, 1, NULL, NULL, N'Available', N'Good', CAST(N'2026-12-21T01:43:30.1270015' AS DateTime2), NULL)
SET IDENTITY_INSERT [dbo].[Assets] OFF
GO
SET IDENTITY_INSERT [dbo].[BorrowRequestItems] ON

INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (1, 1, 1, 1, 1)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (2, 1, 3, 1, 1)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (3, 2, 2, 1, 0)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (4, 2, 4, 1, 0)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (5, 3, 5, 1, 0)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (6, 3, 6, 1, 0)
INSERT [dbo].[BorrowRequestItems] ([RequestItemID], [RequestID], [EquipmentID], [RequestedQuantity], [ApprovedQuantity]) VALUES (7, 4, 4, 2, 0)
SET IDENTITY_INSERT [dbo].[BorrowRequestItems] OFF
GO
SET IDENTITY_INSERT [dbo].[BorrowRequests] ON

INSERT [dbo].[BorrowRequests] ([RequestID], [BorrowerID], [RequestDate], [ExpectedBorrowDate], [ExpectedReturnDate], [Purpose], [RequestStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (1, 1003, CAST(N'2026-12-20T22:59:50.6933333' AS DateTime2), CAST(N'2026-12-21' AS Date), CAST(N'2026-12-28' AS Date), N'Laboratory Practical Work', N'Approved', 1002, CAST(N'2026-12-20T23:12:47.4009236' AS DateTime2), N'Request approved by Equipment Officer.')
INSERT [dbo].[BorrowRequests] ([RequestID], [BorrowerID], [RequestDate], [ExpectedBorrowDate], [ExpectedReturnDate], [Purpose], [RequestStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (2, 1005, CAST(N'2026-12-20T22:59:50.6933333' AS DateTime2), CAST(N'2026-12-21' AS Date), CAST(N'2026-12-28' AS Date), N'Electronics Project Work', N'Pending', NULL, NULL, NULL)
INSERT [dbo].[BorrowRequests] ([RequestID], [BorrowerID], [RequestDate], [ExpectedBorrowDate], [ExpectedReturnDate], [Purpose], [RequestStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (3, 1006, CAST(N'2026-12-20T22:59:50.6933333' AS DateTime2), CAST(N'2026-12-21' AS Date), CAST(N'2026-12-28' AS Date), N'Computer Laboratory Work', N'Rejected', 1002, CAST(N'2026-12-20T23:12:41.0381102' AS DateTime2), N'Request rejected by Equipment Officer.')
INSERT [dbo].[BorrowRequests] ([RequestID], [BorrowerID], [RequestDate], [ExpectedBorrowDate], [ExpectedReturnDate], [Purpose], [RequestStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (4, 1003, CAST(N'2026-12-21T10:35:13.8738667' AS DateTime2), CAST(N'2026-12-21' AS Date), CAST(N'2026-12-28' AS Date), N'na', N'Rejected', 1002, CAST(N'2026-12-21T10:41:34.7830037' AS DateTime2), N'Request rejected by Equipment Officer.')
SET IDENTITY_INSERT [dbo].[BorrowRequests] OFF
GO
SET IDENTITY_INSERT [dbo].[BorrowTransactionItems] ON

INSERT [dbo].[BorrowTransactionItems] ([TransactionItemID], [TransactionID], [RequestItemID], [AssetID], [IssueCondition], [ReturnCondition], [ReturnedAt], [ReceivedBy], [ItemStatus], [ReturnRemarks]) VALUES (1, 2, 1, 1, N'Good', N'Good', CAST(N'2026-12-21T01:09:10.4273026' AS DateTime2), 1002, N'Returned', N'Equipment returned in good condition.')
INSERT [dbo].[BorrowTransactionItems] ([TransactionItemID], [TransactionID], [RequestItemID], [AssetID], [IssueCondition], [ReturnCondition], [ReturnedAt], [ReceivedBy], [ItemStatus], [ReturnRemarks]) VALUES (2, 2, 2, 6, N'Good', NULL, NULL, NULL, N'Issued', N'Return Requested: 21 Dec 2026 11:01 AM')
SET IDENTITY_INSERT [dbo].[BorrowTransactionItems] OFF
GO
SET IDENTITY_INSERT [dbo].[BorrowTransactions] ON

INSERT [dbo].[BorrowTransactions] ([TransactionID], [RequestID], [IssuedBy], [IssueDate], [DueDate], [TransactionStatus], [IssueRemarks]) VALUES (2, 1, 1002, CAST(N'2026-12-20T23:45:04.9503454' AS DateTime2), CAST(N'2026-12-28T00:00:00.0000000' AS DateTime2), N'Partially Returned', N'Equipment issued by Equipment Officer.')
SET IDENTITY_INSERT [dbo].[BorrowTransactions] OFF
GO
SET IDENTITY_INSERT [dbo].[CartItems] ON

INSERT [dbo].[CartItems] ([CartItemID], [BorrowerID], [EquipmentID], [Quantity], [AddedAt]) VALUES (2, 1003, 6, 1, CAST(N'2026-12-21T10:40:37.9337323' AS DateTime2))
SET IDENTITY_INSERT [dbo].[CartItems] OFF
GO
SET IDENTITY_INSERT [dbo].[Categories] ON

INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (1, N'Computer', N'Computers, laptops and computer accessories', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (2, N'Electronics', N'Electronic devices and components', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (3, N'Laboratory Equipment', N'Laboratory instruments and equipment', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (4, N'Audio / Video', N'Cameras, microphones and audio video equipment', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (5, N'Networking Equipment', N'Routers, switches and networking devices', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (6, N'Office Equipment', N'Equipment used in offices', 1)
INSERT [dbo].[Categories] ([CategoryID], [CategoryName], [Description], [IsActive]) VALUES (7, N'Other', N'Other types of equipment', 1)
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
SET IDENTITY_INSERT [dbo].[Equipment] ON

INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (1, N'Laptop', 1, N'Dell', N'Latitude 5420', N'Laptop for laboratory use', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (2, N'Desktop Computer', 1, N'HP', N'ProDesk 400', N'Desktop computer for lab', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (3, N'Digital Multimeter', 2, N'UNI-T', N'UT33D+', N'Digital measuring device', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (4, N'Arduino Uno', 2, N'Arduino', N'UNO R3', N'Microcontroller development board', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (5, N'Oscilloscope', 3, N'Rigol', N'DS1054Z', N'Electronic signal measurement', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (6, N'DC Power Supply', 3, N'GW Instek', N'GPS-3030D', N'Laboratory power supply', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (7, N'Projector', 4, N'Epson', N'EB-X06', N'Multimedia projector', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (8, N'Digital Camera', 4, N'Canon', N'EOS 200D', N'Camera for media studio', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (9, N'Network Router', 5, N'TP-Link', N'Archer C6', N'Wireless network router', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
INSERT [dbo].[Equipment] ([EquipmentID], [EquipmentName], [CategoryID], [Brand], [Model], [Description], [ImagePath], [IsActive], [CreatedAt]) VALUES (10, N'Printer', 6, N'HP', N'LaserJet 107a', N'Office printer', NULL, 1, CAST(N'2026-12-20T21:23:40.9688559' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Equipment] OFF
GO
SET IDENTITY_INSERT [dbo].[EquipmentDemands] ON

INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (1, 1003, N'Existing Equipment', 1, N'Laptop', 1, N'Latitude 5420', 5, N'Required for computer laboratory work.', CAST(N'2026-12-21T00:20:22.0381827' AS DateTime2), N'Under Review', 1002, CAST(N'2026-12-21T00:37:03.2116713' AS DateTime2), N'Borrower notified: Your demand for Laptop has been reviewed.

Required Quantity: 5
Available Quantity: 1

Available equipment is insufficient. Procurement may be required.')
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (2, 1005, N'Existing Equipment', 3, N'Digital Multimeter', 2, N'UT33D+', 10, N'Required for electronics laboratory experiments.', CAST(N'2026-12-21T00:20:22.0381827' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (3, 1006, N'Existing Equipment', 5, N'Oscilloscope', 3, N'DS1054Z', 3, N'Required for physics laboratory practical.', CAST(N'2026-12-21T00:20:22.0381827' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (4, 1005, N'Existing Equipment', 1, N'Laptop', 1, N'Latitude 5420', 4, N'Required for additional laboratory computers.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (5, 1003, N'Existing Equipment', 2, N'Desktop Computer', 1, N'ProDesk 400', 3, N'Required for computer laboratory work.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (6, 1006, N'Existing Equipment', 3, N'Digital Multimeter', 2, N'UT33D+', 5, N'Required for electronics laboratory practical.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (7, 1005, N'Existing Equipment', 4, N'Arduino Uno', 2, N'UNO R3', 2, N'Required for electronics project development.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (8, 1006, N'Existing Equipment', 6, N'DC Power Supply', 3, N'GPS-3030D', 4, N'Required for circuit design experiments.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (9, 1007, N'Existing Equipment', 7, N'Projector', 4, N'EB-X06', 2, N'Required for classroom presentations.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
INSERT [dbo].[EquipmentDemands] ([DemandID], [BorrowerID], [DemandType], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [RequiredQuantity], [DemandReason], [DemandDate], [DemandStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks]) VALUES (10, 1003, N'Existing Equipment', 8, N'Digital Camera', 4, N'EOS 200D', 2, N'Required for media production activities.', CAST(N'2026-12-21T00:53:22.4691904' AS DateTime2), N'Submitted', NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[EquipmentDemands] OFF
GO
SET IDENTITY_INSERT [dbo].[Locations] ON

INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (1, N'Computer Laboratory', N'Laboratory', NULL, 1)
INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (2, N'Electronics Laboratory', N'Laboratory', NULL, 1)
INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (3, N'Networking Laboratory', N'Laboratory', NULL, 1)
INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (4, N'Administrative Office', N'Office', NULL, 1)
INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (5, N'Media Studio', N'Studio', NULL, 1)
INSERT [dbo].[Locations] ([LocationID], [LocationName], [LocationType], [RoomNumber], [IsActive]) VALUES (6, N'Equipment Storage', N'Storage', NULL, 1)
SET IDENTITY_INSERT [dbo].[Locations] OFF
GO
SET IDENTITY_INSERT [dbo].[MaintenanceRecords] ON

INSERT [dbo].[MaintenanceRecords] ([RecordID], [TicketID], [TechnicianID], [Diagnosis], [RepairDetails], [PartsReplaced], [TestingResult], [TestingNotes], [WorkDate], [HandoverStatus], [HandoverDate], [ReceivedBy], [ReceivedAt], [UpdatedAt]) VALUES (1, 3, 1004, NULL, NULL, NULL, N'In Progress', NULL, CAST(N'2026-12-21' AS Date), N'Pending', NULL, NULL, NULL, CAST(N'2026-12-21T01:43:30.1305146' AS DateTime2))
INSERT [dbo].[MaintenanceRecords] ([RecordID], [TicketID], [TechnicianID], [Diagnosis], [RepairDetails], [PartsReplaced], [TestingResult], [TestingNotes], [WorkDate], [HandoverStatus], [HandoverDate], [ReceivedBy], [ReceivedAt], [UpdatedAt]) VALUES (2, 4, 1004, N'Cooling fan is damaged.', N'Cleaning and cooling fan replacement in progress.', N'Cooling Fan', N'In Progress', N'Temperature testing is pending.', CAST(N'2026-12-21' AS Date), N'Pending', NULL, NULL, NULL, CAST(N'2026-12-21T01:43:30.1315137' AS DateTime2))
INSERT [dbo].[MaintenanceRecords] ([RecordID], [TicketID], [TechnicianID], [Diagnosis], [RepairDetails], [PartsReplaced], [TestingResult], [TestingNotes], [WorkDate], [HandoverStatus], [HandoverDate], [ReceivedBy], [ReceivedAt], [UpdatedAt]) VALUES (3, 5, 1004, N'Damaged test probes.', N'Replaced probes and tested voltage measurement.', N'Test Probes', N'Repaired', N'All measurement tests passed.', CAST(N'2026-12-21' AS Date), N'Handed Over', CAST(N'2026-12-21T01:43:30.1315137' AS DateTime2), NULL, NULL, CAST(N'2026-12-21T01:43:30.1315137' AS DateTime2))
INSERT [dbo].[MaintenanceRecords] ([RecordID], [TicketID], [TechnicianID], [Diagnosis], [RepairDetails], [PartsReplaced], [TestingResult], [TestingNotes], [WorkDate], [HandoverStatus], [HandoverDate], [ReceivedBy], [ReceivedAt], [UpdatedAt]) VALUES (4, 6, 1004, N'Faulty control knob.', N'Replaced the control knob and tested the equipment.', N'Control Knob', N'Repaired', N'Equipment is working correctly.', CAST(N'2026-12-21' AS Date), N'Received', CAST(N'2026-12-18T01:43:30.1315137' AS DateTime2), 1002, CAST(N'2026-12-19T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-21T01:43:30.1315137' AS DateTime2))
SET IDENTITY_INSERT [dbo].[MaintenanceRecords] OFF
GO
SET IDENTITY_INSERT [dbo].[MaintenanceTickets] ON

INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (1, 21, NULL, 1002, NULL, N'Laptop battery is not charging properly.', N'High', CAST(N'2026-12-21T01:43:30.1295106' AS DateTime2), NULL, NULL, NULL, N'Pending')
INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (2, 22, NULL, 1002, NULL, N'Multimeter displays incorrect voltage readings.', N'Medium', CAST(N'2026-12-21T01:43:30.1305146' AS DateTime2), NULL, NULL, NULL, N'Pending')
INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (3, 23, NULL, 1002, 1004, N'Oscilloscope display is flickering.', N'High', CAST(N'2026-12-21T01:43:30.1305146' AS DateTime2), CAST(N'2026-12-21T01:43:30.1305146' AS DateTime2), NULL, NULL, N'Assigned')
INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (4, 24, NULL, 1002, 1004, N'Laptop overheats and shuts down automatically.', N'Urgent', CAST(N'2026-12-19T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-20T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-21T01:43:30.1315137' AS DateTime2), NULL, N'In Progress')
INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (5, 25, NULL, 1002, 1004, N'Multimeter test probes are damaged.', N'Medium', CAST(N'2026-12-18T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-19T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-20T01:43:30.1315137' AS DateTime2), NULL, N'In Progress')
INSERT [dbo].[MaintenanceTickets] ([TicketID], [AssetID], [DamageReportID], [CreatedBy], [AssignedTechnicianID], [ProblemDescription], [Priority], [CreatedAt], [AssignedAt], [StartedAt], [CompletedAt], [TicketStatus]) VALUES (6, 26, NULL, 1002, 1004, N'Oscilloscope control knob is not responding.', N'Low', CAST(N'2026-12-14T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-15T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-16T01:43:30.1315137' AS DateTime2), CAST(N'2026-12-19T01:43:30.1315137' AS DateTime2), N'Completed')
SET IDENTITY_INSERT [dbo].[MaintenanceTickets] OFF
GO
SET IDENTITY_INSERT [dbo].[Notifications] ON

INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (1, 1003, N'Equipment Demand Update', N'Your demand for Laptop has been reviewed.

Required Quantity: 5
Available Quantity: 1

Available equipment is insufficient. Procurement may be required.', CAST(N'2026-12-21T00:49:06.2530445' AS DateTime2), 0, NULL)
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (2, 1003, N'Borrow Request Rejected', N'Your borrow request #4 has been rejected. Remarks: Request rejected by Equipment Officer.', CAST(N'2026-12-21T10:41:34.7893805' AS DateTime2), 0, NULL)
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (3, 1002, N'Equipment Return Request', N'Borrower ID: 1003 requested return of Digital Multimeter (Asset Code: AST-006). Transaction ID: 2', CAST(N'2026-12-21T11:01:50.2840466' AS DateTime2), 0, NULL)
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (4, 1009, N'Equipment Return Request', N'Borrower ID: 1003 requested return of Digital Multimeter (Asset Code: AST-006). Transaction ID: 2', CAST(N'2026-12-21T11:01:50.2840466' AS DateTime2), 0, NULL)
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (5, 1010, N'Equipment Return Request', N'Borrower ID: 1003 requested return of Digital Multimeter (Asset Code: AST-006). Transaction ID: 2', CAST(N'2026-12-21T11:01:50.2840466' AS DateTime2), 0, NULL)
INSERT [dbo].[Notifications] ([NotificationID], [UserID], [Title], [Message], [CreatedAt], [IsRead], [ReadAt]) VALUES (6, 1011, N'Equipment Return Request', N'Borrower ID: 1003 requested return of Digital Multimeter (Asset Code: AST-006). Transaction ID: 2', CAST(N'2026-12-21T11:01:50.2840466' AS DateTime2), 0, NULL)
SET IDENTITY_INSERT [dbo].[Notifications] OFF
GO
SET IDENTITY_INSERT [dbo].[ProcurementDemands] ON

INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (1, NULL, 1002, NULL, N'Laptop', 1, N'Dell Latitude 5440', N'New Equipment', 5, 0, 0, N'Required for computer laboratory', CAST(N'2026-12-20T21:31:44.8291249' AS DateTime2), N'Pending', NULL, NULL, NULL, NULL)
INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (2, NULL, 1002, NULL, N'Digital Multimeter', 2, N'UNI-T UT61E', N'New Equipment', 10, 0, 0, N'Required for electronics laboratory', CAST(N'2026-12-20T21:31:44.8291249' AS DateTime2), N'Pending', NULL, NULL, NULL, NULL)
INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (3, NULL, 1002, NULL, N'Oscilloscope', 3, N'Rigol DS1102Z', N'New Equipment', 3, 0, 0, N'Required for laboratory experiments', CAST(N'2026-12-20T21:31:44.8291249' AS DateTime2), N'Pending', NULL, NULL, NULL, NULL)
INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (4, NULL, 1002, NULL, N'Projector', 4, N'Epson EB-X49', N'New Equipment', 2, 2, 0, N'Required for classroom presentations', CAST(N'2026-12-20T21:31:44.8291249' AS DateTime2), N'Approved', 1001, CAST(N'2026-12-20T21:38:27.5404508' AS DateTime2), NULL, NULL)
INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (5, NULL, 1002, NULL, N'Network Switch', 5, N'TP-Link TL-SG1024', N'New Equipment', 4, 0, 0, N'Required for networking laboratory', CAST(N'2026-12-20T21:31:44.8291249' AS DateTime2), N'Rejected', 1001, CAST(N'2026-12-20T21:38:34.4135797' AS DateTime2), NULL, NULL)
INSERT [dbo].[ProcurementDemands] ([ProcurementID], [DemandID], [RequestedBy], [EquipmentID], [EquipmentName], [CategoryID], [EquipmentModel], [DemandType], [RequiredQuantity], [ApprovedQuantity], [FulfilledQuantity], [DemandReason], [SubmittedAt], [ProcurementStatus], [ReviewedBy], [ReviewedAt], [ReviewRemarks], [FulfilledAt]) VALUES (6, 1, 1002, 1, N'Laptop', 1, N'Latitude 5420', N'Additional Units', 5, 0, 0, N'Required for computer laboratory work.', CAST(N'2026-12-21T00:49:39.4091254' AS DateTime2), N'Pending', NULL, NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[ProcurementDemands] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON

INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (3, N'Borrower')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (2, N'Equipment Officer')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (4, N'Maintenance Technician')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (1, N'System Administrator')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[StaffRequests] ON;

INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (1, N'Demo Staff Applicant 1', N'staff.applicant1@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-20T17:25:58.8089785' AS DateTime2), N'Rejected', 1001, CAST(N'2026-12-22T11:50:27.3800000' AS DateTime2), NULL);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (2, N'Demo Staff Applicant 2', N'staff.applicant2@assetflow.example.invalid', N'0000000000', 4, CAST(N'2026-12-20T17:25:58.8089785' AS DateTime2), N'Pending', NULL, NULL, NULL);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (3, N'Demo Staff Applicant 3', N'staff.applicant3@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-20T17:25:58.8089785' AS DateTime2), N'Pending', NULL, NULL, NULL);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (4, N'Demo Staff Applicant 4', N'staff.applicant4@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-20T20:51:46.6656296' AS DateTime2), N'Approved', 1001, CAST(N'2026-12-22T11:53:56.5733333' AS DateTime2), 1008);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (5, N'Demo Staff Applicant 5', N'staff.applicant5@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-20T20:56:50.5131534' AS DateTime2), N'Approved', 1001, CAST(N'2026-12-20T20:57:33.4665739' AS DateTime2), 1009);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (6, N'Demo Staff Applicant 6', N'staff.applicant6@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-20T21:06:03.4010181' AS DateTime2), N'Approved', 1001, CAST(N'2026-12-22T11:07:54.0017239' AS DateTime2), 1010);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (7, N'Demo Staff Applicant 7', N'staff.applicant7@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-22T12:02:37.4433333' AS DateTime2), N'Pending', NULL, NULL, NULL);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (8, N'Demo Staff Applicant 8', N'staff.applicant8@assetflow.example.invalid', N'0000000000', 4, CAST(N'2026-12-22T12:02:37.4433333' AS DateTime2), N'Pending', NULL, NULL, NULL);
INSERT [dbo].[StaffRequests] ([RequestID], [FullName], [Email], [Phone], [RoleID], [RequestDate], [RequestStatus], [ReviewedBy], [ReviewedAt], [UserID]) VALUES (9, N'Demo Staff Applicant 9', N'staff.applicant9@assetflow.example.invalid', N'0000000000', 2, CAST(N'2026-12-22T12:02:37.4433333' AS DateTime2), N'Pending', NULL, NULL, NULL);

SET IDENTITY_INSERT [dbo].[StaffRequests] OFF
GO
-- Demo passwords are generated at execution time and are not stored in this script.
-- NOTE: The current application compares plaintext passwords. This is for local/demo setup only.
-- Implement salted password hashing in the application before any production deployment.
DECLARE @Password1001 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1002 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1003 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1004 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1005 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1006 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1007 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1008 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1009 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1010 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));
DECLARE @Password1011 NVARCHAR(255) = CONVERT(NVARCHAR(48), CONVERT(VARCHAR(48), CRYPT_GEN_RANDOM(24), 2));

SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1001, N'System Administrator', N'admin', @Password1001, N'admin@assetflow.example.invalid', NULL, 1, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1002, N'Equipment Officer', N'officer', @Password1002, N'officer@assetflow.example.invalid', NULL, 2, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1003, N'Borrower', N'borrower', @Password1003, N'borrower@assetflow.example.invalid', NULL, 3, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1004, N'Maintenance Technician', N'technician', @Password1004, N'technician@assetflow.example.invalid', NULL, 4, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1005, N'Demo Borrower 1', N'demo_borrower_1', @Password1005, N'demo.borrower.1@assetflow.example.invalid', NULL, 3, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1006, N'Demo Borrower 2', N'demo_borrower_2', @Password1006, N'demo.borrower.2@assetflow.example.invalid', NULL, 3, 0, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1007, N'Demo Borrower 3', N'demo_borrower_3', @Password1007, N'demo.borrower.3@assetflow.example.invalid', NULL, 3, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1008, N'Demo Equipment Officer 1', N'demo_officer_1', @Password1008, N'demo.officer.1@assetflow.example.invalid', NULL, 2, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1009, N'Demo Equipment Officer 2', N'demo_officer_2', @Password1009, N'demo.officer.2@assetflow.example.invalid', NULL, 2, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1010, N'Demo Equipment Officer 3', N'demo_officer_3', @Password1010, N'demo.officer.3@assetflow.example.invalid', NULL, 2, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
INSERT [dbo].[Users] ([UserID], [FullName], [Username], [Password], [Email], [Phone], [RoleID], [IsActive], [CreatedAt]) VALUES (1011, N'Demo Equipment Officer 4', N'demo_officer_4', @Password1011, N'demo.officer.4@assetflow.example.invalid', NULL, 2, 1, CAST(N'2026-12-20T11:49:48.8930173' AS DateTime2));
SET IDENTITY_INSERT [dbo].[Users] OFF;

-- Save these generated demo credentials after running this script. The login form asks for User ID and password.
SELECT 1001 AS UserID, N'System Administrator' AS DemoRole, @Password1001 AS InitialPassword
UNION ALL SELECT 1002, N'Equipment Officer', @Password1002
UNION ALL SELECT 1003, N'Borrower', @Password1003
UNION ALL SELECT 1004, N'Maintenance Technician', @Password1004
UNION ALL SELECT 1005, N'Demo Borrower 1', @Password1005
UNION ALL SELECT 1006, N'Demo Borrower 2 (Inactive)', @Password1006
UNION ALL SELECT 1007, N'Demo Borrower 3', @Password1007
UNION ALL SELECT 1008, N'Demo Equipment Officer 1', @Password1008
UNION ALL SELECT 1009, N'Demo Equipment Officer 2', @Password1009
UNION ALL SELECT 1010, N'Demo Equipment Officer 3', @Password1010
UNION ALL SELECT 1011, N'Demo Equipment Officer 4', @Password1011;
GO
CREATE NONCLUSTERED INDEX [IX_ActivityLogs_UserID] ON [dbo].[ActivityLogs]
(
	[UserID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_AssetReservations_RequestItemID] ON [dbo].[AssetReservations]
(
	[RequestItemID] ASC
)
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_AssetReservations_Active] ON [dbo].[AssetReservations]
(
	[AssetID] ASC
)
WHERE ([ReservationStatus]='Active')

GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Assets] ADD UNIQUE NONCLUSTERED
(
	[AssetCode] ASC
)
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_Assets_AssetStatus] ON [dbo].[Assets]
(
	[AssetStatus] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_Assets_EquipmentID] ON [dbo].[Assets]
(
	[EquipmentID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_Assets_LocationID] ON [dbo].[Assets]
(
	[LocationID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_Assets_ProcurementID] ON [dbo].[Assets]
(
	[ProcurementID] ASC
)
GO
SET ANSI_PADDING ON
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Assets_SerialNumber] ON [dbo].[Assets]
(
	[SerialNumber] ASC
)
WHERE ([SerialNumber] IS NOT NULL)

GO
ALTER TABLE [dbo].[BorrowRequestItems] ADD UNIQUE NONCLUSTERED
(
	[RequestID] ASC,
	[EquipmentID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_BorrowRequestItems_RequestID] ON [dbo].[BorrowRequestItems]
(
	[RequestID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_BorrowRequests_BorrowerID] ON [dbo].[BorrowRequests]
(
	[BorrowerID] ASC
)
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_BorrowRequests_RequestStatus] ON [dbo].[BorrowRequests]
(
	[RequestStatus] ASC
)
GO
ALTER TABLE [dbo].[BorrowTransactionItems] ADD UNIQUE NONCLUSTERED
(
	[TransactionID] ASC,
	[AssetID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_BorrowTransactionItems_AssetID] ON [dbo].[BorrowTransactionItems]
(
	[AssetID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_BorrowTransactionItems_TransactionID] ON [dbo].[BorrowTransactionItems]
(
	[TransactionID] ASC
)
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_BorrowTransactionItems_ActiveAsset] ON [dbo].[BorrowTransactionItems]
(
	[AssetID] ASC
)
WHERE ([ItemStatus]='Issued')

GO
CREATE NONCLUSTERED INDEX [IX_BorrowTransactions_DueDate] ON [dbo].[BorrowTransactions]
(
	[DueDate] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_BorrowTransactions_RequestID] ON [dbo].[BorrowTransactions]
(
	[RequestID] ASC
)
GO
ALTER TABLE [dbo].[CartItems] ADD UNIQUE NONCLUSTERED
(
	[BorrowerID] ASC,
	[EquipmentID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_CartItems_BorrowerID] ON [dbo].[CartItems]
(
	[BorrowerID] ASC
)
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Categories] ADD UNIQUE NONCLUSTERED
(
	[CategoryName] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_DamageReports_AssetID] ON [dbo].[DamageReports]
(
	[AssetID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_Equipment_CategoryID] ON [dbo].[Equipment]
(
	[CategoryID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_EquipmentDemands_BorrowerID] ON [dbo].[EquipmentDemands]
(
	[BorrowerID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceRecords_TicketID] ON [dbo].[MaintenanceRecords]
(
	[TicketID] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceTickets_TechnicianID] ON [dbo].[MaintenanceTickets]
(
	[AssignedTechnicianID] ASC
)
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_MaintenanceTickets_TicketStatus] ON [dbo].[MaintenanceTickets]
(
	[TicketStatus] ASC
)
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_MaintenanceTickets_ActiveAsset] ON [dbo].[MaintenanceTickets]
(
	[AssetID] ASC
)
WHERE ([TicketStatus] IN ('Pending', 'Assigned', 'In Progress'))

GO
CREATE NONCLUSTERED INDEX [IX_Notifications_UserID_IsRead] ON [dbo].[Notifications]
(
	[UserID] ASC,
	[IsRead] ASC
)
GO
SET ANSI_PADDING ON
GO
CREATE NONCLUSTERED INDEX [IX_ProcurementDemands_ProcurementStatus] ON [dbo].[ProcurementDemands]
(
	[ProcurementStatus] ASC
)
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Roles] ADD UNIQUE NONCLUSTERED
(
	[RoleName] ASC
)
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED
(
	[Username] ASC
)
GO
CREATE NONCLUSTERED INDEX [IX_Users_RoleID] ON [dbo].[Users]
(
	[RoleID] ASC
)
GO
ALTER TABLE [dbo].[ActivityLogs] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[AssetReservations] ADD  DEFAULT (sysdatetime()) FOR [ReservedAt]
GO
ALTER TABLE [dbo].[AssetReservations] ADD  DEFAULT ('Active') FOR [ReservationStatus]
GO
ALTER TABLE [dbo].[Assets] ADD  DEFAULT ('Available') FOR [AssetStatus]
GO
ALTER TABLE [dbo].[Assets] ADD  DEFAULT ('Good') FOR [ConditionStatus]
GO
ALTER TABLE [dbo].[Assets] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[BorrowRequestItems] ADD  DEFAULT ((0)) FOR [ApprovedQuantity]
GO
ALTER TABLE [dbo].[BorrowRequests] ADD  DEFAULT (sysdatetime()) FOR [RequestDate]
GO
ALTER TABLE [dbo].[BorrowRequests] ADD  DEFAULT ('Pending') FOR [RequestStatus]
GO
ALTER TABLE [dbo].[BorrowTransactionItems] ADD  DEFAULT ('Issued') FOR [ItemStatus]
GO
ALTER TABLE [dbo].[BorrowTransactions] ADD  DEFAULT (sysdatetime()) FOR [IssueDate]
GO
ALTER TABLE [dbo].[BorrowTransactions] ADD  DEFAULT ('Active') FOR [TransactionStatus]
GO
ALTER TABLE [dbo].[CartItems] ADD  DEFAULT ((1)) FOR [Quantity]
GO
ALTER TABLE [dbo].[CartItems] ADD  DEFAULT (sysdatetime()) FOR [AddedAt]
GO
ALTER TABLE [dbo].[Categories] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[DamageReports] ADD  DEFAULT (sysdatetime()) FOR [ReportDate]
GO
ALTER TABLE [dbo].[DamageReports] ADD  DEFAULT ('Medium') FOR [Severity]
GO
ALTER TABLE [dbo].[DamageReports] ADD  DEFAULT ('Pending') FOR [ReportStatus]
GO
ALTER TABLE [dbo].[Equipment] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Equipment] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[EquipmentDemands] ADD  DEFAULT (sysdatetime()) FOR [DemandDate]
GO
ALTER TABLE [dbo].[EquipmentDemands] ADD  DEFAULT ('Submitted') FOR [DemandStatus]
GO
ALTER TABLE [dbo].[Locations] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[MaintenanceRecords] ADD  DEFAULT ('In Progress') FOR [TestingResult]
GO
ALTER TABLE [dbo].[MaintenanceRecords] ADD  DEFAULT (CONVERT([date],getdate())) FOR [WorkDate]
GO
ALTER TABLE [dbo].[MaintenanceRecords] ADD  DEFAULT ('Pending') FOR [HandoverStatus]
GO
ALTER TABLE [dbo].[MaintenanceRecords] ADD  DEFAULT (sysdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[MaintenanceTickets] ADD  DEFAULT ('Medium') FOR [Priority]
GO
ALTER TABLE [dbo].[MaintenanceTickets] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[MaintenanceTickets] ADD  DEFAULT ('Pending') FOR [TicketStatus]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Notifications] ADD  DEFAULT ((0)) FOR [IsRead]
GO
ALTER TABLE [dbo].[ProcurementDemands] ADD  DEFAULT ((0)) FOR [ApprovedQuantity]
GO
ALTER TABLE [dbo].[ProcurementDemands] ADD  DEFAULT ((0)) FOR [FulfilledQuantity]
GO
ALTER TABLE [dbo].[ProcurementDemands] ADD  DEFAULT (sysdatetime()) FOR [SubmittedAt]
GO
ALTER TABLE [dbo].[ProcurementDemands] ADD  DEFAULT ('Pending') FOR [ProcurementStatus]
GO
ALTER TABLE [dbo].[StaffRequests] ADD  DEFAULT (sysdatetime()) FOR [RequestDate]
GO
ALTER TABLE [dbo].[StaffRequests] ADD  DEFAULT ('Pending') FOR [RequestStatus]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[ActivityLogs]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[AssetReservations]  WITH CHECK ADD FOREIGN KEY([AssetID])
REFERENCES [dbo].[Assets] ([AssetID])
GO
ALTER TABLE [dbo].[AssetReservations]  WITH CHECK ADD FOREIGN KEY([RequestItemID])
REFERENCES [dbo].[BorrowRequestItems] ([RequestItemID])
GO
ALTER TABLE [dbo].[AssetReservations]  WITH CHECK ADD FOREIGN KEY([ReservedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD FOREIGN KEY([EquipmentID])
REFERENCES [dbo].[Equipment] ([EquipmentID])
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD FOREIGN KEY([LocationID])
REFERENCES [dbo].[Locations] ([LocationID])
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD  CONSTRAINT [FK_Assets_ProcurementDemands] FOREIGN KEY([ProcurementID])
REFERENCES [dbo].[ProcurementDemands] ([ProcurementID])
GO
ALTER TABLE [dbo].[Assets] CHECK CONSTRAINT [FK_Assets_ProcurementDemands]
GO
ALTER TABLE [dbo].[BorrowRequestItems]  WITH CHECK ADD FOREIGN KEY([EquipmentID])
REFERENCES [dbo].[Equipment] ([EquipmentID])
GO
ALTER TABLE [dbo].[BorrowRequestItems]  WITH CHECK ADD FOREIGN KEY([RequestID])
REFERENCES [dbo].[BorrowRequests] ([RequestID])
GO
ALTER TABLE [dbo].[BorrowRequests]  WITH CHECK ADD FOREIGN KEY([BorrowerID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BorrowRequests]  WITH CHECK ADD FOREIGN KEY([ReviewedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD FOREIGN KEY([AssetID])
REFERENCES [dbo].[Assets] ([AssetID])
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD FOREIGN KEY([ReceivedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD FOREIGN KEY([RequestItemID])
REFERENCES [dbo].[BorrowRequestItems] ([RequestItemID])
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD FOREIGN KEY([TransactionID])
REFERENCES [dbo].[BorrowTransactions] ([TransactionID])
GO
ALTER TABLE [dbo].[BorrowTransactions]  WITH CHECK ADD FOREIGN KEY([IssuedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[BorrowTransactions]  WITH CHECK ADD FOREIGN KEY([RequestID])
REFERENCES [dbo].[BorrowRequests] ([RequestID])
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD FOREIGN KEY([BorrowerID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD FOREIGN KEY([EquipmentID])
REFERENCES [dbo].[Equipment] ([EquipmentID])
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD FOREIGN KEY([AssetID])
REFERENCES [dbo].[Assets] ([AssetID])
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD FOREIGN KEY([ReportedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD FOREIGN KEY([ReviewedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD FOREIGN KEY([TransactionItemID])
REFERENCES [dbo].[BorrowTransactionItems] ([TransactionItemID])
GO
ALTER TABLE [dbo].[Equipment]  WITH CHECK ADD FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Categories] ([CategoryID])
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD FOREIGN KEY([BorrowerID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Categories] ([CategoryID])
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD FOREIGN KEY([EquipmentID])
REFERENCES [dbo].[Equipment] ([EquipmentID])
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD FOREIGN KEY([ReceivedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD FOREIGN KEY([TechnicianID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD FOREIGN KEY([TicketID])
REFERENCES [dbo].[MaintenanceTickets] ([TicketID])
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD FOREIGN KEY([AssetID])
REFERENCES [dbo].[Assets] ([AssetID])
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD FOREIGN KEY([AssignedTechnicianID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD FOREIGN KEY([DamageReportID])
REFERENCES [dbo].[DamageReports] ([DamageReportID])
GO
ALTER TABLE [dbo].[Notifications]  WITH CHECK ADD FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD FOREIGN KEY([CategoryID])
REFERENCES [dbo].[Categories] ([CategoryID])
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD FOREIGN KEY([DemandID])
REFERENCES [dbo].[EquipmentDemands] ([DemandID])
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD FOREIGN KEY([EquipmentID])
REFERENCES [dbo].[Equipment] ([EquipmentID])
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD FOREIGN KEY([RequestedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[StaffRequests]  WITH CHECK ADD FOREIGN KEY([ReviewedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[StaffRequests]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[StaffRequests]  WITH CHECK ADD  CONSTRAINT [FK_StaffRequests_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[StaffRequests] CHECK CONSTRAINT [FK_StaffRequests_Users]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])
GO
ALTER TABLE [dbo].[AssetReservations]  WITH CHECK ADD CHECK  (([ReservationStatus]='Expired' OR [ReservationStatus]='Cancelled' OR [ReservationStatus]='Issued' OR [ReservationStatus]='Active'))
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD CHECK  ((NOT ([AssetStatus]='Reserved' OR [AssetStatus]='Available') OR ([ConditionStatus]='Fair' OR [ConditionStatus]='Good')))
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD CHECK  (([AssetStatus]='Retired' OR [AssetStatus]='Under Maintenance' OR [AssetStatus]='Damaged' OR [AssetStatus]='Borrowed' OR [AssetStatus]='Reserved' OR [AssetStatus]='Available'))
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD CHECK  (([ConditionStatus]='Unrepairable' OR [ConditionStatus]='Damaged' OR [ConditionStatus]='Fair' OR [ConditionStatus]='Good'))
GO
ALTER TABLE [dbo].[Assets]  WITH CHECK ADD CHECK  (([PurchasePrice]>=(0)))
GO
ALTER TABLE [dbo].[BorrowRequestItems]  WITH CHECK ADD CHECK  (([RequestedQuantity]>(0)))
GO
ALTER TABLE [dbo].[BorrowRequestItems]  WITH CHECK ADD CHECK  (([ApprovedQuantity]>=(0) AND [ApprovedQuantity]<=[RequestedQuantity]))
GO
ALTER TABLE [dbo].[BorrowRequests]  WITH CHECK ADD CHECK  (([RequestStatus]='Cancelled' OR [RequestStatus]='Issued' OR [RequestStatus]='Partially Issued' OR [RequestStatus]='Rejected' OR [RequestStatus]='Approved' OR [RequestStatus]='Pending'))
GO
ALTER TABLE [dbo].[BorrowRequests]  WITH CHECK ADD CHECK  (([ExpectedReturnDate]>=[ExpectedBorrowDate]))
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD CHECK  (([IssueCondition]='Fair' OR [IssueCondition]='Good'))
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD CHECK  (([ItemStatus]='Returned' OR [ItemStatus]='Issued'))
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD CHECK  (([ReturnCondition]='Unrepairable' OR [ReturnCondition]='Damaged' OR [ReturnCondition]='Fair' OR [ReturnCondition]='Good'))
GO
ALTER TABLE [dbo].[BorrowTransactionItems]  WITH CHECK ADD CHECK  (([ItemStatus]='Issued' AND [ReturnedAt] IS NULL AND [ReceivedBy] IS NULL AND [ReturnCondition] IS NULL OR [ItemStatus]='Returned' AND [ReturnedAt] IS NOT NULL AND [ReceivedBy] IS NOT NULL AND [ReturnCondition] IS NOT NULL))
GO
ALTER TABLE [dbo].[BorrowTransactions]  WITH CHECK ADD CHECK  (([TransactionStatus]='Returned' OR [TransactionStatus]='Partially Returned' OR [TransactionStatus]='Active'))
GO
ALTER TABLE [dbo].[BorrowTransactions]  WITH CHECK ADD CHECK  (([DueDate]>=[IssueDate]))
GO
ALTER TABLE [dbo].[CartItems]  WITH CHECK ADD CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD CHECK  (([ReportStatus]='Rejected' OR [ReportStatus]='Resolved' OR [ReportStatus]='Maintenance Required' OR [ReportStatus]='Under Review' OR [ReportStatus]='Pending'))
GO
ALTER TABLE [dbo].[DamageReports]  WITH CHECK ADD CHECK  (([Severity]='Critical' OR [Severity]='High' OR [Severity]='Medium' OR [Severity]='Low'))
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD CHECK  (([DemandType]='New Equipment' OR [DemandType]='Existing Equipment'))
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD CHECK  (([DemandStatus]='Cancelled' OR [DemandStatus]='Fulfilled' OR [DemandStatus]='Forwarded' OR [DemandStatus]='Rejected' OR [DemandStatus]='Approved' OR [DemandStatus]='Under Review' OR [DemandStatus]='Submitted'))
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD CHECK  (([RequiredQuantity]>(0)))
GO
ALTER TABLE [dbo].[EquipmentDemands]  WITH CHECK ADD CHECK  (([DemandType]<>'Existing Equipment' OR [EquipmentID] IS NOT NULL))
GO
ALTER TABLE [dbo].[Locations]  WITH CHECK ADD CHECK  (([LocationType]='Other' OR [LocationType]='Storage' OR [LocationType]='Studio' OR [LocationType]='Office' OR [LocationType]='Laboratory'))
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD CHECK  (([HandoverStatus]='Received' OR [HandoverStatus]='Handed Over' OR [HandoverStatus]='Pending'))
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD CHECK  (([TestingResult]='Unrepairable' OR [TestingResult]='Repaired' OR [TestingResult]='In Progress'))
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD CHECK  (([HandoverStatus]='Pending' OR ([TestingResult]='Unrepairable' OR [TestingResult]='Repaired') AND [HandoverDate] IS NOT NULL))
GO
ALTER TABLE [dbo].[MaintenanceRecords]  WITH CHECK ADD CHECK  (([HandoverStatus]<>'Received' OR [ReceivedBy] IS NOT NULL AND [ReceivedAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD CHECK  (([Priority]='Urgent' OR [Priority]='High' OR [Priority]='Medium' OR [Priority]='Low'))
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD CHECK  (([TicketStatus]='Cancelled' OR [TicketStatus]='Completed' OR [TicketStatus]='In Progress' OR [TicketStatus]='Assigned' OR [TicketStatus]='Pending'))
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD CHECK  ((NOT ([TicketStatus]='Completed' OR [TicketStatus]='In Progress' OR [TicketStatus]='Assigned') OR [AssignedTechnicianID] IS NOT NULL AND [AssignedAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD CHECK  ((NOT ([TicketStatus]='Completed' OR [TicketStatus]='In Progress') OR [StartedAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[MaintenanceTickets]  WITH CHECK ADD CHECK  (([TicketStatus]<>'Completed' OR [CompletedAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([DemandType]='Additional Units' OR [DemandType]='New Equipment'))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([ProcurementStatus]='Cancelled' OR [ProcurementStatus]='Fulfilled' OR [ProcurementStatus]='Partially Fulfilled' OR [ProcurementStatus]='Rejected' OR [ProcurementStatus]='Approved' OR [ProcurementStatus]='Under Review' OR [ProcurementStatus]='Pending'))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([RequiredQuantity]>(0)))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([ApprovedQuantity]>=(0) AND [ApprovedQuantity]<=[RequiredQuantity]))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([FulfilledQuantity]>=(0) AND [FulfilledQuantity]<=[ApprovedQuantity]))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([DemandType]<>'Additional Units' OR [EquipmentID] IS NOT NULL))
GO
ALTER TABLE [dbo].[ProcurementDemands]  WITH CHECK ADD CHECK  (([ProcurementStatus]<>'Fulfilled' OR [ApprovedQuantity]>(0) AND [FulfilledQuantity]=[ApprovedQuantity] AND [FulfilledAt] IS NOT NULL))
GO
ALTER TABLE [dbo].[StaffRequests]  WITH CHECK ADD CHECK  (([RequestStatus]='Rejected' OR [RequestStatus]='Approved' OR [RequestStatus]='Pending'))
GO
ALTER TABLE [dbo].[StaffRequests]  WITH CHECK ADD CHECK  (([RoleID]=(4) OR [RoleID]=(2)))
GO
