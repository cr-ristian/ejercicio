using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)

        {
            for (int i = 5; i > 0; i--)//i=5 4 3 2 1|
            {
                Console.Clear();//limpia la console
                Console.Beep(950, 675);
                Console.WriteLine("!!!" + 1 + "!!");
                Thread.Sleep(600);

            }
            //++ = 1+ +=2 = 2 en 2 , i-- =- , -=4
            Console.Write("ingrese la cantidad de notas a regristar: ");
            int cantidad = int.Parse(Console.ReadLine());//cantidad=4
            int aprobados = 0;
            int desaprobados = 0;
            float acumulado = 0;
            for (int i = 0; i < cantidad; i++) //repetitiva= iterativa
            { //i=3 ; 3<3(false) ;

                Console.WriteLine("ingrese nota" + (i + 1) + ":"); //1 2 3
                float nota = float.Parse(Console.ReadLine());//nota=20
                if (nota >= 11.5 & nota <= 20)
                {
                    aprobados++;//aprobados= aprobados+1
                }
                else
                {
                    desaprobados++;
                }
                acumulado += nota;//acumulado = acumulaso
            }
            Console.WriteLine("el N° de aprobados: " + aprobados);
            Console.WriteLine("el N° de aprobados: " + desaprobados);
            Console.WriteLine("el promedio grupal");
            Console.WriteLine("fin algoritmo");
        }
        

        }
}


