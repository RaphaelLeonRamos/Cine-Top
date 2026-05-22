namespace CineTop.API.modelos
{
    public class Filme
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Sala { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Diretor { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public int CapacidadeTotal { get; set; }
        public DateTime DataSessao { get; set; } = DateTime.Now;
        public decimal PrecoPadrao { get; set; }
        public int DuracaoMinutos { get; set; } = 120;
        public string Classificacao { get; set; } = "14 anos";
        public string Sinopse { get; set; } = string.Empty;
        public string? ImagemUrl { get; set; }
    }
}

