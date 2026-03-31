using System;
using System.Diagnostics.Eventing.Reader;

class Program
{
    static void Main()
    {

        System.Console.WriteLine("Choose difficulty level (easy/hard): ");
        string level = System.Console.ReadLine();
        int attemptsLeft;

        if(level=="easy")
        {
            attemptsLeft = 10;
        }
        else if(level=="hard")
        {
            attemptsLeft = 4;
        }
        else
        {
            System.Console.WriteLine($"Invalid Input..Please choose either easy or hard");
            return;
        }

        //string[] words = { "banana", "computer", "programmer", "cherry", "cauliflower", "accessories", 
        //    "phenomenon","Worcestershire" };

        string[] easywords = { "apple", "orange", "box", "cat", "dog", "rabbit", "mouse", "hand", "circle", 
            "square" };
        string[] toughwords = { "xylophone", "abstraction", "polymorphism", "metamorphism", "elderberry", 
            "worcestershire" };

        Random rnd = new Random();

        System.Console.WriteLine("Select difficulty for words: (easy/tough): ");
        string difficulty = System.Console.ReadLine();

        string[] words;

        if(difficulty=="easy")
        {
            words = easywords;
        }
        else
        {
            words = toughwords;
        }
        int randomIndex = rnd.Next(words.Length);
        string wordToGuess = words[randomIndex];

        char[] guessedWord = new char[wordToGuess.Length];

        for(int i=0;i<guessedWord.Length;i++)
        {
            guessedWord[i] = '_';
        }

        //int attemptsLeft = 5;

        bool wordGuessed = false;

        while(!wordGuessed && attemptsLeft > 0)
        {
            System.Console.WriteLine("Please Guess a Letter in the word: ");

            for(int i=0;i<guessedWord.Length;i++)
            {
                System.Console.Write($"{guessedWord[i]} ");
            }
            System.Console.WriteLine();
            System.Console.WriteLine($"Attempts Left: {attemptsLeft}");

            char letter = char.Parse(System.Console.ReadLine());
            bool letterInWord = false;
            for(int i=0;i<wordToGuess.Length;i++)
            {
                if (letter == wordToGuess[i])
                {
                    guessedWord[i] = letter;
                    letterInWord = true;
                }
            }
            if (!letterInWord)
            {
                attemptsLeft--;
            }

            if(new string(guessedWord) == wordToGuess)
            {
                wordGuessed = true;
                System.Console.WriteLine($"Congratulations! You guessed the word {wordToGuess} correctly");
            }
        }
        if (!wordGuessed)
        {
            System.Console.WriteLine($"Sorry, there is no attemts left. THe word was {wordToGuess}");
        }

        System.Console.ReadKey();

    }
}