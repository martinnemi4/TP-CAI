using Datos;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Persistencia
{
    public class MateriaPersistencia
    {
        public List<MateriaAlumno> ObtenerMateriasDelAlumno(int alumnoId)
        {
            var response = WebHelper.Get($"tpIntensivo/alumno/{alumnoId}/materias");
            if (!response.IsSuccessStatusCode) return new List<MateriaAlumno>();

            string json = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<MateriaAlumno>>(json);
        }

        public List<MateriaCarrera> ObtenerMateriasDeLaCarrera(int carreraId)
        {
            var response = WebHelper.Get($"tpIntensivo/materias/{carreraId}");
            if (!response.IsSuccessStatusCode) return new List<MateriaCarrera>();

            string json = response.Content.ReadAsStringAsync().Result;

            return JsonConvert.DeserializeObject<List<MateriaCarrera>>(json);
        }

    }
}
