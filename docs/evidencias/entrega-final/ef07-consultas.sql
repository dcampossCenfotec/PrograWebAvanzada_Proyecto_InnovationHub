SELECT TOP(2) [s].[Id], [s].[UserId], [s].[RevokedAt], [s].[ExpiresAt], [u].[Active]
FROM [Sessions] AS [s]
INNER JOIN [Users] AS [u] ON [s].[UserId] = [u].[Id]
WHERE [s].[TokenHash] = @hash

SELECT COUNT_BIG(*)
FROM [Initiatives] AS [i]
WHERE [i].[State] IN (N'published', N'forming_team', N'converted') AND ([i].[Visibility] <> N'private' OR [i].[OwnerId] = @actorId OR ([i].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
    SELECT 1
    FROM [Memberships] AS [m]
    WHERE [i].[Id] = [m].[InitiativeId] AND [m].[State] = N'active' AND [m].[UserId] = @actorId) OR [i].[Visibility] = N'public' OR [i].[Visibility] = N'institutional'))) AND CASE
    WHEN [i].[OwnerId] = @actorId OR ([i].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m0]
        WHERE [i].[Id] = [m0].[InitiativeId] AND [m0].[State] = N'active' AND [m0].[UserId] = @actorId) OR [i].[Visibility] = N'public' OR [i].[Visibility] = N'institutional')) THEN CASE
        WHEN [i].[SearchText] LIKE @normalized_contains ESCAPE N'\' THEN CAST(1 AS bit)
        ELSE CAST(0 AS bit)
    END
    WHEN [i].[PublicSearchText] LIKE @normalized_contains0 ESCAPE N'\' THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END = CAST(1 AS bit) AND [i].[EstimatedMembers] <= (
    SELECT COUNT(*)
    FROM [Memberships] AS [m1]
    WHERE [i].[Id] = [m1].[InitiativeId] AND [m1].[State] = N'active')

SELECT [i0].[Id], [i0].[Title], [i0].[Type], [i0].[Summary], [c].[Id], [c].[Name], [u].[Id], [s0].[SkillId], [s0].[Name], [s0].[InitiativeId], [s0].[Id], [i0].[EstimatedMembers], (
    SELECT COUNT(*)
    FROM [Memberships] AS [m3]
    WHERE [i0].[Id] = [m3].[InitiativeId] AND [m3].[State] = N'active'), [i0].[Visibility], [i0].[State], CASE
    WHEN [i0].[OwnerId] = @actorId THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END, CASE
    WHEN EXISTS (
        SELECT 1
        FROM [Memberships] AS [m4]
        WHERE [i0].[Id] = [m4].[InitiativeId] AND [m4].[State] = N'active' AND [m4].[UserId] = @actorId) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END, CASE
    WHEN EXISTS (
        SELECT 1
        FROM [ParticipationRequests] AS [p]
        WHERE [i0].[Id] = [p].[InitiativeId] AND [p].[ApplicantId] = @actorId AND [p].[State] = N'pending') THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END, CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m5]
        WHERE [i0].[Id] = [m5].[InitiativeId] AND [m5].[State] = N'active' AND [m5].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN CAST(1 AS bit)
    ELSE CAST(0 AS bit)
END, CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m6]
        WHERE [i0].[Id] = [m6].[InitiativeId] AND [m6].[State] = N'active' AND [m6].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN [i0].[OwnerId]
END, CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m7]
        WHERE [i0].[Id] = [m7].[InitiativeId] AND [m7].[State] = N'active' AND [m7].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN [u].[FirstName]
END, CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m8]
        WHERE [i0].[Id] = [m8].[InitiativeId] AND [m8].[State] = N'active' AND [m8].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN [u].[LastName]
END, [i3].[Value], [i3].[InitiativeId], [i3].[Position], CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m10]
        WHERE [i0].[Id] = [m10].[InitiativeId] AND [m10].[State] = N'active' AND [m10].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN [i0].[CreatedAt]
END, CASE
    WHEN [i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m11]
        WHERE [i0].[Id] = [m11].[InitiativeId] AND [m11].[State] = N'active' AND [m11].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')) THEN [i0].[UpdatedAt]
END
FROM (
    SELECT [i].[Id], [i].[CategoryId], [i].[CreatedAt], [i].[EstimatedMembers], [i].[OwnerId], [i].[State], [i].[Summary], [i].[Title], [i].[Type], [i].[UpdatedAt], [i].[Visibility], (
        SELECT COUNT(*)
        FROM [Memberships] AS [m2]
        WHERE [i].[Id] = [m2].[InitiativeId] AND [m2].[State] = N'active') AS [c], CONVERT(varchar(36), [i].[Id]) AS [c0]
    FROM [Initiatives] AS [i]
    WHERE [i].[State] IN (N'published', N'forming_team', N'converted') AND ([i].[Visibility] <> N'private' OR [i].[OwnerId] = @actorId OR ([i].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m]
        WHERE [i].[Id] = [m].[InitiativeId] AND [m].[State] = N'active' AND [m].[UserId] = @actorId) OR [i].[Visibility] = N'public' OR [i].[Visibility] = N'institutional'))) AND CASE
        WHEN [i].[OwnerId] = @actorId OR ([i].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
            SELECT 1
            FROM [Memberships] AS [m0]
            WHERE [i].[Id] = [m0].[InitiativeId] AND [m0].[State] = N'active' AND [m0].[UserId] = @actorId) OR [i].[Visibility] = N'public' OR [i].[Visibility] = N'institutional')) THEN CASE
            WHEN [i].[SearchText] LIKE @normalized_contains ESCAPE N'\' THEN CAST(1 AS bit)
            ELSE CAST(0 AS bit)
        END
        WHEN [i].[PublicSearchText] LIKE @normalized_contains0 ESCAPE N'\' THEN CAST(1 AS bit)
        ELSE CAST(0 AS bit)
    END = CAST(1 AS bit) AND [i].[EstimatedMembers] <= (
        SELECT COUNT(*)
        FROM [Memberships] AS [m1]
        WHERE [i].[Id] = [m1].[InitiativeId] AND [m1].[State] = N'active')
    ORDER BY (
        SELECT COUNT(*)
        FROM [Memberships] AS [m2]
        WHERE [i].[Id] = [m2].[InitiativeId] AND [m2].[State] = N'active') DESC, CONVERT(varchar(36), [i].[Id]) DESC
    OFFSET @p8 ROWS FETCH NEXT @p9 ROWS ONLY
) AS [i0]
INNER JOIN [Categories] AS [c] ON [i0].[CategoryId] = [c].[Id]
INNER JOIN [Users] AS [u] ON [i0].[OwnerId] = [u].[Id]
LEFT JOIN (
    SELECT [i1].[SkillId], [s].[Name], [i1].[InitiativeId], [s].[Id], [i1].[Position]
    FROM [InitiativeSkills] AS [i1]
    INNER JOIN [Skills] AS [s] ON [i1].[SkillId] = [s].[Id]
) AS [s0] ON [i0].[Id] = [s0].[InitiativeId]
OUTER APPLY (
    SELECT [i2].[Value], [i2].[InitiativeId], [i2].[Position]
    FROM [InitiativeTags] AS [i2]
    WHERE [i0].[Id] = [i2].[InitiativeId] AND ([i0].[OwnerId] = @actorId OR ([i0].[State] NOT IN (N'draft', N'archived') AND (EXISTS (
        SELECT 1
        FROM [Memberships] AS [m9]
        WHERE [i0].[Id] = [m9].[InitiativeId] AND [m9].[State] = N'active' AND [m9].[UserId] = @actorId) OR [i0].[Visibility] = N'public' OR [i0].[Visibility] = N'institutional')))
) AS [i3]
ORDER BY [i0].[c] DESC, [i0].[c0] DESC, [i0].[Id], [c].[Id], [u].[Id], [s0].[Position], [s0].[InitiativeId], [s0].[SkillId], [s0].[Id], [i3].[Position]