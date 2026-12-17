/* =====================================================================
   06_Prepare_Web.sql  -  Learning System 2.0
   ---------------------------------------------------------------------
   Run AFTER 05_Clean_Design.sql and BEFORE using the new web code.

   1. Old columns ShortCode / SubjectKey / TableName become optional.
      New subjects added from the web do not get them.
   2. The sync trigger skips subjects without a ShortCode and also copies
      code, credits and the syllabus file to the old dbo.Syllabus table,
      so the CURRENT mobile app keeps working until the app developer
      switches to vw_AppSubjects / vw_AppNotes.

   Safe to run more than once.
   Run in SSMS: File > Open > this file > Execute (F5).
   ===================================================================== */
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- 1. Old unique constraints -> filtered unique indexes ---------- */
IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Subject_SubjectKey' AND parent_object_id = OBJECT_ID('dbo.Subject'))
    ALTER TABLE dbo.Subject DROP CONSTRAINT UQ_Subject_SubjectKey;

IF EXISTS (SELECT 1 FROM sys.key_constraints WHERE name = 'UQ_Subject_TableName' AND parent_object_id = OBJECT_ID('dbo.Subject'))
    ALTER TABLE dbo.Subject DROP CONSTRAINT UQ_Subject_TableName;
GO

ALTER TABLE dbo.Subject ALTER COLUMN SubjectKey NVARCHAR(50)  NULL;
ALTER TABLE dbo.Subject ALTER COLUMN ShortCode  NVARCHAR(20)  NULL;
ALTER TABLE dbo.Subject ALTER COLUMN TableName  NVARCHAR(128) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Subject_SubjectKey' AND object_id = OBJECT_ID('dbo.Subject'))
    CREATE UNIQUE INDEX UX_Subject_SubjectKey ON dbo.Subject (SubjectKey) WHERE SubjectKey IS NOT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Subject_TableName' AND object_id = OBJECT_ID('dbo.Subject'))
    CREATE UNIQUE INDEX UX_Subject_TableName ON dbo.Subject (TableName) WHERE TableName IS NOT NULL;
GO

/* ---------- 2. Trigger: keep the old Syllabus table in step (temporary) ---------- */
CREATE OR ALTER TRIGGER dbo.trg_Subject_SyncSyllabus
ON dbo.Subject
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- name, code and credits (code only if no other row in that department uses it)
    UPDATE sy
    SET    sy.FullSubjectName = i.SubjectName,
           sy.SubjectCode     = CASE WHEN i.SubjectCode IS NOT NULL
                                      AND NOT EXISTS (SELECT 1 FROM dbo.Syllabus x
                                                      WHERE x.Department  = sy.Department
                                                        AND x.SubjectCode = i.SubjectCode
                                                        AND x.Id <> sy.Id)
                                     THEN i.SubjectCode ELSE sy.SubjectCode END,
           sy.CreditScore     = ISNULL(i.Credits, sy.CreditScore),
           sy.TotalHours      = ISNULL(i.TotalHours, sy.TotalHours)
    FROM   dbo.Syllabus sy
    JOIN   inserted i ON sy.SubjectName = i.ShortCode AND sy.Department = i.DepartmentCode
    WHERE  i.ShortCode IS NOT NULL;

    -- syllabus file, only when it was changed
    IF UPDATE(SyllabusFile)
        UPDATE sy
        SET    sy.FileName     = i.SyllabusFileName,
               sy.ContentType  = i.SyllabusContentType,
               sy.FileData     = i.SyllabusFile,
               sy.UploadedDate = i.SyllabusUploadedAt
        FROM   dbo.Syllabus sy
        JOIN   inserted i ON sy.SubjectName = i.ShortCode AND sy.Department = i.DepartmentCode
        WHERE  i.ShortCode IS NOT NULL;

    -- old subjects that have no Syllabus row yet
    INSERT dbo.Syllabus (SubjectName, Department, FullSubjectName, SubjectCode, CreditScore, TotalHours)
    SELECT i.ShortCode, i.DepartmentCode, i.SubjectName,
           i.ShortCode,
           ISNULL(i.Credits, 0),
           ISNULL(i.TotalHours, 0)
    FROM   inserted i
    WHERE  i.ShortCode IS NOT NULL
      AND  NOT EXISTS (SELECT 1 FROM dbo.Syllabus sy
                       WHERE sy.SubjectName = i.ShortCode AND sy.Department = i.DepartmentCode);
END
GO

/* ---------- 3. Checks ---------- */
SELECT name, is_nullable
FROM   sys.columns
WHERE  object_id = OBJECT_ID('dbo.Subject') AND name IN ('SubjectKey', 'ShortCode', 'TableName');   -- all 1

SELECT name FROM sys.indexes
WHERE  object_id = OBJECT_ID('dbo.Subject') AND name IN ('UX_Subject_SubjectKey', 'UX_Subject_TableName');  -- 2 rows
GO
