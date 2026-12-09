CREATE DATABASE Week4_StudentDB;
GO

USE Week4_StudentDB;
GO

CREATE TABLE Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,

    FullName NVARCHAR(100) NOT NULL,

    Course NVARCHAR(20) NOT NULL,

    YearLevel INT NOT NULL,

    CONSTRAINT CK_Students_YearLevel
        CHECK (YearLevel BETWEEN 1 AND 4)
);
GO