using System.ComponentModel.DataAnnotations;

namespace IMCAppNet8.Models
{
    public class HistorialIMC
    {
        [Key]
        public int Id { get; set; }
        public double Peso { get; set; }
        public double Estatura { get; set; }
        public double IMC { get; set; }
        public string Clasificacion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
