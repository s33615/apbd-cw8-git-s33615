using System.ComponentModel.DataAnnotations;

namespace ComputerApi.Models
{
    public class ComponentType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Abbreviation { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        // Właściwość nawigacyjna
        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}