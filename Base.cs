using System;
using static System.Console;
namespace blolok_club
{
    internal class Base
    {
       

      
       

        public virtual void  Display() { }
        public static void wrong() { Console.WriteLine("Wrong number try agin"); }
        public static void check(out int a)
        {
            while (true)
            {
                 if (int.TryParse(ReadLine(), out a)) break;
               wrong();
            }
           

        }
        public static void check(out float a)
        {
            while (true)
            {
                if (float.TryParse(ReadLine(), out a)) break;
                wrong() ;
            }
        }
    }
}
