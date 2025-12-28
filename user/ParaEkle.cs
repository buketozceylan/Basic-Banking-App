namespace BankingApp.Process
{
    public class ParaEkleme : Transaction
    {
        public override string Execute(Dictionary<string, string> user, double amount)
        {
            double currentBalance = double.Parse(user["balance"]);
            double newBalance = currentBalance + amount;

            user["balance"] = newBalance.ToString();

            if (UpdateUserFile(user))
            {
                SaveLog(user, "Para Yatırma", amount, newBalance);
                return "SUCCESS";
            }
            return "Dosya güncelleme hatası!";
        }
    }
}