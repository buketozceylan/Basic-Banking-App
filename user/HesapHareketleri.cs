using System;
using System.Collections.Generic;
using System.Linq;

namespace BankingApp.Process
{
    public class HesapHareketleri
    {
        public List<Dictionary<string, string>> HareketleriGetir(string userTc)
        {
            
            var tumIslemler = FileSystemCus.FindAll("transactions", "");

            var kullaniciIslemleri = tumIslemler
                .Where(islem => islem.ContainsKey("tc") && islem["tc"] == userTc)
                .ToList();

            kullaniciIslemleri.Reverse();

            return kullaniciIslemleri;
        }
    }
}