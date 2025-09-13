using System;
using System.Collections.Generic;
using System.Linq;

namespace Parcial_Poe
{
    internal class Ejercicio2
    {
        public class Producto
        {
            public string Nombre { get; set; } = "";
            public decimal Precio { get; set; }
            public int Cantidad { get; set; }
            public decimal ValorTotal => Precio * Cantidad;

            public override string ToString()
                => $"{Nombre,-18}  Precio: {Precio,8:C}  Cant: {Cantidad,3}  Total: {ValorTotal,10:C}";
        }

        private static readonly List<Producto> inventario = new List<Producto>();

        public static void Run()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- Inventario ---");
                Console.WriteLine("1) Agregar/Actualizar");
                Console.WriteLine("2) Buscar");
                Console.WriteLine("3) Listar");
                Console.WriteLine("4) Total");
                Console.WriteLine("5) Salir");
                Console.Write("Opción: ");

                switch ((Console.ReadLine() ?? "").Trim())
                {
                    case "1": AgregarActualizar(); break;
                    case "2": Buscar(); break;
                    case "3": Listar(); break;
                    case "4": Total(); break;
                    case "5": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }

        private static void AgregarActualizar()
        {
            string nombre = LeerTexto("Nombre: ");
            decimal precio = LeerDecimalPositivo("Precio: ");
            int cant = LeerEnteroNoNeg("Cantidad: ");

            if (inventario.Any(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                var prod = inventario
                    .Where(x => x.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                    .First();

                prod.Precio = precio;
                prod.Cantidad = cant;
                Console.WriteLine("Producto actualizado.");
            }
            else
            {
                inventario.Add(new Producto { Nombre = nombre, Precio = precio, Cantidad = cant });
                Console.WriteLine("Producto agregado.");
            }
        }

        private static void Buscar()
        {
            string q = LeerTexto("Buscar nombre o parte: ");
            var resultados = inventario
                .Where(x => x.Nombre.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(x => x.Nombre)
                .ToList();

            if (resultados.Any())
                foreach (var prod in resultados) Console.WriteLine(prod);
            else
                Console.WriteLine("Sin resultados.");
        }

        private static void Listar()
        {
            if (!inventario.Any()) { Console.WriteLine("Inventario vacío."); return; }
            foreach (var prod in inventario.OrderBy(x => x.Nombre))
                Console.WriteLine(prod);
        }

        private static void Total()
        {
            decimal total = inventario.Sum(x => x.ValorTotal);
            Console.WriteLine($"Valor total: {total:C}");
        }

        private static string LeerTexto(string msg)
        {
            while (true)
            {
                Console.Write(msg);
                var s = (Console.ReadLine() ?? "").Trim();
                if (s.Length > 0) return s;
                Console.WriteLine("No puede estar vacío.");
            }
        }

        private static decimal LeerDecimalPositivo(string msg)
        {
            decimal v;
            Console.Write(msg);
            while (!decimal.TryParse(Console.ReadLine(), out v) || v <= 0)
                Console.Write("Ingrese un decimal > 0: ");
            return v;
        }

        private static int LeerEnteroNoNeg(string msg)
        {
            int v;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out v) || v < 0)
                Console.Write("Ingrese un entero ≥ 0: ");
            return v;
        }
    }
}
/*

PREGUNTAS TEÓRICAS – EJERCICIO 2 (Inventario)


1) ¿Qué son las propiedades automáticas en C#?
   - Son una forma simplificada de declarar propiedades 
     sin tener que escribir un campo privado manualmente.
   - Ejemplo:
        public string Nombre { get; set; }
     Aquí C# crea de manera automática un campo interno 
     y los métodos get/set.

2) ¿Cuál es la diferencia entre un campo y una propiedad?
   - Campo: variable declarada directamente dentro de una clase.
       Ejemplo: private string nombre;
   - Propiedad: expone un valor de un campo con la posibilidad 
     de controlar el acceso (lectura, validación, lógica, etc.).
       Ejemplo: public string Nombre { get; set; }

3) ¿Qué ventajas tiene usar get y set en las propiedades?
   - Permiten controlar la lectura y escritura de un valor.
   - Se pueden agregar validaciones (ej: no permitir valores negativos).
   - Mejoran el encapsulamiento → la clase protege sus datos internos.

4) ¿Cómo funciona la propiedad calculada ValorTotal?
   - Se define así: public decimal ValorTotal => Precio * Cantidad;
   - Es una propiedad de solo lectura (no tiene set).
   - Cada vez que se accede a ValorTotal, el programa calcula 
     automáticamente Precio × Cantidad en lugar de guardar un valor fijo.
   - Esto asegura que el resultado siempre esté actualizado 
     aunque cambien Precio o Cantidad.

Ejemplo práctico:
--------------------------------------------------------
Producto p = new Producto { Nombre = "Arroz", Precio = 10, Cantidad = 3 };
Console.WriteLine(p.ValorTotal); // imprime 30
--------------------------------------------------------
*/
