using System;

namespace AppImobiliaria.Models
{
    public class Casa : Imovel
    {
        public Casa(
            string endereco,
            int numero,
            string bairro,
            string cidade,
            Proprietario proprietario,
            decimal valorMensal,
            bool alugado = false)
            : base(endereco, numero, bairro, cidade, proprietario, alugado)
        {
            AlterarValorMensal(valorMensal);
        }

        public override decimal CalcularAluguel(int meses)
        {
            if (meses <= 0) throw new ArgumentOutOfRangeException(nameof(meses));
            return ObterValorMensal() * meses;
        }

        public override string EstaAlugadoMsg()
            => EstaAlugadoBool() ? "A casa está alugada." : "A casa está disponível.";
    }
}
