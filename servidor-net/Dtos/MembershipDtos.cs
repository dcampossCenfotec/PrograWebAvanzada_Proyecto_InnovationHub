using System.Text.Json;
using System.Text.Json.Serialization;

namespace InnovationHub.ServidorNet.Dtos;

public sealed record MembershipDto(
    Guid Id,
    Guid InitiativeId,
    RequestPersonDto User,
    string Role,
    string State,
    DateTimeOffset JoinedAt,
    DateTimeOffset? RetiredAt
);

public sealed record MembershipDecisionDto(
    Guid Id,
    string State
);

public sealed record RequestDecisionResultDto(
    ParticipationRequestDto Request,
    MembershipDecisionDto? Membership
);

[JsonConverter(typeof(RequestDecisionInputConverter))]
public sealed record RequestDecisionDto(
    JsonElement Decision,
    JsonElement Comment
) : ParticipationInputDto;

public sealed class RequestDecisionInputConverter
    : ParticipationInputConverter<RequestDecisionDto>
{
    protected override string[] Names =>
        ["decision", "comment"];

    protected override RequestDecisionDto Construct(
        JsonElement[] values)
        => new(values[0], values[1]);
}
