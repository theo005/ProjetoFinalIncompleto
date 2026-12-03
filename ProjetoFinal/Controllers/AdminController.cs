
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProjetoFinal.Models;
using ProjetoFinal.Services;

namespace ProjetoFinal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApiService _apiService;

        public AdminController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // =========================
        // PRODUTOS
        // =========================

        public async Task<IActionResult> Produtos(string? busca)
        {
            try
            {
                var resultado =
                    await _apiService.GetAsync<PaginadoDTO<InstrumentoDTO>>(
                        "Instrumentos");

                var instrumentos = resultado?.Itens ?? new List<InstrumentoDTO>();

                if (!string.IsNullOrWhiteSpace(busca))
                {
                    instrumentos = instrumentos
                        .Where(p =>
                            p.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                            p.Marca.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                            p.Categoria.Contains(busca, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                var model = new ProdutoAdminViewModel
                {
                    Instrumentos = instrumentos
                };

                return View(model);
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar os produtos. Verifique se a API está funcionando.";
                return View(new ProdutoAdminViewModel());
            }
        }

        public async Task<IActionResult> NovoProduto()
        {
            var model = new ProdutoAdminViewModel();

            await CarregarOpcoes(model);

            return View("ProdutoFormulario", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NovoProduto(ProdutoAdminViewModel model)
        {
            try
            {
                var dados = new
                {
                    Identificação = model.Identificacao,
                    Nome = model.Nome,
                    Preco = model.Preco,
                    Descricao = model.Descricao,
                    Estoque = model.Estoque,
                    IdCategoria = model.IdCategoria,
                    IdMarca = model.IdMarca
                };

                await _apiService.PostAsync<object, object>(
                    "Instrumentos", dados);

                TempData["Sucesso"] = "Produto cadastrado com sucesso!";
                return RedirectToAction(nameof(Produtos));
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível cadastrar o produto. Confira os dados e tente novamente.";
                await CarregarOpcoes(model);
                return View("ProdutoFormulario", model);
            }
        }

        public async Task<IActionResult> EditarProduto(Guid id)
        {
            try
            {
                var instrumento =
                    await _apiService.GetAsync<InstrumentoDTO>(
                        $"Instrumentos/{id}");

                if (instrumento == null)
                    return NotFound();

                var model = new ProdutoAdminViewModel
                {
                    Id = instrumento.Id,
                    Identificacao = instrumento.Identificação,
                    Nome = instrumento.Nome,
                    Preco = instrumento.Preco,
                    Descricao = instrumento.Descricao,
                    Estoque = instrumento.Estoque
                };

                await CarregarOpcoes(model);

                model.IdCategoria = model.Categorias
                    .FirstOrDefault(c => c.Nome == instrumento.Categoria)?.Id ?? Guid.Empty;

                model.IdMarca = model.Marcas
                    .FirstOrDefault(m => m.Nome == instrumento.Marca)?.Id ?? Guid.Empty;

                return View("ProdutoFormulario", model);
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar o produto.";
                return RedirectToAction(nameof(Produtos));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarProduto(ProdutoAdminViewModel model)
        {
            try
            {
                var dados = new
                {
                    Id = model.Id,
                    Identificação = model.Identificacao,
                    Nome = model.Nome,
                    Preco = model.Preco,
                    Descricao = model.Descricao,
                    Estoque = model.Estoque,
                    IdCategoria = model.IdCategoria,
                    IdMarca = model.IdMarca
                };

                await _apiService.PutAsync<object, object>(
                    $"Instrumentos/{model.Id}", dados);

                TempData["Sucesso"] = "Produto atualizado com sucesso!";
                return RedirectToAction(nameof(Produtos));
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível atualizar o produto.";
                await CarregarOpcoes(model);
                return View("ProdutoFormulario", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirProduto(Guid id)
        {
            try
            {
                await _apiService.DeleteAsync($"Instrumentos/{id}");
                TempData["Sucesso"] = "Produto excluído com sucesso!";
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível excluir o produto.";
            }

            return RedirectToAction(nameof(Produtos));
        }

        private async Task CarregarOpcoes(ProdutoAdminViewModel model)
        {
            model.Categorias =
                (await _apiService.GetAsync<List<OpcaoAdminDTO>>("Categorias"))
                ?? new List<OpcaoAdminDTO>();

            model.Marcas =
                (await _apiService.GetAsync<List<OpcaoAdminDTO>>("Marcas"))
                ?? new List<OpcaoAdminDTO>();
        }

        // =========================
        // CATEGORIAS
        // =========================

        public async Task<IActionResult> Categorias()
        {
            try
            {
                var categorias =
                    await _apiService.GetAsync<List<OpcaoAdminDTO>>("Categorias");

                var model = new CategoriaAdminViewModel
                {
                    Categorias = categorias ?? new List<OpcaoAdminDTO>()
                };

                return View(model);
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar as categorias.";
                return View(new CategoriaAdminViewModel());
            }
        }

        public IActionResult NovaCategoria()
        {
            return View("CategoriaFormulario", new CategoriaAdminViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NovaCategoria(CategoriaAdminViewModel model)
        {
            try
            {
                var dados = new
                {
                    Nome = model.Nome
                };

                await _apiService.PostAsync<object, object>("Categorias", dados);

                TempData["Sucesso"] = "Categoria cadastrada com sucesso!";
                return RedirectToAction(nameof(Categorias));
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível cadastrar a categoria.";
                return View("CategoriaFormulario", model);
            }
        }

        public async Task<IActionResult> EditarCategoria(Guid id)
        {
            try
            {
                var categoria =
                    await _apiService.GetAsync<OpcaoAdminDTO>($"Categorias/{id}");

                if (categoria == null)
                    return NotFound();

                var model = new CategoriaAdminViewModel
                {
                    Id = categoria.Id,
                    Nome = categoria.Nome
                };

                return View("CategoriaFormulario", model);
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar a categoria.";
                return RedirectToAction(nameof(Categorias));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCategoria(CategoriaAdminViewModel model)
        {
            try
            {
                var dados = new
                {
                    Id = model.Id,
                    Nome = model.Nome
                };

                await _apiService.PutAsync<object, object>(
                    $"Categorias/{model.Id}", dados);

                TempData["Sucesso"] = "Categoria atualizada com sucesso!";
                return RedirectToAction(nameof(Categorias));
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível atualizar a categoria.";
                return View("CategoriaFormulario", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirCategoria(Guid id)
        {
            try
            {
                await _apiService.DeleteAsync($"Categorias/{id}");
                TempData["Sucesso"] = "Categoria excluída com sucesso!";
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível excluir a categoria. Verifique se existem produtos vinculados a ela.";
            }

            return RedirectToAction(nameof(Categorias));
        }

        // =========================
        // CLIENTES
        // =========================

        public async Task<IActionResult> Clientes()
        {
            try
            {
                var clientes =
                    await _apiService.GetAsync<List<UsuarioAdminDTO>>("Usuarios");

                return View(clientes ?? new List<UsuarioAdminDTO>());
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar os clientes.";
                return View(new List<UsuarioAdminDTO>());
            }
        }

        public async Task<IActionResult> EditarCliente(Guid id)
        {
            try
            {
                var cliente =
                    await _apiService.GetAsync<UsuarioAdminDTO>($"Usuarios/{id}");

                if (cliente == null)
                    return NotFound();

                var model = new ClienteAdminViewModel
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    NomeUsuario = cliente.NomeUsuario,
                    Email = cliente.Email,
                    CPF = cliente.CPF,
                    Cargo = cliente.Cargo
                };

                return View("ClienteFormulario", model);
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível carregar o cliente.";
                return RedirectToAction(nameof(Clientes));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCliente(ClienteAdminViewModel model)
        {
            try
            {
                var dados = new
                {
                    Nome = model.Nome,
                    NomeUsuario = model.NomeUsuario,
                    Email = model.Email,
                    CPF = model.CPF
                };

                await _apiService.PutAsync<object, object>(
                    $"Usuarios/{model.Id}", dados);

                TempData["Sucesso"] = "Cliente atualizado com sucesso!";
                return RedirectToAction(nameof(Clientes));
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível atualizar o cliente.";
                return View("ClienteFormulario", model);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarCargoCliente(Guid id, string cargo)
        {
            try
            {
                var dados = new
                {
                    Cargo = cargo
                };

                await _apiService.PatchAsync<object, object>(
                    $"Usuarios/{id}/cargo", dados);

                TempData["Sucesso"] = "Cargo do cliente atualizado!";
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível alterar o cargo.";
            }

            return RedirectToAction(nameof(Clientes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirCliente(Guid id)
        {
            try
            {
                await _apiService.DeleteAsync($"Usuarios/{id}");

                TempData["Sucesso"] = "Cliente excluído com sucesso!";
            }
            catch (Exception)
            {
                TempData["Erro"] = "Não foi possível excluir o cliente.";
            }

            return RedirectToAction(nameof(Clientes));
        }


        // =========================
        // PEDIDOS
        // =========================

        public IActionResult Pedidos()
        {
            return View();
        }
    }
}
