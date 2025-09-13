using System;
using System.Collections.Generic;
using System.Linq;

namespace Parcial_Poe
{
    internal class Ejercicio5
    {
        private enum Dificultad { Facil, Media, Dificil }

        private static readonly Random Rng = new Random();

        // Historial global de intentos (todas las partidas)
        private static readonly List<int> IntentosHistorial = new List<int>();

        // Récord por dificultad (menor cantidad de intentos)
        private static readonly Dictionary<Dificultad, int> RecordPorDificultad = new();

        public static void Run()
        {
            bool otra = true;
            while (otra)
            {
                var dif = ElegirDificultad();
                int max = RangoMaximo(dif);                 // switch expression
                int secreto = Rng.Next(1, max + 1);         // Random.Next

                int intentos = JugarUnaPartida(secreto, max);
                IntentosHistorial.Add(intentos);

                // actualizar récord por dificultad
                if (!RecordPorDificultad.ContainsKey(dif) || intentos < RecordPorDificultad[dif])
                    RecordPorDificultad[dif] = intentos;

                Console.Write("¿Jugar otra vez? (s/n): ");
                otra = (Console.ReadLine() ?? "").Trim().ToLower() == "s";
            }

            MostrarEstadisticasFinales();
        }

        // --- Lógica de juego ---

        private static Dificultad ElegirDificultad()
        {
            Console.WriteLine("\nElija dificultad:");
            Console.WriteLine("1) Fácil  (1–50)");
            Console.WriteLine("2) Media  (1–100)");
            Console.WriteLine("3) Difícil(1–200)");
            Console.Write("Opción: ");

            return (Console.ReadLine() ?? "") switch
            {
                "1" => Dificultad.Facil,
                "3" => Dificultad.Dificil,
                _ => Dificultad.Media
            };
        }

        private static int RangoMaximo(Dificultad dif) => dif switch
        {
            Dificultad.Facil => 50,
            Dificultad.Media => 100,
            Dificultad.Dificil => 200,
            _ => 100
        };

        private static int JugarUnaPartida(int secreto, int max)
        {
            Console.WriteLine($"\nAdivine el número (1–{max}).");
            int intentos = 0;

            while (true)
            {
                intentos++;
                int num = LeerEntero($"Intento #{intentos}: ");

                if (num == secreto)
                {
                    Console.WriteLine($"¡Correcto! Lo lograste en {intentos} intento(s).");
                    return intentos;
                }

                // Pistas según distancia relativa al rango
                int diff = Math.Abs(num - secreto);
                double ratio = diff / (double)max; // qué tan lejos estás, 0..1

                if (num > secreto)
                    Console.WriteLine(ratio > 0.25 ? "Muy alto." : "Alto.");
                else
                    Console.WriteLine(ratio > 0.25 ? "Muy bajo." : "Bajo.");
            }
        }

        // --- Estadísticas ---

        private static void MostrarEstadisticasFinales()
        {
            Console.WriteLine("\n=== Estadísticas ===");

            if (!IntentosHistorial.Any())
            {
                Console.WriteLine("No se jugaron partidas.");
                return;
            }

            Console.WriteLine($"Partidas jugadas: {IntentosHistorial.Count}");
            Console.WriteLine($"Mejor partida (mín. intentos): {IntentosHistorial.Min()}");
            Console.WriteLine($"Promedio de intentos: {IntentosHistorial.Average():F2}");

            if (RecordPorDificultad.Any())
            {
                Console.WriteLine("\nRécord por dificultad:");
                foreach (var kv in RecordPorDificultad.OrderBy(k => k.Key))
                    Console.WriteLine($"- {kv.Key}: {kv.Value} intento(s)");
            }
        }

        // --- Utilidad de entrada ---

        private static int LeerEntero(string msg)
        {
            Console.Write(msg);
            int v; // declarar antes
            while (!int.TryParse(Console.ReadLine(), out v) || v <= 0)
            {
                Console.Write("Ingrese un entero válido (>0): ");
            }
            return v;
        }
    }
}

// --- Preguntas teóricas  Ejercicio 5---
// ¿Qué son las enumeraciones en C# y cuándo usarlas?
// Una enumeración (enum) es un tipo que agrupa un conjunto de constantes con nombre.
// Se usan cuando una variable puede tomar solo valores limitados y definidos, 
// por ejemplo: Dificultad {Facil, Media, Dificil}.
// Ayudan a que el código sea más legible y menos propenso a errores 
// que usar números o strings sueltos.

// ¿Cuál es la diferencia entre switch statement tradicional y switch expression?
// El switch statement es la forma clásica, con "case" y "break" en varias líneas.
// El switch expression es más compacto y moderno, devuelve un valor directamente.
// Ejemplo tradicional:
// switch (op) { case 1: ... break; default: ... break; }
// Ejemplo expression:
// var mensaje = op switch { 1 => "Opción 1", _ => "Inválida" };

