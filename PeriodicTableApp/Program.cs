using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<int, (string Name, string Type)> elements = new Dictionary<int, (string, string)>()
        {
            {1, ("Hydrogen", "Non-metal")},
            {2, ("Helium", "Noble Gas")},
            {3, ("Lithium", "Alkali Metal")},
            {4, ("Beryllium", "Alkaline Earth Metal")},
            {5, ("Boron", "Metalloid")},
            {6, ("Carbon", "Non-metal")},
            {7, ("Nitrogen", "Non-metal")},
            {8, ("Oxygen", "Non-metal")},
            {9, ("Fluorine", "Halogen")},
            {10, ("Neon", "Noble Gas")},
            {11, ("Sodium", "Alkali Metal")},
            {12, ("Magnesium", "Alkaline Earth Metal")},
            {13, ("Aluminium", "Metal")},
            {14, ("Silicon", "Metalloid")},
            {15, ("Phosphorus", "Non-metal")},
            {16, ("Sulfur", "Non-metal")},
            {17, ("Chlorine", "Halogen")},
            {18, ("Argon", "Noble Gas")},
            {19, ("Potassium", "Alkali Metal")},
            {20, ("Calcium", "Alkaline Earth Metal")},
            {21, ("Scandium", "Transition Metal")},
            {22, ("Titanium", "Transition Metal")},
            {23, ("Vanadium", "Transition Metal")},
            {24, ("Chromium", "Transition Metal")},
            {25, ("Manganese", "Transition Metal")},
            {26, ("Iron", "Transition Metal")},
            {27, ("Cobalt", "Transition Metal")},
            {28, ("Nickel", "Transition Metal")},
            {29, ("Copper", "Transition Metal")},
            {30, ("Zinc", "Transition Metal")}
        };

        char choice = 'y';

        while(choice == 'y' || choice == 'Y')
        {
            Console.Write("Provide atomic number of the element: ");
            int num = int.Parse(Console.ReadLine());

            if(elements.ContainsKey(num))
            {
                Console.WriteLine($"Atomic Number: {num}");
                Console.WriteLine($"Name: {elements[num].Name}");
                Console.WriteLine($"Class: {elements[num].Type}");
            }
            else
            {
                Console.WriteLine("Element not found (only 1–30 supported).");
            }

            Console.Write("Do you want to know more elements [y/n]? ");
            choice = Console.ReadLine()[0];
        }

        Console.WriteLine("Thanks!");
    }
}