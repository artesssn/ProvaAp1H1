namespace ProvaDoH1.Controllers
{
    using ProvaDoH1.Services;
    using Microsoft.AspNetCore.Mvc;
    using ProvaDoH1.Models;
    using ProvaDoH1.Repository;

    [ApiController]
    [Route("api/[controller]")]

    public class ProjetosController : ControllerBase
    {
        private readonly IProjeto _service;

        public ProjetosController(IProjeto service)
        {
            _service = service;;
        }

        HttpGet("ObterProjetoPorNumero/{numero}")]
        public IActionResult AdicionarProjeto([FromBody] Projeto projeto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var projetoAdicionado = _service.AdicionarProjeto(projeto);
                return CreatedAtAction(nameof(ObterProjetoPorNumero), new { numero = projetoAdicionado.NroProjeto }, projetoAdicionado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ObterTodosProjetos")]
        public IActionResult ObterTodosProjetos()
        {
            var projetos = _service.ObterTodosProjetos();
            return Ok(projetos);
        }

        [HttpPost("RegistrarVisita")]
        public IActionResult RegistrarVisita([FromBody] Visita visita)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var visitasRegistradas = _service.RegistrarVisita(visita);
            return Ok(visitasRegistradas);
        }

        [HttpGet("ObterVisitasPorNumeroProjeto/{numeroProjeto}")]
        public IActionResult ObterVisitasPorNumeroProjeto(int numeroProjeto)
        {
            var visitas = _service.ObterVisitasPorNumeroProjeto(numeroProjeto);
            return Ok(visitas);
        }

        [HttpGet("ObterProjetoPorNumero/{numero}")
        public IActionResult ObterProjetoPorNumero(int numero)
        {
            var projeto = _service.ObterTodosProjetos().FirstOrDefault(p => p.NroProjeto == numero);
            if (projeto == null)
            {
                return NotFound();
            }
            return Ok(projeto);
        }
    }
}

