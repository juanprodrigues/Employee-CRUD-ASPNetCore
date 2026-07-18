-- ============================================================
-- 010_UpdateSchema.sql
-- Contactos REST API — Migración de esquema existente
-- ============================================================
-- Ejecutar SOLO si la BD DBCRUDCORE ya existe con el schema
-- original (VARCHAR en lugar de NVARCHAR, sin campos de auditoría).
-- Este script actualiza el esquema existente de forma segura.
-- ============================================================

USE DBCRUDCORE;
GO

SET NOCOUNT ON;

-- ─────────────────────────────────────────────────────────────
-- 1. Agregar columna FechaCreacion si no existe
-- ─────────────────────────────────────────────────────────────
IF COL_LENGTH('dbo.CONTACTO', 'FechaCreacion') IS NULL
BEGIN
    ALTER TABLE dbo.CONTACTO
        ADD FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE();

    PRINT '✅ Columna FechaCreacion agregada a CONTACTO.';
END
ELSE
BEGIN
    PRINT '⚠️  Columna FechaCreacion ya existe.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- 2. Agregar columna FechaModificacion si no existe
-- ─────────────────────────────────────────────────────────────
IF COL_LENGTH('dbo.CONTACTO', 'FechaModificacion') IS NULL
BEGIN
    ALTER TABLE dbo.CONTACTO
        ADD FechaModificacion DATETIME2 NOT NULL DEFAULT GETUTCDATE();

    PRINT '✅ Columna FechaModificacion agregada a CONTACTO.';
END
ELSE
BEGIN
    PRINT '⚠️  Columna FechaModificacion ya existe.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- 3. Ampliar columna Nombre de VARCHAR(50) a NVARCHAR(100)
-- ─────────────────────────────────────────────────────────────
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'CONTACTO'
      AND COLUMN_NAME = 'Nombre'
      AND (DATA_TYPE = 'varchar' OR CHARACTER_MAXIMUM_LENGTH < 100)
)
BEGIN
    ALTER TABLE dbo.CONTACTO
        ALTER COLUMN Nombre NVARCHAR(100) NOT NULL;

    PRINT '✅ Columna Nombre actualizada a NVARCHAR(100).';
END
ELSE
BEGIN
    PRINT '⚠️  Columna Nombre ya tiene el tipo correcto.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- 4. Ampliar columna Telefono de VARCHAR(50) a NVARCHAR(50)
-- ─────────────────────────────────────────────────────────────
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'CONTACTO'
      AND COLUMN_NAME = 'Telefono'
      AND DATA_TYPE = 'varchar'
)
BEGIN
    ALTER TABLE dbo.CONTACTO
        ALTER COLUMN Telefono NVARCHAR(50) NOT NULL;

    PRINT '✅ Columna Telefono actualizada a NVARCHAR(50).';
END
ELSE
BEGIN
    PRINT '⚠️  Columna Telefono ya tiene el tipo correcto.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- 5. Ampliar columna Correo de VARCHAR(50) a NVARCHAR(200)
--    (el original tenía solo 50 caracteres — insuficiente)
-- ─────────────────────────────────────────────────────────────
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'CONTACTO'
      AND COLUMN_NAME = 'Correo'
      AND (DATA_TYPE = 'varchar' OR CHARACTER_MAXIMUM_LENGTH < 200)
)
BEGIN
    ALTER TABLE dbo.CONTACTO
        ALTER COLUMN Correo NVARCHAR(200) NOT NULL;

    PRINT '✅ Columna Correo actualizada a NVARCHAR(200).';
END
ELSE
BEGIN
    PRINT '⚠️  Columna Correo ya tiene el tipo correcto.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- 6. Agregar UNIQUE constraint en Correo si no existe
-- ─────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UQ_CONTACTO_Correo'
      AND object_id = OBJECT_ID('dbo.CONTACTO')
)
BEGIN
    ALTER TABLE dbo.CONTACTO
        ADD CONSTRAINT UQ_CONTACTO_Correo UNIQUE (Correo);

    PRINT '✅ Constraint UNIQUE en Correo agregado.';
END
ELSE
BEGIN
    PRINT '⚠️  Constraint UNIQUE en Correo ya existe.';
END
GO

PRINT '';
PRINT '✅ Migración de esquema completada correctamente.';
GO
