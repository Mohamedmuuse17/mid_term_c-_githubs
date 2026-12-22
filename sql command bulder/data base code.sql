
CREATE DATABASE School;

USE School;

CREATE TABLE Student (
    ID INT,
    Name VARCHAR(50),
    Age INT,
    Gender VARCHAR(10)
);

INSERT INTO Student VALUES
(1, 'Ahmed', 20, 'Male'),
(2, 'Amina', 19, 'Female'),
(3, 'Ali', 22, 'Male');

SELECT * FROM Student;
