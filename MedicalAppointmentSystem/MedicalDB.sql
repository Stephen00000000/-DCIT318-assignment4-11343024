-- SQL Server script to create MedicalDB and tables
CREATE DATABASE MedicalDB;
GO
USE MedicalDB;
GO
CREATE TABLE Doctors (
    DoctorID INT PRIMARY KEY IDENTITY(1,1),
    FullName VARCHAR(100),
    Specialty VARCHAR(100),
    Availability BIT
);
CREATE TABLE Patients (
    PatientID INT PRIMARY KEY IDENTITY(1,1),
    FullName VARCHAR(100),
    Email VARCHAR(100)
);
CREATE TABLE Appointments (
    AppointmentID INT PRIMARY KEY IDENTITY(1,1),
    DoctorID INT FOREIGN KEY REFERENCES Doctors(DoctorID),
    PatientID INT FOREIGN KEY REFERENCES Patients(PatientID),
    AppointmentDate DATETIME,
    Notes VARCHAR(255)
);
-- Sample data
INSERT INTO Doctors (FullName, Specialty, Availability) VALUES
('Dr. John Smith', 'Cardiology', 1),
('Dr. Jane Doe', 'Dermatology', 1),
('Dr. Alice Brown', 'Pediatrics', 0);
INSERT INTO Patients (FullName, Email) VALUES
('Michael Johnson', 'michael.johnson@email.com'),
('Sarah Lee', 'sarah.lee@email.com');
