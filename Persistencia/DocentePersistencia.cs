using Datos;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;

namespace Persistencia
{
    public class DocentePersistencia
    {
        public List<Docente> ObtenerTodos()
        {
            var response = WebHelper.Get("tpIntensivo/docente");
            if (!response.IsSuccessStatusCode) return new List<Docente>();

            string json = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<Docente>>(json);
        }

        public bool Crear(Docente docente)
        {
            string json = JsonConvert.SerializeObject(docente);
            var response = WebHelper.Post("tpIntensivo/docente", json);
            return response.IsSuccessStatusCode;
        }

        public bool Modificar(Docente docente)
        {
            string json = JsonConvert.SerializeObject(docente);
            var response = WebHelper.Put($"tpIntensivo/docente/{docente.id}", json);
            return response.IsSuccessStatusCode;
        }

        public bool Eliminar(int id)
        {
            var response = WebHelper.Delete($"tpIntensivo/docente/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
