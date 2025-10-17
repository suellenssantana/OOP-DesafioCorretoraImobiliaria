using System;
using System.Linq;

namespace AppImobiliaria.Models
{
    public abstract class Imovel
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        protected string _endereco = "";
        protected int _numero;
        protected string _bairro = "";
        protected string _cidade = "";
        protected bool _alugado;
        protected Proprietario _proprietario;

        protected decimal _valorMensal;

        public Guid ObterId() => Id;
        public string ObterEndereco() => _endereco;
        public int ObterNumero() => _numero;
        public string ObterBairro() => _bairro;
        public string ObterCidade() => _cidade;
        public bool EstaAlugadoBool() => _alugado;
        public Proprietario ObterProprietario() => _proprietario;
        public decimal ObterValorMensal() => _valorMensal;

        public void AlterarProprietario(Proprietario novoProprietario)
        {
            _proprietario = novoProprietario ?? throw new ArgumentNullException(nameof(novoProprietario));
        }

        public void AlterarEndereco(string novo)
        {
            if (string.IsNullOrWhiteSpace(novo))
                throw new ArgumentException("Digite um endereço válido!");
            if (novo.Any(char.IsDigit))
                throw new ArgumentException("Não inclua número no campo Endereço.");
            _endereco = novo.Trim();
        }

        public void AlterarNumero(int numero)
        {
            if (numero <= 0)
                throw new ArgumentOutOfRangeException(nameof(numero), "Número deve ser > 0.");
            _numero = numero;
        }

        public void AlterarBairro(string bairro)
        {
            if (string.IsNullOrWhiteSpace(bairro))
                throw new ArgumentException("Digite um bairro válido!");
            _bairro = bairro.Trim();
        }

        public void AlterarCidade(string cidade)
        {
            if (string.IsNullOrWhiteSpace(cidade))
                throw new ArgumentException("Digite uma cidade válida!");
            _cidade = cidade.Trim();
        }

        public void AlterarStatusAluguel(bool alugado) => _alugado = alugado;

        public void AlterarValorMensal(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor mensal deve ser > 0.");
            _valorMensal = decimal.Round(valor, 2);
        }

        public string ContatoProprietario() => $"{_proprietario.Nome} | {_proprietario.Telefone}";

        public abstract decimal CalcularAluguel(int meses);

        public abstract string EstaAlugadoMsg();

        protected Imovel(string endereco, int numero, string bairro, string cidade, Proprietario proprietario, bool alugado = false)
        {
            AlterarEndereco(endereco);
            AlterarNumero(numero);
            AlterarBairro(bairro);
            AlterarCidade(cidade);
            _proprietario = proprietario ?? throw new ArgumentNullException(nameof(proprietario));
            _alugado = alugado;
        }
        public override string ToString()
            => $"{GetType().Name} || ID: {Id}\n" +
               $"{ObterEndereco()}, nº {ObterNumero()} - {ObterBairro()}, {ObterCidade()} | " +
               $"{ObterValorMensal():c}/mês | {(EstaAlugadoBool() ? "ALUGADO" : "DISPONÍVEL")} | " +
               $"Proprietário: {ObterProprietario().Nome}";
    }
}
