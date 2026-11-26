
using ProjetoFinal.Models;

namespace ProjetoFinal.Services
{
    public static class InstrumentoMapper
    {
        public static Instrumento Converter(InstrumentoDTO dto)
        {
            return new Instrumento
            {
                Id = dto.Id,
                Nome = dto.Nome,
                Preco = dto.Preco,
                Tipo = dto.Categoria,
                Marca = dto.Marca,
                Descricao = dto.Descricao
            };
        }

        public static List<Instrumento> ConverterLista(
            IEnumerable<InstrumentoDTO> instrumentos)
        {
            return instrumentos
                .Select(Converter)
                .ToList();
        }
    }
}
