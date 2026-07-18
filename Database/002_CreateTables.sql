-- ============================================================
-- 002_CreateTables.sql
-- Contactos REST API — Creación de Tablas
-- ============================================================
-- Idempotente: Verifica existencia antes de crear.
-- Mejoras respecto al script original:
--   - VARCHAR → NVARCHAR (soporte Unicode)
--   - Longitudes ajustadas a la realidad del dominio
--   - Restricciones NOT NULL explícitas
--   - CHECK CONSTRAINT para validar formato básico de correo
--   - CONSTRAINT de unicidad en Correo
--   - Timestamps de auditoría (FechaCreacion, FechaModificacion)
-- ============================================================

USE DBCRUDCORE;
GO

-- ─────────────────────────────────────────────────────────────
-- Tabla: CONTACTO
-- ─────────────────────────────────────────────────────────────

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'CONTACTO'
)
BEGIN
    CREATE TABLE dbo.CONTACTO
    (
        -- Clave primaria con IDENTITY
        IdContacto      INT             NOT NULL IDENTITY(1,1),

        -- Datos del contacto
        Nombre          NVARCHAR(100)   NOT NULL,
        Telefono        NVARCHAR(50)    NOT NULL,
        Correo          NVARCHAR(200)   NOT NULL,

        -- Auditoría
        FechaCreacion       DATETIME2   NOT NULL DEFAULT GETUTCDATE(),
        FechaModificacion   DATETIME2   NOT NULL DEFAULT GETUTCDATE(),

        -- Constraints
        CONSTRAINT PK_CONTACTO          PRIMARY KEY CLUSTERED (IdContacto ASC),
        CONSTRAINT UQ_CONTACTO_Correo   UNIQUE (Correo),
        CONSTRAINT CK_CONTACTO_Correo   CHECK  (Correo LIKE '%@%.%'),
        CONSTRAINT CK_CONTACTO_Nombre   CHECK  (LEN(LTRIM(RTRIM(Nombre))) >= 2)
    );

    PRINT '✅ Tabla CONTACTO creada correctamente.';
END
ELSE
BEGIN
    PRINT '⚠️  La tabla CONTACTO ya existe. Se omite la creación.';
END
GO
