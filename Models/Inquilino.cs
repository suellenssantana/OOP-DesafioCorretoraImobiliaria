using System;
using System.Linq;

namespace AppImobiliaria.Models
{
    public class Inquilino
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        private string _nome = "";
        private string _telefone = "";
        private string _cpf = "";

        public string Nome
        {
            get => _nome;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Preencha o campo nome!");
                _nome = value.Trim();
            }
        }
        public string Telefone
        {
            get => _telefone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Digite um telefone.");

                if (!value.All(char.IsDigit))
                    throw new ArgumentException("Digite um telefone válido (apenas números).");

                if (value.Length != 11)
                    throw new ArgumentException("Telefone deve ter 11 dígitos (DDD + 9 9999-9999).");

                _telefone = value;
            }
        }

        public string Cpf
        {
            get => _cpf;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Digite um CPF.");

                if (!value.All(char.IsDigit))
                    throw new ArgumentException("Digite um CPF válido (apenas números).");

                if (value.Length != 11)
                    throw new ArgumentException("CPF deve ter 11 dígitos.");

                _cpf = value;
            }
        }
        public Inquilino(string nome, string telefone, string cpf)
        {
            Nome = nome;
            Telefone = telefone;
            Cpf = cpf;
        }
        public override string ToString()
        {
            return $"Inquilino: {Nome} | Tel: {FormatarTelefone(_telefone)} | CPF: {FormatarCpf(_cpf)}";
        }
        private static string FormatarTelefone(string digitos)
        {
            var ddd = digitos[..2];
            var p1 = digitos.Substring(2, 5);
            var p2 = digitos.Substring(7, 4);
            return $"({ddd}) {p1}-{p2}";
        }
        private static string FormatarCpf(string digitos)
        {
            var p1 = digitos.Substring(0, 3);
            var p2 = digitos.Substring(3, 3);
            var p3 = digitos.Substring(6, 3);
            var p4 = digitos.Substring(9, 2);
            return $"{p1}.{p2}.{p3}-{p4}";
        }
    }
}
