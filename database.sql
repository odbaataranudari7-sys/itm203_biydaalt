-- SQL Server Management Studio дээр нээгээд F5 дарна (нэг л удаа)
CREATE DATABASE BujinEnglish;
GO
USE BujinEnglish;
GO
CREATE TABLE Words (
    Id INT IDENTITY PRIMARY KEY,
    English NVARCHAR(30) NOT NULL UNIQUE,
    Mongolian NVARCHAR(30) NOT NULL
);
CREATE TABLE Player (
    Id INT PRIMARY KEY,
    Carrots INT NOT NULL,
    Friends INT NOT NULL
);
INSERT INTO Player VALUES (1, 0, 0);
INSERT INTO Words (English, Mongolian) VALUES
(N'cat', N'муур'),
(N'dog', N'нохой'),
(N'fish', N'загас'),
(N'bird', N'шувуу'),
(N'cow', N'үнээ'),
(N'apple', N'алим'),
(N'banana', N'гадил'),
(N'milk', N'сүү'),
(N'bread', N'талх'),
(N'egg', N'өндөг'),
(N'sun', N'нар'),
(N'moon', N'сар'),
(N'star', N'од'),
(N'tree', N'мод'),
(N'flower', N'цэцэг'),
(N'book', N'ном'),
(N'ball', N'бөмбөг'),
(N'car', N'машин'),
(N'house', N'байшин'),
(N'hat', N'малгай');
