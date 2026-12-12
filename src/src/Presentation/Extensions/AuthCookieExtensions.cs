namespace QuizApp.Presentation.Extensions
{
    public static class AuthCookieExtensions
    {
        private const string CookieName = "QuizApp.Auth";

        public static void WriteAuthCookie(this HttpResponse response, string token, int minutes)
        {
            response.Cookies.Append(CookieName, token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(minutes),
                Path = "/",
                IsEssential = true
            });
        }

        public static void ClearAuthCookie(this HttpResponse response)
        {
            response.Cookies.Delete(CookieName, new CookieOptions
            {
                Path = "/",
                Secure = true,
                SameSite = SameSiteMode.Lax
            });
        }
    }
}
