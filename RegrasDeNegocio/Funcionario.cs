using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppBanco.RegrasDeNegocio
{
    public abstract class Funcionario
    {
        public int? ID { get; set; }
        public string? Nome { get; set; }
        public string? CPF { get; set; }

    }
}
