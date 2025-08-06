using System;
using SimuladorCartas;
using SistemaEstudiantes;
using EjerciciosPrograma;

namespace ProgramaPrincipal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Title = "Sistema de Ejercicios - Programación";

            bool continuar = true;

            while (continuar)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        EjecutarSimuladorCartas();
                        break;
                    case "2":
                        EjecutarSistemaEstudiantes();
                        break;
                    case "3":
                        EjecutarProcesadorMatriz();
                        break;
                    default:
                        Console.WriteLine("\nOpcion no valida. Por favor, seleccione una opcion del menu.");
                        PausarPantalla();
                        break;
                }
            }
        }


        private static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("==============================================================");
            Console.WriteLine("                    MENU PRINCIPAL");
            Console.WriteLine("==============================================================");
            Console.WriteLine();
            Console.WriteLine("Seleccione el ejercicio que desea ejecutar:");
            Console.WriteLine();
            Console.WriteLine("1. Ejercicio 1 - Simulador de Cartas");
            Console.WriteLine();
            Console.WriteLine("2. Ejercicio 2 - Sistema de Gestion de Estudiantes");
            Console.WriteLine();
            Console.WriteLine("3. Ejercicio 3 - Procesador de Matriz Bidimensional");
            Console.WriteLine();
            Console.WriteLine("==============================================================");
            Console.Write("Ingrese su opcion: ");
        }

        private static void EjecutarSimuladorCartas()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== INICIANDO SIMULADOR DE CARTAS ===");
                Console.WriteLine();

                EjercicioCartas simuladorCartas = new EjercicioCartas();
                simuladorCartas.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el Simulador de Cartas: {ex.Message}");
                PausarPantalla();
            }
        }

        private static void EjecutarSistemaEstudiantes()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== INICIANDO SISTEMA DE ESTUDIANTES ===");
                Console.WriteLine();

                EjercicioEstudiantes sistemaEstudiantes = new EjercicioEstudiantes();
                sistemaEstudiantes.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el Sistema de Estudiantes: {ex.Message}");
                PausarPantalla();
            }
        }

        private static void EjecutarProcesadorMatriz()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== INICIANDO PROCESADOR DE MATRIZ ===");
                Console.WriteLine();

                SimuladorMatrices procesadorMatriz = new SimuladorMatrices();
                procesadorMatriz.EjecutarEjercicio();
            }
            
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el Procesador de Matriz: {ex.Message}");
                PausarPantalla();
            }
        }


        private static void PausarPantalla()
        {
            Console.WriteLine();
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}