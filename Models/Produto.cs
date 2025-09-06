using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace estocai.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public decimal PrecoCusto { get; set; }
        public int QuantidadeEmEstoque { get; set; }
        public int UnidadeEmMedida { get; set; }
        public DateTime DataDeCadastro { get; set; } = DateTime.Now;
        public DateTime DataDeAtualizacao { get; set; } = DateTime.Now;
    }
}