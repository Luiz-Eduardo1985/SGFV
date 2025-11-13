using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGFV.Models
{
    public class Abastecimento
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
        public double QuantidadeLitros { get; set; }
        public decimal ValorTotal { get; set; }
        public string TipoCombustivel { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public int Quilometragem { get; set; }
    }
}