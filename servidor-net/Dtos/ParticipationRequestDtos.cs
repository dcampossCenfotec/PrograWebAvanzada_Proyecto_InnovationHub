namespace InnovationHub.ServidorNet.Dtos;

public sealed record RequestInitiativeDto(
    Guid Id,
    string Title
);

public sealed record RequestPersonDto(
    Guid Id,
    string FirstName,
    string LastName
);

public sealed record ParticipationRequestDto(
    Guid Id,
    RequestInitiativeDto Initiative,
    RequestPersonDto Applicant,
    string Message,
    SkillDto OfferedSkill,
    string Role,
    string Availability,
    string State,
    string? DecisionComment,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? DecidedAt
);
