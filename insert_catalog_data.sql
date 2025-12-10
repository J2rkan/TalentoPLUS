-- SQL Script to verify and insert catalog data if missing
-- This ensures the Departments, JobTitles, and EducationLevels tables have the required seed data

-- Check current data
SELECT 'Departments' as TableName, COUNT(*) as RowCount FROM "Deparments"
UNION ALL
SELECT 'JobTitles', COUNT(*) FROM "JobTitles"
UNION ALL  
SELECT 'EducationLevels', COUNT(*) FROM "EducationLevels";

-- Insert Departments if they don't exist
INSERT INTO "Deparments" ("Id", "Name")
SELECT 1, 'Tecnología'
WHERE NOT EXISTS (SELECT 1 FROM "Deparments" WHERE "Id" = 1);

INSERT INTO "Deparments" ("Id", "Name")
SELECT 2, 'Recursos Humanos'
WHERE NOT EXISTS (SELECT 1 FROM "Deparments" WHERE "Id" = 2);

INSERT INTO "Deparments" ("Id", "Name")
SELECT 3, 'Ventas'
WHERE NOT EXISTS (SELECT 1 FROM "Deparments" WHERE "Id" = 3);

-- Insert JobTitles if they don't exist
INSERT INTO "JobTitles" ("Id", "Name")
SELECT 1, 'Auxiliar'
WHERE NOT EXISTS (SELECT 1 FROM "JobTitles" WHERE "Id" = 1);

INSERT INTO "JobTitles" ("Id", "Name")
SELECT 2, 'Analista Senior'
WHERE NOT EXISTS (SELECT 1 FROM "JobTitles" WHERE "Id" = 2);

INSERT INTO "JobTitles" ("Id", "Name")
SELECT 3, 'Gerente'
WHERE NOT EXISTS (SELECT 1 FROM "JobTitles" WHERE "Id" = 3);

-- Insert EducationLevels if they don't exist
INSERT INTO "EducationLevels" ("Id", "Name")
SELECT 1, 'Bachiller'
WHERE NOT EXISTS (SELECT 1 FROM "EducationLevels" WHERE "Id" = 1);

INSERT INTO "EducationLevels" ("Id", "Name")
SELECT 2, 'Profesional'
WHERE NOT EXISTS (SELECT 1 FROM "EducationLevels" WHERE "Id" = 2);

INSERT INTO "EducationLevels" ("Id", "Name")
SELECT 3, 'Maestría'
WHERE NOT EXISTS (SELECT 1 FROM "EducationLevels" WHERE "Id" = 3);

-- Verify the inserts
SELECT 'Departments' as TableName, COUNT(*) as RowCount FROM "Deparments"
UNION ALL
SELECT 'JobTitles', COUNT(*) FROM "JobTitles"
UNION ALL
SELECT 'EducationLevels', COUNT(*) FROM "EducationLevels";
