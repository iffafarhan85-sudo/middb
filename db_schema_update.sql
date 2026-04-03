-- ============================================================
-- Database Schema Update for Evaluation Management System
-- Run this script on your MySQL database: middb26_2025ga32
-- ============================================================

USE middb26_2025ga32;

-- Rubric table (linked to CLO)
CREATE TABLE IF NOT EXISTS Rubric (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(200) NOT NULL,
    Description TEXT,
    MaxLevel    INT NOT NULL DEFAULT 4,
    CloId       INT,
    FOREIGN KEY (CloId) REFERENCES Clo(Id) ON DELETE SET NULL
);

-- Rubric Level table (defines each level of a rubric)
CREATE TABLE IF NOT EXISTS RubricLevel (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    RubricId    INT NOT NULL,
    Level       INT NOT NULL,
    Description TEXT,
    FOREIGN KEY (RubricId) REFERENCES Rubric(Id) ON DELETE CASCADE,
    UNIQUE KEY uq_rubric_level (RubricId, Level)
);

-- Assessment table
CREATE TABLE IF NOT EXISTS Assessment (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Name        VARCHAR(200) NOT NULL,
    Type        VARCHAR(100),
    DateCreated DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Assessment Component table (questions/components mapped to rubrics)
CREATE TABLE IF NOT EXISTS AssessmentComponent (
    Id           INT AUTO_INCREMENT PRIMARY KEY,
    AssessmentId INT NOT NULL,
    Name         VARCHAR(200) NOT NULL,
    RubricId     INT,
    Marks        DECIMAL(8,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (AssessmentId) REFERENCES Assessment(Id) ON DELETE CASCADE,
    FOREIGN KEY (RubricId) REFERENCES Rubric(Id) ON DELETE SET NULL
);

-- Student Evaluation table (stores obtained rubric level per student per component)
CREATE TABLE IF NOT EXISTS StudentEvaluation (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    StudentId   INT NOT NULL,
    ComponentId INT NOT NULL,
    ObtainedLevel INT NOT NULL DEFAULT 0,
    FOREIGN KEY (StudentId) REFERENCES Student(Id) ON DELETE CASCADE,
    FOREIGN KEY (ComponentId) REFERENCES AssessmentComponent(Id) ON DELETE CASCADE,
    UNIQUE KEY uq_student_component (StudentId, ComponentId)
);
