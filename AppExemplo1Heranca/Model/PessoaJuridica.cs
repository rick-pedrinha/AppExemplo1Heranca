using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppExemplo1Heranca.Model
{
    public class PessoaJuridica: Pessoa
    {
        private string cnpj;
        private string inscricaoEstadual;
        private string isncricaoMunicipal;

        public string Cnpj { get => cnpj; set => cnpj = value; }
        public string InscricaoEstadual { get => inscricaoEstadual; set => inscricaoEstadual = value; }
        public string IsncricaoMunicipal { get => isncricaoMunicipal; set => isncricaoMunicipal = value; }
    }
}
