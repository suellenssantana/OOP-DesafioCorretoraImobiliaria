using System;
using System.Collections.Generic;
using System.Linq;
using AppImobiliaria.Models;

namespace AppImobiliaria.Services
{
    public class ImoveisService
    {
        private readonly List<Imovel> _imoveis = new();

        public void AdicionarImovel(Imovel imovel)
        {
            if (imovel is null) throw new ArgumentNullException(nameof(imovel));
            _imoveis.Add(imovel);
        }
        public IReadOnlyList<Imovel> ListarImoveis() => _imoveis.AsReadOnly();

        public IReadOnlyList<Imovel> ListarImoveisDisponiveis()
            => _imoveis.Where(i => !i.EstaAlugadoBool()).ToList();

        public IReadOnlyList<Imovel> ListarImoveisAlugados()
            => _imoveis.Where(i => i.EstaAlugadoBool()).ToList();

        public bool RemoverImovel(Imovel imovel)
        {
            if (imovel is null) throw new ArgumentNullException(nameof(imovel));
            return _imoveis.Remove(imovel);
        }

        public bool RemoverPorId(Guid id)
        {
            var item = BuscarPorId(id);
            return item != null && _imoveis.Remove(item);
        }

        public Imovel? BuscarPorId(Guid id)
            => _imoveis.FirstOrDefault(i => i.ObterId() == id);

        public Imovel? BuscarImovelPorEndereco(string endereco)
        {
            if (string.IsNullOrWhiteSpace(endereco)) return null;
            var alvo = endereco.Trim();
            return _imoveis.FirstOrDefault(i =>
                string.Equals(i.ObterEndereco(), alvo, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<Imovel> BuscarPorBairro(string bairro)
        {
            if (string.IsNullOrWhiteSpace(bairro)) return Array.Empty<Imovel>();
            var alvo = bairro.Trim();
            return _imoveis
                .Where(i => string.Equals(i.ObterBairro(), alvo, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IReadOnlyList<Imovel> BuscarPorProprietario(string nomeProprietario)
        {
            if (string.IsNullOrWhiteSpace(nomeProprietario)) return Array.Empty<Imovel>();
            var alvo = nomeProprietario.Trim();
            return _imoveis
                .Where(i => string.Equals(i.ObterProprietario().Nome, alvo, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IReadOnlyList<string> ListarBairros()
            => _imoveis.Select(i => i.ObterBairro())
                       .Where(b => !string.IsNullOrWhiteSpace(b))
                       .Distinct(StringComparer.OrdinalIgnoreCase)
                       .OrderBy(b => b, StringComparer.OrdinalIgnoreCase)
                       .ToList();

        public bool Alugar(Guid id)
        {
            var i = BuscarPorId(id);
            if (i is null || i.EstaAlugadoBool()) return false;
            i.AlterarStatusAluguel(true);
            return true;
        }

        public bool Disponibilizar(Guid id)
        {
            var i = BuscarPorId(id);
            if (i is null || !i.EstaAlugadoBool()) return false;
            i.AlterarStatusAluguel(false);
            return true;
        }

        public decimal CalcularTotal(Guid id, int meses)
        {
            var i = BuscarPorId(id) ?? throw new ArgumentException("Imóvel não encontrado.", nameof(id));
            return i.CalcularAluguel(meses); 
        }

        public bool AtualizarValorMensal(Guid id, decimal novoValor)
        {
            var i = BuscarPorId(id);
            if (i is null) return false;
            i.AlterarValorMensal(novoValor); 
            return true;
        }
    }
}


