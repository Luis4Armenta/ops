using Operadores.DTOs;
using Operadores.Models;

namespace Operadores.Services;

public interface IOperatorServidce
{
  Task<OperadorCarretero> ObtenerOperadorAsync(string rfc);
  Task<IEnumerable<OperadorCarretero>> ListarOperadoresAsync();
  Task<OperadorCarretero> AgregarOperadorAsync(CrearOperadorDto operador);
  Task<OperadorCarretero> ActualizarOperadorAsync(OperadorCarretero operador);
  Task<bool> EliminarOperadorAsync(string rfc);
}