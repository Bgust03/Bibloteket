namespace Bibloteket
{
    internal class Program
    {
        static string[] books = { "Lucia är död", "Kvinnorna", "Artens överlevnad", "Hon som blev kvar", "Vargars lek" };
        static int[] amountOfBooks = { 11, 9, 7, 3, 13 };
        static string[] borrowedBooks = new string[5];
        static void Main(string[] args)
        {
            string[] AccountUsernames = { "liam", "linus", "jonahs", "helena", "nemo" };
            int[] AccountCodes = { 1234, 4321, 1337, 6789, 2244 };
            bool programRun = true;
            bool AttemptsIsNotThree = true;
            bool usernameWrong = true;
            int usernameIndex = -1;
            bool MainMenuRun = true;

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
                            Console.WriteLine("Du har försökt 3 gånger, programmet avslutas");                            
                            AttemptsIsNotThree = false;
                            MainMenuRun = false;
                            programRun = false;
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


                while (MainMenuRun)
                {
                    Console.WriteLine();
                    MainMenu();
                    int userChoice = ReadInt();
                    SwitchMenu(userChoice);
                }
            }
        } 
        static void MainMenu()
        {
            Console.WriteLine("1. Visa böcker\n2. Låna bok\n3. Lämna tillbaka bok\n4. Mina lån\n5. Logga ut");
        }
        static void SwitchMenu(int userChoice)
        {
            switch(userChoice)
            {
                case 1:
                    ShowBooks();
                    break;
                case 2:
                    BorrowBook();
                    break;
                case 3:
                    // Lämna tillbaka bok
                    break;
                case 4:
                    // Mina lån
                    break;
                case 5:
                    // Logga ut
                    break;
            }
        }
        static void ShowBooks()
        {
            int i = 0;

            foreach (string book in books)
            {
                Console.WriteLine($"{i}: {book} | Amount left: {amountOfBooks[i]}");
                i++;
            }
        }
        static void BorrowBook()
        {            
            
            Console.Write("Vilken bok vill du låna? Ange bokens nummer:");
            int userChoice = ReadInt() - 1;
            Console.WriteLine(userChoice);
            
            if (amountOfBooks[userChoice] < 1)
            {
                Console.WriteLine("Det finns inga fler exemplar av den boken");
            }
            else
            {
                if (borrowedBooks[userChoice] == null)
                {
                    amountOfBooks[userChoice] = amountOfBooks[userChoice];
                    borrowedBooks[userChoice] = books[userChoice];
                    Console.WriteLine($"Du lånar nu boken {books[userChoice]}");
                }
                else
                {
                    Console.WriteLine("Du lånar redan den boken!");
                }
                                
            }
            
            
        }
        static int ReadInt()
        {
            int userInput;
            while (true)
            {
                while (!int.TryParse(Console.ReadLine(), out userInput))
                {
                    Console.WriteLine("ogiligt val");
                }
                if (userInput > 5 || userInput < 1)
                {
                    Console.WriteLine("ogiltigt val");
                }
                else
                {
                    return userInput;                   
                }
            }            
        }
    }
}
