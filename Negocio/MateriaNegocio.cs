using Datos;
using Persistencia;
using System.Collections.Generic;
using System.Linq;

namespace Negocio
{
    public class MateriaNegocio
    {
        private readonly MateriaPersistencia materiaPersistencia = new();
        private readonly AlumnoPersistencia alumnoPersistencia = new();
        private readonly CarreraPersistencia carreraPersistencia = new();

        public bool InscribirseAFinal(int alumnoId, int idMateria)
        {
            return alumnoPersistencia.InscribirseAFinal(alumnoId, idMateria);
        }

        public List<MateriaAlumno> ObtenerFinalesPendientes(int alumnoId)
        {
            var materiasAlumno = alumnoPersistencia.ObtenerMateriasDelAlumno(alumnoId);

            return materiasAlumno
                .Where(m => m.condicion == "REGULAR" || m.condicion == "INSCRIPTO")
                .ToList();
        }

        public List<MateriaCarrera> ObtenerMateriasDisponibles(int alumnoId)
        {
            // 1. Materias que ya cursó el alumno
            var materiasAlumno = alumnoPersistencia.ObtenerMateriasDelAlumno(alumnoId);

            var materiasAprobadas = materiasAlumno
                .Where(m => m.condicion == "APROBADO")
                .Select(m => m.nombre)
                .ToList();

            var materiasEnCurso = materiasAlumno
                .Where(m => m.condicion == "INSCRIPTO")
                .Select(m => m.nombre)
                .ToList();

            // 2. Obtener todas las carreras
            var carreras = carreraPersistencia.ObtenerCarreras();

            // 3. Acumular materias inscribibles sin duplicados
            var materiasDisponibles = new List<MateriaCarrera>();
            var idsAgregados = new HashSet<int>();

            foreach (var carrera in carreras)
            {
                var materiasCarrera = materiaPersistencia.ObtenerMateriasDeLaCarrera(carrera.id);

                foreach (var materia in materiasCarrera)
                {
                    // Ya cursada o inscripto
                    if (materiasAprobadas.Contains(materia.nombre) || materiasEnCurso.Contains(materia.nombre))
                        continue;

                    // Verificar correlativas
                    var correlativas = materia.correlativas ?? new List<MateriaCarrera>();
                    bool cumpleCorrelativas = correlativas.All(c => materiasAprobadas.Contains(c.nombre));

                    if (cumpleCorrelativas && !idsAgregados.Contains(materia.id))
                    {
                        materiasDisponibles.Add(materia);
                        idsAgregados.Add(materia.id);
                    }
                }
            }


            return materiasDisponibles;
        }
    }
}
