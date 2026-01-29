using System;
using Arquitectura3Capas.Modelo;
using Arquitectura3Capas.Negocio;

namespace Arquitectura3Capas.Presentacion
{
    class Program
    {
        // Instancia global del servicio para usarla en todos los métodos
        static AlumnoService servicio = new AlumnoService();

        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE ALUMNOS (3 CAPAS) ===");
                Console.WriteLine("1. Mostrar Alumnos");
                Console.WriteLine("2. Agregar Alumno");
                Console.WriteLine("3. Modificar Alumno");
                Console.WriteLine("4. Eliminar Alumno");
                Console.WriteLine("5. Buscar por ID");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MostrarAlumnos(); break;
                    case "2": AgregarAlumno(); break;
                    case "3": ModificarAlumno(); break;
                    case "4": EliminarAlumno(); break;
                    case "5": BuscarAlumno(); break;
                    case "6": continuar = false; break;
                    default: Console.WriteLine("Opción no válida."); break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                    Console.ReadKey();
                }
            }
        }

        static void MostrarAlumnos()
        {
            Console.WriteLine("\n--- Lista de Alumnos ---");
            var lista = servicio.ListarAlumnos();
            if (lista.Count == 0) Console.WriteLine("No hay registros.");

            foreach (var a in lista)
            {
                Console.WriteLine($"ID: {a.Id} | Nombre: {a.Nombre} | Correo: {a.Correo}");
            }
        }

        static void AgregarAlumno()
        {
            Console.WriteLine("\n--- Nuevo Registro ---");

            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Error: El ID debe ser un número válido.");
                return;
            }

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            var nuevo = new Alumno { Id = id, Nombre = nombre, Correo = correo };

            // El servicio nos dirá si hubo un error de duplicado o campos vacíos
            string resultado = servicio.RegistrarAlumno(nuevo);
            Console.WriteLine(resultado);
        }

        static void ModificarAlumno()
        {
            Console.Write("Ingrese el ID del alumno a modificar: ");
            int id = int.Parse(Console.ReadLine());

            // Primero pedimos los nuevos datos
            Console.Write("Nuevo Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Nuevo Correo: ");
            string correo = Console.ReadLine();

            var actualizado = new Alumno { Id = id, Nombre = nombre, Correo = correo };
            // Nota: Deberás tener un método 'Actualizar' en tu AlumnoService
            bool exito = servicio.Actualizar(actualizado);

            Console.WriteLine(exito ? "Modificado con éxito." : "No se encontró el alumno.");
        }

        static void EliminarAlumno()
        {
            Console.Write("Ingrese el ID a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            bool exito = servicio.DarDeBaja(id);
            Console.WriteLine(exito ? "Alumno eliminado." : "Error: ID no encontrado.");
        }
        static void BuscarAlumno()
        {
            Console.Write("\nIngrese el ID a buscar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID no válido.");
                return;
            }

            var alumno = servicio.BuscarPorId(id);

            if (alumno != null)
            {
                Console.WriteLine("\n--- Alumno Encontrado ---");
                Console.WriteLine($"ID: {alumno.Id}");
                Console.WriteLine($"Nombre: {alumno.Nombre}");
                Console.WriteLine($"Correo: {alumno.Correo}");
            }
            else
            {
                Console.WriteLine("No se encontró ningún alumno con ese ID.");
            }
        }
    }
}