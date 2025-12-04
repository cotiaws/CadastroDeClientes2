using CadastroDeClientes.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeClientes.Servicos
{
    /// <summary>
    /// Classe de serviço para realizar operações com cliente.
    /// </summary>
    public class ServicoCliente
    {
        /// <summary>
        /// Método para exportar e salvar os dados do cliente em arquivo
        /// </summary>
        public void ExportarDados(Cliente cliente)
        {
            //Abrindo um arquivo em modo de escrita
            var streamWriter = new StreamWriter("c:\\temp\\clientes.txt", true);

            //Escrever os dados do cliente no arquivo
            streamWriter.WriteLine(cliente.Id);
            streamWriter.WriteLine(cliente.Nome);
            streamWriter.WriteLine(cliente.DataNascimento);
            streamWriter.WriteLine(cliente.Telefone);
            streamWriter.WriteLine(cliente.Email);
            streamWriter.WriteLine(cliente.Cpf);
            streamWriter.WriteLine(cliente.DataHoraCadastro);
            streamWriter.WriteLine("...");

            //Fechando o arquivo
            streamWriter.Close();
        }
    }
}
