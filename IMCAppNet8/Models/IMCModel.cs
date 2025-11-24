using System.ComponentModel.DataAnnotations;

namespace IMCAppNet8.Models
{
    public class IMCModel
    {
        [Required]
        [Range(1,500)]
        public double Peso { get; set; }

        [Required]
        [Range(0.5,3)]
        public double Estatura { get; set; }

        public double Resultado { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
    }
}
