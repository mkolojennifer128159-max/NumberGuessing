using System;

class GuessGame
{
    static void Main()
    {
        Random rand = new Random();
        int number = rand.Next(1, 101);
        int guess = 0;

        Console.WriteLine("Guess the number between 1 and 100");

        while (guess != number)
        {
            Console.Write("Enter guess: ");
            guess = int.Parse(Console.ReadLine());

            if (guess > number)
                Console.WriteLine("Too high!");
            else if (guess < number)
                Console.WriteLine("Too low!");
            else
                Console.WriteLine("Correct! 🎉");
        }
    }
}