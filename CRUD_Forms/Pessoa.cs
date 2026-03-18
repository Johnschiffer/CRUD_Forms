using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Forms
{
    public class Pessoa
    {
        private static int idContador = 1;
        public Pessoa(string nome)
        {
            Nome = nome;
            Id = idContador++;
        }

        public int Id { get; private set; }
        public string Nome { get; private set; }

        public string UpdatePessoa(string nome)
        {
            return Nome = nome;
        }
    }
}
