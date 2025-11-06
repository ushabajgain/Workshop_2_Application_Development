using System;
using System.Collections.Generic;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating a List<string> containing the names of 3 favorite fruits

            List<string> fruits = new List<string>() { "Mango", "Apple", "Banana" };

            // Adding a new fruit to the list
            fruits.Add("Orange");

            // Removing one fruit from the list
            fruits.Remove("Banana");

            // Print all fruits in the list using a foreach loop
            Console.WriteLine("List of Fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"- {fruit}");
            }

            Console.WriteLine();

           
            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>()
            {
                { 1, "Mango" },
                { 2, "Orange" },
                { 3, "Apple" }
            };

            // Adding a new entry to the dictionary
            fruitDictionary.Add(4, "Grapes");

            // Printing all key-value pairs
            Console.WriteLine("Fruit Dictionary:");
            foreach (KeyValuePair<int, string> kvp in fruitDictionary)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
            }
        }
    }
}