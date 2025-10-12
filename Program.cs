namespace Bibloteket
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] AccountUsernames = { "liam", "linus", "jonahs", "helena", "nemo" };
            int[] AccountCodes = { 1234, 4321, 1337, 6789, 2244 };                        
            bool programRun = true;
            bool AttemptsIsNotThree = true;
            bool usernameWrong = true;
            int usernameIndex = -1;

            while (programRun)
            {
                Console.WriteLine("Välkommen till Bibloteket!\n");
                Thread.Sleep(1000);

                usernameWrong = true;
                while (usernameWrong)
                {
                    Console.Write("Var vänlig och skriv in ditt\nAnvändarnamn: ");
                    string usernameInput = Console.ReadLine().ToLower().Trim();
                    for (int i = 0; i < AccountUsernames.Length; i++)
                    {
                        if (usernameInput == AccountUsernames[i])
                        {
                            usernameIndex = i;
                            usernameWrong = false;
                            break;
                        }
                        else if (i >= 4)
                        {
                            Console.WriteLine("Det användarnamnet finns inte, försök igen!");                            
                        }
                    }
                }                
                AttemptsIsNotThree = true;
                int attempts = 0;
                while (AttemptsIsNotThree)
                {
                    Console.Write("Pin-kod: ");
                    int userCode;                                        
                    while (!int.TryParse(Console.ReadLine(), out userCode))
                    {                                               
                        Console.Write("Du måste skriva ett nummer! Försök igen: ");
                    }
                    for (int i = 0; i < 4; i++)
                    {                       
                        if (attempts == 2 && userCode != AccountCodes[usernameIndex])
                        {
                            Console.WriteLine("Du har försökt 3 gånger, programmet startas om!");
                            Console.ReadLine();
                            Console.Clear();
                            AttemptsIsNotThree = false;
                            break;
                        }
                        if (userCode == AccountCodes[usernameIndex])
                        {
                            AttemptsIsNotThree = false;
                            break;
                        }                        
                    }
                    attempts++;
                }
               
                MainMenu();
                int userChoice = ReadInt();
            }
        } 
        static void MainMenu()
        {
            Console.WriteLine("1. Visa böcker\n2. Låna bok\n3. Lämna tillbaka bok\n4. Mina lån\n5. Logga ut");
        }
        static int ReadInt()
        {
            int UserInput;

            while(!int.TryParse(Console.ReadLine(), out UserInput))
            {
                Console.WriteLine("ogiligt val");
            }
            return UserInput;
        }
    }
}
