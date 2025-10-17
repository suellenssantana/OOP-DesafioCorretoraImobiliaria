using System;

namespace AppImobiliaria.Models
{
    public class Apartamento : Imovel
    {

        public Apartamento(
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
            => EstaAlugadoBool()
                ? $"O apartamento de n° {ObterNumero()} está alugado."
                : $"O apartamento de n° {ObterNumero()} está disponível.";
    }
}
