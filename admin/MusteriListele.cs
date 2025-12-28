using BankingApp;
namespace admin
{
    public class MusteriListele : Musteri
    {
        public List<Dictionary<string, string>> TumMusterileriGetir()
        {
            return FileSystemCus.FindAll("users", "");
        }
    }
}
