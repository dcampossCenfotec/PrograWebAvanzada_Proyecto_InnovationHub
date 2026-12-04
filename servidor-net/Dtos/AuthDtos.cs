namespace InnovationHub.ServidorNet.Dtos;

public sealed record RegisterDto(string? FirstName, string? LastName, string? MemberType,
    string? Email, string? Password, string? PasswordConfirmation, bool? TermsAccepted);
public sealed record LoginDto(string? Email, string? Password);
public sealed record AuthUserDto(Guid Id, string FirstName, string LastName, string MemberType, string Email);
public sealed record AuthSessionDto(AuthUserDto User, string AccessToken, DateTimeOffset ExpiresAt);
public sealed record UserSkillDto(Guid SkillId, string Level);
public sealed record OwnUserDto(Guid Id, string FirstName, string LastName, string MemberType, string Email,
    string? Career, string? AvatarUrl, string? Bio, string[] Interests, string Availability,
    string? PortfolioUrl, UserSkillDto[] Skills, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
