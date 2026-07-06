using System.ComponentModel.DataAnnotations;

namespace Operadores.Models;

public class OperadorCarretero
{
  public int Id { set; get; }

  public string Rfc { set; get; } = string.Empty;

  public string RazonSocial { set; get; } = string.Empty;

  public decimal ComisionPorcentaje { set; get; }
  public bool EstadoActivo { set; get; } = true;
}