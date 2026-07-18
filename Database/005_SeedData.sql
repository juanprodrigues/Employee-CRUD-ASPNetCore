-- ============================================================
-- 005_SeedData.sql
-- Contactos REST API — Datos iniciales de prueba
-- ============================================================
-- Idempotente: Solo inserta si el registro no existe (por Correo).
-- Provee datos de ejemplo para probar todos los endpoints.
-- ============================================================

USE DBCRUDCORE;
GO

SET NOCOUNT ON;

-- ─────────────────────────────────────────────────────────────
-- Datos de prueba para la entidad CONTACTO
-- ─────────────────────────────────────────────────────────────

IF NOT EXISTS (SELECT 1 FROM dbo.CONTACTO WHERE Correo = 'juan.perez@example.com')
BEGIN
    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES ('Juan Pérez', '+54 9 11 1234-5678', 'juan.perez@example.com');
    PRINT '✅ Contacto Juan Pérez insertado.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.CONTACTO WHERE Correo = 'maria.garcia@example.com')
BEGIN
    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES ('María García', '+54 9 11 8765-4321', 'maria.garcia@example.com');
    PRINT '✅ Contacto María García insertado.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.CONTACTO WHERE Correo = 'carlos.rodriguez@example.com')
BEGIN
    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES ('Carlos Rodríguez', '+54 9 11 5555-0001', 'carlos.rodriguez@example.com');
    PRINT '✅ Contacto Carlos Rodríguez insertado.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.CONTACTO WHERE Correo = 'ana.lopez@example.com')
BEGIN
    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES ('Ana López', '+54 9 11 4444-0002', 'ana.lopez@example.com');
    PRINT '✅ Contacto Ana López insertado.';
END

IF NOT EXISTS (SELECT 1 FROM dbo.CONTACTO WHERE Correo = 'pedro.martinez@example.com')
BEGIN
    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES ('Pedro Martínez', '+54 9 11 3333-0003', 'pedro.martinez@example.com');
    PRINT '✅ Contacto Pedro Martínez insertado.';
END

PRINT '';
PRINT '✅ Seed completado. Verificación:';
SELECT IdContacto, Nombre, Telefono, Correo, FechaCreacion FROM dbo.CONTACTO;
GO
