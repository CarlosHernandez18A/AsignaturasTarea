using Asignaturas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignaturas.Repository
{
    public interface IAsignaturaRepository
    {
        List<Asignatura> GetAll();
    }
}
