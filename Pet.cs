using System;
using System.Collections.Generic;
using System.Text;

namespace SWE201_245060021
{
    public class Pet
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Breed { get; set; }

        public Pet()
        {
            Name = "Unknown";
            Age = 0;
            Breed = "Unknown";
        }

        public Pet(string name, int age, string breed)
        {
            Name = name;
            Age = age;
            Breed = breed;
        }

        public void Bark()
        {
            if (Breed.ToLower().Contains("husky"))
            {
                Console.WriteLine(Name + " howls: Awoooo!");
            }
            else if (Breed.ToLower().Contains("chihuahua"))
            {
                Console.WriteLine(Name + " yaps: yap yap yap!!");
            }
            else
            {
                Console.WriteLine(Name + " barks: Woof!");
            }
        }

        public void CelebrateBirthday()
        {
            Age++;
        }

        public override string ToString()
        {
            return "Pet Name: " + Name + ", Age: " + Age + ", Breed: " + Breed;
        }

    }
}
