using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Parcial_Poe
{
    internal class Ejercicio4
    {
        public static void Run()
        {
            Console.WriteLine("=== Analizador de texto ===");
            string texto = Console.ReadLine() ?? "";

            // 1) Caracteres
            int conEspacios = texto.Length;
            // Uso de Regex para quitar espacios en blanco
            int sinEspacios = Regex.Replace(texto, @"\s+", "").Length;

            // 2) Palabras (solo letras Unicode)
            var mPalabras = Regex.Matches(texto, @"\p{L}+");
            string[] palabras = mPalabras.Cast<Match>().Select(m => m.Value).ToArray();
            int totalPalabras = palabras.Length;

            // 3) Oraciones (terminadas en . ! ?)
            int totalOraciones = Regex.Matches(texto, @"[^.!?]+[.!?]").Count;

            // 4) Palabra más larga y más corta (LINQ)
            string palabraLarga = palabras.OrderByDescending(p => p.Length).FirstOrDefault() ?? "";
            string palabraCorta = palabras.OrderBy(p => p.Length).FirstOrDefault() ?? "";

            // 5) Frecuencia de vocales (a, e, i, o, u) usando ToLower
            var freqVocal = new Dictionary<char, int> { ['a'] = 0, ['e'] = 0, ['i'] = 0, ['o'] = 0, ['u'] = 0 };
            foreach (char c in texto.ToLower())
                if (freqVocal.ContainsKey(c)) freqVocal[c]++;

            // 6) Conteo por inicial (agrupando por inicial en MAYÚSCULA para mostrar ToUpper)
            var conteoInicial = palabras
                .Where(p => p.Length > 0)
                .GroupBy(p => char.ToUpper(p[0]))
                .OrderBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()}");

            // --- Resultados ---
            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Caracteres (con espacios): {conEspacios}");
            Console.WriteLine($"Caracteres (sin espacios): {sinEspacios}");
            Console.WriteLine($"Palabras: {totalPalabras}");
            Console.WriteLine($"Oraciones: {totalOraciones}");
            Console.WriteLine($"Más larga: {palabraLarga}");
            Console.WriteLine($"Más corta: {palabraCorta}");

            Console.WriteLine("\nFrecuencia de vocales:");
            foreach (var kv in freqVocal) Console.WriteLine($"{kv.Key}: {kv.Value}");

            Console.WriteLine("\nConteo por inicial:");
            foreach (var item in conteoInicial) Console.WriteLine(item);
        }
    }
}
/*
========================================================
PREGUNTAS TEÓRICAS – EJERCICIO 4
========================================================

1) ¿Cuál es la diferencia entre tipos por valor y tipos por referencia?
   - Tipos por valor: guardan directamente el dato en memoria.
     Ejemplo: int, double, bool.
     Cuando se asignan a otra variable, se copia el valor.
   - Tipos por referencia: guardan una dirección hacia el dato real.
     Ejemplo: string, arrays, clases.
     Cuando se asignan, ambas variables apuntan al mismo objeto en memoria.

2) ¿Por qué usar decimal para precios en lugar de double?
   - decimal tiene mayor precisión para cálculos financieros.
   - double usa aproximaciones en coma flotante y puede generar errores
     de redondeo (ej: 0.1 + 0.2 ≠ 0.3 exacto).
   - Por eso decimal es más confiable en dinero.

3) ¿Qué sucede en memoria cuando se crea un array de 1000 elementos?
   - Se reserva un bloque continuo de memoria capaz de guardar esos 1000 elementos.
   - Cada posición se inicializa con su valor por defecto:
        int[] → 0
        bool[] → false
        objetos[] → null

4) ¿Cuándo se libera la memoria ocupada por las variables locales?
   - Cuando finaliza el método o bloque donde fueron creadas.
   - El recolector de basura (GC) libera la memoria automáticamente
     si ya no hay referencias al objeto.
*/
