namespace InnovationHub.ServidorNet.Servicios;

public static class ContractId
{
    public static bool TryParse(string? value, out Guid id)
    {
        id=default;
        return value is {Length:36} && value[14]=='4' && "89abAB".Contains(value[19])
            && Guid.TryParseExact(value,"D",out id);
    }
}
