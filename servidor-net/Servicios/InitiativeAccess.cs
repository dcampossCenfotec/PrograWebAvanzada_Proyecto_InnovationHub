using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

public static class InitiativeAccess
{
    public static bool CanRead(Guid ownerId,string visibility,string state,Guid? actorId,bool isMember)
        =>actorId==ownerId || (state is not ("draft" or "archived")
            && (isMember || visibility=="public" || (actorId is not null&&visibility=="institutional")));

    public static ServiceError? RequireDetails(Guid ownerId,string visibility,string state,Guid? actorId,bool isMember)
    {
        if(CanRead(ownerId,visibility,state,actorId,isMember))return null;
        if(visibility=="private"||state is "draft" or "archived")
            return new(ServiceErrorKind.NotFound,"NOT_FOUND","No se encontró el recurso solicitado.");
        return actorId is null
            ?new(ServiceErrorKind.Authentication,"AUTHENTICATION_REQUIRED","Se requiere una sesión válida.")
            :new(ServiceErrorKind.Forbidden,"FORBIDDEN","No tienes permiso para realizar esta acción.");
    }

    public static InitiativeAccessDto Capabilities(Guid ownerId,string visibility,string state,Guid? actorId,
        bool isMember,int memberCount,bool hasPending)
    {
        var owner=actorId==ownerId;var readable=CanRead(ownerId,visibility,state,actorId,isMember);
        return new(readable,owner&&state!="archived",owner,owner&&state!="archived",
            actorId is not null&&readable&&state is ("published" or "forming_team" or "converted")&&!owner&&!isMember&&!hasPending,
            owner,readable,owner&&state is ("published" or "forming_team")&&memberCount>1);
    }
}
