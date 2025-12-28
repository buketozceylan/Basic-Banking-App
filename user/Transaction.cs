using System;
using System.Collections.Generic;
using BankingApp;

namespace BankingApp.Process
{
    public abstract class Transaction
    {
        public abstract string Execute(Dictionary<string, string> user, double amount);

        protected void SaveLog(Dictionary<string, string> user, string type, double amount, double finalBalance)
        {
            var log = new Dictionary<string, string>
    {
        { "tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm") },
        { "id", user["id"] },
        { "tc", user["tc"] },
        { "ad", user["fullname"] },
        { "islem", type },
        { "miktar", amount.ToString("N2") + " TL" },
        { "bakiye", finalBalance.ToString("N2") + " TL" }
    };

            FileSystemCus.WriteData("transactions", log);
        }
        protected bool UpdateUserFile(Dictionary<string, string> user)
        {
            return FileSystemCus.UpdateRow("users", user["tc"], user);
        }
    }
}