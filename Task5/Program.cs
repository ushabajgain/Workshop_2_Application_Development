namespace Task5
{
   internal class Program
   {
       static void Main(string[] args)
       {
        // Create a DateTime variable representing your birthdate
        DateTime birthDate = new DateTime(2005, 7, 30);

        // Create another DateTime variable representing the current date and time
        DateTime currentDate = DateTime.Now;

        // Convert total days to years (approximate)
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.TotalDays / 365.25); 

           // Print the birthdate, current date, and age
           Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
           Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
           Console.WriteLine("Your Age: " + ageInYears + " years");

           // Add 10 days to the birthdate
           DateTime newDate = birthDate.AddDays(10);
           Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
       }
   }
}