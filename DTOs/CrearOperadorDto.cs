using System.ComponentModel.DataAnnotations;

namespace Operadores.DTOs;

public class CrearOperadorDto
{
  public int Id { set; get; }
  [Required(ErrorMessage = "El campo {0} es obligatorio.")]
  [StringLength(13, ErrorMessage = "El Campo {0} debe tener un longitud máxima de {1} caracteres.")]
  public string Rfc { set; get; } = string.Empty;
  [Required(ErrorMessage = "El campo {0} es requerido.")]
  [StringLength(100, ErrorMessage = "El campo {0} puede tener una longitud máxima de {1} caracteres.")]
  public string RazonSocial { set; get; } = string.Empty;
  [Required(ErrorMessage = "El campo {0} es obligatorio.")]
  [Range(0.00, 100.00, ErrorMessage = "El porcentaje de comisión debe ser un número entre 0.00% y 100.00%.")]
  public decimal ComisionPorcentaje { set; get; }
  public bool EstadoActivo { set; get; } = true;
}