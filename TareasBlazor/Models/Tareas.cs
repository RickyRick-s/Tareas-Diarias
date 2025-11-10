namespace TareasBlazor.Models
{
    public class Tareas
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public DateTime fechaCreacion { get; set; } = DateTime.Now;
        public DateTime? fecha { get; set; }
        public bool Completada { get; set; }

        public int? TipoTareaId { get; set; }
        public TipoTarea? TipoTarea { get; set; }
        public string? ImagenUrl { get; set; }
    }
}
