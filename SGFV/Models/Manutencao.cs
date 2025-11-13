using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGFV.Models
{
    public class Manutencao
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
        public string Tipo { get; set; } = "Preventiva";
        public DateTime Data { get; set; } = DateTime.Now;
        public int Quilometragem { get; set; }
        public string ItensSubstituidos { get; set; } = string.Empty;
        public string Oficina { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime ProximaRevisao { get; set; }
    }
}