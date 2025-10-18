using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión
{
    public abstract class Estudiante
    {
        public string Nombre { get; set; }
        public string Matricula { get; set; }
        public double Calificacion { get; set; }

        public Estudiante(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula;
            Calificacion = 0;
        }

        // Esto está para mostrar la información een general
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"Nombre: {Nombre} | Matrícula: {Matricula} | Nota: {Calificacion}");
        }

        // Método para calcular la nota
        public abstract void CalcularNota(double examen, double practica);
    }

}
