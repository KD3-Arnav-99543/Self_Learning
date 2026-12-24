USE master;
GO

IF DB_ID('onlinefoodordering_db') IS NOT NULL
BEGIN
    ALTER DATABASE onlinefoodordering_db
    SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

    DROP DATABASE onlinefoodordering_db;
END
GO

CREATE DATABASE onlinefoodordering_db;
GO

USE onlinefoodordering_db;
GO

CREATE TABLE Users
(
    uid INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(20),
    email VARCHAR(50),
    password VARCHAR(100),
    mobile CHAR(10)
);

CREATE TABLE Food
(
    fid INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(20),
    price DECIMAL(7,2),
    description VARCHAR(300),
    image VARCHAR(100)
);

CREATE TABLE Orders
(
    oid INT IDENTITY(1,1) PRIMARY KEY,
    uid INT,
    odate DATETIME DEFAULT GETDATE(),
    deldate DATETIME NULL,
    total_amount DECIMAL(9,2),

    CONSTRAINT FK_Orders_Users
    FOREIGN KEY(uid)
    REFERENCES Users(uid)
    ON DELETE CASCADE
);

CREATE TABLE OrderDetails
(
    oid INT,
    fid INT,
    quantity INT,

    CONSTRAINT PK_OrderDetails
    PRIMARY KEY(oid, fid),

    CONSTRAINT FK_OrderDetails_Orders
    FOREIGN KEY(oid)
    REFERENCES Orders(oid)
    ON DELETE CASCADE,

    CONSTRAINT FK_OrderDetails_Food
    FOREIGN KEY(fid)
    REFERENCES Food(fid)
    ON DELETE CASCADE
);
USE onlinefoodordering_db;
GO

SELECT name
FROM sys.tables;
GO