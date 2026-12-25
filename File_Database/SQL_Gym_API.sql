CREATE DATABASE GymManagement;
GO

USE GymManagement;
GO

CREATE TABLE Users
(
    UserID NVARCHAR(20) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleUser NVARCHAR(50) NOT NULL CHECK (RoleUser IN ('Admin', 'Member', 'Trainer'))
);

CREATE TABLE Members
(
    MemberID NVARCHAR(20) PRIMARY KEY,
    UserID NVARCHAR(20) UNIQUE,
    Name_M NVARCHAR(200) NOT NULL,
    Phone_M NVARCHAR(15),
    Email_M NVARCHAR(200) NOT NULL,
    Status_M NVARCHAR(20) DEFAULT 'Active', -- Active, Inactive
    CONSTRAINT FK_Members_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE MemberShipPlans
(
    PlanID NVARCHAR(20) PRIMARY KEY,
    PlanName NVARCHAR(100) UNIQUE NOT NULL,
    Duration INT NOT NULL,
    DurationType NVARCHAR(50) NOT NULL, -- Ngày, Tháng, Năm
    Plan_price DECIMAL(18,2) NOT NULL
);


CREATE TABLE MemberShips
(
    MemberShipID NVARCHAR(20) PRIMARY KEY,
    MemberID NVARCHAR(20) NOT NULL,
    PlanID NVARCHAR(20) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Status_MS NVARCHAR(20) DEFAULT 'Active', -- Active, Expired, Cancelled
    CONSTRAINT FK_MemberShips_Members FOREIGN KEY (MemberID) REFERENCES Members(MemberID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_MemberShips_Plans FOREIGN KEY (PlanID) REFERENCES MemberShipPlans(PlanID) ON DELETE NO ACTION ON UPDATE CASCADE
);


CREATE TABLE Trainers
(
    TrainerID NVARCHAR(20) PRIMARY KEY,
    UserID NVARCHAR(20) UNIQUE,
    Name_T NVARCHAR(200) NOT NULL,
    Gender_T NVARCHAR(20) NOT NULL,
    Phone_T NVARCHAR(15) NOT NULL,
    Email_T NVARCHAR(200) NOT NULL,
    Expertise NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Trainers_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE Facilities
(
    FacilityID NVARCHAR(20) PRIMARY KEY,
    Name_F NVARCHAR(100) NOT NULL,
    Address_F NVARCHAR(500)
);


CREATE TABLE Schedules
(
    ScheduleID NVARCHAR(20) PRIMARY KEY,
    MemberID NVARCHAR(20) NOT NULL,
    TrainerID NVARCHAR(20) NOT NULL,
    FacilityID NVARCHAR(20) NOT NULL,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    Status_SCH NVARCHAR(20) DEFAULT 'Scheduled', -- Scheduled, Completed, Cancelled
    CONSTRAINT FK_Schedules_Members FOREIGN KEY (MemberID) REFERENCES Members(MemberID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_Schedules_Trainers FOREIGN KEY (TrainerID) REFERENCES Trainers(TrainerID),
    CONSTRAINT FK_Schedules_Facilities FOREIGN KEY (FacilityID) REFERENCES Facilities(FacilityID)
);


CREATE TABLE Sessions_S
(
    SessionID NVARCHAR(20) PRIMARY KEY,
    ScheduleID NVARCHAR(20) NOT NULL,
    Notes_S NVARCHAR(MAX), -- PT ghi chú thông tin buổi tập
    CONSTRAINT FK_Sessions_Schedules FOREIGN KEY (ScheduleID) REFERENCES Schedules(ScheduleID) ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE Checkins
(
    CheckID NVARCHAR(20) PRIMARY KEY,
    MemberID NVARCHAR(20) NOT NULL,
    SessionID NVARCHAR(20) NOT NULL,
    CheckInTime DATETIME2 NOT NULL DEFAULT GETDATE(),
    CheckOutTime DATETIME2,
    CONSTRAINT FK_Checkins_Members FOREIGN KEY (MemberID) REFERENCES Members(MemberID),
    CONSTRAINT FK_Checkins_Sessions FOREIGN KEY (SessionID) REFERENCES Sessions_S(SessionID) ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE Invoices
(
    InvoiceID NVARCHAR(20) PRIMARY KEY,
    MemberID NVARCHAR(20) NOT NULL,
    MemberShipID NVARCHAR(20) NOT NULL,
    OriginalAmount DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status_INV NVARCHAR(20) DEFAULT 'Unpaid', -- Unpaid, Paid, Cancelled
    CreatedDate DATETIME2 DEFAULT GETDATE(),
    CONSTRAINT FK_Invoices_Members FOREIGN KEY (MemberID) REFERENCES Members(MemberID),
    CONSTRAINT FK_Invoices_MemberShips FOREIGN KEY (MemberShipID) REFERENCES MemberShips(MemberShipID) ON DELETE CASCADE ON UPDATE CASCADE
);


CREATE TABLE Payments
(
    PaymentID NVARCHAR(20) PRIMARY KEY,
    InvoiceID NVARCHAR(20) NOT NULL,
    Payment_Date DATETIME2 NOT NULL DEFAULT GETDATE(),
    Amount DECIMAL(18,2) NOT NULL,
    Payment_Methods NVARCHAR(100) NOT NULL, -- Cash, Transfer, CreditCard
    CONSTRAINT FK_Payments_Invoices FOREIGN KEY (InvoiceID) REFERENCES Invoices(InvoiceID)
);


CREATE TABLE Auditlogs
(
    AuditlogID NVARCHAR(20) PRIMARY KEY,
    UserID NVARCHAR(20) NOT NULL,
    MemberShipID NVARCHAR(20) NOT NULL,
    OldPlanID NVARCHAR(20) NOT NULL,
    NewPlanID NVARCHAR(20) NOT NULL,
    Action_AL NVARCHAR(100),
    ChangeAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Auditlogs_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Auditlogs_MemberShips FOREIGN KEY (MemberShipID) REFERENCES MemberShips(MemberShipID),
    CONSTRAINT FK_Auditlogs_OldPlan FOREIGN KEY (OldPlanID) REFERENCES MemberShipPlans(PlanID),
    CONSTRAINT FK_Auditlogs_NewPlan FOREIGN KEY (NewPlanID) REFERENCES MemberShipPlans(PlanID)
);


DROP DATABASE GymManagement

SELECT * FROM Users
SELECT * FROM Members
SELECT * FROM MemberShipPlans
SELECT * FROM MemberShips
SELECT * FROM Trainers
SELECT * FROM Facilities
SELECT * FROM Schedules
SELECT * FROM Sessions_S
SELECT * FROM Checkins
SELECT * FROM Invoices
SELECT * FROM Payments
SELECT * FROM Auditlogs

delete MemberShipPlans

INSERT INTO Users (UserID, Username, PasswordHash, RoleUser)
VALUES (
    'UADMIN01',
    'admin',
    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Admin@123'), 2),
    'Admin'
);