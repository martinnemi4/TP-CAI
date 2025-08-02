using System.Collections.Generic;

namespace Datos
{
    public class MateriaCarrera
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public int horasSemanales { get; set; }
        public List<MateriaCarrera>? correlativas { get; set; }
    }
}
