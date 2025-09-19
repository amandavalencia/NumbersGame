namespace NumbersGame
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true) // Väljer en while loop för att den ska loopa tills att användaren inte vill fortsätta spela.
            {
                Console.Clear();
                Console.WriteLine("Välkommen! Jag tänker på ett nummer mellan 1-20. Kan du gissa vilket? Du får fem försök.");
                Random random = new Random();
                int rdmNumber = random.Next(1, 21);
                checkGuess(rdmNumber);

                Console.WriteLine("\nVill du spela igen? Y/N");
                string? startGame = Console.ReadLine()?.ToUpper();

                if (startGame != "Y")
                {
                    Console.Clear();
                    Console.WriteLine("Ses nästa gång!");
                    break;
                }
            }
        }
        public static void checkGuess(int number)
        {
            for (int i = 0; i < 5; i++) // använder mig av for loopen då användaren bara får 5 chanser på sig.
            {
                string? guess = Console.ReadLine();
                int numberGuess;
                int.TryParse(guess, out numberGuess);

                if (numberGuess == number)
                {
                    Console.WriteLine("Du gissade rätt!");
                    break;
                }
                else if (numberGuess < number)
                {
                    Console.WriteLine("Tyvärr, du gissade för lågt!");
                }
                else if (numberGuess > number)
                {
                    Console.WriteLine("Tyvärr, du gissade för högt!");
                }
            }
            Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
        }



    }
}
