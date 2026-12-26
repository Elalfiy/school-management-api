CREATE TABLE [Subjects] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [Code] nvarchar(10) NOT NULL,
    [Description] nvarchar(300) NOT NULL,
    [PassMark] int NOT NULL,
    CONSTRAINT [PK_Subjects] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Classrooms] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(20) NOT NULL,
    [Grade] int NOT NULL,
    [Capacity] int NOT NULL,
    CONSTRAINT [PK_Classrooms] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Teachers] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [Phone] nvarchar(15) NOT NULL,
    [SubjectId] int NOT NULL,
    CONSTRAINT [PK_Teachers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Teachers_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(20) NOT NULL,
    [TeacherId] int NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Users_Teachers_TeacherId] FOREIGN KEY ([TeacherId]) REFERENCES [Teachers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Students] (
    [Id] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NOT NULL,
    [Phone] nvarchar(15) NOT NULL,
    [DateOfBirth] datetime2 NOT NULL,
    [Address] nvarchar(200) NOT NULL,
    [ClassroomId] int NOT NULL,
    CONSTRAINT [PK_Students] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Students_Classrooms_ClassroomId] FOREIGN KEY ([ClassroomId]) REFERENCES [Classrooms] ([Id])
);
GO

CREATE TABLE [ClassSubjects] (
    [Id] int NOT NULL IDENTITY,
    [ClassroomId] int NOT NULL,
    [SubjectId] int NOT NULL,
    [TeacherId] int NOT NULL,
    CONSTRAINT [PK_ClassSubjects] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ClassSubjects_Classrooms_ClassroomId] FOREIGN KEY ([ClassroomId]) REFERENCES [Classrooms] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ClassSubjects_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]),
    CONSTRAINT [FK_ClassSubjects_Teachers_TeacherId] FOREIGN KEY ([TeacherId]) REFERENCES [Teachers] ([Id])
);
GO

CREATE TABLE [Marks] (
    [Id] int NOT NULL IDENTITY,
    [StudentId] int NOT NULL,
    [SubjectId] int NOT NULL,
    [Term] int NOT NULL,
    [Score] decimal(5,2) NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Marks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Marks_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Marks_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id])
);
GO

CREATE TABLE [Attendance] (
    [Id] int NOT NULL IDENTITY,
    [StudentId] int NOT NULL,
    [Date] datetime2 NOT NULL,
    [IsPresent] bit NOT NULL,
    CONSTRAINT [PK_Attendance] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Attendance_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [Students] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Subjects_Code] ON [Subjects] ([Code]);
CREATE UNIQUE INDEX [IX_Classrooms_Name] ON [Classrooms] ([Name]);
CREATE UNIQUE INDEX [IX_Teachers_Email] ON [Teachers] ([Email]);
CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
CREATE UNIQUE INDEX [IX_Students_Email] ON [Students] ([Email]);
CREATE UNIQUE INDEX [IX_ClassSubjects_ClassroomId_SubjectId] ON [ClassSubjects] ([ClassroomId], [SubjectId]);
CREATE UNIQUE INDEX [IX_Marks_StudentId_SubjectId_Term] ON [Marks] ([StudentId], [SubjectId], [Term]);
CREATE UNIQUE INDEX [IX_Attendance_StudentId_Date] ON [Attendance] ([StudentId], [Date]);
GO
