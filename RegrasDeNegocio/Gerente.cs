using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBanco.RegrasDeNegocio
{
    public class Gerente:Funcionario, IAutenticacao
    {
        public void Autenticar()
        {
            Console.WriteLine("Ter acesso as contas da minha âgencia");
        }
    }
}
