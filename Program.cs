namespace Bibloteket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] AccountUsernames = { "Liam", "Linus", "Jonahs", "Helena", "Nemo" };
            int[] AccountCodes = { 1234, 4321, 1337, 6789, 2244 };
            string UserUsername;
            int UserCode;
            bool programRun = true;
            bool AttemptsIsNotThree = true;

            while (programRun)
            {
                Console.WriteLine("Välkommen till Bibloteket!\n");
                Thread.Sleep(1000);
                Console.Write("Var vänlig och registrera dig\nAnvändarnamn: ");
                UserUsername = Console.ReadLine();
                Console.Write("PIN-Kod: ");

                AttemptsIsNotThree = true;
                while (AttemptsIsNotThree)
                {
                    int attempts = 0;
                    while (!int.TryParse(Console.ReadLine(), out UserCode))
                    {
                        attempts++;
                        if (attempts == 3)
                        {
                            Console.WriteLine("Du har försökt 3 gånger, programmet startas om!");
                            Console.ReadLine();
                            Console.Clear();
                            AttemptsIsNotThree = false;
                            break;
                        }
                        Console.Write("Du måste skriva ett nummer! Försök igen: ");
                    }
                }
            }
        }        
    }
}
