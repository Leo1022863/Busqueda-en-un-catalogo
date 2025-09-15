using System;
using System.Collections.Generic;
using System.Linq;

namespace CatalogoRevistas
{
    
    /// Clase principal de la aplicación de catálogo de revistas.
    
    class Program
    {
      
        /// Punto de entrada principal de la aplicación.
   
        static void Main(string[] args)
        {
            // 1. Crear el catálogo de revistas.
            List<string> catalogo = CrearCatalogo();
            
            // ¡Importante! Para la búsqueda binaria recursiva, la lista DEBE estar ordenada.
            catalogo.Sort();

            bool salir = false;

            // 2. Bucle principal del menú interactivo.
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        // Realizar búsqueda iterativa (lineal)
                        Console.Write("\nIngrese el título a buscar (Iterativa): ");
                        string tituloBusquedaIterativa = Console.ReadLine();
                        bool encontradoIterativo = BusquedaIterativa(catalogo, tituloBusquedaIterativa);
                        Console.WriteLine(encontradoIterativo ? ">> Resultado: Encontrado" : ">> Resultado: No encontrado");
                        break;

                    case "2":
                        // Realizar búsqueda recursiva (binaria)
                        Console.Write("\nIngrese el título a buscar (Recursiva): ");
                        string tituloBusquedaRecursiva = Console.ReadLine();
                        // La búsqueda binaria se inicia con todo el rango de la lista (de 0 al último índice).
                        bool encontradoRecursivo = BusquedaBinariaRecursiva(catalogo, tituloBusquedaRecursiva, 0, catalogo.Count - 1);
                        Console.WriteLine(encontradoRecursivo ? ">> Resultado: Encontrado" : ">> Resultado: No encontrado");
                        break;

                    case "3":
                        // Salir del programa
                        salir = true;
                        Console.WriteLine("\n¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, intente de nuevo.");
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Crea y retorna una lista con al menos 10 títulos de revistas.
        /// </summary>
        /// <returns>Una lista de strings con los títulos de las revistas.</returns>
        public static List<string> CrearCatalogo()
        {
            return new List<string>
            {
                "National Geographic",
                "Time",
                "The New Yorker",
                "Wired",
                "Scientific American",
                "Vogue",
                "Forbes",
                "Muy Interesante",
                "PC Gamer",
                "Sports Illustrated",
                "Rolling Stone"
            };
        }

        /// <summary>
        /// Muestra el menú de opciones en la consola.
        /// </summary>
        public static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("   CATÁLOGO DE REVISTAS 📖");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Buscar título (Método Iterativo)");
            Console.WriteLine("2. Buscar título (Método Recursivo)");
            Console.WriteLine("3. Salir");
            Console.WriteLine("========================================");
            Console.Write("Seleccione una opción: ");
        }

        /// <summary>
        /// Realiza una búsqueda lineal iterativa en el catálogo.
        /// Compara cada elemento uno por uno.
        /// </summary>
        /// <param name="catalogo">La lista de revistas donde buscar.</param>
        /// <param name="tituloBuscado">El título a encontrar.</param>
        /// <returns>True si se encuentra el título, False en caso contrario.</returns>
        public static bool BusquedaIterativa(List<string> catalogo, string tituloBuscado)
        {
            foreach (string revista in catalogo)
            {
                // Usamos StringComparison.OrdinalIgnoreCase para una búsqueda sin distinguir mayúsculas/minúsculas.
                if (revista.Equals(tituloBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    return true; // Encontrado
                }
            }
            return false; // No encontrado después de revisar toda la lista
        }

        /// <summary>
        /// Realiza una búsqueda binaria recursiva en un catálogo ORDENADO.
        /// </summary>
        /// <param name="catalogoOrdenado">La lista de revistas (debe estar ordenada).</param>
        /// <param name="tituloBuscado">El título a encontrar.</param>
        /// <param name="inicio">El índice inicial del segmento de búsqueda.</param>
        /// <param name="fin">El índice final del segmento de búsqueda.</param>
        /// <returns>True si se encuentra el título, False en caso contrario.</returns>
        public static bool BusquedaBinariaRecursiva(List<string> catalogoOrdenado, string tituloBuscado, int inicio, int fin)
        {
            // Caso base: Si el índice de inicio supera al de fin, el elemento no está.
            if (inicio > fin)
            {
                return false;
            }

            // Calcular el punto medio para dividir la búsqueda.
            int medio = inicio + (fin - inicio) / 2;
            string valorMedio = catalogoOrdenado[medio];

            // Comparamos el título buscado con el valor del medio.
            int comparacion = string.Compare(tituloBuscado, valorMedio, StringComparison.OrdinalIgnoreCase);

            if (comparacion == 0)
            {
                // ¡Encontrado!
                return true;
            }
            else if (comparacion < 0)
            {
                // Si es menor, buscar en la mitad izquierda del segmento.
                // La llamada se hace a sí misma (recursión) con un rango más pequeño.
                return BusquedaBinariaRecursiva(catalogoOrdenado, tituloBuscado, inicio, medio - 1);
            }
            else
            {
                // Si es mayor, buscar en la mitad derecha del segmento.
                return BusquedaBinariaRecursiva(catalogoOrdenado, tituloBuscado, medio + 1, fin);
            }
        }
    }
}