using Datos;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Persistencia
{
    public class CarreraPersistencia
    {
        public List<Carrera> ObtenerCarreras()
        {
            var response = WebHelper.Get("tpIntensivo/carreras");
            if (!response.IsSuccessStatusCode) return new List<Carrera>();

            string json = response.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<Carrera>>(json);
        }
    }
}
