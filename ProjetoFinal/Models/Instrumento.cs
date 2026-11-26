
namespace ProjetoFinal.Models
{
    public class Instrumento
    {
        public Guid Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;
    }
}
