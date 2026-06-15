-- Database setup script for Rental Management System
-- Run this in SQL Server (e.g. LocalDB or standard instance)

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'RentalManagementDB')
BEGIN
    CREATE DATABASE RentalManagementDB;
END
GO

USE RentalManagementDB;
GO

-- Drop tables if they exist to start fresh
IF OBJECT_ID('dbo.RentalAgreements', 'U') IS NOT NULL DROP TABLE dbo.RentalAgreements;
IF OBJECT_ID('dbo.Tenants', 'U') IS NOT NULL DROP TABLE dbo.Tenants;
IF OBJECT_ID('dbo.Properties', 'U') IS NOT NULL DROP TABLE dbo.Properties;

-- 1. Properties Table
CREATE TABLE Properties (
    PropertyId NVARCHAR(50) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    Type NVARCHAR(50) NOT NULL,        -- 'Apartment', 'House', 'Shop'
    RentAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL,      -- 'Available', 'Rented', 'Maintenance'
    Description NVARCHAR(500)
);

-- 2. Tenants Table
CREATE TABLE Tenants (
    TenantId NVARCHAR(50) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    CNIC NVARCHAR(20) NOT NULL,
    Address NVARCHAR(200),
    EmergencyContact NVARCHAR(100)
);

-- 3. RentalAgreements Table
CREATE TABLE RentalAgreements (
    AgreementId NVARCHAR(50) PRIMARY KEY,
    PropertyId NVARCHAR(50) NOT NULL,
    TenantId NVARCHAR(50) NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    MonthlyRent DECIMAL(10,2) NOT NULL,
    SecurityDeposit DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL,      -- 'Active', 'Expired', 'Terminated'
    Notes NVARCHAR(500)
);

-- Insert Sample Properties
INSERT INTO Properties (PropertyId, Title, Address, Type, RentAmount, Status, Description) VALUES
('prop-1', 'Ocean View Apartment 4A', '102 Beachside Ave, Miami', 'Apartment', 1500.00, 'Rented', 'Stunning 2-bedroom oceanfront view.'),
('prop-2', 'Suburban Family House', '405 Maple St, Springfield', 'House', 2200.00, 'Available', 'Spacious 4-bedroom house with a backyard.'),
('prop-3', 'Downtown Retail Shop', '78 Broadway, New York', 'Shop', 3500.00, 'Available', 'High foot-traffic commercial retail space.'),
('prop-4', 'Cozy Studio Suite', '12 Pine Lane, Seattle', 'Apartment', 950.00, 'Maintenance', 'Renovating the bathroom and kitchen layout.'),
('prop-5', 'Modern Shop Unit B', '109 Commercial Road, Boston', 'Shop', 2800.00, 'Rented', 'Ground floor retail unit with glass facade.');

-- Insert Sample Tenants
INSERT INTO Tenants (TenantId, FullName, Email, Phone, CNIC, Address, EmergencyContact) VALUES
('tenant-1', 'John Doe', 'john.doe@email.com', '555-0199', '42101-1234567-1', '102 Beachside Ave, Miami', 'Jane Doe (555-0188)'),
('tenant-2', 'Alice Smith', 'alice.smith@email.com', '555-0144', '35202-7654321-2', '78 Broadway, New York', 'Bob Smith (555-0145)'),
('tenant-3', 'David Miller', 'david.miller@email.com', '555-0122', '33103-9876543-1', '90 Oak Rd, Springfield', 'Sarah Miller (555-0123)');

-- Insert Sample Rental Agreements
-- Note: prop-1 and prop-5 are marked 'Rented', matching active agreement states
INSERT INTO RentalAgreements (AgreementId, PropertyId, TenantId, StartDate, EndDate, MonthlyRent, SecurityDeposit, Status, Notes) VALUES
('agree-1', 'prop-1', 'tenant-1', '2025-01-01 00:00:00', '2026-01-01 00:00:00', 1500.00, 3000.00, 'Active', 'Standard 1-year residential lease. Security deposit paid in full.'),
('agree-2', 'prop-5', 'tenant-2', '2024-06-01 00:00:00', '2025-06-01 00:00:00', 2800.00, 5600.00, 'Active', 'Commercial lease for retail store. Requires quarterly maintenance reviews.'),
('agree-3', 'prop-3', 'tenant-3', '2023-01-01 00:00:00', '2024-01-01 00:00:00', 3500.00, 7000.00, 'Expired', 'Agreement expired, tenant moved out in good standing.');
GO
