using System;
using System.Linq;

namespace SistemaEstudiantes
{
    // Enumeracion para los grados academicos
    public enum Grado
    {
        Primero = 1,
        Segundo = 2,
        Tercero = 3,
        Cuarto = 4,
        Quinto = 5,
        Sexto = 6,
        Septimo = 7,
        Octavo = 8
    }

    // Clase que representa un estudiante
    public class Estudiante
    {
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Carrera { get; set; }
        public Grado Grado { get; set; }

        public Estudiante()
        {
            Matricula = "";
            Nombre = "";
            Apellido = "";
            Telefono = "";
            Correo = "";
            Carrera = "";
            Grado = Grado.Primero;
        }

        public Estudiante(string matricula, string nombre, string apellido, string telefono, string correo, string carrera, Grado grado)
        {
            Matricula = matricula;
            Nombre = nombre;
            Apellido = apellido;
            Telefono = telefono;
            Correo = correo;
            Carrera = carrera;
            Grado = grado;
        }

        public string NombreCompleto => $"{Nombre} {Apellido}";

        public override string ToString()
        {
            return $"{Matricula} - {NombreCompleto} - {Carrera} - {Grado} Grado";
        }

        public string MostrarDetalle()
        {
            return $"Matricula: {Matricula}\n" +
                   $"Nombre: {NombreCompleto}\n" +
                   $"Telefono: {Telefono}\n" +
                   $"Correo: {Correo}\n" +
                   $"Carrera: {Carrera}\n" +
                   $"Grado: {Grado}";
        }

        public bool ContieneCriterio(string criterio)
        {
            string criterioBusqueda = criterio.ToLower();
            return Matricula.ToLower().Contains(criterioBusqueda) ||
                   Nombre.ToLower().Contains(criterioBusqueda) ||
                   Apellido.ToLower().Contains(criterioBusqueda) ||
                   Telefono.Contains(criterioBusqueda) ||
                   Correo.ToLower().Contains(criterioBusqueda) ||
                   Carrera.ToLower().Contains(criterioBusqueda) ||
                   Grado.ToString().ToLower().Contains(criterioBusqueda);
        }
    }

    // Clase que valida los datos de entrada
    public class ValidadorEstudiante
    {
        public static bool ValidarMatricula(string matricula)
        {
            return !string.IsNullOrWhiteSpace(matricula) && matricula.Length >= 5;
        }

        public static bool ValidarNombre(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre) && nombre.Length >= 2;
        }

        public static bool ValidarApellido(string apellido)
        {
            return !string.IsNullOrWhiteSpace(apellido) && apellido.Length >= 2;
        }

        public static bool ValidarTelefono(string telefono)
        {
            return !string.IsNullOrWhiteSpace(telefono) && telefono.Length >= 8;
        }

        public static bool ValidarCorreo(string correo)
        {
            return !string.IsNullOrWhiteSpace(correo) && correo.Contains("@") && correo.Contains(".");
        }

        public static bool ValidarCarrera(string carrera)
        {
            return !string.IsNullOrWhiteSpace(carrera) && carrera.Length >= 3;
        }

        public static bool ValidarGrado(int grado)
        {
            return grado >= 1 && grado <= 8;
        }
    }

    // Clase que maneja la coleccion de estudiantes usando arrays
    public class RepositorioEstudiantes
    {
        private Estudiante[] estudiantes;
        private int capacidad;
        private int cantidadActual;

        public int CantidadEstudiantes => cantidadActual;
        public bool EstaLleno => cantidadActual >= capacidad;

        public RepositorioEstudiantes(int capacidadMaxima = 100)
        {
            capacidad = capacidadMaxima;
            estudiantes = new Estudiante[capacidad];
            cantidadActual = 0;
        }

        // Agregar un nuevo estudiante
        public bool AgregarEstudiante(Estudiante estudiante)
        {
            if (EstaLleno)
                return false;

            if (BuscarPorMatricula(estudiante.Matricula) != null)
                return false; // La matricula ya existe

            estudiantes[cantidadActual] = estudiante;
            cantidadActual++;
            return true;
        }

        // Buscar estudiante por matricula
        public Estudiante BuscarPorMatricula(string matricula)
        {
            for (int i = 0; i < cantidadActual; i++)
            {
                if (estudiantes[i].Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase))
                {
                    return estudiantes[i];
                }
            }
            return null;
        }

        // Buscar estudiantes por criterio general
        public Estudiante[] BuscarPorCriterio(string criterio)
        {
            Estudiante[] resultados = new Estudiante[cantidadActual];
            int contador = 0;

            for (int i = 0; i < cantidadActual; i++)
            {
                if (estudiantes[i].ContieneCriterio(criterio))
                {
                    resultados[contador] = estudiantes[i];
                    contador++;
                }
            }

            // Crear array del tamaño exacto de resultados
            Estudiante[] resultadosFinales = new Estudiante[contador];
            for (int i = 0; i < contador; i++)
            {
                resultadosFinales[i] = resultados[i];
            }

            return resultadosFinales;
        }

        // Modificar estudiante existente
        public bool ModificarEstudiante(string matricula, Estudiante estudianteModificado)
        {
            for (int i = 0; i < cantidadActual; i++)
            {
                if (estudiantes[i].Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase))
                {
                    // Mantener la matricula original para evitar duplicados
                    estudianteModificado.Matricula = estudiantes[i].Matricula;
                    estudiantes[i] = estudianteModificado;
                    return true;
                }
            }
            return false;
        }

        // Eliminar estudiante por matricula
        public bool EliminarEstudiante(string matricula)
        {
            for (int i = 0; i < cantidadActual; i++)
            {
                if (estudiantes[i].Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase))
                {
                    // Mover todos los elementos posteriores una posicion hacia atras
                    for (int j = i; j < cantidadActual - 1; j++)
                    {
                        estudiantes[j] = estudiantes[j + 1];
                    }
                    cantidadActual--;
                    estudiantes[cantidadActual] = null; // Limpiar la ultima posicion
                    return true;
                }
            }
            return false;
        }

        // Obtener todos los estudiantes
        public Estudiante[] ObtenerTodos()
        {
            Estudiante[] todos = new Estudiante[cantidadActual];
            for (int i = 0; i < cantidadActual; i++)
            {
                todos[i] = estudiantes[i];
            }
            return todos;
        }

        // Obtener estudiantes ordenados por nombre
        public Estudiante[] ObtenerOrdenadosPorNombre()
        {
            // Obtener una copia de todos los estudiantes
            Estudiante[] estudiantesOrdenados = ObtenerTodos();

            // Algoritmo de ordenamiento burbuja
            // Compara elementos adyacentes y los intercambia si estan en orden incorrecto
            for (int i = 0; i < estudiantesOrdenados.Length - 1; i++)
            {
                // En cada pasada, el elemento mas grande "burbujea" hacia el final
                for (int j = 0; j < estudiantesOrdenados.Length - 1 - i; j++)
                {
                    // Comparar nombres completos ignorando mayusculas/minusculas
                    if (string.Compare(estudiantesOrdenados[j].NombreCompleto,
                                     estudiantesOrdenados[j + 1].NombreCompleto,
                                     StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // Intercambiar elementos si estan en orden incorrecto
                        Estudiante temp = estudiantesOrdenados[j];
                        estudiantesOrdenados[j] = estudiantesOrdenados[j + 1];
                        estudiantesOrdenados[j + 1] = temp;
                    }
                }
            }

            return estudiantesOrdenados;
        }

        // Limpiar todos los estudiantes
        public void LimpiarTodos()
        {
            for (int i = 0; i < cantidadActual; i++)
            {
                estudiantes[i] = null;
            }
            cantidadActual = 0;
        }
    }

    // Clase principal del ejercicio 2
    public class EjercicioEstudiantes
    {
        private RepositorioEstudiantes repositorio;

        public EjercicioEstudiantes()
        {
            repositorio = new RepositorioEstudiantes();
            CargarDatosPrueba();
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
                        AgregarEstudiante();
                        break;
                    case "2":
                        ModificarEstudiante();
                        break;
                    case "3":
                        EliminarEstudiante();
                        break;
                    case "4":
                        BuscarEstudiante();
                        break;
                    case "5":
                        ListarTodosLosEstudiantes();
                        break;
                    case "6":
                        ListarEstudiantesOrdenados();
                        break;
                    case "7":
                        MostrarEstadisticas();
                        break;
                    case "8":
                        LimpiarTodosLosEstudiantes();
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
            Console.WriteLine("=== SISTEMA DE GESTION DE ESTUDIANTES ===");
            Console.WriteLine($"Estudiantes registrados: {repositorio.CantidadEstudiantes}");
            Console.WriteLine();
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Modificar estudiante");
            Console.WriteLine("3. Eliminar estudiante");
            Console.WriteLine("4. Buscar estudiante");
            Console.WriteLine("5. Listar todos los estudiantes");
            Console.WriteLine("6. Listar estudiantes ordenados por nombre");
            Console.WriteLine("7. Mostrar estadisticas");
            Console.WriteLine("8. Limpiar todos los estudiantes");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\nSeleccione una opcion: ");
        }

        private void AgregarEstudiante()
        {
            Console.WriteLine("\n=== AGREGAR ESTUDIANTE ===");

            if (repositorio.EstaLleno)
            {
                Console.WriteLine("El sistema ha alcanzado la capacidad maxima de estudiantes.");
                return;
            }

            Estudiante nuevoEstudiante = new Estudiante();

            // Capturar matricula
            Console.Write("Matricula (minimo 5 caracteres): ");
            nuevoEstudiante.Matricula = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarMatricula(nuevoEstudiante.Matricula))
            {
                Console.WriteLine("Matricula no valida.");
                return;
            }

            // Verificar si la matricula ya existe
            if (repositorio.BuscarPorMatricula(nuevoEstudiante.Matricula) != null)
            {
                Console.WriteLine("Ya existe un estudiante con esa matricula.");
                return;
            }

            // Capturar nombre
            Console.Write("Nombre: ");
            nuevoEstudiante.Nombre = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarNombre(nuevoEstudiante.Nombre))
            {
                Console.WriteLine("Nombre no valido.");
                return;
            }

            // Capturar apellido
            Console.Write("Apellido: ");
            nuevoEstudiante.Apellido = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarApellido(nuevoEstudiante.Apellido))
            {
                Console.WriteLine("Apellido no valido.");
                return;
            }

            // Capturar telefono
            Console.Write("Telefono: ");
            nuevoEstudiante.Telefono = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarTelefono(nuevoEstudiante.Telefono))
            {
                Console.WriteLine("Telefono no valido.");
                return;
            }

            // Capturar correo
            Console.Write("Correo electronico: ");
            nuevoEstudiante.Correo = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarCorreo(nuevoEstudiante.Correo))
            {
                Console.WriteLine("Correo no valido.");
                return;
            }

            // Capturar carrera
            Console.Write("Carrera: ");
            nuevoEstudiante.Carrera = Console.ReadLine();
            if (!ValidadorEstudiante.ValidarCarrera(nuevoEstudiante.Carrera))
            {
                Console.WriteLine("Carrera no valida.");
                return;
            }

            // Capturar grado
            Console.Write("Grado (1-8): ");
            if (int.TryParse(Console.ReadLine(), out int grado) && ValidadorEstudiante.ValidarGrado(grado))
            {
                nuevoEstudiante.Grado = (Grado)grado;
            }
            else
            {
                Console.WriteLine("Grado no valido.");
                return;
            }

            // Agregar estudiante
            if (repositorio.AgregarEstudiante(nuevoEstudiante))
            {
                Console.WriteLine("Estudiante agregado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al agregar el estudiante.");
            }
        }

        private void ModificarEstudiante()
        {
            Console.WriteLine("\n=== MODIFICAR ESTUDIANTE ===");
            Console.Write("Ingrese la matricula del estudiante a modificar: ");
            string matricula = Console.ReadLine();

            Estudiante estudiante = repositorio.BuscarPorMatricula(matricula);
            if (estudiante == null)
            {
                Console.WriteLine("No se encontro un estudiante con esa matricula.");
                return;
            }

            Console.WriteLine($"\nEstudiante encontrado:");
            Console.WriteLine(estudiante.MostrarDetalle());
            Console.WriteLine("\nIngrese los nuevos datos (presione Enter para mantener el valor actual):");

            Estudiante estudianteModificado = new Estudiante();
            estudianteModificado.Matricula = estudiante.Matricula; // Mantener matricula

            // Modificar nombre
            Console.Write($"Nombre [{estudiante.Nombre}]: ");
            string nuevoNombre = Console.ReadLine();
            estudianteModificado.Nombre = string.IsNullOrWhiteSpace(nuevoNombre) ? estudiante.Nombre : nuevoNombre;

            // Modificar apellido
            Console.Write($"Apellido [{estudiante.Apellido}]: ");
            string nuevoApellido = Console.ReadLine();
            estudianteModificado.Apellido = string.IsNullOrWhiteSpace(nuevoApellido) ? estudiante.Apellido : nuevoApellido;

            // Modificar telefono
            Console.Write($"Telefono [{estudiante.Telefono}]: ");
            string nuevoTelefono = Console.ReadLine();
            estudianteModificado.Telefono = string.IsNullOrWhiteSpace(nuevoTelefono) ? estudiante.Telefono : nuevoTelefono;

            // Modificar correo
            Console.Write($"Correo [{estudiante.Correo}]: ");
            string nuevoCorreo = Console.ReadLine();
            estudianteModificado.Correo = string.IsNullOrWhiteSpace(nuevoCorreo) ? estudiante.Correo : nuevoCorreo;

            // Modificar carrera
            Console.Write($"Carrera [{estudiante.Carrera}]: ");
            string nuevaCarrera = Console.ReadLine();
            estudianteModificado.Carrera = string.IsNullOrWhiteSpace(nuevaCarrera) ? estudiante.Carrera : nuevaCarrera;

            // Modificar grado
            Console.Write($"Grado [{(int)estudiante.Grado}]: ");
            string nuevoGradoStr = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nuevoGradoStr))
            {
                estudianteModificado.Grado = estudiante.Grado;
            }
            else if (int.TryParse(nuevoGradoStr, out int nuevoGrado) && ValidadorEstudiante.ValidarGrado(nuevoGrado))
            {
                estudianteModificado.Grado = (Grado)nuevoGrado;
            }
            else
            {
                Console.WriteLine("Grado no valido. Se mantendra el valor anterior.");
                estudianteModificado.Grado = estudiante.Grado;
            }

            if (repositorio.ModificarEstudiante(matricula, estudianteModificado))
            {
                Console.WriteLine("Estudiante modificado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al modificar el estudiante.");
            }
        }

        private void EliminarEstudiante()
        {
            Console.WriteLine("\n=== ELIMINAR ESTUDIANTE ===");
            Console.Write("Ingrese la matricula del estudiante a eliminar: ");
            string matricula = Console.ReadLine();

            Estudiante estudiante = repositorio.BuscarPorMatricula(matricula);
            if (estudiante == null)
            {
                Console.WriteLine("No se encontro un estudiante con esa matricula.");
                return;
            }

            Console.WriteLine($"\nEstudiante encontrado:");
            Console.WriteLine(estudiante.MostrarDetalle());
            Console.Write("\nEsta seguro de eliminar este estudiante? (s/n): ");
            string confirmacion = Console.ReadLine();

            if (confirmacion?.ToLower() == "s")
            {
                if (repositorio.EliminarEstudiante(matricula))
                {
                    Console.WriteLine("Estudiante eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("Error al eliminar el estudiante.");
                }
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }
        }

        private void BuscarEstudiante()
        {
            Console.WriteLine("\n=== BUSCAR ESTUDIANTE ===");
            Console.WriteLine("1. Buscar por matricula");
            Console.WriteLine("2. Buscar por criterio general");
            Console.Write("Seleccione el tipo de busqueda: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    BuscarPorMatricula();
                    break;
                case "2":
                    BuscarPorCriterioGeneral();
                    break;
                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }
        }

        private void BuscarPorMatricula()
        {
            Console.Write("Ingrese la matricula: ");
            string matricula = Console.ReadLine();

            Estudiante estudiante = repositorio.BuscarPorMatricula(matricula);
            if (estudiante != null)
            {
                Console.WriteLine("\nEstudiante encontrado:");
                Console.WriteLine(estudiante.MostrarDetalle());
            }
            else
            {
                Console.WriteLine("No se encontro un estudiante con esa matricula.");
            }
        }

        // <summary>
        /// Metodo para buscar estudiantes usando un criterio general
        /// Busca en todos los campos del estudiante
        /// </summary>
        private void BuscarPorCriterioGeneral()
        {
            Console.Write("Ingrese el criterio de busqueda (nombre, apellido, carrera, etc.): ");
            string criterio = Console.ReadLine();

            // Realizar busqueda por criterio en todos los campos
            Estudiante[] resultados = repositorio.BuscarPorCriterio(criterio);

            if (resultados.Length > 0)
            {
                Console.WriteLine($"\nSe encontraron {resultados.Length} estudiante(s):");
                // Mostrar todos los resultados encontrados
                for (int i = 0; i < resultados.Length; i++)
                {
                    Console.WriteLine($"\n{i + 1}. {resultados[i].MostrarDetalle()}");
                    Console.WriteLine(new string('-', 40)); // Separador visual
                }
            }
            else
            {
                Console.WriteLine("No se encontraron estudiantes que coincidan con el criterio.");
            }
        }

        private void ListarTodosLosEstudiantes()
        {
            Console.WriteLine("\n=== LISTA DE ESTUDIANTES ===");
            Estudiante[] estudiantes = repositorio.ObtenerTodos();

            if (estudiantes.Length == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            for (int i = 0; i < estudiantes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {estudiantes[i]}");
            }
        }

        private void ListarEstudiantesOrdenados()
        {
            Console.WriteLine("\n=== ESTUDIANTES ORDENADOS POR NOMBRE ===");
            Estudiante[] estudiantes = repositorio.ObtenerOrdenadosPorNombre();

            if (estudiantes.Length == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            for (int i = 0; i < estudiantes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {estudiantes[i]}");
            }
        }

        private void MostrarEstadisticas()
        {
            Console.WriteLine("\n=== ESTADISTICAS DEL SISTEMA ===");
            Console.WriteLine($"Total de estudiantes: {repositorio.CantidadEstudiantes}");

            if (repositorio.CantidadEstudiantes == 0)
            {
                Console.WriteLine("No hay datos para mostrar estadisticas.");
                return;
            }

            // Contar estudiantes por grado
            int[] contadorPorGrado = new int[8];
            Estudiante[] estudiantes = repositorio.ObtenerTodos();

            for (int i = 0; i < estudiantes.Length; i++)
            {
                contadorPorGrado[(int)estudiantes[i].Grado - 1]++;
            }

            Console.WriteLine("\nDistribucion por grado:");
            for (int i = 0; i < contadorPorGrado.Length; i++)
            {
                if (contadorPorGrado[i] > 0)
                {
                    Console.WriteLine($"  {i + 1}° Grado: {contadorPorGrado[i]} estudiante(s)");
                }
            }
        }

        /// <summary>
        /// Metodo para limpiar completamente el sistema de estudiantes
        /// Incluye confirmacion de seguridad debido a que es una operacion destructiva
        /// </summary>
        private void LimpiarTodosLosEstudiantes()
        {
            Console.WriteLine("\n=== LIMPIAR TODOS LOS ESTUDIANTES ===");
            Console.Write("Esta seguro de eliminar todos los estudiantes? (s/n): ");
            string confirmacion = Console.ReadLine();

            // Confirmar antes de realizar la operacion destructiva
            if (confirmacion?.ToLower() == "s")
            {
                repositorio.LimpiarTodos();
                Console.WriteLine("Todos los estudiantes han sido eliminados.");
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }
        }

        private void CargarDatosPrueba()
        {
            // Cargar algunos datos de prueba para facilitar las demostraciones
            repositorio.AgregarEstudiante(new Estudiante("12345", "Juan", "Perez", "809-555-1234", "juan.perez@email.com", "Ingenieria de Sistemas", Grado.Tercero));
            repositorio.AgregarEstudiante(new Estudiante("12346", "Maria", "Rodriguez", "809-555-1235", "maria.rodriguez@email.com", "Medicina", Grado.Segundo));
            repositorio.AgregarEstudiante(new Estudiante("12347", "Pedro", "Martinez", "809-555-1236", "pedro.martinez@email.com", "Derecho", Grado.Cuarto));
        }
    }
}