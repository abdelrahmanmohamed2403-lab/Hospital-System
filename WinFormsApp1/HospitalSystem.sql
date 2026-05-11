CREATE DATABASE HospitalSystem;

USE HospitalSystem;

CREATE TABLE Doctors (
    DoctorID        INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL,
    Specialization  NVARCHAR(100) NOT NULL,
    WorkTime        NVARCHAR(50)  NOT NULL,
    Phone           NCHAR(11)     NOT NULL,
    Price           INT           NOT NULL,
    Username        NVARCHAR(50)  NOT NULL UNIQUE,
    Password        NVARCHAR(100) NOT NULL
);

CREATE TABLE Patients (
    PatientID   INT IDENTITY(1,1) PRIMARY KEY,
    NationalID  NCHAR(14)      NOT NULL UNIQUE,
    Name        NVARCHAR(100)  NOT NULL,
    Age         INT            NOT NULL,
    Phone       NCHAR(11)      NOT NULL,
    Email       NVARCHAR(100)  NOT NULL UNIQUE,
    Password    NVARCHAR(100)  NOT NULL,
    History     NVARCHAR(500)  NULL
);

CREATE TABLE Reservations (
    ReservationID   INT IDENTITY(1,1) PRIMARY KEY,
    PatientID       INT NOT NULL,
    DoctorID        INT NOT NULL,
    PaymentMethod   NVARCHAR(20) NOT NULL 
        CHECK (PaymentMethod IN ('Cash', 'Instapay')),
    PaymentStatus   NVARCHAR(20) NOT NULL 
        CHECK (PaymentStatus IN ('Pending', 'Paid')),
    ReservationDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Reservations_Patients
        FOREIGN KEY (PatientID)
        REFERENCES Patients(PatientID)
        ON DELETE CASCADE,

    CONSTRAINT FK_Reservations_Doctors
        FOREIGN KEY (DoctorID)
        REFERENCES Doctors(DoctorID)
        ON DELETE CASCADE
);