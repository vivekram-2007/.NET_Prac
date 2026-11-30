-- Run on (localdb)\MSSQLLocalDB
CREATE DATABASE PlacementDB;
GO

USE PlacementDB;
GO

CREATE TABLE Placements (
    PlacementId INT IDENTITY(1,1) PRIMARY KEY,
    StudentName NVARCHAR(100) NOT NULL,
    Branch      NVARCHAR(20)  NOT NULL,
    Company     NVARCHAR(100) NULL,
    Package     DECIMAL(5,2)  NULL,   -- in LPA
    Status      NVARCHAR(20)  NOT NULL  -- Placed / Not Placed
);
GO

INSERT INTO Placements (StudentName, Branch, Company, Package, Status) VALUES
('Amit Sharma',  'CSE',  'TCS',       7.00,  'Placed'),
('Priya Reddy',  'CSE',  'Infosys',   6.50,  'Placed'),
('Rahul Verma',  'IT',   'Wipro',     4.50,  'Placed'),
('Sneha Patel',  'IT',   'Accenture', 8.00,  'Placed'),
('Kiran Kumar',  'ECE',  'Capgemini', 5.00,  'Placed'),
('Neha Singh',   'ECE',  NULL,        NULL,  'Not Placed'),
('Vikram Rao',   'MECH', 'L&T',       5.50,  'Placed'),
('Anjali Das',   'MECH', NULL,        NULL,  'Not Placed'),
('Rohan Mehta',  'CSE',  'Google',    24.00, 'Placed'),
('Divya Nair',   'IT',   NULL,        NULL,  'Not Placed');
GO