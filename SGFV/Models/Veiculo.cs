namespace SGFV.Models
{
    public class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Renavam { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Quilometragem { get; set; }
        public string Situacao { get; set; } = "ativo";
        public string LocalAlocacao { get; set; } = string.Empty;
    }
}
