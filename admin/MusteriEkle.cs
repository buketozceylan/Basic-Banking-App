using BankingApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace admin
{
    public class MusteriEkle:Musteri
    {
        public string Kaydet(Dictionary<string, string> veri)
        {
            if (veri["tc"].Length != 11 || !veri["tc"].All(char.IsDigit))
                return "Hata: TC Kimlik No tam olarak 11 haneli bir sayı olmalıdır!";

            var kontrol = FileSystemCus.FindOne("users", veri["tc"]);
            if (kontrol.Count > 0)
                return "Hata: Bu TC Kimlik numarası ile kayıtlı bir müşteri zaten var!";

            
            if (veri["password"].Length != 4 || !veri["password"].All(char.IsDigit))
                return "Hata: Şifre 4 haneli bir sayı olmalıdır!";

           
            veri["card"] = GlobalCus.GenerateNumber(16);
            veri["expiry"] = GlobalCus.GenerateExpiryDate();
            veri["cvc"] = GlobalCus.GenerateNumber(3);
            veri["balance"] = "0";

            try
            {
                FileSystemCus.WriteData("users", veri);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                return "Dosya Hatası: " + ex.Message;
            }
        }
    }
}
