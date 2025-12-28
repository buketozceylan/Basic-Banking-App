using System;
using System.Collections.Generic;

namespace BankingApp.Process
{
    public class ParaCek : Transaction
    {
        public override string Execute(Dictionary<string, string> user, double amount)
        {
            
            double mevcutBakiye = double.Parse(user["balance"]);

            
            if (amount > mevcutBakiye)
            {
                return "Yetersiz bakiye! Hesabınızda bu kadar para bulunmuyor.";
            }

            
            double yeniBakiye = mevcutBakiye - amount;

            
            user["balance"] = yeniBakiye.ToString();

            
            bool guncellendi = UpdateUserFile(user);

            if (guncellendi)
            {
                
                SaveLog(user, "Para Çekme", amount, yeniBakiye);
                return "SUCCESS";
            }

            return "İşlem sırasında bir hata oluştu. Lütfen tekrar deneyin.";
        }
    }
}