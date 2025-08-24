-- SQL Server script to create PharmacyDB, tables, and stored procedures
CREATE DATABASE PharmacyDB;
GO
USE PharmacyDB;
GO
CREATE TABLE Medicines (
    MedicineID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100),
    Category VARCHAR(100),
    Price DECIMAL(10,2),
    Quantity INT
);
CREATE TABLE Sales (
    SaleID INT PRIMARY KEY IDENTITY(1,1),
    MedicineID INT FOREIGN KEY REFERENCES Medicines(MedicineID),
    QuantitySold INT,
    SaleDate DATETIME
);
GO
-- Stored Procedures
CREATE PROCEDURE AddMedicine
    @Name VARCHAR(100),
    @Category VARCHAR(100),
    @Price DECIMAL(10,2),
    @Quantity INT
AS
BEGIN
    INSERT INTO Medicines (Name, Category, Price, Quantity)
    VALUES (@Name, @Category, @Price, @Quantity)
END
GO
CREATE PROCEDURE SearchMedicine
    @SearchTerm VARCHAR(100)
AS
BEGIN
    SELECT * FROM Medicines
    WHERE Name LIKE '%' + @SearchTerm + '%' OR Category LIKE '%' + @SearchTerm + '%'
END
GO
CREATE PROCEDURE UpdateStock
    @MedicineID INT,
    @Quantity INT
AS
BEGIN
    UPDATE Medicines SET Quantity = @Quantity WHERE MedicineID = @MedicineID
END
GO
CREATE PROCEDURE RecordSale
    @MedicineID INT,
    @QuantitySold INT
AS
BEGIN
    INSERT INTO Sales (MedicineID, QuantitySold, SaleDate)
    VALUES (@MedicineID, @QuantitySold, GETDATE())
    UPDATE Medicines SET Quantity = Quantity - @QuantitySold WHERE MedicineID = @MedicineID
END
GO
CREATE PROCEDURE GetAllMedicines
AS
BEGIN
    SELECT * FROM Medicines
END
GO
