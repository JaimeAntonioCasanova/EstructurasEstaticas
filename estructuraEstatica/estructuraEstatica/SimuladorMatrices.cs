using System;

namespace EjerciciosPrograma
{
    public class SimuladorMatrices
    {
        private int[,] matriz;
        private int filas;
        private int columnas;

        public void EjecutarEjercicio()
        {
            Console.WriteLine("=== EJERCICIO 3: PROCESAMIENTO DE MATRIZ BIDIMENSIONAL ===\n");

            SolicitarDimensiones();
            CrearMatriz();
            IngresarValores();
            MostrarMatriz();
            ProcesarMatriz();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void SolicitarDimensiones()
        {
            Console.WriteLine("Ingrese las dimensiones de la matriz:");

            do
            {
                Console.Write("Numero de filas: ");
                if (!int.TryParse(Console.ReadLine(), out filas) || filas <= 0)
                {
                    Console.WriteLine("Error: Debe ingresar un numero entero positivo.");
                }
            } while (filas <= 0);

            do
            {
                Console.Write("Numero de columnas: ");
                if (!int.TryParse(Console.ReadLine(), out columnas) || columnas <= 0)
                {
                    Console.WriteLine("Error: Debe ingresar un numero entero positivo.");
                }
            } while (columnas <= 0);

            Console.WriteLine($"\nMatriz de {filas} x {columnas} creada.\n");
        }

        private void CrearMatriz()
        {
            matriz = new int[filas, columnas];
        }

        private void IngresarValores()
        {
            Console.WriteLine("Ingrese los valores de la matriz:");

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    bool valorValido = false;

                    do
                    {
                        Console.Write($"Elemento [{i}][{j}]: ");
                        if (int.TryParse(Console.ReadLine(), out int valor))
                        {
                            matriz[i, j] = valor;
                            valorValido = true;
                        }
                        else
                        {
                            Console.WriteLine("Error: Debe ingresar un numero entero valido.");
                        }
                    } while (!valorValido);
                }
            }
        }

        private void MostrarMatriz()
        {
            Console.WriteLine("\n=== MATRIZ COMPLETA ===");
            Console.WriteLine("Formato tabular:\n");

            // Encabezado de columnas
            Console.Write("     ");
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Col{j,-6}");
            }
            Console.WriteLine();

            // Separador
            Console.Write("     ");
            for (int j = 0; j < columnas; j++)
            {
                Console.Write("------");
            }
            Console.WriteLine();

            // Contenido de la matriz con etiquetas de fila
            for (int i = 0; i < filas; i++)
            {
                Console.Write($"F{i}: ");
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"{matriz[i, j],-6}");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        private void ProcesarMatriz()
        {
            Console.WriteLine("=== PROCESAMIENTO DE LA MATRIZ ===");
            Console.WriteLine("Recorriendo matriz con ciclos anidados...\n");

            // Inicializar valores con el primer elemento
            int valorMaximo = matriz[0, 0];
            int valorMinimo = matriz[0, 0];
            int filaMaximo = 0, columnaMaximo = 0;
            int filaMinimo = 0, columnaMinimo = 0;

            // Recorrer la matriz con ciclos anidados
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    int valorActual = matriz[i, j];

                    // Verificar si es el valor maximo
                    if (valorActual > valorMaximo)
                    {
                        valorMaximo = valorActual;
                        filaMaximo = i;
                        columnaMaximo = j;
                    }

                    // Verificar si es el valor minimo
                    if (valorActual < valorMinimo)
                    {
                        valorMinimo = valorActual;
                        filaMinimo = i;
                        columnaMinimo = j;
                    }
                }
            }

            // Mostrar resultados
            MostrarResultados(valorMaximo, filaMaximo, columnaMaximo,
                            valorMinimo, filaMinimo, columnaMinimo);
        }

        private void MostrarResultados(int valorMax, int filaMax, int colMax,
                                     int valorMin, int filaMin, int colMin)
        {
            Console.WriteLine("=== RESULTADOS DEL PROCESAMIENTO ===\n");

            Console.WriteLine("VALOR MAXIMO ENCONTRADO:");
            Console.WriteLine($"  Valor: {valorMax}");
            Console.WriteLine($"  Posicion: Fila {filaMax}, Columna {colMax}");
            Console.WriteLine($"  Indice: [{filaMax}][{colMax}]\n");

            Console.WriteLine("VALOR MINIMO ENCONTRADO:");
            Console.WriteLine($"  Valor: {valorMin}");
            Console.WriteLine($"  Posicion: Fila {filaMin}, Columna {colMin}");
            Console.WriteLine($"  Indice: [{filaMin}][{colMin}]\n");

            Console.WriteLine("=== RESUMEN ESTADISTICO ===");
            Console.WriteLine($"Matriz procesada: {filas} x {columnas} = {filas * columnas} elementos");
            Console.WriteLine($"Rango de valores: {valorMin} a {valorMax}");
            Console.WriteLine($"Diferencia: {valorMax - valorMin}");
        }
    }
}