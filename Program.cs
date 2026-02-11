using System;

namespace MapaDeClases
// Practica P2 - Mapa de Clases
// Programación Orientada a Objetos
// Jeferson Flores Paniagua
// Matrícula: 2024-0260
{

    public class MiembroDeLaComunidad
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Gmail { get; set; }

        public MiembroDeLaComunidad(string nombre, int edad, string gmail)
        {
            Nombre = nombre;
            Edad = edad;
            Gmail = gmail;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Gmail: {Gmail}");
        }
    }

    public class Estudiante : MiembroDeLaComunidad
    {
        public string Carrera { get; set; }

        public Estudiante(string nombre, int edad, string gmail, string carrera)
            : base(nombre, edad, gmail)
        {
            Carrera = carrera;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Carrera: {Carrera}");
        }
    }

    public class ExAlumno : MiembroDeLaComunidad
    {
        public int AnioGraduacion { get; set; }

        public ExAlumno(string nombre, int edad, string gmail, int anioGraduacion)
            : base(nombre, edad, gmail)
        {
            AnioGraduacion = anioGraduacion;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Año de graduación: {AnioGraduacion}");
        }
    }

    public class Empleado : MiembroDeLaComunidad
    {
        public double Salario { get; set; }

        public Empleado(string nombre, int edad, string gmail, double salario)
            : base(nombre, edad, gmail)
        {
            Salario = salario;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Salario: {Salario}");
        }
    }

    public class Docente : Empleado
    {
        public string Asignatura { get; set; }

        public Docente(string nombre, int edad, string gmail, double salario, string asignatura)
            : base(nombre, edad, gmail, salario)
        {
            Asignatura = asignatura;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Asignatura: {Asignatura}");
        }
    }

    public class Administrativo : Empleado
    {
        public string Departamento { get; set; }

        public Administrativo(string nombre, int edad, string gmail, double salario, string departamento)
            : base(nombre, edad, gmail, salario)
        {
            Departamento = departamento;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Departamento: {Departamento}");
        }
    }


    public class Administrador : Docente
    {
        public string Cargo { get; set; }

        public Administrador(string nombre, int edad, string gmail, double salario, string asignatura, string cargo)
            : base(nombre, edad, gmail, salario, asignatura)
        {
            Cargo = cargo;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Cargo: {Cargo}");
        }
    }

    public class Maestro : Docente
    {
        public int HorasClase { get; set; }

        public Maestro(string nombre, int edad, string gmail, double salario, string asignatura, int horasClase)
            : base(nombre, edad, gmail, salario, asignatura)
        {
            HorasClase = horasClase;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Horas de clase: {HorasClase}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE LA COMUNIDAD ===\n");

            MiembroDeLaComunidad miembro =
                new MiembroDeLaComunidad("Jeferson Flores Paniagua", 20, "jefersonfp@gmail.com");
            miembro.MostrarInformacion();
            Console.WriteLine();

            Empleado empleado =
                new Empleado("Brayan Emil Perez", 23, "brayanp23@gmail.com", 58000);
            empleado.MostrarInformacion();
            Console.WriteLine();

            Docente docente =
                new Docente("Sofia Muñoz", 38, "sofia.munoz@gmail.com", 60000, "Física");
            docente.MostrarInformacion();
            Console.WriteLine();

            Administrativo administrativo =
                new Administrativo("Carlos Moreno Diaz", 39, "carlos.moreno@gmail.com", 52000, "TI");
            administrativo.MostrarInformacion();
            Console.WriteLine();

            Administrador administrador =
                new Administrador("Jose Valdez", 45, "jose.valdez@gmail.com", 65000, "Gestión", "Director Académico");
            administrador.MostrarInformacion();
            Console.WriteLine();

            Maestro maestro =
                new Maestro("Pedro Montero", 50, "pedro.montero@gmail.com", 60000, "Programación", 24);
            maestro.MostrarInformacion();
            Console.WriteLine();

            Estudiante estudiante =
                new Estudiante("Elizabeth Infante", 20, "elizabeth.infante@gmail.com", "Desarrollo de Software");
            estudiante.MostrarInformacion();
            Console.WriteLine();

            ExAlumno exAlumno =
                new ExAlumno("Maria Ortega Aracena", 21, "maria.ortega@gmail.com", 2019);
            exAlumno.MostrarInformacion();

            Console.ReadKey();
        }
    }
}


