-- ============================================================
-- 008_StoredProcedures.sql
-- Contactos REST API — Stored Procedures (REFACTORIZADOS)
-- ============================================================
-- ANTES: Usaban CREATE PROCEDURE (fallaban al ejecutar 2 veces)
--        sp_Guardar no retornaba el Id generado
--        sp_Obtener no usaba prefijo @
--        No actualizaban FechaModificacion
--
-- AHORA: CREATE OR ALTER PROCEDURE (idempotentes)
--        sp_Guardar retorna SCOPE_IDENTITY() para el 201 Created
--        Prefijos @ consistentes en todos los parámetros
--        sp_Editar actualiza FechaModificacion automáticamente
--        SET NOCOUNT ON en todos los procedures
-- ============================================================

USE DBCRUDCORE;
GO

-- ─────────────────────────────────────────────────────────────
-- sp_Listar — Obtiene todos los contactos
-- ─────────────────────────────────────────────────────────────
CREATE OR ALTER PROCEDURE dbo.sp_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdContacto,
        Nombre,
        Telefono,
        Correo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.CONTACTO
    ORDER BY IdContacto ASC;
END
GO

PRINT '✅ sp_Listar creado/actualizado.';
GO

-- ─────────────────────────────────────────────────────────────
-- sp_Obtener — Obtiene un contacto por Id
-- ─────────────────────────────────────────────────────────────
CREATE OR ALTER PROCEDURE dbo.sp_Obtener
(
    @IdContacto INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdContacto,
        Nombre,
        Telefono,
        Correo,
        FechaCreacion,
        FechaModificacion
    FROM dbo.CONTACTO
    WHERE IdContacto = @IdContacto;
END
GO

PRINT '✅ sp_Obtener creado/actualizado.';
GO

-- ─────────────────────────────────────────────────────────────
-- sp_Guardar — Crea un contacto y retorna el Id generado
-- CAMBIO CRÍTICO: SELECT SCOPE_IDENTITY() al final
-- El repositorio usa ExecuteScalarAsync() para obtener el Id.
-- ─────────────────────────────────────────────────────────────
CREATE OR ALTER PROCEDURE dbo.sp_Guardar
(
    @Nombre     NVARCHAR(100),
    @Telefono   NVARCHAR(50),
    @Correo     NVARCHAR(200)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CONTACTO (Nombre, Telefono, Correo)
    VALUES (@Nombre, @Telefono, @Correo);

    -- Retorna el Id del registro recién creado
    SELECT SCOPE_IDENTITY() AS NuevoId;
END
GO

PRINT '✅ sp_Guardar creado/actualizado.';
GO

-- ─────────────────────────────────────────────────────────────
-- sp_Editar — Actualiza un contacto existente
-- CAMBIO: Actualiza FechaModificacion automáticamente
-- ─────────────────────────────────────────────────────────────
CREATE OR ALTER PROCEDURE dbo.sp_Editar
(
    @IdContacto INT,
    @Nombre     NVARCHAR(100),
    @Telefono   NVARCHAR(50),
    @Correo     NVARCHAR(200)
)
AS
BEGIN
    SET NOCOUNT OFF; -- ON haría @@ROWCOUNT = 0, necesitamos el conteo

    UPDATE dbo.CONTACTO
    SET
        Nombre              = @Nombre,
        Telefono            = @Telefono,
        Correo              = @Correo,
        FechaModificacion   = GETUTCDATE()
    WHERE IdContacto = @IdContacto;
END
GO

PRINT '✅ sp_Editar creado/actualizado.';
GO

-- ─────────────────────────────────────────────────────────────
-- sp_Eliminar — Elimina un contacto por Id
-- ─────────────────────────────────────────────────────────────
CREATE OR ALTER PROCEDURE dbo.sp_Eliminar
(
    @IdContacto INT
)
AS
BEGIN
    SET NOCOUNT OFF; -- Necesitamos @@ROWCOUNT para saber si se eliminó

    DELETE FROM dbo.CONTACTO
    WHERE IdContacto = @IdContacto;
END
GO

PRINT '✅ sp_Eliminar creado/actualizado.';
GO

PRINT '';
PRINT '✅ Todos los Stored Procedures han sido creados/actualizados correctamente.';
GO
