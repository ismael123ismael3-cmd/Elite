namespace Calculadora
{
    public class Program
    {
        static void Main(string[] args)
        {
         Console.WriteLine("CALCULADORA");
         double a;
         double b;
         Console.WriteLine("ingrese un valor para a");
         a = double.Parse(Console.ReadLine());
         Console.WriteLine("ingrese un valor para b");
         b = double.Parse(Console.ReadLine());


            Console.WriteLine("ingrese una opcion");
            Console.WriteLine("1.- Suma");
            Console.WriteLine("2.- Resta");
            Console.WriteLine("3.- Multiplicacion");
            Console.WriteLine("4.- Division");

            double resultado = double.Parse(Console.ReadLine());


            if (resultado == 1)
        { 
           Console.WriteLine("la suma es " + (a + b));
        }

         else if (resultado == 2)
            {
                Console.WriteLine("la resta es " + (a - b));

            }
         else if (resultado == 3)
            {
                Console.WriteLine("la multiplicacion es " + (a * b));

            }
         else
            {
                Console.WriteLine(" la divison es " + (a / b));

            }





        }
    }
}