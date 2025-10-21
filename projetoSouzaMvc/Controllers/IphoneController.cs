using ProjetoSouzaMvc.Models;
using ProjetoSouzaMvc.Repository;
using Microsoft.AspNetCore.Mvc;

namespace ProjetoSouzaMvc.Controllers
{
    public class IphoneController : Controller
    {
        private readonly IIphoneRepository _iphoneRepository;

        public IphoneController(IIphoneRepository iphoneRepository)
        {
            _iphoneRepository = iphoneRepository;
        }

        // LISTAGEM
       public IActionResult Iphones()
{
    var iphones = _iphoneRepository.listarIphones();
    return View(iphones);
}

        // FORM DE CRIAÇÃO
        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(IphoneModel iphone, IFormFile imagemProduto)
        {
            if (!ModelState.IsValid) return View(iphone);

            try
            {
                if (imagemProduto?.Length > 0)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", imagemProduto.FileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    imagemProduto.CopyTo(stream);

                    iphone.ImagemProduto = "/img/" + imagemProduto.FileName;
                }

                _iphoneRepository.adicionar(iphone);
                TempData["Sucesso"] = "iPhone adicionado com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao adicionar iPhone: " + ex.Message;
                return View(iphone);
            }
        }

        // EDIÇÃO
        public IActionResult Editar(int id)
        {
            try
            {
                var iphone = _iphoneRepository.listarId(id);
                return View(iphone);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Editar(IphoneModel iphone, IFormFile imagemProduto)
        {
            if (!ModelState.IsValid) return View(iphone);

            try
            {
                if (imagemProduto != null && imagemProduto.Length > 0)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", imagemProduto.FileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    imagemProduto.CopyTo(stream);

                    iphone.ImagemProduto = "/img/" + imagemProduto.FileName;
                }

                _iphoneRepository.editar(iphone);
                TempData["Sucesso"] = "iPhone atualizado com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao editar: " + ex.Message;
                return View(iphone);
            }
        }

        // CONFIRMAR EXCLUSÃO
        public IActionResult ConfirmaDeletar(int id)
        {
            try
            {
                var iphone = _iphoneRepository.listarId(id);
                return View(iphone);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Deletar(int id)
        {
            try
            {
                _iphoneRepository.deletar(id);
                TempData["Sucesso"] = "iPhone removido!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao remover: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
