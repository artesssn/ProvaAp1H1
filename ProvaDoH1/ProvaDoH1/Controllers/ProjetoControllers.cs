namespace ProvaDoH1.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ProvaDoH1.Models;
    using ProvaDoH1.Repository;

    [ApiController]
    [Route("api/[controller]")]

    public class ProjetosController : ControllerBase
    {
        private readonly IProjeto _repositorio;

        public ProjetosController(IProjeto repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpPost("AdicionarProjeto")]
        public IActionResult AdicionarProjeto([FromBody] Projeto projeto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var projetoAdicionado = _repositorio.AdicionarProjeto(projeto);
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
            var projetos = _repositorio.ObterTodosProjetos();
            return Ok(projetos);
        }

        [HttpPost("RegistrarVisita")]
        public IActionResult RegistrarVisita([FromBody] Visita visita)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var visitasRegistradas = _repositorio.RegistrarVisita(visita);
            return Ok(visitasRegistradas);
        }

        [HttpGet("ObterVisitasPorNumeroProjeto/{numeroProjeto}")]
        public IActionResult ObterVisitasPorNumeroProjeto(int numeroProjeto)
        {
            var visitas = _repositorio.ObterVisitasPorNumeroProjeto(numeroProjeto);
            return Ok(visitas);
        }

        [HttpGet("ObterProjetoPorNumero/{numero}")
        public IActionResult ObterProjetoPorNumero(int numero)
        {
            var projeto = _repositorio.ObterTodosProjetos().FirstOrDefault(p => p.NroProjeto == numero);
            if (projeto == null)
            {
                return NotFound();
            }
            return Ok(projeto);
        }
    }
}
