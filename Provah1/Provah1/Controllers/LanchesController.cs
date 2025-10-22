using LanchesApi.Models;
using LanchesApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LanchesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LanchesController : ControllerBase
    {
        private readonly ILancheRepository _repository;

        public LanchesController(ILancheRepository repository)
        {
            _repository = repository;
        }

        #region POST - Cadastrar Lanche
        [HttpPost]
        public IActionResult CadastrarLanche([FromBody] Lanche lanche)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (lanche.DataLanche.Date < DateTime.Today)
                return BadRequest("Não é possível cadastrar lanches com datas retroativas.");

            _repository.Add(lanche);
            return CreatedAtAction(nameof(GetAll), new { id = lanche.Id }, lanche);
        }
        #endregion

        #region GET - Todos os Lanches
        [HttpGet]
        public IActionResult GetAll()
        {
            var lanches = _repository.GetAll();
            return Ok(lanches);
        }
        #endregion

        #region PUT - Atualizar Lanche Pago
        [HttpPut("{id}/pago")]
        public IActionResult AtualizarPago(int id, [FromQuery] bool pago)
        {
            var lanche = _repository.GetById(id);
            if (lanche == null) return NotFound();

            lanche.LanchePago = pago;
            _repository.Update(lanche);
            return Ok(lanche);
        }
        #endregion

        #region GET - Lanches não pagos
        [HttpGet("nao-pagos")]
        public IActionResult GetNaoPagos()
        {
            var lanches = _repository.GetNaoPagos();
            return Ok(lanches);
        }
        #endregion
    }
}
