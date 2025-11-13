using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SGFV.Models
{
    public class Peca
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CodigoEstoque { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public string Fornecedor { get; set; } = string.Empty;
    }
}