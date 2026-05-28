using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBanco.RegrasDeNegocio
{
    public class Cliente:IAutenticacao
    {
        public int? ID { get; set; }
        public string? Nome { get; set; }
        public string? CPF { get; set; }
        public string? Telefone {  get; set; }

        public void Autenticar()
        {
            Console.WriteLine("Ter acesso as contas próprias");
        }
    }
}
