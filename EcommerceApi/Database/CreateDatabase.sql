-- Create Database Script for EcommerceApi
-- Run this script to create the database and tables

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EcommerceDb')
BEGIN
    CREATE DATABASE EcommerceDb;
END
GO

USE EcommerceDb;
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        Id int IDENTITY(1,1) PRIMARY KEY,
        UserName nvarchar(50) NOT NULL UNIQUE,
        Password nvarchar(100) NOT NULL,
        Email nvarchar(100) NOT NULL UNIQUE,
        LastLoginTime datetime2 NULL,
        CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt datetime2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- Create Products table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
BEGIN
    CREATE TABLE Products (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Category nvarchar(100) NOT NULL,
        ProductCode nvarchar(20) NOT NULL UNIQUE,
        Name nvarchar(200) NOT NULL,
        ImagePath nvarchar(500) NULL,
        Price decimal(18,2) NOT NULL,
        MinimumQuantity int NOT NULL,
        DiscountRate decimal(5,2) NOT NULL DEFAULT 0,
        CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt datetime2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- Create RefreshTokens table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RefreshTokens' AND xtype='U')
BEGIN
    CREATE TABLE RefreshTokens (
        Id int IDENTITY(1,1) PRIMARY KEY,
        Token nvarchar(500) NOT NULL UNIQUE,
        UserId nvarchar(50) NOT NULL,
        ExpiresAt datetime2 NOT NULL,
        CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE(),
        IsRevoked bit NOT NULL DEFAULT 0
    );
END
GO

-- Create indexes for better performance
CREATE NONCLUSTERED INDEX IX_Users_UserName ON Users(UserName);
CREATE NONCLUSTERED INDEX IX_Users_Email ON Users(Email);
CREATE NONCLUSTERED INDEX IX_Products_ProductCode ON Products(ProductCode);
CREATE NONCLUSTERED INDEX IX_Products_Category ON Products(Category);
CREATE NONCLUSTERED INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
CREATE NONCLUSTERED INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
CREATE NONCLUSTERED INDEX IX_RefreshTokens_ExpiresAt ON RefreshTokens(ExpiresAt);
GO

-- Insert sample data
IF NOT EXISTS (SELECT * FROM Users WHERE UserName = 'admin')
BEGIN
    INSERT INTO Users (UserName, Password, Email) 
    VALUES ('admin', 'admin123', 'admin@example.com');
END
GO

IF NOT EXISTS (SELECT * FROM Products WHERE ProductCode = 'P01')
BEGIN
    INSERT INTO Products (Category, ProductCode, Name, Price, MinimumQuantity, DiscountRate)
    VALUES 
        ('Electronics', 'P01', 'Laptop Computer', 999.99, 1, 10.00),
        ('Electronics', 'P02', 'Smartphone', 699.99, 1, 5.00),
        ('Clothing', 'P03', 'T-Shirt', 29.99, 1, 0.00),
        ('Books', 'P04', 'Programming Book', 49.99, 1, 15.00),
        ('Home', 'P05', 'Coffee Maker', 89.99, 1, 0.00);
END
GO

PRINT 'Database setup completed successfully!';
