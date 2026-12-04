using System.Text.Json.Serialization;

namespace InnovationHub.ServidorNet.Dtos;

public sealed record CategoryDto(string Id, string Name);
public sealed record SkillDto(Guid Id, string Name);
public sealed record PublicUserDto(Guid Id, string FirstName, string LastName, string MemberType,
    string? Career, string? AvatarUrl, string? Bio, string[] Interests, string Availability,
    string? PortfolioUrl, UserSkillDto[] Skills, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record UserProfileDto(Guid Id, string FirstName, string LastName, string MemberType,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Email,
    string? Career, string? AvatarUrl, string? Bio, string[] Interests, string Availability,
    string? PortfolioUrl, UserSkillDto[] Skills, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record UpdateSkillDto(string? SkillId, string? Level);
public sealed record UpdateProfileDto(
    [property:JsonRequired] string? FirstName, [property:JsonRequired] string? LastName,
    [property:JsonRequired] string? MemberType, [property:JsonRequired] string? Career,
    [property:JsonRequired] string? Bio, [property:JsonRequired] string?[]? Interests,
    [property:JsonRequired] string? Availability, [property:JsonRequired] string? PortfolioUrl,
    [property:JsonRequired] UpdateSkillDto?[]? Skills);
