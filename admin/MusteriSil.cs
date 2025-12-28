using BankingApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace admin
{
    public class MusteriSil : Musteri
    {
        public Dictionary<string, string> MusteriBul(string tc)
        {
            return FileSystemCus.FindOne("users", tc);
        }

        public string Sil(Dictionary<string, string> musteri)
        {
            if (double.TryParse(musteri["balance"], out double bakiye))
            {
                if (bakiye > 0)
                    return $"HATA: Müşterinin hesabında {bakiye} TL var. Silinemez!";
            }

            bool sonuc = FileSystemCus.DeleteRow("users", musteri["tc"]);

            return sonuc ? "SUCCESS" : "HATA: Dosya silinirken bir sorun oluştu.";
        }


    }
}
