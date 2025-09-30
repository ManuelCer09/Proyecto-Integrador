using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_genérico_de_gestión_de_datos_estudiantiles
{
    internal class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public double Calificacion { get; set; }

        public override string ToString()
        {
            return $"{Id} - {Nombre} - {Edad} años - {Calificacion}";
        }
    }
}
