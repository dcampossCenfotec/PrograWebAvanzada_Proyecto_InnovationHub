using System.Text.Json.Serialization;

namespace InnovationHub.ServidorNet.Dtos;

public sealed record InitiativeOwnerDto(Guid Id,string FirstName,string LastName);
public sealed record InitiativeAccessDto(bool CanViewDetails,bool CanEdit,bool CanDelete,bool CanArchive,
    bool CanRequest,bool CanManageRequests,bool CanViewTeam,bool CanConvert);

// Null en estos campos significa omisión contractual de propiedades, no un dato público vacío.
public sealed record InitiativeDto(Guid Id,string Title,string Type,string Summary,CategoryDto Category,
    SkillDto[] Skills,int EstimatedMembers,int MemberCount,int AvailableSpaces,string Visibility,string State,
    InitiativeAccessDto Access,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] InitiativeOwnerDto? Owner,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string[]? Tags,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? CreatedAt,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? UpdatedAt,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Description,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Problem,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Beneficiaries);

public sealed record InitiativeArchiveDto(Guid Id,string State,string Operation);
