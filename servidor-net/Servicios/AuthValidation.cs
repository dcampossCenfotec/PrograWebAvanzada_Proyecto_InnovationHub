using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using InnovationHub.ServidorNet.Dtos;

namespace InnovationHub.ServidorNet.Servicios;

internal static partial class AuthValidation
{
    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailPattern();

    internal static string NormalizeEmail(string email) => email.Trim().ToLower(CultureInfo.GetCultureInfo("en-US"));

    internal static ServiceError? Register(RegisterDto input)
    {
        var fields = new Dictionary<string,string>();
        Text(input.FirstName, "firstName", 2, 60, fields);
        Text(input.LastName, "lastName", 2, 80, fields);
        Email(input.Email, fields);
        if (input.MemberType is not ("student" or "professor" or "administrative" or "graduate" or "external"))
            fields["memberType"] = "Selecciona un tipo de miembro válido.";
        if (input.Password is null || input.Password.Length is < 10 or > 128)
            fields["password"] = "Debe tener entre 10 y 128 caracteres.";
        else if (!input.Password.EnumerateRunes().Any(Rune.IsLetter) || !input.Password.EnumerateRunes().Any(Rune.IsNumber))
            fields["password"] = "Debe incluir al menos una letra y un número.";
        if (input.PasswordConfirmation != input.Password)
            fields["passwordConfirmation"] = "Las contraseñas no coinciden.";
        if (input.TermsAccepted != true) fields["termsAccepted"] = "Debes aceptar los términos.";
        return Error(fields);
    }

    internal static ServiceError? Login(LoginDto input)
    {
        var fields = new Dictionary<string,string>();
        Email(input.Email, fields);
        if (string.IsNullOrEmpty(input.Password)) fields["password"] = "Es obligatoria.";
        return Error(fields);
    }

    private static void Email(string? value, Dictionary<string,string> fields)
    {
        Text(value, "email", 3, 254, fields);
        if (!string.IsNullOrEmpty(value?.Trim()) && !EmailPattern().IsMatch(value.Trim()))
            fields["email"] = "Debe ser un correo electrónico válido.";
    }
    private static void Text(string? value, string field, int minimum, int maximum, Dictionary<string,string> fields)
    {
        if (value is null) fields[field] = "Debe ser texto.";
        else if (value.Trim().Length < minimum || value.Trim().Length > maximum)
            fields[field] = $"Debe tener entre {minimum} y {maximum} caracteres.";
    }
    private static ServiceError? Error(Dictionary<string,string> fields) => fields.Count == 0 ? null
        : new(ServiceErrorKind.Validation, "VALIDATION_ERROR", "Revisa los campos indicados.", fields);
}
