using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión
{
    public class Grupo
    {
        public string NombreGrupo { get; set; }
        public List<Estudiante> Estudiantes { get; set; }

        public Grupo(string nombreGrupo)
        {
            NombreGrupo = nombreGrupo;
            Estudiantes = new List<Estudiante>();
        }

        // Agregar un estudiante al grupo
        public OperationResult AgregarEstudiante(Estudiante estudiante)
        {
            Estudiantes.Add(estudiante);
            return new OperationResult($"Estudiante {estudiante.Nombre} agregado al grupo {NombreGrupo}.", true);
        }

        // Muestra las calificaciones de todos los estudiantes
        public void MostrarCalificaciones()
        {
            Console.WriteLine($"\n📘 Grupo: {NombreGrupo}");
            foreach (var e in Estudiantes)
                e.MostrarInfo();
        }

        // Calcular el porcentaje de aprobados
        public double CalcularPorcentajeAprobados()
        {
            if (Estudiantes.Count == 0) return 0;
            int aprobados = 0;
            foreach (var e in Estudiantes)
                if (e.Calificacion >= 70) aprobados++;

            return (aprobados * 100.0) / Estudiantes.Count;
        }
    }

}
