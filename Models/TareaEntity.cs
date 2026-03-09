using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pruebagrupo22.Models
{
    [Table("Tareas")]
    public class TareaEntity
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(40)]
        public string? Tarea { get; set; }

        [Required, StringLength(120)]
        public string? Descripcion { get; set; }

        public bool Estatus { get; set; }
    }
}

