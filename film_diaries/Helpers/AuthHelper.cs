using System.Security.Principal;
using System.Web.Security;

namespace film_diaries.Helpers
{
    // Giris yapmis kullanicinin UserID'sini Forms Authentication biletinden okur
    // (Session'a bagimli degildir, session dusse bile calisir).
    // Bilet formati AccountController.SignIn icinde "Role|ID" seklindedir.
    // Admin de User tablosunda oldugu icin her iki rolde de UserID doner; anonimse 0.
    public static class AuthHelper
    {
        public static long CurrentUserId(IPrincipal user)
        {
            var identity = user != null ? user.Identity as FormsIdentity : null;
            if (identity == null || identity.Ticket == null) return 0;

            string[] parts = (identity.Ticket.UserData ?? "").Split('|');
            long id;
            if (parts.Length == 2 && (parts[0] == "User" || parts[0] == "Admin") && long.TryParse(parts[1], out id))
                return id;
            return 0;
        }
    }
}