using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGFV.Models
{
    public class Alocacao
    {
        public int Id { get; set; }
        public int VeiculoId { get; set; }
        public string LocalOrigem { get; set; } = string.Empty;
        public string LocalDestino { get; set; } = string.Empty;
        public DateTime DataTransferencia { get; set; } = DateTime.Now;
        public string UsuarioResponsavel { get; set; } = string.Empty;
    }
}