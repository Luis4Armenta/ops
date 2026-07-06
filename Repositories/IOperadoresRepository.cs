using Operadores.Models;

namespace Operadores.Repositories;

public interface IOperadoresRepository
{
  Task<OperadorCarretero?> ObtenerUnoPorRfcAsync(string rfc);
  Task<IEnumerable<OperadorCarretero>> ObtenerTodosAsync();
  Task<OperadorCarretero> AgregarAsync(OperadorCarretero operador);
  Task<OperadorCarretero?> ActualizarAsync(OperadorCarretero operador);
  Task<bool> EliminarAsync(string rfc);
}