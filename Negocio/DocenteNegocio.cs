using Datos;
using Persistencia;
using System.Collections.Generic;

namespace Negocio
{
    public class DocenteNegocio
    {
        private DocentePersistencia persistencia = new DocentePersistencia();

        public List<Docente> ObtenerTodos()
        {
            return persistencia.ObtenerTodos();
        }

        public bool Crear(Docente docente)
        {
            return persistencia.Crear(docente);
        }

        public bool Modificar(Docente docente)
        {
            return persistencia.Modificar(docente);
        }

        public bool Eliminar(int id)
        {
            return persistencia.Eliminar(id);
        }
    }
}
