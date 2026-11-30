CREATE DATABASE InventoryDB;
GO
USE InventoryDB;
GO
CREATE TABLE Products (
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(50),
    Quantity    INT NOT NULL,
    Price       DECIMAL(10,2) NOT NULL
);
GO
INSERT INTO Products (ProductName, Category, Quantity, Price) VALUES
('Keyboard', 'Electronics', 25, 450.00),
('Notebook', 'Stationery', 100, 40.00);
GO