// See https://aka.ms/new-console-template for more information
using SWE201_245060021;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        string petName = "WraithDog";
        int petAge = 3;
        string petBreed = "Husky";

        Pet p1 = new Pet();
        Pet p2 = new Pet(petName, petAge, petBreed);

        p2.CelebrateBirthday();
        p2.Bark();
        p1.Bark();

        Console.WriteLine(p1);
        Console.WriteLine(p2);
    }
}

