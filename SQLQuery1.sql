GO

CREATE TABLE Department
(
    ID INT PRIMARY KEY IDENTITY(1,1),
    NAME NVARCHAR(50)
);

CREATE TABLE EMPLOYEE
(
    ID INT PRIMARY KEY IDENTITY(1,1),
    NAME NVARCHAR(50) NOT NULL,
    HIREDATE DATETIME NOT NULL,
    EMAIL NVARCHAR(50) NOT NULL,
    DEPARTMENT_ID INT NOT NULL,

    CONSTRAINT FK_Departments_Employee FOREIGN KEY (DEPARTMENT_ID)
        REFERENCES dbo.Department(ID)
);

INSERT INTO Department (NAME)
VALUES 
    ('IT'),
    ('HR');


    INSERT INTO Employee (NAME, HIREDATE, EMAIL, DEPARTMENT_ID)
VALUES
    ('Ahmed Mohamed', '2022-01-15', 'ahmed@example.com', 1),
    ('Mahmoud Ali', '2023-03-10', 'mahmoud@example.com', 1),
    ('Mohamed Hassan', '2021-06-20', 'mohamed@example.com', 1),
    ('Omar Khaled', '2024-02-12', 'omar@example.com', 2),
    ('Sara Ahmed', '2023-07-15', 'sara@example.com', 2),
    ('Mona Ibrahim', '2022-09-01', 'mona@example.com', 3),
    ('Ali Mostafa', '2024-05-18', 'ali@example.com', 3);