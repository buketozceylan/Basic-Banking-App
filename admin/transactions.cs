using BankingApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace admin
{
    public class transactions
    {
        public List<Dictionary<string, string>> TumIslemleriGetir()
        {
            return FileSystemCus.FindAll("transactions", "");
        }
    }
}
