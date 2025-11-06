public class Task3
{
    // Declare and initialize variables of different data types
   public byte i = 254;
   public short j = 32766;
   public int k = 2147483646;
   public long l = 9223372036854775806;
   public double d = 1234567890.1234567;
   public float f = 1234567890.1234567F;
   public char c = 'A';
   public bool b = true;

   public static void Main()
   {
       //convert int value into string
       Task3 p = new Task3();
       string intToString = p.k.ToString();

       //Convert a string "3.14" to a double and store it in a new variable.
       Console.WriteLine(intToString);

       double stringToDouble = Convert.ToDouble("3.14");
       Console.WriteLine(stringToDouble);

       Console.WriteLine(p.i);
       Console.WriteLine(p.j);
       Console.WriteLine(p.k);
       Console.WriteLine(p.l);
       Console.WriteLine(p.d);
       Console.WriteLine(p.f);
       Console.WriteLine(p.c);
       Console.WriteLine(p.b);
   }
}
