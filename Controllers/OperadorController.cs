
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Operadores.DTOs;
using Operadores.Models;
using Operadores.Services;


namespace Operadores.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OperadoresController : ControllerBase
{
  private readonly IOperatorServidce _operadorService;
  private readonly ILogger<OperadoresController> _logger;

  public OperadoresController(
    IOperatorServidce operadorService,
    ILogger<OperadoresController> logger
  )
  {
    _operadorService = operadorService ?? throw new ArgumentNullException(nameof(operadorService));
    _logger = logger ?? throw new ArgumentNullException(nameof(logger));
  }
  [HttpPost]
  public async Task<ActionResult<OperadorCarretero>> PostOperador([FromBody] CrearOperadorDto operador)
  {

    return await _operadorService.AgregarOperadorAsync(operador);


  }

  [HttpGet]
  public async Task<ActionResult<IEnumerable<OperadorCarretero>>> GetOperadores()
  {
    var operadores = await _operadorService.ListarOperadoresAsync();

    return operadores.ToList();
  }

  [HttpGet("{rfc}")]
  public async Task<ActionResult<OperadorCarretero>> GetOperador([Required][StringLength(13, MinimumLength = 30)] string rfc)
  {
    return await _operadorService.ObtenerOperadorAsync(rfc);
  }

  [HttpDelete]
  public async Task<ActionResult> DeleteOperador(string rfc)
  {
    return Ok(await _operadorService.EliminarOperadorAsync(rfc));
  }
}