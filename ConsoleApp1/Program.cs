using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
            comparacion obcomp = new comparacion();
            obcomp.leerDatos();
            obcomp.mostrarDatos();

        }

        public class comparacion
        { 
            public string nombre { get; set; }
            public int edad { get; set; }
            public double peso { get; set; }
            public int añodeNacimiento { get; set; }

            //Constructor
            public comparacion() { }

            public void leerDatos()
            {
                Console.WriteLine("Ingrese su nombre:");
                nombre = Console.ReadLine();

                Console.WriteLine("Ingrese su edad:");
                edad = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingrese su peso:");
                peso = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Ingresa tu año de nacimiento:");
                añodeNacimiento = Convert.ToInt32(Console.ReadLine());
            }

            public void mostrarDatos()
            {

                Console.WriteLine($"Hola {nombre}, tienes {edad} años, naciste en {añodeNacimiento} y tu peso es de {peso} kg");
            }


        }
    }
}
