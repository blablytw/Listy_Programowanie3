IF DB_ID(N'Library') IS NULL CREATE DATABASE Library;
GO
USE Library;
GO
IF OBJECT_ID(N'dbo.Books') IS NOT NULL DROP TABLE dbo.Books;
IF OBJECT_ID(N'dbo.Categories') IS NOT NULL DROP TABLE dbo.Categories;
GO
CREATE TABLE dbo.Categories (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE dbo.Books (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200) NOT NULL,
    Author      NVARCHAR(150) NOT NULL,
    PublishYear INT NULL,
    CategoryId  INT NOT NULL CONSTRAINT FK_Books_Categories REFERENCES dbo.Categories(Id),
    IsRead      BIT NOT NULL DEFAULT 0
);
GO
SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (Id, Name) VALUES
(1, N'Fantasy'), (2, N'Science Fiction'), (3, N'Crime'), (4, N'Non-fiction');
SET IDENTITY_INSERT dbo.Categories OFF;

SET IDENTITY_INSERT dbo.Books ON;
INSERT INTO dbo.Books (Id, Title, Author, PublishYear, CategoryId, IsRead) VALUES
(1,  N'The Hobbit',                     N'J.R.R. Tolkien',     1937, 1, 1),
(2,  N'The Last Wish',                  N'Andrzej Sapkowski',  1993, 1, 0),
(3,  N'Forgotten Legends',              N'Anonymous',          NULL, 1, 0),
(4,  N'Dune',                           N'Frank Herbert',      1965, 2, 1),
(5,  N'Solaris',                        N'Stanisław Lem',      1961, 2, 0),
(6,  N'Lost Signal',                    N'Unknown Author',     NULL, 2, 0),
(7,  N'Murder on the Orient Express',   N'Agatha Christie',    1934, 3, 1),
(8,  N'The Girl with the Dragon Tattoo',N'Stieg Larsson',      2005, 3, 0),
(9,  N'Sapiens',                        N'Yuval Noah Harari',  2011, 4, 1),
(10, N'Family Cookbook',                N'Anonymous',          NULL, 4, 0);
SET IDENTITY_INSERT dbo.Books OFF;
GO
