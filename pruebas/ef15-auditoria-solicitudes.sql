USE [InnovationHub_Final_Test];
GO

SET NOCOUNT ON;

IF DB_NAME() <> N'InnovationHub_Final_Test'
BEGIN
    THROW 51000,
        'La auditoria requiere exclusivamente Final_Test.',
        1;
END;

DECLARE @InitiativeId uniqueidentifier;

SELECT @InitiativeId = Id
FROM dbo.Initiatives
WHERE Title = N'EF15 Validacion contractual';

IF @InitiativeId IS NULL
BEGIN
    THROW 51001,
        'No se encontro la iniciativa sintetica de EF15.',
        1;
END;

-- No pueden coexistir dos solicitudes pendientes
-- para el mismo solicitante e iniciativa.
IF EXISTS (
    SELECT InitiativeId, ApplicantId
    FROM dbo.ParticipationRequests
    GROUP BY InitiativeId, ApplicantId
    HAVING SUM(
        CASE WHEN State = 'pending' THEN 1 ELSE 0 END
    ) > 1
)
BEGIN
    THROW 51002,
        'Existen solicitudes pendientes duplicadas.',
        1;
END;

-- No pueden coexistir dos periodos activos
-- de la misma persona dentro de una iniciativa.
IF EXISTS (
    SELECT InitiativeId, UserId
    FROM dbo.Memberships
    GROUP BY InitiativeId, UserId
    HAVING SUM(
        CASE WHEN State = 'active' THEN 1 ELSE 0 END
    ) > 1
)
BEGIN
    THROW 51003,
        'Existen membresias activas duplicadas.',
        1;
END;

IF (
    SELECT COUNT(*)
    FROM dbo.ParticipationRequests
    WHERE InitiativeId = @InitiativeId
) <> 4
BEGIN
    THROW 51004,
        'No se conservaron los cuatro intentos de EF15.',
        1;
END;

-- Cada aceptacion conserva su periodo de membresia.
IF EXISTS (
    SELECT 1
    FROM dbo.ParticipationRequests AS r
    WHERE r.InitiativeId = @InitiativeId
      AND r.State = 'accepted'
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.Memberships AS m
          WHERE m.SourceRequestId = r.Id
            AND m.InitiativeId = r.InitiativeId
            AND m.UserId = r.ApplicantId
      )
)
BEGIN
    THROW 51005,
        'Solicitud aceptada sin membresia historica.',
        1;
END;

-- Cada periodo requiere un evento de ingreso.
IF EXISTS (
    SELECT 1
    FROM dbo.Memberships AS m
    WHERE m.InitiativeId = @InitiativeId
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.MembershipEvents AS e
          WHERE e.MembershipId = m.Id
            AND e.Type = 'joined'
      )
)
BEGIN
    THROW 51006,
        'Membresia sin evento de ingreso.',
        1;
END;

-- Cada periodo retirado requiere un evento de retiro.
IF EXISTS (
    SELECT 1
    FROM dbo.Memberships AS m
    WHERE m.InitiativeId = @InitiativeId
      AND m.State = 'retired'
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.MembershipEvents AS e
          WHERE e.MembershipId = m.Id
            AND e.Type = 'retired'
      )
)
BEGIN
    THROW 51007,
        'Periodo retirado sin evento historico.',
        1;
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.Memberships
    WHERE InitiativeId = @InitiativeId
      AND State = 'retired'
      AND RetiredAt IS NOT NULL
)
BEGIN
    THROW 51008,
        'No se conservo el retiro esperado.',
        1;
END;

SELECT
    Id,
    Title,
    State,
    Revision,
    EstimatedMembers
FROM dbo.Initiatives
WHERE Id = @InitiativeId;

SELECT
    Id,
    ApplicantId,
    State,
    Role,
    CreatedAt,
    UpdatedAt,
    DecidedAt
FROM dbo.ParticipationRequests
WHERE InitiativeId = @InitiativeId
ORDER BY CreatedAt, Id;

SELECT
    Id,
    UserId,
    SourceRequestId,
    Role,
    State,
    JoinedAt,
    RetiredAt
FROM dbo.Memberships
WHERE InitiativeId = @InitiativeId
ORDER BY JoinedAt, Id;

SELECT
    e.Id,
    e.MembershipId,
    e.ActorId,
    e.RequestId,
    e.Type,
    e.OccurredAt
FROM dbo.MembershipEvents AS e
INNER JOIN dbo.Memberships AS m
    ON m.Id = e.MembershipId
WHERE m.InitiativeId = @InitiativeId
ORDER BY e.OccurredAt, e.Id;

SELECT
    'PASS' AS Result,
    'Integridad e historial de EF15 verificados' AS Detail;
