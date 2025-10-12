namespace Bibloteket
{
    internal class Program
    {
        static string[] books = { "Lucia är död", "Kvinnorna", "Artens överlevnad", "Hon som blev kvar", "Vargars lek" };
        static int[] amountOfBooks = { 11, 9, 7, 8, 13 };
        static string[] borrowedBooksNames = { " ", " ", " ", " ", " " };
        static int[] borrowedBooksAmount = { 0, 0, 0, 0, 0};
        static bool mainMenuRun = true;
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
                mainMenuRun = true;
                Console.WriteLine("Välkommen till Bibloteket!\n");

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
                            mainMenuRun = false;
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


                while (mainMenuRun)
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
                    GiveBackBook();
                    break;
                case 4:
                    BorrowedBooks();
                    break;
                case 5:
                    mainMenuRun = false;
                    break;
                    
                    
            }
        }
        static void ShowBooks()
        {
            for (int i = 0; i < amountOfBooks.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {books[i]} | Antal kvar: {amountOfBooks[i] - borrowedBooksAmount[i]}");
            }
        }
        static void BorrowBook()
        {            
            
            Console.Write("Vilken bok vill du låna? Ange bokens nummer:");
            int userChoice = ReadInt() - 1;
            
            if (amountOfBooks[userChoice] < 1)
            {
                Console.WriteLine("Det finns inga fler exemplar av den boken");
            }
            else
            {                
                borrowedBooksAmount[userChoice] = borrowedBooksAmount[userChoice] + 1;
                borrowedBooksNames[userChoice] = books[userChoice];
                Console.WriteLine($"Du lånar nu boken \"{books[userChoice]}\"");                                                
            }
            
            
        }
        static void GiveBackBook()
        {
            Console.WriteLine("Just nu har du lånat dessa böcker:\n");
            for (int i = 0; i < books.Length; i++)
            {
                if (borrowedBooksNames[i] == " ")
                {

                }
                else
                {                   
                    Console.WriteLine($"{borrowedBooksAmount[i]} stycken \"{books[i]}\"");
                }
            }            
            
            Console.Write("Vilken bok vill du lämna tillbaka? Ange bokens nummer:");
            int userChoice = ReadInt() - 1;

            if (borrowedBooksAmount[userChoice] == 0)
            {
                Console.WriteLine($"Du har inga mer exemplar av \"{books[userChoice]}\" kvar");
            }
            else
            {
                borrowedBooksAmount[userChoice] = borrowedBooksAmount[userChoice] - 1;
                if (borrowedBooksAmount[userChoice] == 0)
                {
                    borrowedBooksNames[userChoice] = borrowedBooksNames[userChoice] = " ";
                }                
                Console.WriteLine($"Du har nu lämnat tillbaka boken \"{books[userChoice]}\"");
            }
        }
        static void BorrowedBooks()
        {
            int prints = 0;
            for (int i = 0; i < books.Length; i++)
            {                
                if (borrowedBooksNames[i] == " ")
                {

                }
                else
                {
                    Console.WriteLine($"{borrowedBooksAmount[i]} stycken \"{books[i]}\"");
                    prints++;
                }
                if (prints == 0 && i == 4)
                {
                    Console.WriteLine("Du har inga lånade böcker just nu!");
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
