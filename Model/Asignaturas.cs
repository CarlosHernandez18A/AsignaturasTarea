using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignaturas.Model
{
    public class Asignatura
    {
        
        public string NombreAsignatura { get; set; }
        public string NombreCarrera { get; set; }

        public string Descripcion { get; set; }

        public Asignatura(string n,string d,string c)
        {
           NombreAsignatura = n;
            NombreCarrera = d;
            Descripcion = c;            

        }
    }
}
