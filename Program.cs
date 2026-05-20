using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace DiceRollGame
{
    public class Dice
    {

        public int DiceRoll()
        {
            Random rand = new Random();
            int randomNumber = rand.Next(1, 7);

            return randomNumber;
        }
    }

    public class User
    {
        public int GuessTheNumber()
        {

            while (true)
            {
                Console.WriteLine("Guess a number: ");
                string userGuess = Console.ReadLine();

                if (int.TryParse(userGuess, out int userGuessInt))
                {
                    return userGuessInt;
                }

                Console.WriteLine("Incorrect. Try again");

            }


        }
    }

    public class GamePlay
    {
        public void Chances()
        {
            User guess = new User();
            Dice generatedNumber = new Dice();
            int generatedNumberResult = generatedNumber.DiceRoll();

            int tries = 0;

            while (tries < 3)
            {
                int guessResult = guess.GuessTheNumber();

                if (guessResult == generatedNumberResult)
                {
                    Console.WriteLine("You win!");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("Wrong number");
                    tries++;
                }
            }

            if (tries == 3)
            {
                Console.WriteLine("You lose");
            }
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            GamePlay game = new GamePlay();
            game.Chances();
        }
    }

}
