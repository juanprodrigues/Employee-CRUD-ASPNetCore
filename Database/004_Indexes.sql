-- ============================================================
-- 004_Indexes.sql
-- Contactos REST API — Índices de rendimiento
-- ============================================================
-- Idempotente: Verifica existencia antes de crear.
-- Índices creados:
--   - IX_CONTACTO_Nombre   : Búsqueda por nombre (frecuente en filtros)
--   - IX_CONTACTO_Correo   : Búsqueda por correo (login/lookup futuro)
-- Nota: El índice UNIQUE de Correo ya fue creado como constraint en 002.
-- ============================================================

USE DBCRUDCORE;
GO

-- ─────────────────────────────────────────────────────────────
-- Índice en Nombre — búsquedas y filtros frecuentes
-- ─────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_CONTACTO_Nombre'
      AND object_id = OBJECT_ID('dbo.CONTACTO')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_CONTACTO_Nombre
        ON dbo.CONTACTO (Nombre ASC);

    PRINT '✅ Índice IX_CONTACTO_Nombre creado correctamente.';
END
ELSE
BEGIN
    PRINT '⚠️  Índice IX_CONTACTO_Nombre ya existe.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- Índice en Correo — búsquedas de lookup por email
-- (El UNIQUE constraint ya garantiza un índice,
--  este es adicional para consultas de solo lectura más rápidas)
-- ─────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_CONTACTO_Correo'
      AND object_id = OBJECT_ID('dbo.CONTACTO')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_CONTACTO_Correo
        ON dbo.CONTACTO (Correo ASC)
        INCLUDE (Nombre, Telefono);

    PRINT '✅ Índice IX_CONTACTO_Correo creado correctamente.';
END
ELSE
BEGIN
    PRINT '⚠️  Índice IX_CONTACTO_Correo ya existe.';
END
GO

-- ─────────────────────────────────────────────────────────────
-- Índice en FechaCreacion — útil para ordenar por fecha
-- ─────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_CONTACTO_FechaCreacion'
      AND object_id = OBJECT_ID('dbo.CONTACTO')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_CONTACTO_FechaCreacion
        ON dbo.CONTACTO (FechaCreacion DESC);

    PRINT '✅ Índice IX_CONTACTO_FechaCreacion creado correctamente.';
END
ELSE
BEGIN
    PRINT '⚠️  Índice IX_CONTACTO_FechaCreacion ya existe.';
END
GO
