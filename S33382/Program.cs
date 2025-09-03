using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S33382
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //pedir codigo , nombres ,estatura, edad
            //de un alumno y moostrarlo en pantalla
            //ademas mostrar en que año nacio

            // ENTRADA (definir las variables)

           string codigo;  //N000123123 a-z o numeros "#!"#
           string nombres; // "Juan Perez"
           int edad;             // 20
           float estatura;      //1.75
           int anioNacimiento;
            //float 6 - 9 decimailes desde el punto 23123.123456789
            //double 15 - 17 decimales desde el punto 23123123123123.12345678901234567
            //decimal 28 - 29 decimales desde el punto 2312312312312312312312312312.1234567890123456789012345678 

            //PROCESO (logica)
            Console.WriteLine("Ingrese su codigo: ");
            codigo= Console.ReadLine();
            Console.WriteLine("Ingrese su nombres: ");
            nombres = Console.ReadLine();
            Console.WriteLine("Ingrese su edad: ");
            edad =int.Parse(Console.ReadLine());// 20
            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());// 20

            anioNacimiento = 2025 - edad;
            //SALIDA (imprimir el resultado)
            Console.WriteLine("Bienvenido!");
            Console.Beep(600,300);
            Console.Beep(1200, 600);
            Console.Beep(700, 300);
            Console.WriteLine(nombres +": tu edad es: "+edad);
            Console.WriteLine("tu naciste en el año: " + anioNacimiento);

         
        }
    }
}
