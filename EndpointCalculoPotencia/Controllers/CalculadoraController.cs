using EndpointCalculoPotencia.Models;
using Microsoft.AspNetCore.Mvc;

namespace EndpointCalculoPotencia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculadoraController : ControllerBase
    {
        [HttpPost("potencia")]
        public IActionResult CalcularPotencia([FromBody] PotenciaModel model)
        {
            double resultado = Math.Pow(model.Base, model.Exponente);

            return Ok(new
            {
                Base = model.Base,
                Exponente = model.Exponente,
                Resultado = resultado
            });
        }
    }
}
