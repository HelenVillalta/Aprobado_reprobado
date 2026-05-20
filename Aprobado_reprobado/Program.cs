using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aprobado_reprobado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese su nota final:");

            int nota = int.Parse(Console.ReadLine());
            if (nota > 70)
            {
                Console.WriteLine("Estás aprobado, bien hecho c:");
            }
            else if (nota == 70)
            {
                Console.WriteLine("Pasaste de panzaso :o");
            }
            else
            {
                Console.WriteLine("Estás reprobado, preocúpate :o");
            }
        }
    }
}
