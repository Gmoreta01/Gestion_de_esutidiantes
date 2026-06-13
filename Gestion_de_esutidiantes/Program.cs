using System;
using System.Collections.Generic;

namespace SistemaEstudiantes
{
    class Estudiante
    {
        public int Id;
        public string Nombre;
        public string Apellido;
        public int Edad;
        public string Carrera;
        public double Promedio;
    }

    class Program
    {
        static List<Estudiante> lista = new List<Estudiante>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            DatosPrueba();

            bool salir = false;
            Console.WriteLine("=== SISTEMA DE ESTUDIANTES ===");

            while (!salir)
            {
                Console.WriteLine("\n-- Menu --");
                Console.WriteLine("1) Agregar");
                Console.WriteLine("2) Buscar");
                Console.WriteLine("3) Modificar");
                Console.WriteLine("4) Eliminar");
                Console.WriteLine("5) Listar todos");
                Console.WriteLine("6) Salir");
                Console.Write("Opcion: ");

                string op = Console.ReadLine();

                if (op == "1") Agregar();
                else if (op == "2") Buscar();
                else if (op == "3") Modificar();
                else if (op == "4") Eliminar();
                else if (op == "5") Listar(lista);
                else if (op == "6") { salir = true; Console.WriteLine("Saliendo..."); }
                else Console.WriteLine("Opcion no valida.");
            }
        }

        static void DatosPrueba()
        {
            lista.Add(new Estudiante { Id = nextId++, Nombre = "Juan", Apellido = "Perez", Edad = 20, Carrera = "Ingenieria", Promedio = 85.5 });
            lista.Add(new Estudiante { Id = nextId++, Nombre = "Maria", Apellido = "Gonzalez", Edad = 22, Carrera = "Medicina", Promedio = 91.0 });
            lista.Add(new Estudiante { Id = nextId++, Nombre = "Luis", Apellido = "Martinez", Edad = 19, Carrera = "Derecho", Promedio = 73.2 });
            lista.Add(new Estudiante { Id = nextId++, Nombre = "Ana", Apellido = "Ramirez", Edad = 21, Carrera = "Ingenieria", Promedio = 60.8 });
            lista.Add(new Estudiante { Id = nextId++, Nombre = "Pedro", Apellido = "Sanchez", Edad = 23, Carrera = "Arquitectura", Promedio = 78.4 });
        }

        static Estudiante BuscarId(int id)
        {
            foreach (Estudiante e in lista)
                if (e.Id == id) return e;
            return null;
        }

        static void VerEstudiante(Estudiante e)
        {
            Console.WriteLine("  ID       : " + e.Id);
            Console.WriteLine("  Nombre   : " + e.Nombre + " " + e.Apellido);
            Console.WriteLine("  Edad     : " + e.Edad);
            Console.WriteLine("  Carrera  : " + e.Carrera);
            Console.WriteLine("  Promedio : " + e.Promedio.ToString("F2"));
            Console.WriteLine("  Estado   : " + (e.Promedio >= 70 ? "Aprobado" : "Reprobado"));
        }

        static void Listar(List<Estudiante> lst)
        {
            if (lst.Count == 0)
            {
                Console.WriteLine("No hay registros.");
                return;
            }
            Console.WriteLine("\n  {0,-4} {1,-12} {2,-12} {3,-5} {4,-14} {5,-9} {6}",
                "ID", "Nombre", "Apellido", "Edad", "Carrera", "Promedio", "Estado");
            Console.WriteLine("  " + new string('-', 65));
            foreach (Estudiante e in lst)
            {
                string est = e.Promedio >= 70 ? "Aprobado" : "Reprobado";
                Console.WriteLine("  {0,-4} {1,-12} {2,-12} {3,-5} {4,-14} {5,-9:F2} {6}",
                    e.Id, e.Nombre, e.Apellido, e.Edad, e.Carrera, e.Promedio, est);
            }
            Console.WriteLine("  Total: " + lst.Count);
        }

        static void Agregar()
        {
            Console.WriteLine("\n-- Agregar Estudiante --");

            Console.Write("Nombre: ");
            string nom = Console.ReadLine().Trim();
            if (nom == "") { Console.WriteLine("El nombre no puede estar vacio."); return; }

            Console.Write("Apellido: ");
            string ape = Console.ReadLine().Trim();
            if (ape == "") { Console.WriteLine("El apellido no puede estar vacio."); return; }

            Console.Write("Edad: ");
            int edad;
            if (!int.TryParse(Console.ReadLine(), out edad) || edad < 15 || edad > 60)
            { Console.WriteLine("Edad no valida (15-60)."); return; }

            Console.Write("Carrera: ");
            string car = Console.ReadLine().Trim();
            if (car == "") { Console.WriteLine("La carrera no puede estar vacia."); return; }

            Console.Write("Promedio (0-100): ");
            double prom;
            if (!double.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out prom) || prom < 0 || prom > 100)
            { Console.WriteLine("Promedio no valido."); return; }

            lista.Add(new Estudiante { Id = nextId++, Nombre = nom, Apellido = ape, Edad = edad, Carrera = car, Promedio = prom });
            Console.WriteLine("Estudiante agregado con ID " + (nextId - 1) + ".");
        }

        static void Buscar()
        {
            bool volver = false;

            while (!volver)
            {
                Console.WriteLine("\n-- Buscar --");
                Console.WriteLine("1) Por ID");
                Console.WriteLine("2) Por nombre");
                Console.WriteLine("3) Por apellido");
                Console.WriteLine("4) Por carrera");
                Console.WriteLine("5) Por estado (aprobado/reprobado)");
                Console.WriteLine("6) Volver");
                Console.Write("Opcion: ");

                string op = Console.ReadLine();

                if (op == "6") { volver = true; continue; }

                List<Estudiante> res = new List<Estudiante>();

                if (op == "1")
                {
                    Console.Write("ID: ");
                    int id;
                    if (!int.TryParse(Console.ReadLine(), out id)) { Console.WriteLine("ID invalido."); continue; }
                    Estudiante e = BuscarId(id);
                    if (e == null) Console.WriteLine("No existe un estudiante con ese ID.");
                    else VerEstudiante(e);
                    continue;
                }
                else if (op == "2")
                {
                    Console.Write("Nombre: ");
                    string v = Console.ReadLine().ToLower();
                    foreach (Estudiante e in lista)
                        if (e.Nombre.ToLower().Contains(v)) res.Add(e);
                }
                else if (op == "3")
                {
                    Console.Write("Apellido: ");
                    string v = Console.ReadLine().ToLower();
                    foreach (Estudiante e in lista)
                        if (e.Apellido.ToLower().Contains(v)) res.Add(e);
                }
                else if (op == "4")
                {
                    Console.Write("Carrera: ");
                    string v = Console.ReadLine().ToLower();
                    foreach (Estudiante e in lista)
                        if (e.Carrera.ToLower().Contains(v)) res.Add(e);
                }
                else if (op == "5")
                {
                    Console.Write("Estado (aprobado/reprobado): ");
                    string v = Console.ReadLine().Trim().ToLower();
                    if (v == "aprobado")
                        foreach (Estudiante e in lista) { if (e.Promedio >= 70) res.Add(e); }
                    else if (v == "reprobado")
                        foreach (Estudiante e in lista) { if (e.Promedio < 70) res.Add(e); }
                    else { Console.WriteLine("Escriba 'aprobado' o 'reprobado'."); continue; }
                }
                else { Console.WriteLine("Opcion no valida."); continue; }

                Listar(res);
            }
        }

        static void Modificar()
        {
            Console.WriteLine("\n-- Modificar Estudiante --");
            Console.Write("ID del estudiante: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) { Console.WriteLine("ID invalido."); return; }

            Estudiante e = BuscarId(id);
            if (e == null) { Console.WriteLine("No se encontro ese ID."); return; }

            Console.WriteLine("Datos actuales:");
            VerEstudiante(e);
            Console.WriteLine("(Enter para dejar igual)");

            Console.Write("Nombre [" + e.Nombre + "]: ");
            string nom = Console.ReadLine().Trim();
            if (nom != "") e.Nombre = nom;

            Console.Write("Apellido [" + e.Apellido + "]: ");
            string ape = Console.ReadLine().Trim();
            if (ape != "") e.Apellido = ape;

            Console.Write("Edad [" + e.Edad + "]: ");
            string edadStr = Console.ReadLine().Trim();
            if (edadStr != "")
            {
                int edad;
                if (!int.TryParse(edadStr, out edad) || edad < 15 || edad > 60)
                    Console.WriteLine("Edad no valida, se deja la anterior.");
                else
                    e.Edad = edad;
            }

            Console.Write("Carrera [" + e.Carrera + "]: ");
            string car = Console.ReadLine().Trim();
            if (car != "") e.Carrera = car;

            Console.Write("Promedio [" + e.Promedio.ToString("F2") + "]: ");
            string promStr = Console.ReadLine().Trim();
            if (promStr != "")
            {
                double prom;
                if (!double.TryParse(promStr, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out prom) || prom < 0 || prom > 100)
                    Console.WriteLine("Promedio no valido, se deja el anterior.");
                else
                    e.Promedio = prom;
            }

            Console.WriteLine("Datos actualizados.");
        }

        static void Eliminar()
        {
            Console.WriteLine("\n-- Eliminar Estudiante --");
            Console.Write("ID del estudiante: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) { Console.WriteLine("ID invalido."); return; }

            Estudiante e = BuscarId(id);
            if (e == null) { Console.WriteLine("No se encontro ese ID."); return; }

            VerEstudiante(e);
            Console.Write("Seguro que desea eliminarlo? (s/n): ");
            string conf = Console.ReadLine().Trim().ToLower();

            if (conf == "s")
            {
                lista.Remove(e);
                Console.WriteLine("Estudiante eliminado.");
            }
            else
                Console.WriteLine("Operacion cancelada.");
        }
    }
}