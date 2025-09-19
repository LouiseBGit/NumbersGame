using System.IO.Pipes;
using System.Xml.Linq;

namespace NumbersGame
{
    //Louise Bladh, SUT25
    internal class Program
    {
        static void Main(string[] args)
        {
            //Make a list that can storage tries in winning rounds
            List<int> game = new List<int>(10);
            //Welcomes the user 
            Console.WriteLine("Välkommen! Jag tänker på ett nummer. Kan du gissa vilket? Du får fem försök.");
            //Creates a while-loop that continues as long as the user chooses to use the program.
            while (true)
            {
                //Prints out a menu that receives the user's response
                Console.WriteLine("Meny:");
                Console.WriteLine("Tryck S för att spela spelet");
                Console.WriteLine("Tryck H för att visa ditt highscore");
                Console.WriteLine("Tryck E för att avsluta programmet");
                string? answer = Console.ReadLine();
                
                
                //Clearing the console
                Console.Clear();
                
                //Make an if-statement for each menu option
                if (answer == "S" || answer == "s")
                {
                    //Make a random number between 1-20
                    Random randomnumber = new Random();
                    int randomNr = randomnumber.Next(1, 21);
                    //Creates a variable for the user's guess, a counter for the number of guesses, and how many attempts the user has left.
                    int guess;
                    int counter = 1;
                    int count = 4;

                    //do while-loop for the game, with different scenarios. As long as guess are wrong and counter have not been reatch 5 tryes
                    do
                    {
                        Console.WriteLine("Varsågod att gissa:");
                        //error message if the user use wrong format and save the right response in a variable
                        bool ok = int.TryParse(Console.ReadLine(), out guess);
                        if (!ok)
                        {
                            Console.WriteLine("Ange enbart siffror tack!");
                            continue;
                        }

                        //saves the calculation from Math.Abs (the value between guess and randomnumber)
                        int diff = Math.Abs(guess - randomNr);
                        //If-statement for different scenarios
                        //If guess are same as randomnumber
                        if (guess == randomNr)
                        {
                            Console.WriteLine("Wohoo! Du gjorde det! Rätt svar var " + randomNr + "!");
                            Console.WriteLine("Du klarade det på " + counter + " försök!");
                            Console.WriteLine("Tryck enter för att komma till menyn...");
                            game.Add(counter);
                        }
                        //if user has not found the right answer
                        else if (counter > 4)
                        {
                            Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök! Rätt svar var: " + randomNr);
                            Console.WriteLine("Tryck enter för att komma till menyn...");
                        }
                        //message if guessnumber are lower than 1 or over 20
                        else if (guess == 0 || guess > 20)
                        {
                            Console.WriteLine("Du får bara gissa på ett nummer mellan 1-20!");
                        }
                        //if guess are to low
                        else if (guess < randomNr)
                        {
                            Console.WriteLine("Tyvärr, du gissade för lågt!");
                            Console.WriteLine("Du har nu " + count + " gissningar kvar...");
                            //gives a message to tell the user he is close (5 numbers from the right answer)
                            if (diff <= 5)
                            {
                                Console.WriteLine("Nu är du nära..!");
                            }
                        }
                        //if guess are to high
                        else
                        {
                            Console.WriteLine("Tyvärr, du gissade för högt!");
                            Console.WriteLine("Du har nu " + count + " gissningar kvar...");
                            //gives a message to tell the user he is close (5 numbers from the right answer)
                            if (diff <= 5)
                            {
                                Console.WriteLine("Nu är du nära..!");
                            }
                        }
                        //count up  
                        counter++;
                        //count down
                        count--;


                    } while (guess != randomNr && counter <= 5);
                }
                else if (answer == "H" || answer == "h")
                {
                    //Anropar metoden för att skriva ut listan
                    highscore(game);

                }
                else if (answer == "E" || answer == "e")
                {
                    Console.Clear();
                    Console.WriteLine("Tack för att du spelade! Ha en fin dag!");
                    //so that the console doesn't close
                    Console.ReadKey();
                    //break, to stop the while-loop
                    break;
                } 
                //vid fel inmatningen 
                else
                {
                    Console.WriteLine("Vänligen ange något av menyvalen, Tack!");
                }
                //so that the console does not close
                Console.ReadKey();

            }

            //method for highscore that wrotes out the list with a loop and calculates the best round
            static void highscore(List<int> game)
            {
                Console.Clear();
                //error message, if the List is empty
                if (game.Count == 0)
                {
                    Console.WriteLine("Du har tyvärr inte någon vinst registrerad...");
                    Console.WriteLine("Tryck enter för att komma till menyn");
                }
                else
                {
                    //prints out all completed registered rounds
                    foreach (int item in game)
                    {
                        Console.WriteLine(item + " försök!");
                    }
                    //takes out lowest number from the List and print it
                    int best = game.Min();
                    Console.WriteLine("Din bästa omgång slutade på " + best + " försök! Bra jobbat!");
                    Console.WriteLine("Tryck enter för att komma till menyn");
                }
            }
        }
    }
}
