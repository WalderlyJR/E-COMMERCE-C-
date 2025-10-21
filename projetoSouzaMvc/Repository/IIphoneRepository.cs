using System.Collections.Generic;
using ProjetoSouzaMvc.Models;

namespace ProjetoSouzaMvc.Repository
{
    // contrato que define as operações para manipular os iPhones
    public interface IIphoneRepository
    {
        IphoneModel adicionar(IphoneModel iphone); 
        IphoneModel listarId(int id);                   
        List<IphoneModel> listarIphones();                       
        IphoneModel editar(IphoneModel iphone);
        bool deletar(int id);      
    }
}
