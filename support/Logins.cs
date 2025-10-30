namespace QaTaskCSharp.Support;

public enum CredentialComponents
{
    StandardUser,
    LockedUser,
    ProblemUser,
    PerfGlitchUser,
    ValidPassword,
    EmptyUsername,
    EmptyPassword
}

public interface ICredential
{
    string Username { get; }
    string Password { get; }
}

public interface IInvalidCredential : ICredential
{
    string ErrorMessage { get; }
}

public static class ValidLogins
{
    public static ICredential ValidUsernameAndPassword => new Credential(
        CredentialComponents.StandardUser.GetValue(),
        CredentialComponents.ValidPassword.GetValue()
    );
}

public static class InvalidLogins
{
    public static IInvalidCredential InvalidUsernameAndPassword => new InvalidCredential(
        CredentialComponents.EmptyUsername.GetValue(),
        CredentialComponents.EmptyPassword.GetValue(),
        "Epic sadface: Username and password do not match any user in this service"
    );

    public static IInvalidCredential LockedUsernameAndPassword => new InvalidCredential(
        CredentialComponents.LockedUser.GetValue(),
        CredentialComponents.ValidPassword.GetValue(),
        "Epic sadface: Sorry, this user has been locked out."
    );
}

public static class ProblemLogins
{
    public static ICredential ProblemUser => new Credential(
        CredentialComponents.ProblemUser.GetValue(),
        CredentialComponents.ValidPassword.GetValue()
    );

    public static ICredential PerfGlitchUser => new Credential(
        CredentialComponents.PerfGlitchUser.GetValue(),
        CredentialComponents.ValidPassword.GetValue()
    );
}

public record Credential(string Username, string Password) : ICredential;
public record InvalidCredential(string Username, string Password, string ErrorMessage) : IInvalidCredential;

public static class CredentialComponentsExtensions
{
    public static string GetValue(this CredentialComponents component) => component switch
    {
        CredentialComponents.StandardUser => "standard_user",
        CredentialComponents.LockedUser => "locked_out_user",
        CredentialComponents.ProblemUser => "problem_user",
        CredentialComponents.PerfGlitchUser => "performance_glitch_user",
        CredentialComponents.ValidPassword => "secret_sauce",
        CredentialComponents.EmptyUsername => " ",
        CredentialComponents.EmptyPassword => " ",
        _ => throw new ArgumentOutOfRangeException(nameof(component))
    };
}
