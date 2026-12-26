# School Management API

ASP.NET Core Web API for running a school: classes, subjects, teachers, students, marks, attendance and report cards.

**Built with:** C#, ASP.NET Core 8 Web API, Entity Framework Core, SQL Server, JWT, Swagger

## What it does

- Two kinds of users: **Admin** manages everything, **Teacher** enters marks and takes attendance
- Classes with a capacity: a student can't join a full class
- Each class has its subjects, and every subject in a class has its teacher
- A teacher can enter marks only for his own subject in the classes he teaches
- Marks from 0 to 100 for term 1 and term 2, entering a mark again updates it
- Daily attendance for a whole class in one request (send only the absent students)
- Report card for each student: mark of every subject, passed or failed, average, final result and attendance rate
- Ranking of the students of a class by their average
- Data stays correct: unique emails and class names, a class with students can't be deleted,
  a teacher who still teaches classes can't be deleted, student age between 5 and 20

## How to run

1. Open `SchoolManagementApi.sln` in Visual Studio and run it
2. On the first run it creates the database `SchoolManagementDb` on `(localdb)\MSSQLLocalDB` with sample classes, subjects, teachers, students and marks
3. Swagger opens on `http://localhost:5110/swagger`

You can also make the tables yourself with `database/create.sql`.

## Test accounts

| Role | Email | Password |
|---|---|---|
| Admin | youssefelalfiy1@gmail.com | 123456 |
| Teacher (Mathematics) | teacher1@school.test | 123456 |
| Teacher (Science) | teacher2@school.test | 123456 |

Log in from `POST /api/auth/login`, copy the token, press **Authorize** in Swagger and paste it.

## Endpoints

| Method | Endpoint | Who |
|---|---|---|
| POST | /api/auth/login | Everyone |
| GET | /api/classrooms, /api/classrooms/{id} | Admin, Teacher |
| POST, PUT, DELETE | /api/classrooms | Admin |
| POST | /api/classrooms/{id}/subjects | Admin |
| GET | /api/subjects, /api/teachers | Admin, Teacher |
| POST, DELETE | /api/subjects, /api/teachers | Admin |
| GET | /api/students?classroomId=&name= , /api/students/{id} | Admin, Teacher |
| POST, PUT, DELETE | /api/students | Admin |
| GET | /api/students/{id}/report?term=1 | Admin, Teacher |
| POST | /api/marks | Admin, the subject's teacher |
| POST | /api/attendance | Admin, Teacher |
| GET | /api/reports/classrooms/{id}/ranking?term=1 | Admin, Teacher |

The scenario and the rules are in [CASE_STUDY.md](CASE_STUDY.md).
