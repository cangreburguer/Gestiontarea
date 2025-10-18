using Gestión;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Sistema de Gestión de Estudiantes ===");

        // Aquí creamos asignatura y grupos
        Asignatura asignatura = new Asignatura("Programación I");
        Grupo grupoA = new Grupo("Grupo A");
        Grupo grupoB = new Grupo("Grupo B");

        asignatura.AgregarGrupo(grupoA);
        asignatura.AgregarGrupo(grupoB);

        // Aquí la entrada de datos
        Console.Write("¿Cuántos estudiantes desea registrar?: ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nEstudiante {i + 1}:");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Matrícula: ");
            string matricula = Console.ReadLine();
            Console.Write("Tipo (1=Presencial, 2=Distancia): ");
            int tipo = int.Parse(Console.ReadLine());

            Estudiante estudiante;
            if (tipo == 1)
                estudiante = new EstudiantePresencial(nombre, matricula);
            else
                estudiante = new EstudianteDistancia(nombre, matricula);

            Console.Write("Nota de examen: ");
            double examen = double.Parse(Console.ReadLine());
            Console.Write("Nota de práctica: ");
            double practica = double.Parse(Console.ReadLine());

            estudiante.CalcularNota(examen, practica);

            Console.Write("Agregar a (1=Grupo A, 2=Grupo B): ");
            int grupoSeleccion = int.Parse(Console.ReadLine());
            if (grupoSeleccion == 1)
                grupoA.AgregarEstudiante(estudiante);
            else
                grupoB.AgregarEstudiante(estudiante);
        }

        // Muestra el reporte
        asignatura.MostrarReporte();
    }
}
