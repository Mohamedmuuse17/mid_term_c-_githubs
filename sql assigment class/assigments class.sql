CREATE DATABASE University;


USE University;


CREATE TABLE Student (
    st_id      INT          PRIMARY KEY,
    full_name  VARCHAR(10),
    age        INT,
    mobile     VARCHAR(20)  UNIQUE
);

INSERT INTO Student (st_id, full_name, age, mobile)
VALUES
    (1, 'Axmed Ali', 20, '+252611111111'),
    (2, 'Faadumo',   21, '+252612222222'),
    (3, 'Xasan Nur', 22, '+252613333333');

SELECT * FROM Student;

select @@Servername