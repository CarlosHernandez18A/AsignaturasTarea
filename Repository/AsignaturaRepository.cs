using Asignaturas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignaturas.Repository
{
    public class AsignaturaRepository : IAsignaturaRepository
    {
        public List<Asignatura> GetAll()
        {
            return new List<Asignatura>
    {
        new Asignatura("Matematicas","Clase General","Ing.Industrial"),
        new Asignatura("PE","Clase General","Ing.Civil, Sistemas, Industrial"),
        new Asignatura("BD","Clase General","Ing.Sistemas"),
        new Asignatura("AD","Clase General","Ing.Industrial"),
        new Asignatura("Matematicas","Clase General","Ing.Industrial"),
        new Asignatura("Fisica","Clase General","Ing.Civil") 
    };
        }
    }
}
