using Datos;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;

namespace Persistencia
{
    public class AlumnoPersistencia
    {
        public List<MateriaAlumno> ObtenerMateriasDelAlumno(int alumnoId)
        {
            var response = WebHelper.Get($"tpIntensivo/alumno/{alumnoId}/materias");
            if (!response.IsSuccessStatusCode)
                return new List<MateriaAlumno>();

            string json = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<MateriaAlumno>>(json);
        }
        public List<Alumno> ObtenerTodos()
        {
            var response = WebHelper.Get("tpIntensivo/alumno");
            if (!response.IsSuccessStatusCode) return new List<Alumno>();

            string json = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<Alumno>>(json);
        }

        public bool InscribirseAFinal(int alumnoId, int idMateria)
        {
            var payload = new { idMateria = idMateria };
            string json = JsonConvert.SerializeObject(payload);
            var response = WebHelper.Post($"tpIntensivo/alumno/{alumnoId}/materias", json);
            return response.IsSuccessStatusCode;
        }


        public bool Crear(Alumno alumno)
        {
            string json = JsonConvert.SerializeObject(alumno);
            var response = WebHelper.Post("tpIntensivo/alumno", json);
            return response.IsSuccessStatusCode;
        }

        public bool Modificar(Alumno alumno)
        {
            string json = JsonConvert.SerializeObject(alumno);
            var response = WebHelper.Put($"tpIntensivo/alumno/{alumno.id}", json);
            return response.IsSuccessStatusCode;
        }

        public bool Eliminar(int id)
        {
            var response = WebHelper.Delete($"tpIntensivo/alumno/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
