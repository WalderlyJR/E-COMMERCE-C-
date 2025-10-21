using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjetoSouzaMvc.Models;

namespace ProjetoSouzaMvc.Data
{
    // Usmaos o usando o Entity Framework ter acesso ao banco de dados
    public class IphoneContext : DbContext
    {

       /*  Nosso construtor recebe as opções de configuração do DbContext, com isso é passado
        as opções para a classe base DbContext para configuração da a conexão (seria masi ou menos isso). */

        public IphoneContext(DbContextOptions<IphoneContext> options) : base(options) { }


        //o DbSet seria uma representação da nossa tabela, tem a interação com a coleção de iphones do banco dados. 

        public DbSet<IphoneModel> Iphones { get; set; }

    }
}


