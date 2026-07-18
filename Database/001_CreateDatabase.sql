-- ============================================================
-- 001_CreateDatabase.sql
-- Contactos REST API — Creación de Base de Datos
-- ============================================================
-- Idempotente: Solo crea la BD si no existe.
-- Ejecutar con privilegios de sysadmin o dbcreator.
-- ============================================================

USE master;
GO

IF NOT EXISTS (
    SELECT name FROM sys.databases WHERE name = N'DBCRUDCORE'
)
BEGIN
    CREATE DATABASE DBCRUDCORE
        COLLATE SQL_Latin1_General_CP1_CI_AS;

    PRINT '✅ Base de datos DBCRUDCORE creada correctamente.';
END
ELSE
BEGIN
    PRINT '⚠️  La base de datos DBCRUDCORE ya existe. Se omite la creación.';
END
GO

USE DBCRUDCORE;
GO
