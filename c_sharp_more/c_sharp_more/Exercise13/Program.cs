using System;
using System.Runtime.Serialization.Formatters;

class Program
{
    static void Main()
    {
        System.Console.WriteLine("PASSWORD GENERATOR PROGRAM");
        System.Console.WriteLine("How much length you want to keep for your password: ");
        int passwordLength = int.Parse(System.Console.ReadLine());
        string password = "";
        string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0" +
            "123456789!@#$%^&*()_-+=|{}[]'<.>,?/`~:;";
        Random random = new Random();

        for(int i = 0; i < passwordLength; i++)
        {
            password += validChars[random.Next(validChars.Length)];
        }
        System.Console.WriteLine($"Your generated password is:{password}");

        System.Console.ReadKey();

    }
}