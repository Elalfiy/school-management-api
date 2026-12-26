# Case Study: School Management

## The problem

A private school keeps students, marks and attendance in Excel sheets. Every teacher has his own sheet,
classes get more students than the room holds, and making the report cards at the end of the term takes days.

## The solution

One API that the school website or a mobile app can use. The admin manages the school data,
teachers enter marks and attendance, and report cards are calculated at any time.

## Main entities

- **Classroom**: name (1-A), grade, capacity
- **Subject**: name, code, pass mark
- **Teacher**: name, email, phone and the subject he teaches. Every teacher gets a login account
- **ClassSubject**: a subject taught in a class and the teacher who teaches it
- **Student**: name, email, phone, date of birth, address and class
- **Mark**: a student's score in a subject for term 1 or 2
- **Attendance**: present or absent for a student on a day

## Rules

1. Only the admin adds classes, subjects, teachers and students.
2. A class can't take more students than its capacity, and its capacity can't go under the number of students in it.
3. Class names, subject codes and emails are unique.
4. A subject is given to a class with a teacher of the same subject only.
5. A teacher enters marks for his subject in his classes only. The admin can enter any mark.
6. A mark is between 0 and 100. Entering it again replaces the old one.
7. A mark can't be entered for a subject that is not taught in the student's class.
8. Attendance is taken once a day per class, not for a future day and not on Friday.
9. A student passes a subject when his score reaches the subject's pass mark.
   The final result is Passed only when he passes all subjects, and Incomplete while a mark is missing.
10. When a student moves to another class, his marks of the old class are removed.
11. A class with students, a subject with teachers or classes, and a teacher with classes can't be deleted.

## Tested

All the rules above are covered by API tests: logins, permissions, capacity, duplicates, marks,
teacher limits, report cards, attendance and ranking (65 checks).
