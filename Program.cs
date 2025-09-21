namespace Numbersgame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                // Greet the user
                Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");

                // Create a instance of Random to ranomize a number
                Random random = new Random();
                // Randomize a number between 1 and 20
                int number = random.Next(1, 21);
                // Variable to hold the number of attempts
                int attempts = 0;
                // Bool to keep track if the user guessed correctly
                bool guessedCorrectly = false;  

                //Programloop
                while (attempts < 5 && !guessedCorrectly)
                {
                    Console.Write("Gissa ett tal mellan 1 och 20: ");
                    string? input = Console.ReadLine();

                    //check if input is a valid number
                    if (int.TryParse(input, out int guess))
                    {
                        // Increase the number of attempts
                        attempts++;
                        //Check if the guess was correct
                        guessedCorrectly = CheckGuess(guess, number);

                        // If the guess was incorrect give feedback
                        if (!guessedCorrectly)
                        {
                            if (guess < number)
                                Console.WriteLine("Tyvärr, du gissade för lågt!");
                            else
                                Console.WriteLine("Tyvärr, du gissade för högt!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Det var inte ett giltigt tal. Försök igen.");
                    }
                }

                //If user didnt get "it" after 5 attempts
                if (!guessedCorrectly)
                {
                    //scold em'!
                    Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
                }
            }

            //Method for the guess check
            static bool CheckGuess(int guess, int number)
            {
                if (guess == number)
                {
                    Console.WriteLine("Wohoo! Du klarade det!");
                    return true;  //Guess was Correct
                }
                return false;  //Guess was not correct
            }
        }

    }

}
