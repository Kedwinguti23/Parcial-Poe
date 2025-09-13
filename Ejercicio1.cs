
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Parcial_Poe
{
    internal class Ejercicio1
    {
        public static void Run()   
        {
            Console.WriteLine("Calculadora de Promedio (0–100)");

            int n = LeerEnteroPositivo("¿Cuántas calificaciones ingresará? ");
            double[] notas = new double[n];

            for (int i = 0; i < n; i++)
                notas[i] = LeerNota($"Nota #{i + 1}: ");

            double suma = 0;
            double max = notas[0];
            double min = notas[0];

            for (int i = 0; i < n; i++)
            {
                double x = notas[i];
                suma += x;
                if (x > max) max = x;
                if (x < min) min = x;
            }

            double promedio = suma / n;

            Console.WriteLine("\nResultados:");
            Console.WriteLine($"Promedio: {promedio:F2}");
            Console.WriteLine($"Mayor: {max}");
            Console.WriteLine($"Menor: {min}");
            Console.WriteLine(promedio >= 7 ? "Aprobado" : "Reprobado");
        }

        private static int LeerEnteroPositivo(string msg)
        {
            int v;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out v) || v <= 0)
                Console.Write("Ingrese un entero > 0: ");
            return v;
        }

        private static double LeerNota(string msg)
        {
            double v;
            Console.Write(msg);
            while (!double.TryParse(Console.ReadLine(), out v) || v < 0 || v > 100)
                Console.Write("Ingrese un número entre 0 y 100: ");
            return v;
        }
    }
}



/*
========================================================
PREGUNTA: Explique la diferencia entre int.Parse( ), 
int.TryParse( ) y TryParse( ) ¿Cuál es más recomendable 
usar para validar entrada del usuario y por qué?
========================================================

1) int.Parse()
   - Convierte un string a entero.
   - Si el valor no es válido (ej: "hola"), lanza una excepción y el programa se rompe.
   - Ejemplo:
        int numero = int.Parse("123");   // OK → numero = 123
        int invalido = int.Parse("hola"); // ERROR → FormatException

2) int.TryParse()
   - Intenta convertir un string a entero.
   - Devuelve true si la conversión fue exitosa y guarda el valor en la variable "out".
   - Devuelve false si no pudo convertir, sin lanzar error (el programa no se detiene).
   - Ejemplo:
        bool ok = int.TryParse("456", out int resultado);  
        // ok = true, resultado = 456

        bool fallo = int.TryParse("hola", out int error);
        // fallo = false, error = 0 (valor por defecto)

3) TryParse() en general
   - Es el mismo método pero disponible en otros tipos de datos 
     (double.TryParse, decimal.TryParse, DateTime.TryParse, etc.).
   - Se usa para validar conversiones de cualquier tipo evitando errores.

--------------------------------------------------------
¿Cuál usar para validar entrada del usuario?
- Lo más recomendable es usar TryParse(), porque:
    * Evita que el programa se caiga con excepciones.
    * Permite verificar si el dato ingresado es correcto.
    * Devuelve un valor booleano que se puede usar en condiciones.

Ejemplo típico de validación con TryParse:
--------------------------------------------------------
Console.Write("Ingrese un número: ");
string entrada = Console.ReadLine();

if (int.TryParse(entrada, out int numero))
{
    Console.WriteLine($"Número válido: {numero}");
}
else
{
    Console.WriteLine("Entrada inválida, ingrese un entero.");
}
*/
