public class Task4
{
   public static void Main()
   {
       int[] numbers = { 2, 7, 55, 75, 10};
       System.Array.Sort(numbers);
       System.Console.WriteLine("Favorite Numbers in Ascending Order:");
       foreach (int number in numbers)
       {
           System.Console.WriteLine(number);
       }
       //Using Array.Reverse() to reverse the sorted array.
       System.Array.Reverse(numbers);
       System.Console.WriteLine("Favorite Numbers in Descending Order:");
       foreach (int number in numbers)
       {
           System.Console.WriteLine(number);
       }
       // Print the elements of the array using a for loop.
       System.Console.WriteLine("Favorite Numbers printed by For loop:");
       for (int i = 0; i < numbers.Length; i++)
       {
           System.Console.WriteLine(numbers[i]);
       }
       // Finding the index of a specific number in the array using Array.IndexOf().
       int specificNumber = 9;
       int index = System.Array.IndexOf(numbers, specificNumber);


   }
}


