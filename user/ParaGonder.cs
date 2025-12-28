using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingApp.Process
{
    public class ParaGonder : Transaction
    {
        public string TransferYap(Dictionary<string, string> gonderen, string aliciMail, double miktar)
        {
            
            if (gonderen["email"] == aliciMail)
                return "Kendi hesabınıza para gönderemezsiniz!";

            var sonuclar = FileSystemCus.FindAll("users", aliciMail);
            var alici = sonuclar.FirstOrDefault(u => u["email"] == aliciMail);

            if (alici == null)
                return "Bu mail adresine kayıtlı bir banka müşterisi bulunamadı!";

            double gonderenBakiye = double.Parse(gonderen["balance"]);
            if (miktar > gonderenBakiye)
                return "Yetersiz bakiye!";

            double aliciBakiye = double.Parse(alici["balance"]);

            double gonderenYeniBakiye = gonderenBakiye - miktar;
            double aliciYeniBakiye = aliciBakiye + miktar;

            gonderen["balance"] = gonderenYeniBakiye.ToString();
            alici["balance"] = aliciYeniBakiye.ToString();

            bool gonderenGuncellendi = UpdateUserFile(gonderen);
            bool aliciGuncellendi = UpdateUserFile(alici);

            if (gonderenGuncellendi && aliciGuncellendi)
            {
                SaveLog(gonderen, $"Transfer: {alici["fullname"]} tarafına", miktar, gonderenYeniBakiye);
                SaveLog(alici, $"Transfer: {gonderen["fullname"]} tarafından", miktar, aliciYeniBakiye);

                return "SUCCESS";
            }

            return "İşlem sırasında bir dosya hatası oluştu!";
        }

        public override string Execute(Dictionary<string, string> user, double amount) => "";
    }
}