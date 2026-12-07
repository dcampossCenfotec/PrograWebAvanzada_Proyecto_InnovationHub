SET NOCOUNT ON;
INSERT INTO [Initiatives] ([Id], [Beneficiaries], [CategoryId], [CreatedAt], [Description], [EstimatedMembers], [OwnerId], [Problem], [PublicSearchText], [Revision], [SearchText], [State], [Summary], [Title], [TitleNormalized], [TitleSortKey], [Type], [UpdatedAt], [Visibility])
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11, @p12, @p13, @p14, @p15, @p16, @p17, @p18);
INSERT INTO [InitiativeSkills] ([InitiativeId], [SkillId], [Position])
VALUES (@p19, @p20, @p21),
(@p22, @p23, @p24);
INSERT INTO [InitiativeTags] ([InitiativeId], [Position], [NormalizedValue], [Value])
VALUES (@p25, @p26, @p27, @p28),
(@p29, @p30, @p31, @p32);
INSERT INTO [Memberships] ([Id], [InitiativeId], [JoinedAt], [RetiredAt], [Role], [SourceRequestId], [State], [UserId])
VALUES (@p33, @p34, @p35, @p36, @p37, @p38, @p39, @p40);
INSERT INTO [MembershipEvents] ([Id], [ActorId], [MembershipId], [OccurredAt], [RequestId], [Type])
VALUES (@p41, @p42, @p43, @p44, @p45, @p46);


SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [Initiatives] SET [PublicSearchText] = @p0, [Revision] = @p1, [SearchText] = @p2, [Title] = @p3, [TitleNormalized] = @p4, [TitleSortKey] = @p5, [UpdatedAt] = @p6, [Visibility] = @p7
OUTPUT 1
WHERE [Id] = @p8 AND [Revision] = @p9;


SET IMPLICIT_TRANSACTIONS OFF;
SET NOCOUNT ON;
UPDATE [Initiatives] SET [PublicSearchText] = @p0, [Revision] = @p1, [SearchText] = @p2, [Title] = @p3, [TitleNormalized] = @p4, [TitleSortKey] = @p5, [UpdatedAt] = @p6
OUTPUT 1
WHERE [Id] = @p7 AND [Revision] = @p8;
