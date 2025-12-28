namespace BankingApp
{
    public class LoginManager
    {
        
        public static Dictionary<string, string> Authenticate(string email, string password, out string errorMessage)
        {
            errorMessage = "";

            if (email == "admin" && password == "Admin")
            {
                return new Dictionary<string, string>
                {
                    { "fullname", "System Administrator" },
                    { "email", "admin" },
                    { "role", "admin" }
                };
            }

            if (!email.Contains('@') || !email.Contains('.'))
            {
                errorMessage = "Email formatı hatalı!";
                return null;
            }

            var matchingUser = FileSystemCus.FindOne("users", email);

            if (matchingUser.Count == 0)
            {
                errorMessage = "Kullanıcı bulunamadı!";
                return null;
            }

            if (matchingUser["password"] != password)
            {
                errorMessage = "Hatalı şifre!";
                return null;
            }

            return matchingUser;
        }
    }
}