CREATE DATABASE ZelisTrainingDB;


USE ZelisTrainingDB;


CREATE TABLE Employee (
    EmpId INT PRIMARY KEY ,
    EmpName VARCHAR(100) NOT NULL,
    EmpDesignation VARCHAR(50),
    EmpEmail VARCHAR(100),
    EmpPhone VARCHAR(20)
);

CREATE TABLE Technology (
    TechnologyId INT PRIMARY KEY ,
    Name VARCHAR(100),
    Level CHAR CHECK (Level IN ('B', 'I', 'A')),
    Duration INT
);

CREATE TABLE Trainer (
    TrainerId INT PRIMARY KEY ,
    Name VARCHAR(100),
    Type CHAR CHECK (Type IN ('I', 'E')),
    Email VARCHAR(100),
    Phone VARCHAR(20)
);

CREATE TABLE Training (
    TrainingId INT PRIMARY KEY ,
    TrainerId INT FOREIGN KEY REFERENCES Trainer(TrainerId),
    TechnologyId INT FOREIGN KEY REFERENCES Technology(TechnologyId),
    StartDate DATE,
    EndDate DATE
);

CREATE TABLE Trainee (
    TrainingId INT,
    EmpId INT,
    Status CHAR CHECK (Status IN ('C', 'N')),
    PRIMARY KEY (TrainingId, EmpId),
    FOREIGN KEY (TrainingId) REFERENCES Training(TrainingId),
    FOREIGN KEY (EmpId) REFERENCES Employee(EmpId)
);
