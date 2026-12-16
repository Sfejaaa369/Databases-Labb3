USE SveaSchoolDB

--change the grades from VG/G/IG to A-F format instead
UPDATE Grade
SET Grade = 'A'
WHERE GradeId = 1;
UPDATE Grade
SET Grade = 'B'
WHERE GradeId = 2;
UPDATE Grade
SET Grade = 'C'
WHERE GradeId = 3;

INSERT INTO Grade (Grade)
VALUES('D'),('E'),('F')

SELECT * FROM Grade

--add extra values into Staff table
INSERT INTO Staff(FirstName, LastName, RoleId)
VALUES 
('Ria', 'Wynen', 1),
('Linda', 'Boons', 3),
('Femke', 'Mermans', 4),
('Elin', 'Bolina', 4),
('Prislla', 'Pattuzo', 1),
('Mara', 'Giza', 2),
('Sara', 'Granestrand', 1)

--update some of the teachers responsible for the classes
UPDATE Class
SET StaffId = '6'
WHERE ClassId = 5;

UPDATE Class
SET StaffId = '10'
WHERE ClassId = 3;

UPDATE Class
SET StaffId = '12'
WHERE ClassId = 2;


--add extra values into Student table
INSERT INTO Student(FirstName, LastName, Email, PhoneNumber, PersonalNumber, ClassId)
VALUES
('Rasmus', 'Rololo', 'test0@gmail.com', '0728000050', '199402020009', 3),
('Hampus', 'Hililo', 'test7@gmail.com', '0727008000', '199902090001', 2),
('Johan', 'Jololo', 'testy@gmail.com', '0726000220', '197203250034', 1),
('Aldor', 'Aloo', 'testa@gmail.com', '0725003330', '198901200345', 5),
('Sven', 'Svensson', 'test99@gmail.com', '0724000890', '199909191204', 4),
('Rollo', 'Rollollo', 'rollo@gmail.com', '0728000050', '199402020009', 3),
('Coco', 'Corrorro', 'coco@gmail.com', '0728008050', '199011072239', 1),
('Jamie', 'Fraser', 'james@gmail.com', '0728550050', '199402020009', 1)


--add extra values into Course table
INSERT INTO Course(CourseName)
VALUES
('C++'), ('Java'), ('Svenska'), ('Engelska'), ('Franska')

--add extra values into GradeRecord table
INSERT INTO GradeRecord(Date, StaffId, CourseId, GradeId, StudentId)
VALUES
('2026-12-09', 6, 10, 3, 12),
('2026-12-03', 10, 9, 3, 12),
('2026-12-04', 10, 9, 2, 10),
('2026-12-09', 12, 8, 1, 10),
('2026-12-01', 12, 8, 2, 9),
('2026-11-28', 6, 10, 1, 8),
('2026-05-09', 6, 10, 2, 7)

--change some of the grades given to students from VG/G/IG to A-F format
UPDATE GradeRecord
SET GradeId = '4'
WHERE GradeRecordId = 3;

UPDATE GradeRecord
SET GradeId = '5'
WHERE GradeRecordId = 7;

UPDATE GradeRecord
SET GradeId = '6'
WHERE GradeRecordId = 11;

SELECT * FROM GradeRecord


--show all classes with the amount of students per class and the name of the class teacher
SELECT class.classId, class.ClassName, 
staff.FirstName + ' ' + staff.LastName AS ClassTeacher,
COUNT(student.studentId) AS AmountOfStudents

FROM Class

JOIN Staff
ON class.StaffId = staff.staffId

LEFT JOIN Student
ON class.classId = student.classId

GROUP BY
class.ClassId,
class.ClassName,
Staff.FirstName,
Staff.LastName


--list with all courses and their average, minimum and maximum scores
SELECT Course.CourseName,

    CAST(
        AVG(
            CASE Grade.Grade
                WHEN 'A' THEN 20
                WHEN 'B' THEN 17.5
                WHEN 'C' THEN 15
                WHEN 'D' THEN 12.5
                WHEN 'E' THEN 10
                WHEN 'F' THEN 0
            END
        )
        AS DECIMAL(4,2) --4 = total amount of numbers, 2 = amount of numbers after the comma
    ) AS AverageGrade,

    MAX(
        CASE Grade.Grade
            WHEN 'A' THEN 20
            WHEN 'B' THEN 17.5
            WHEN 'C' THEN 15
            WHEN 'D' THEN 12.5
            WHEN 'E' THEN 10
            WHEN 'F' THEN 0
        END
    ) AS HighestGrade,

    MIN(
        CASE Grade.Grade
            WHEN 'A' THEN 20
            WHEN 'B' THEN 17.5
            WHEN 'C' THEN 15
            WHEN 'D' THEN 12.5
            WHEN 'E' THEN 10
            WHEN 'F' THEN 0
        END
    ) AS LowestGrade

FROM Course
JOIN GradeRecord
    ON Course.CourseId = GradeRecord.CourseId
JOIN Grade
    ON GradeRecord.GradeId = Grade.GradeId

GROUP BY
    Course.CourseName;