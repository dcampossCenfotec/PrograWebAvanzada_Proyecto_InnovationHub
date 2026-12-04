using System.Linq.Expressions;
using InnovationHub.ServidorNet.Dtos;
using InnovationHub.ServidorNet.Modelos;

namespace InnovationHub.ServidorNet.Servicios;

public static class UserProjection
{
    public static readonly Expression<Func<User, OwnUserDto>> Own = user => new(
        user.Id, user.FirstName, user.LastName, user.MemberType, user.Email, user.Career,
        null, user.Bio, user.Interests.OrderBy(i => i.Position).Select(i => i.Value).ToArray(),
        user.Availability, user.PortfolioUrl,
        user.UserSkills.OrderBy(s => s.Position).Select(s => new UserSkillDto(s.SkillId, s.Level)).ToArray(),
        user.CreatedAt, user.UpdatedAt);
}
