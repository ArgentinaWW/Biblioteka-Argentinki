USE master;
GO

IF DB_ID('LibraryFinal') IS NOT NULL
BEGIN
    ALTER DATABASE LibraryFinal SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibraryFinal;
END
GO

CREATE DATABASE LibraryFinal;
GO

USE LibraryFinal;
GO

CREATE TABLE Publishers (
    Id_Publisher INT IDENTITY(1,1) PRIMARY KEY,
    PublisherName NVARCHAR(255) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    Country NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Genres (
    Id_Genre INT IDENTITY(1,1) PRIMARY KEY,
    GenreName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL
);
GO

CREATE TABLE Authors (
    Id_Author INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    BirthDate DATE NOT NULL,
    Country NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Readers (
    Id_Reader INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(255) NOT NULL,
    ContactInfo NVARCHAR(255) NOT NULL,
    RegistrationDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE)
);
GO

CREATE TABLE Books (
    Id_Book INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    YearPublished INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    Id_Publisher INT NOT NULL,
    Id_Genre INT NOT NULL,
    CONSTRAINT FK_Books_Publishers FOREIGN KEY (Id_Publisher) REFERENCES Publishers(Id_Publisher),
    CONSTRAINT FK_Books_Genres FOREIGN KEY (Id_Genre) REFERENCES Genres(Id_Genre)
);
GO

CREATE TABLE BookAuthors (
    Id_Book INT NOT NULL,
    Id_Author INT NOT NULL,
    CONSTRAINT PK_BookAuthors PRIMARY KEY (Id_Book, Id_Author),
    CONSTRAINT FK_BookAuthors_Books FOREIGN KEY (Id_Book) REFERENCES Books(Id_Book),
    CONSTRAINT FK_BookAuthors_Authors FOREIGN KEY (Id_Author) REFERENCES Authors(Id_Author)
);
GO

CREATE TABLE Issues (
    Id_Issue INT IDENTITY(1,1) PRIMARY KEY,
    Id_Book INT NOT NULL,
    Id_Reader INT NOT NULL,
    IssueDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    DueDate DATE NULL,
    CONSTRAINT FK_Issues_Books FOREIGN KEY (Id_Book) REFERENCES Books(Id_Book),
    CONSTRAINT FK_Issues_Readers FOREIGN KEY (Id_Reader) REFERENCES Readers(Id_Reader)
);
GO

CREATE TABLE Returns (
    Id_Return INT IDENTITY(1,1) PRIMARY KEY,
    Id_Issue INT NOT NULL UNIQUE,
    ReturnDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    CONSTRAINT FK_Returns_Issues FOREIGN KEY (Id_Issue) REFERENCES Issues(Id_Issue)
);
GO
