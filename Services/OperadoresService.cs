using Operadores.DTOs;
using Operadores.Models;
using Operadores.Repositories;

namespace Operadores.Services;

public class OperadoresService : IOperatorServidce
{
  private readonly IOperadoresRepository _repository;
  // private readonly ILogger _logger;
  public OperadoresService(IOperadoresRepository operadorRepository)
  {
    _repository = operadorRepository ?? throw new ArgumentNullException(nameof(operadorRepository));
    // _logger = logger ?? throw new ArgumentNullException(nameof(logger));
  }
  public Task<OperadorCarretero> ActualizarOperadorAsync(OperadorCarretero operador)
  {
    throw new NotImplementedException();
  }

  public async Task<OperadorCarretero> AgregarOperadorAsync(CrearOperadorDto operador)
  {
    return await this._repository.AgregarAsync(new OperadorCarretero
    {
      Rfc = operador.Rfc,
      ComisionPorcentaje = operador.ComisionPorcentaje,
      EstadoActivo = operador.EstadoActivo,
      RazonSocial = operador.RazonSocial
    });
  }

  public async Task<bool> EliminarOperadorAsync(string rfc)
  {
    return await _repository.EliminarAsync(rfc);
  }

  public async Task<IEnumerable<OperadorCarretero>> ListarOperadoresAsync()
  {
    return await this._repository.ObtenerTodosAsync();
  }

  public async Task<OperadorCarretero> ObtenerOperadorAsync(string rfc)
  {
    var operador = await _repository.ObtenerUnoPorRfcAsync(rfc);

    if (operador != null)
    {
      return operador;
    }
    else
    {
      throw new KeyNotFoundException("No se encontró ningun registro con el RFC dado.");
    }
  }
}