using System;

namespace Lab01_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== chuong trinh doan so 3 chu so ===");
            Random random = new Random();
            int targetNumber = random.Next(100, 1000);  // Đúng 100–999
            string targetString = targetNumber.ToString();

            int attempts = 1;
            int MAX_GUESS = 7;
            string guess, feedback = "";

            while (feedback != "+++" && attempts <= MAX_GUESS)
            {
                Console.Write($"Lan doan thu {attempts}: ");
                guess = Console.ReadLine();

                while (guess.Length != 3 || !int.TryParse(guess, out _))
                {
                    Console.Write("Hay nhap 3 chu so: ");
                    guess = Console.ReadLine();
                }

                feedback = GetFeedback(targetString, guess);
                Console.WriteLine($"Phan hoi tu may tinh: {feedback}");

                attempts++;
            }

            Console.WriteLine("Nguoi choi da doan {0} lan. Tro choi ket thuc!", attempts - 1);

            if (feedback == "+++")
                Console.WriteLine("Nguoi choi thang cuoc sau {0} lan doan!", attempts - 1);
            else
                Console.WriteLine("Nguoi choi thua cuoc. So can doan la {0}", targetNumber);

            Console.ReadLine();
        }

        static String GetFeedback(String target, String guess)
        {
            string feedback = "";

            for (int i = 0; i < 3; i++)
            {
                if (guess[i] == target[i])
                    feedback += "+";
                else if (target.Contains(guess[i].ToString()))
                    feedback += "?";
            }

            return feedback;
        }
    }
}
