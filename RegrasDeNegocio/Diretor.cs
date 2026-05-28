using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBanco.RegrasDeNegocio
{
    public class Diretor:Funcionario,IAutenticacao
    {
        public void Autenticar()
        {
            Console.WriteLine("Ter acesso a todas as contas");
        }

    }
}
