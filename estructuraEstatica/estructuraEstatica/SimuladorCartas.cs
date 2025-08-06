using System;
using System.Collections.Generic;
using System.Linq;

namespace SimuladorCartas
{
    // Enumeraciones para los palos y valores de las cartas
    public enum Palo
    {
        Corazones,
        Diamantes,
        Treboles,
        Espadas
    }

    public enum Valor
    {
        As = 1,
        Dos = 2,
        Tres = 3,
        Cuatro = 4,
        Cinco = 5,
        Seis = 6,
        Siete = 7,
        Ocho = 8,
        Nueve = 9,
        Diez = 10,
        Jota = 11,
        Reina = 12,
        Rey = 13
    }

    // Clase que representa una carta individual
    public class Carta
    {
        public Palo Palo { get; private set; }
        public Valor Valor { get; private set; }

        public Carta(Palo palo, Valor valor)
        {
            Palo = palo;
            Valor = valor;
        }

        public override string ToString()
        {
            return $"{Valor} de {Palo}";
        }
    }

    // Clase que representa una baraja completa de cartas
    public class Baraja
    {
        private List<Carta> cartas;
        private Random random;

        public int CartasRestantes => cartas.Count;

        public Baraja()
        {
            random = new Random();
            InicializarBaraja();
        }

        // Inicializa la baraja con todas las cartas
        private void InicializarBaraja()
        {
            cartas = new List<Carta>();

            foreach (Palo palo in Enum.GetValues<Palo>())
            {
                foreach (Valor valor in Enum.GetValues<Valor>())
                {
                    cartas.Add(new Carta(palo, valor));
                }
            }
        }

        // Metodo para barajar las cartas usando algoritmo Fisher-Yates
        public void Barajar()
        {
            for (int i = cartas.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Carta temp = cartas[i];
                cartas[i] = cartas[j];
                cartas[j] = temp;
            }
        }

        // Reparte una carta de la parte superior de la baraja
        public Carta RepartirCarta()
        {
            if (cartas.Count == 0)
                throw new InvalidOperationException("No quedan cartas en la baraja");

            Carta carta = cartas[0];
            cartas.RemoveAt(0);
            return carta;
        }

        // Reparte multiples cartas
        public List<Carta> RepartirCartas(int cantidad)
        {
            if (cantidad > cartas.Count)
                throw new InvalidOperationException($"No hay suficientes cartas. Quedan: {cartas.Count}");

            List<Carta> cartasRepartidas = new List<Carta>();
            for (int i = 0; i < cantidad; i++)
            {
                cartasRepartidas.Add(RepartirCarta());
            }
            return cartasRepartidas;
        }

        // Reinicia la baraja con todas las cartas
        public void Reiniciar()
        {
            InicializarBaraja();
        }

        // Muestra todas las cartas restantes en la baraja
        public void MostrarBaraja()
        {
            Console.WriteLine($"Cartas en la baraja ({cartas.Count}):");
            for (int i = 0; i < cartas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {cartas[i]}");
            }
        }
    }

    // Clase que simula un jugador
    public class Jugador
    {
        public string Nombre { get; private set; }
        public List<Carta> Mano { get; private set; }

        public Jugador(string nombre)
        {
            Nombre = nombre;
            Mano = new List<Carta>();
        }

        // Recibe una carta
        public void RecibirCarta(Carta carta)
        {
            Mano.Add(carta);
        }

        // Recibe multiples cartas
        public void RecibirCartas(List<Carta> cartas)
        {
            Mano.AddRange(cartas);
        }

        // Muestra las cartas del jugador
        public void MostrarMano()
        {
            Console.WriteLine($"\nCartas de {Nombre} ({Mano.Count}):");
            for (int i = 0; i < Mano.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {Mano[i]}");
            }
        }

        // Limpia la mano del jugador
        public void LimpiarMano()
        {
            Mano.Clear();
        }
    }

    // Clase principal del ejercicio 1
    public class EjercicioCartas
    {
        private Baraja baraja;
        private List<Jugador> jugadores;

        public EjercicioCartas()
        {
            baraja = new Baraja();
            jugadores = new List<Jugador>();
        }

        public void Ejecutar()
        {
            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        BarajarCartas();
                        break;
                    case "2":
                        RepartirCartaIndividual();
                        break;
                    case "3":
                        RepartirCartasMultiples();
                        break;
                    case "4":
                        MostrarEstadoBaraja();
                        break;
                    case "5":
                        ConfigurarJugadores();
                        break;
                    case "6":
                        RepartirAJugadores();
                        break;
                    case "7":
                        MostrarManosJugadores();
                        break;
                    case "8":
                        ReiniciarBaraja();
                        break;
                    case "0":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opcion no valida. Intente de nuevo.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("=== SIMULADOR DE CARTAS ===");
            Console.WriteLine("1. Barajar cartas");
            Console.WriteLine("2. Repartir una carta");
            Console.WriteLine("3. Repartir multiples cartas");
            Console.WriteLine("4. Mostrar estado de la baraja");
            Console.WriteLine("5. Configurar jugadores");
            Console.WriteLine("6. Repartir cartas a jugadores");
            Console.WriteLine("7. Mostrar manos de jugadores");
            Console.WriteLine("8. Reiniciar baraja");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\nSeleccione una opcion: ");
        }

        private void BarajarCartas()
        {
            Console.WriteLine("\nBarajando cartas...");
            baraja.Barajar();
            Console.WriteLine("Las cartas han sido barajadas exitosamente.");
        }

        private void RepartirCartaIndividual()
        {
            try
            {
                Console.WriteLine("\nRepartiendo una carta...");
                Carta carta = baraja.RepartirCarta();
                Console.WriteLine($"Carta repartida: {carta}");
                Console.WriteLine($"Cartas restantes en la baraja: {baraja.CartasRestantes}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void RepartirCartasMultiples()
        {
            try
            {
                Console.Write("\nCuantas cartas desea repartir? ");
                if (int.TryParse(Console.ReadLine(), out int cantidad) && cantidad > 0)
                {
                    List<Carta> cartasRepartidas = baraja.RepartirCartas(cantidad);
                    Console.WriteLine($"\nCartas repartidas ({cantidad}):");
                    for (int i = 0; i < cartasRepartidas.Count; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {cartasRepartidas[i]}");
                    }
                    Console.WriteLine($"Cartas restantes en la baraja: {baraja.CartasRestantes}");
                }
                else
                {
                    Console.WriteLine("Cantidad no valida.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void MostrarEstadoBaraja()
        {
            Console.WriteLine($"\nCartas restantes en la baraja: {baraja.CartasRestantes}");
            Console.Write("Desea ver todas las cartas? (s/n): ");
            string respuesta = Console.ReadLine();
            if (respuesta?.ToLower() == "s")
            {
                baraja.MostrarBaraja();
            }
        }

        private void ConfigurarJugadores()
        {
            Console.Write("\nCuantos jugadores participaran? ");
            if (int.TryParse(Console.ReadLine(), out int numJugadores) && numJugadores > 0)
            {
                jugadores.Clear();
                for (int i = 1; i <= numJugadores; i++)
                {
                    Console.Write($"Nombre del jugador {i}: ");
                    string nombre = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nombre))
                    {
                        jugadores.Add(new Jugador(nombre));
                    }
                    else
                    {
                        jugadores.Add(new Jugador($"Jugador {i}"));
                    }
                }
                Console.WriteLine($"\nSe han configurado {jugadores.Count} jugadores.");
            }
            else
            {
                Console.WriteLine("Numero de jugadores no valido.");
            }
        }

        private void RepartirAJugadores()
        {
            if (jugadores.Count == 0)
            {
                Console.WriteLine("\nPrimero debe configurar los jugadores.");
                return;
            }

            Console.Write($"\nCuantas cartas repartir a cada jugador? ");
            if (int.TryParse(Console.ReadLine(), out int cartasPorJugador) && cartasPorJugador > 0)
            {
                try
                {
                    int totalCartas = cartasPorJugador * jugadores.Count;
                    if (totalCartas > baraja.CartasRestantes)
                    {
                        Console.WriteLine($"No hay suficientes cartas. Se necesitan {totalCartas} pero solo quedan {baraja.CartasRestantes}.");
                        return;
                    }

                    // Limpiar manos anteriores
                    foreach (var jugador in jugadores)
                    {
                        jugador.LimpiarMano();
                    }

                    // Repartir cartas
                    for (int i = 0; i < cartasPorJugador; i++)
                    {
                        foreach (var jugador in jugadores)
                        {
                            jugador.RecibirCarta(baraja.RepartirCarta());
                        }
                    }

                    Console.WriteLine($"\nSe han repartido {cartasPorJugador} cartas a cada jugador.");
                    Console.WriteLine($"Cartas restantes en la baraja: {baraja.CartasRestantes}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Cantidad no valida.");
            }
        }

        private void MostrarManosJugadores()
        {
            if (jugadores.Count == 0)
            {
                Console.WriteLine("\nNo hay jugadores configurados.");
                return;
            }

            Console.WriteLine("\n=== MANOS DE LOS JUGADORES ===");
            foreach (var jugador in jugadores)
            {
                jugador.MostrarMano();
            }
        }

        private void ReiniciarBaraja()
        {
            baraja.Reiniciar();
            foreach (var jugador in jugadores)
            {
                jugador.LimpiarMano();
            }
            Console.WriteLine("\nLa baraja ha sido reiniciada y las manos de los jugadores han sido limpiadas.");
        }
    }
}