using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión
{
    
        public class EstudiantePresencial : Estudiante
        {
            public EstudiantePresencial(string nombre, string matricula) : base(nombre, matricula) { }

            public override void CalcularNota(double examen, double practica)
            {
                Calificacion = (examen * 0.7) + (practica * 0.3);
            }

            public override void MostrarInfo()
            {
                Console.WriteLine($"[Presencial] {Nombre} - {Matricula} - Nota Final: {Calificacion}");
            }
        }
    }


