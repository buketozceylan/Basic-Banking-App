using BankingApp;
using System;
using System.Collections.Generic;
using System.Text;

namespace admin
{
    public class Musteri
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string TC { get; set; }
        public string Password { get; set; }
        public string Balance { get; set; } = "0";
        public string CardNumber { get; set; }
        public string ExpiryDate { get; set; }
        public string CVC { get; set; }
   
    
    }
}