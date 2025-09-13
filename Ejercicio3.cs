using System;
using System.Text;

namespace Parcial_Poe
{
    internal class Ejercicio3
    {
        // Arrays estáticos de palabras
        private static readonly string[] Unidades = { "", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve" };
        private static readonly string[] Decenas = { "", "diez", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa" };
        private static readonly string[] Centenas = { "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos" };
        private static readonly string[] Especiales = { "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve" };

        public static void Run()
        {
            int numero;

            do
            {
                Console.Write("Ingrese un número (1–999) o 0 para salir: ");

                while (!int.TryParse(Console.ReadLine(), out numero) || numero < 0 || numero > 999)
                    Console.Write("Valor inválido. Ingrese 0 o un número entre 1 y 999: ");

                if (numero == 0) break;

                string palabras = Convertir(numero);
                Console.WriteLine($"{numero} = \"{palabras}\"");

            } while (true);
        }

        private static string Convertir(int n)
        {
            if (n == 100) return "cien"; // centena exacta especial

            // Algoritmo de separación
            int centena = n / 100;
            int resto = n % 100;
            int decena = resto / 10;
            int unidad = resto % 10;

            var sb = new StringBuilder();

            // Centenas
            if (centena > 0) sb.Append(Centenas[centena]).Append(resto > 0 ? " " : "");

            // 10–19
            if (resto >= 10 && resto < 20)
            {
                sb.Append(Especiales[resto - 10]);
            }
            // 20–29
            else if (resto >= 20 && resto < 30)
            {
                // veinti + unidad (sin “y”)
                sb.Append("veinti").Append(Unidades[unidad]);
            }
            // 30–99
            else
            {
                if (decena > 0)
                {
                    sb.Append(Decenas[decena]);
                    if (unidad > 0) sb.Append(" y ").Append(Unidades[unidad]);
                }
                else
                {
                    // 1–9
                    sb.Append(Unidades[unidad]);
                }
            }

            return sb.ToString().Trim();
        }
    }
}
/*
========================================================
PREGUNTAS TEÓRICAS – EJERCICIO 3 (Conversor de números)
========================================================

1) ¿Cómo funciona el operador módulo en C#?
   - El operador % devuelve el resto de una división entera.
   - Ejemplo: 17 % 5 = 2, porque 5 cabe 3 veces en 17 y sobra 2.
   - Es muy útil cuando necesitamos el residuo de una operación.

2) ¿Por qué es útil para separar unidades, decenas y centenas?
   - Con / y % podemos descomponer un número en sus partes.
   - Ejemplo:
        int numero = 157;
        int centena = numero / 100; // 1
        int resto = numero % 100;   // 57
        int decena = resto / 10;    // 5
        int unidad = resto % 10;    // 7
   - Así podemos saber exactamente cada dígito.

3) Algoritmo usado para convertir 157 a "ciento cincuenta y siete":
   - Paso 1: Separar cifras → 1 centena, 5 decenas, 7 unidades.
   - Paso 2: Buscar palabras → centenas[1] = "ciento", decenas[5] = "cincuenta", unidades[7] = "siete".
   - Paso 3: Construir frase → "ciento" + "cincuenta" + "y siete".
   - Resultado final → "ciento cincuenta y siete".

4) ¿Qué otros problemas se pueden resolver usando aritmética modular?
   - Verificar si un número es par o impar (n % 2 == 0).
   - Calcular dígitos individuales de un número.
   - Ciclos repetitivos, como calcular el día de la semana a partir de una fecha.
   - Problemas de divisibilidad (ej: múltiplos de 3, 5, etc.).
   - Operaciones en relojes (ej: 15 horas % 12 = 3 → formato de 12h).
*/
