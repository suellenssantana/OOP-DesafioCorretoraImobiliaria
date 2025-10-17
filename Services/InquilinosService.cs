using System;
using System.Collections.Generic;
using System.Linq;
using AppImobiliaria.Models;

namespace AppImobiliaria.Services
{
    public class InquilinosService
    {
        private readonly List<(Guid ImovelId, Inquilino Inquilino)> _registros = new();

        public void Vincular(Guid imovelId, Inquilino inquilino)
        {
            if (inquilino is null) throw new ArgumentNullException(nameof(inquilino));
            if (_registros.Any(r => r.ImovelId == imovelId))
                throw new InvalidOperationException("Este imóvel já possui um inquilino vinculado.");

            _registros.Add((imovelId, inquilino));
        }

        public void Trocar(Guid imovelId, Inquilino novoInquilino)
        {
            if (novoInquilino is null) throw new ArgumentNullException(nameof(novoInquilino));

            var idx = _registros.FindIndex(r => r.ImovelId == imovelId);
            if (idx >= 0) _registros[idx] = (imovelId, novoInquilino);
            else _registros.Add((imovelId, novoInquilino));
        }
        public bool DesvincularPorImovel(Guid imovelId)
            => _registros.RemoveAll(r => r.ImovelId == imovelId) > 0;

        public Inquilino? ObterPorImovel(Guid imovelId)
            => _registros.FirstOrDefault(r => r.ImovelId == imovelId).Inquilino;

        public IReadOnlyList<(Guid ImovelId, Inquilino Inquilino)> ListarTodos()
            => _registros.AsReadOnly();


        public IReadOnlyList<(Guid ImovelId, Inquilino Inquilino)> ListarPorCpf(string cpfFormatadoOuNao)
        {
            var digitos = SomenteDigitos(cpfFormatadoOuNao);
            if (digitos.Length != 11) return Array.Empty<(Guid, Inquilino)>();
            return _registros
                .Where(r => SomenteDigitos(r.Inquilino.Cpf) == digitos)
                .ToList()
                .AsReadOnly();
        }

        private static string SomenteDigitos(string? s)
            => string.IsNullOrWhiteSpace(s) ? "" : new string(s.Where(char.IsDigit).ToArray());
    }
}
