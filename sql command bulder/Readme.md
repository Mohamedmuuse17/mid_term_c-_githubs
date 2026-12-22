SQL Command Builder – Student Management System
1. Project Description

This project is a simple Student Management System developed using C# Windows Forms and Microsoft SQL Server.

The application allows users to manage student records using SQL Command Builder and SqlDataAdapter.

2. Technologies Used
C#
Windows Forms (.NET)
Microsoft SQL Server
ADO.NET
SqlDataAdapter
SqlCommandBuilder
DataTable
DataRow
3. Database Information

Database Name: School

Table Name: Student

Student Table Structure
Column Name	Data Type
StudentId	INT (Primary Key)
StudentName	VARCHAR(50)
StudentAge	INT
StudentGender	VARCHAR(10)
SQL Database Creation
sql
CREATE DATABASE School;

USE School;

CREATE TABLE Student (
    StudentId INT PRIMARY KEY,
    StudentName VARCHAR(50),
    StudentAge INT,
    StudentGender VARCHAR(10)
);

4. Database Connection

The application connects to SQL Server using Windows Authentication.

csharp
SqlConnection con = new SqlConnection(
@"Data Source=DESKTOP-SGDV8TN\SQLEXPRESS;Initial Catalog=School;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");


Note: Change the server name if your SQL Server instance has a different name.

5. Application Features
READ
Retrieves all student records from the database.
Uses SqlDataAdapter to execute SELECT.
Displays student records in DataGridView.
ADD / INSERT
Creates a new DataRow.
Gets student information from TextBoxes.
Uses SqlCommandBuilder to generate the INSERT command.
Saves new student records into SQL Server.
UPDATE
Searches for a student using StudentId.
Updates student name, age and gender.
Uses SqlCommandBuilder to generate the UPDATE command.
Saves changes to the database.
DELETE
Searches for a student using StudentId.
Deletes the selected student record.
Uses SqlCommandBuilder to generate the DELETE command.
Updates the database.
6. Windows Form Design

The application contains:

Student ID TextBox
Student Name TextBox
Student Age TextBox
Student Gender TextBox
Read Button
Add Button
Insert Button
Delete Button
DataGridView
7. How to Run the Project
Open the project in Visual Studio.
Make sure SQL Server is running.
Create the School database.
Create the Student table.
Check the SQL Server connection string.
Run the Windows Forms application.
Use the buttons to manage student records.
8. Error Handling

The application uses try-catch blocks to handle errors and display error messages using MessageBox.

9. Conclusion

This project demonstrates how to connect a C# Windows Forms application to SQL Server using ADO.NET and SQL Command Builder.

It provides basic CRUD operations:

Create (Insert)
Read (Select)
Update
Delete

Project Name: SQL Command Builder

Project Type: Student Management System

Language: C#

Database: Microsoft SQL Server