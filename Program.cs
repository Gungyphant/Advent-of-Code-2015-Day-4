using System.Security.Cryptography;

namespace AOC2015Day4
{
    class Program
    {
        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes);
            }
        }
        static string PartOne(string data)
        {
            int n = 0;
            string hash = "";
            while (hash.Length < 5 || hash[..5] != "00000")
            {
                n++;
                hash = CreateMD5($"{data}{n}");
            }
            return Convert.ToString(n);
        }
        static string PartTwo(string data)
        {
            int n = 0;
            string hash = "";
            while (hash.Length < 5 || hash[..6] != "000000")
            {
                n++;
                hash = CreateMD5($"{data}{n}");
            }
            return Convert.ToString(n);
        }
        static void Main()
        {
            string file = File.ReadAllText(@"../../../input.txt");
            Console.WriteLine(PartOne(file));
            Console.WriteLine(PartTwo(file));
        }
    }
}