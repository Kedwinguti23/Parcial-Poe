
using System;
using System.Collections.Generic;

namespace Parcial_Poe
{
    internal class Program
    {
        // Mapa opción → acción
        private static readonly Dictionary<string, Action> Ejercicios = new()
        {
            ["1"] = Ejercicio1.Run,
            ["2"] = Ejercicio2.Run,
            ["3"] = Ejercicio3.Run,
            ["4"] = Ejercicio4.Run,
            ["5"] = Ejercicio5.Run
        };

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                MostrarMenu();

                Console.Write("Opción: ");
                string opcion = (Console.ReadLine() ?? "").Trim();

                // Salir
                if (opcion == "0" || opcion.Equals("salir", StringComparison.OrdinalIgnoreCase))
                    break;

                // Validar opción
                if (!Ejercicios.TryGetValue(opcion, out var accion))
                {
                    Console.WriteLine("Opción no válida.");
                    Pausa();
                    continue;
                }

                // Confirmación (para “cancelar”  en caso de darse un error de dedo)
                Console.Write($"Seleccionaste el Ejercicio {opcion}. ¿Confirmar? (s/n): ");
                string confirma = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (confirma != "s")
                {
                    Console.WriteLine("Acción cancelada.");
                    Pausa();
                    continue;
                }

                // Ejecutar ejercicio de forma segura
                Console.Clear();
                try
                {
                    accion();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nOcurrió un error durante la ejecución:");
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine("\n--- Fin del ejercicio ---");
                Pausa();
            }

            Console.WriteLine("Hasta luego.");
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("     Parcial POE - Menú General  ");
            Console.WriteLine("=================================");
            Console.WriteLine("1) Ejercicio 1");
            Console.WriteLine("2) Ejercicio 2");
            Console.WriteLine("3) Ejercicio 3");
            Console.WriteLine("4) Ejercicio 4");
            Console.WriteLine("5) Ejercicio 5");
            Console.WriteLine("---------------------------------");
            Console.WriteLine("0) Salir");
            Console.WriteLine("=================================");
        }

        private static void Pausa()
        {
            Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
            Console.ReadKey(intercept: true);
        }
    }
}

// Preguntas teóricas finales:
// ¿Cuál es la diferencia entre tipos por valor y tipos por referencia?
// Tipos por valor (int, double, struct) guardan directamente el dato.
// Tipos por referencia (string, arrays, clases) guardan una "dirección" hacia el dato en memoria.
// Por eso, si cambias un objeto de referencia desde un método, el cambio afecta al original.

// ¿Por qué usar decimal para precios en lugar de double?
// Porque decimal tiene mayor precisión en cálculos financieros y evita errores de redondeo 
// que suelen ocurrir con double al trabajar con dinero.

// ¿Qué sucede en memoria cuando se crea un array de 1000 elementos?
// Se reserva un bloque continuo de memoria con espacio para esos 1000 elementos.
// Si es un array de valores, cada posición guarda el dato.
// Si es de referencias, cada posición guarda direcciones hacia objetos.

// ¿Cuándo se libera la memoria ocupada por las variables locales?
// Al terminar la ejecución del método o bloque donde se crearon.
// El recolector de basura (GC) se encarga de liberar esa memoria cuando ya no hay referencias.

// ¿Qué significa que un método sea estático?
// Significa que pertenece a la clase y no a un objeto específico.
// Se puede llamar directamente con el nombre de la clase, sin crear una instancia.

// ¿Cuándo es apropiado usar métodos estáticos vs. métodos de instancia?
// Métodos estáticos: cuando la acción no depende de un objeto, por ejemplo utilidades matemáticas.
// Métodos de instancia: cuando la acción depende de los datos de un objeto concreto.

// ¿Por qué Main() debe ser estático?
// Porque es el punto de entrada del programa y se ejecuta sin necesidad de crear 
// una instancia de la clase Program. El sistema necesita poder llamarlo directamente.

// ¿Qué limitaciones tienen los métodos estáticos?
// No pueden acceder a miembros de instancia (propiedades o métodos no estáticos).
// No se pueden sobreescribir en clases derivadas.
// Siempre trabajan sin un "estado" de objeto específico.

