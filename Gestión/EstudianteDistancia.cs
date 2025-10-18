using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión
{
   
        public class EstudianteDistancia : Estudiante
        {
            public EstudianteDistancia(string nombre, string matricula) : base(nombre, matricula) { }

            public override void CalcularNota(double examen, double practica)
            {
                Calificacion = (examen * 0.5) + (practica * 0.5);
            }

            public override void MostrarInfo()
            {
                Console.WriteLine($"[Distancia] {Nombre} - {Matricula} - Nota Final: {Calificacion}");
            }
        }
    }


