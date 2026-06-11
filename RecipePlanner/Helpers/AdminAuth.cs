using Microsoft.AspNetCore.Http;

namespace RecipePlanner.Helpers;

public static class AdminAuth
{
    public const string SessionKey = "IsAdmin";


    public const string Password = "admin123";

    public static bool IsAdmin(this ISession session)
        => session.GetString(SessionKey) == "1";
}