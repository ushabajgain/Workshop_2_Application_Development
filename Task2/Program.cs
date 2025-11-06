public class Circle
{
   // Pi constant
   public const float pi = 3.14F;
   public int radius;

   public Circle(int radius)
   {
       this.radius = radius;
   }
   public float CalculateArea()
   {
       return pi * radius * radius;
   }
   public float CalculatePerimater()
   {
       return 2 * pi * radius;
   }
}


public class Program
{
   public static void Main()
   {
       Circle circle = new Circle(6);
    
       System.Console.WriteLine("Area: " + circle.CalculateArea());
       System.Console.WriteLine("Perimeter: " + circle.CalculatePerimater());
   }

}