using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión
{
    public class Asignatura
    {
        public string Nombre { get; set; }
        public List<Grupo> Grupos { get; set; }

        public Asignatura(string nombre)
        {
            Nombre = nombre;
            Grupos = new List<Grupo>();
        }

        // Agregar un grupo a la asignatura
        public void AgregarGrupo(Grupo grupo)
        {
            Grupos.Add(grupo);
        }

        // Aquí como dice, muestra el reporte de calificaciones
        public void MostrarReporte()
        {
            Console.WriteLine($"\n===== Reporte de Asignatura: {Nombre} =====");
            foreach (var grupo in Grupos)
            {
                grupo.MostrarCalificaciones();
                Console.WriteLine($"Porcentaje de aprobados: {grupo.CalcularPorcentajeAprobados():F2}%\n");
            }
        }
    }

}
