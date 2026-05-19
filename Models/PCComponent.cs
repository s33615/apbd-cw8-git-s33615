using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerApi.Models
{
    public class PCComponent
    {
        public int PCId { get; set; }

        [Column(TypeName = "char(10)")]
        public string ComponentCode { get; set; } = null!;

        public int Amount { get; set; }

        // Właściwości nawigacyjne
        public PC PC { get; set; } = null!;
        public Component Component { get; set; } = null!;
    }
}