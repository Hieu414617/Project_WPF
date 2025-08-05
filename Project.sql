-- 1️⃣ Tạo Cơ Sở Dữ Liệu

USE EnglishQuizDB;
GO

 -- DROP TABLE IF EXISTS Questions;
  -- DROP TABLE IF EXISTS Answers;
   -- DROP TABLE IF EXISTS Tests;
   -- DROP TABLE IF EXISTS TestDetails;
	-- DROP TABLE IF EXISTS TestQuestions;
	 -- DROP TABLE IF EXISTS TestResults;
	 -- DROP TABLE IF EXISTS Users;

-- 2️⃣ Tạo Bảng
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role INT NOT NULL,
    Gender BIT NOT NULL DEFAULT 1,
    Address NVARCHAR(255) NULL
);

CREATE TABLE Questions (
    QuestionId INT PRIMARY KEY IDENTITY(1,1),
    Content NVARCHAR(MAX) NOT NULL,
    CreatedBy INT FOREIGN KEY REFERENCES Users(UserId)
);

CREATE TABLE Answers (
    AnswerId INT PRIMARY KEY IDENTITY(1,1),
    QuestionId INT FOREIGN KEY REFERENCES Questions(QuestionId),
    AnswerText NVARCHAR(500) NOT NULL,
    IsCorrect BIT NOT NULL DEFAULT 0
);

CREATE TABLE Tests (
    TestId INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(255) NOT NULL,
    CreatedBy INT FOREIGN KEY REFERENCES Users(UserId)
);

CREATE TABLE TestQuestions (
    TestId INT FOREIGN KEY REFERENCES Tests(TestId),
    QuestionId INT FOREIGN KEY REFERENCES Questions(QuestionId),
    PRIMARY KEY (TestId, QuestionId)
);

CREATE TABLE TestResults (
    ResultId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    TestId INT FOREIGN KEY REFERENCES Tests(TestId),
    Score INT NOT NULL,
    TestDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE TestDetails (
    DetailId INT PRIMARY KEY IDENTITY(1,1),
    ResultId INT FOREIGN KEY REFERENCES TestResults(ResultId),
    QuestionId INT FOREIGN KEY REFERENCES Questions(QuestionId),
    UserAnswer NVARCHAR(500) NOT NULL,
    IsCorrect BIT NOT NULL
);

CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

ALTER TABLE Tests
ADD CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId);

-- Insert Categories
INSERT INTO Categories (CategoryName) VALUES 
('School A'), 
('School B');

-- Insert Users (Admin and User)
INSERT INTO Users (Username, Password, FullName, Role, Gender, Address) VALUES 
('admin1', 'Admin@123', 'Admin User', 1, 1, '123 Admin Street'),
('user1', 'User@123', 'John Doe', 2, 1, '456 User Avenue');

-- Insert Tests (Basic and Advanced for each category)
INSERT INTO Tests (Title, CreatedBy, CategoryId) VALUES 
('Basic English - School A', 1, 1),
('Advanced English - School A', 1, 1),
('Basic English - School B', 1, 2),
('Advanced English - School B', 1, 2);

-- Insert Questions for the Basic Test of School A (15 questions)
INSERT INTO Questions (Content, CreatedBy) VALUES
('What is the synonym of "happy"?', 1),
('Which of the following is a verb?', 1),
('Choose the correct spelling:', 1),
('What is the past tense of "run"?', 1),
('Which sentence is grammatically correct?', 1),
('What is the antonym of "cold"?', 1),
('Which word is an adjective?', 1),
('How many vowels are in the English alphabet?', 1),
('Which sentence uses the correct article?', 1),
('What is the plural form of "child"?', 1),
('Which of the following is a noun?', 1),
('What is the opposite of "dark"?', 1),
('Identify the correct sentence:', 1),
('What is the superlative form of "good"?', 1),
('Which word is an adverb?', 1);

-- Link Questions to the Basic English Test of School A
INSERT INTO TestQuestions (TestId, QuestionId) 
SELECT 1, QuestionId FROM Questions WHERE CreatedBy = 1 ORDER BY QuestionId OFFSET 0 ROWS FETCH NEXT 15 ROWS ONLY;

-- Insert Answers for each question
INSERT INTO Answers (QuestionId, AnswerText, IsCorrect) VALUES 
-- Question 1
(1, 'Sad', 0),
(1, 'Joyful', 1),
(1, 'Angry', 0),
-- Question 2
(2, 'Jump', 1),
(2, 'Blue', 0),
(2, 'Quickly', 0),
-- Question 3
(3, 'Receive', 1),
(3, 'Recieve', 0),
(3, 'Receeve', 0),
-- Question 4
(4, 'Ran', 1),
(4, 'Runned', 0),
(4, 'Runed', 0),
-- Question 5
(5, 'She don’t like apples.', 0),
(5, 'She doesn’t like apples.', 1),
(5, 'She not like apples.', 0),
-- Question 6
(6, 'Warm', 1),
(6, 'Freeze', 0),
(6, 'Cool', 0),
-- Question 7
(7, 'Beautiful', 1),
(7, 'Happily', 0),
(7, 'Swim', 0),
-- Question 8
(8, '5', 0),
(8, '6', 0),
(8, '5', 0),
(8, '6', 1),
-- Question 9
(9, 'An elephant is big.', 1),
(9, 'A elephant is big.', 0),
(9, 'The elephant is a big.', 0),
-- Question 10
(10, 'Children', 1),
(10, 'Childs', 0),
(10, 'Childes', 0),
-- Question 11
(11, 'Table', 1),
(11, 'Quickly', 0),
(11, 'Red', 0),
-- Question 12
(12, 'Bright', 1),
(12, 'Darkest', 0),
(12, 'Darker', 0),
-- Question 13
(13, 'He go to school.', 0),
(13, 'He goes to school.', 1),
(13, 'He going to school.', 0),
-- Question 14
(14, 'Best', 1),
(14, 'Better', 0),
(14, 'Goodest', 0),
-- Question 15
(15, 'Quickly', 1),
(15, 'Quick', 0),
(15, 'Quicker', 0);

-- Insert a test result for the user
INSERT INTO TestResults (UserId, TestId, Score) VALUES 
(2, 1, 12); -- User scored 12 out of 15

-- Insert details for test results
INSERT INTO TestDetails (ResultId, QuestionId, UserAnswer, IsCorrect) VALUES 
(1, 1, 'Joyful', 1),
(1, 2, 'Jump', 1),
(1, 3, 'Receive', 1),
(1, 4, 'Ran', 1),
(1, 5, 'She doesn’t like apples.', 1),
(1, 6, 'Warm', 1),
(1, 7, 'Beautiful', 1),
(1, 8, '6', 1),
(1, 9, 'A elephant is big.', 0),  -- Incorrect
(1, 10, 'Children', 1),
(1, 11, 'Table', 1),
(1, 12, 'Bright', 1),
(1, 13, 'He go to school.', 0),  -- Incorrect
(1, 14, 'Best', 1),
(1, 15, 'Quickly', 1);


ALTER TABLE Tests ADD Time INT NULL;

UPDATE Tests SET Time = 15;

ALTER TABLE Tests ALTER COLUMN Time INT NOT NULL;

ALTER TABLE Users ALTER COLUMN Role NVARCHAR(50) NOT NULL;

SELECT * FROM Tests WHERE CategoryId =1

SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'QuestionTest'

ALTER TABLE TestQuestions ADD OrderIndex INT NOT NULL DEFAULT 1;

CREATE TRIGGER trg_AutoIncrementOrderIndex
ON TestQuestions
INSTEAD OF INSERT
AS
BEGIN
    INSERT INTO TestQuestions (TestId, QuestionId, OrderIndex)
    SELECT 
        i.TestId, 
        i.QuestionId, 
        COALESCE((SELECT MAX(OrderIndex) + 1 FROM TestQuestions WHERE TestId = i.TestId), 1)
    FROM inserted i;
END;


ALTER TABLE TestResults
ALTER COLUMN Score DECIMAL(5,2) NOT NULL;

ALTER TABLE Users ADD Email nvarchar(256) NULL;

UPDATE Users
SET Email = 'hieupthe173089@fpt.edu.vn'
WHERE Role = 'Admin';


INSERT INTO Tests (Title, CreatedBy, CategoryId, Time) VALUES 
('Basic English - School C', 1, 1, 10);