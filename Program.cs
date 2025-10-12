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

            Console.WriteLine("Välkommen till Bibloteket!\n");
            Thread.Sleep(1000);
            Console.Write("Var vänlig och registrera dig\nAnvändarnamn: ");
            UserUsername = Console.ReadLine();
            Console.Write("PIN-Kod: ");
            UserCode = ReadInt();
        }
        static int ReadInt()
        {
            int userInput = -1;

            while (!int.TryParse(Console.ReadLine(), out userInput))
            {
                Console.WriteLine("Du måste skriva in ett nummer!");
            }
            return userInput;
        }
    }
}
