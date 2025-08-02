using Datos;
using Persistencia;
using System.Collections.Generic;

namespace Negocio
{
    public class AlumnoNegocio
    {
        private AlumnoPersistencia persistencia = new AlumnoPersistencia();

        public List<Alumno> ObtenerTodos()
        {
            return persistencia.ObtenerTodos();
        }

        public bool Crear(Alumno alumno)
        {
            return persistencia.Crear(alumno);
        }

        public bool Modificar(Alumno alumno)
        {
            return persistencia.Modificar(alumno);
        }

        public bool Eliminar(int id)
        {
            return persistencia.Eliminar(id);
        }
    }
}
