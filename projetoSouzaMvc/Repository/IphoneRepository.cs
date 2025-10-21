using System;
using System.Collections.Generic;
using System.Linq;
using ProjetoSouzaMvc.Models;
using ProjetoSouzaMvc.Data;

namespace ProjetoSouzaMvc.Repository
{
    /* Implementa as operações definidas na interface IIphoneRepository.
       Responsável por manipular os dados no banco através do contexto. */
    public class IphoneRepository : IIphoneRepository
    {
        private readonly IphoneContext _iphoneContext;

        public IphoneRepository(IphoneContext iphoneContext)
        {
            _iphoneContext = iphoneContext;
        }

        public IphoneModel adicionar(IphoneModel iphone)
        {
            _iphoneContext.Iphones.Add(iphone);
            _iphoneContext.SaveChanges();
            return iphone;
        }

        public List<IphoneModel> listarIphones()
        {
            return _iphoneContext.Iphones.ToList();
        }

        public IphoneModel listarId(int id)
        {
            var iphone = _iphoneContext.Iphones.FirstOrDefault(x => x.Id == id);
            if (iphone == null)
                throw new Exception("iPhone não encontrado.");
            return iphone;
        }

        public IphoneModel editar(IphoneModel iphone)
        {
            var iphoneDB = _iphoneContext.Iphones.Find(iphone.Id);
            if (iphoneDB == null)
                throw new Exception("iPhone não encontrado para edição.");

            iphoneDB.Nome = iphone.Nome;
            iphoneDB.Preco = iphone.Preco;
            iphoneDB.Marca = iphone.Marca;
            iphoneDB.SistemaOperacional = iphone.SistemaOperacional;
            iphoneDB.MemoriaRAM = iphone.MemoriaRAM;
            iphoneDB.Cor = iphone.Cor;
            iphoneDB.TamanhoTela = iphone.TamanhoTela;
            iphoneDB.Armazenamento = iphone.Armazenamento;
            iphoneDB.ImagemProduto = iphone.ImagemProduto;

            _iphoneContext.SaveChanges();
            return iphoneDB;
        }

        public bool deletar(int id)
        {
            var iphoneDB = _iphoneContext.Iphones.Find(id);
            if (iphoneDB == null)
                throw new Exception("iPhone não encontrado para exclusão.");

            _iphoneContext.Iphones.Remove(iphoneDB);
            _iphoneContext.SaveChanges();
            return true;
        }
    }
}
