namespace Datos
{
    public class Docente
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }

        // Profesor, Ayudante, Ayudante Ad Honorem
        public string tipoDocente { get; set; }
    }
}
