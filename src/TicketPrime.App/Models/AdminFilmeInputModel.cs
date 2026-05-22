using System.ComponentModel.DataAnnotations;

namespace CineTop.App.Models;

public class AdminFilmeInputModel
{
    [Required(ErrorMessage = "Informe o nome do filme.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a sala da sessão.")]
    public string Sala { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a cidade do cinema.")]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o diretor do filme.")]
    public string Diretor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o gênero do filme.")]
    public string Genero { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "A capacidade deve ser maior que zero.")]
    public int CapacidadeTotal { get; set; } = 1000;

    public DateTime DataSessao { get; set; } = DateTime.Now.AddDays(15);

    [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor valido.")]
    public decimal PrecoPadrao { get; set; } = 99.90m;

    [Range(30, 400, ErrorMessage = "Informe uma duração válida em minutos.")]
    public int DuracaoMinutos { get; set; } = 120;

    [Required(ErrorMessage = "Informe a classificação indicativa.")]
    public string Classificacao { get; set; } = "14 anos";

    [Required(ErrorMessage = "Informe uma sinopse curta.")]
    public string Sinopse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione uma imagem do filme.")]
    public string ImagemUrl { get; set; } = string.Empty;
}
