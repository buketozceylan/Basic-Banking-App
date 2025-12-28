using System;
using System.Collections.Generic;

namespace BankingApp
{
    public class GlobalCus
    {
        private static readonly Random _random = new Random();

        
        public static string GenerateNumber(int count)
        {
            var randomIntegers = new int[count];

            for (int i = 0; i < randomIntegers.Length; i++)
                randomIntegers[i] = _random.Next(0, 10);

            return string.Join("", randomIntegers);
        }

        public static string GenerateExpiryDate()
        {
            int month = _random.Next(1, 13);

            int year = (DateTime.Now.Year % 100) + _random.Next(1, 6);

            return $"{month:D2}/{year}";
        }

        public static string GenerateId()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var charArr = chars.ToCharArray();

            _random.Shuffle(charArr);

            return new string(charArr)[..6];
        }
    }

    static class RandomExtensions
    {
        public static void Shuffle<T>(this Random rng, T[] array)
        {
            int n = array.Length;
            while (n > 1)
            {
                int k = rng.Next(n--);
                (array[k], array[n]) = (array[n], array[k]);
            }
        }
    }
}