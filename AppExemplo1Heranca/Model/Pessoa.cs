using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppExemplo1Heranca.Model
{
    public class Pessoa
    {
        private string nome;
        private string telefone;
        private string endereco;

        public string Nome { get => nome; set => nome = value; }
        public string Telefone { get => telefone; set => telefone = value; }
        public string Endereco { get => endereco; set => endereco = value; }

        public double CalcularImpostoRenda()
        {
            return 0.0;
        
        }
    }


}
