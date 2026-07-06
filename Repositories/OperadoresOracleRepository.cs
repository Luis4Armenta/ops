using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using Operadores.Models;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using Serilog.Context;

namespace Operadores.Repositories;

public class OperadoresOracleRepository : IOperadoresRepository
{
  private readonly ILogger<OperadoresOracleRepository> _logger;
  private readonly string _connectionString;
  public OperadoresOracleRepository(
    IConfiguration configuration,
    ILogger<OperadoresOracleRepository> logger

  )
  {
    _connectionString = configuration.GetConnectionString("OracleConnectionString") ?? throw new ArgumentNullException(nameof(configuration));
    _logger = logger ?? throw new ArgumentNullException(nameof(logger));
  }
  public async Task<OperadorCarretero?> ObtenerUnoPorRfcAsync(string rfc)
  {
    using (LogContext.PushProperty("Repositorio", nameof(OperadoresOracleRepository)))
    {

      using var conn = new OracleConnection(_connectionString);
      using var cmd = conn.CreateCommand();

      await conn.OpenAsync();

      cmd.CommandText = @"select 
                        ID_OPERADOR,
                        RFC_OPERADOR,
                        RAZON_SOCIAL,
                        COMISION_PORCENTAJE,
                        ESTADO_ACTIVO
                      from OPERADORES_CARRETEROS
                      where RFC_OPERADOR = :rfc
                      ;";
      cmd.BindByName = true;

      cmd.Parameters.Add(new OracleParameter("rfc", OracleDbType.Varchar2, ParameterDirection.Input) { Value = rfc });

      var reader = await cmd.ExecuteReaderAsync();
      if (await reader.ReadAsync())
      {
        return new OperadorCarretero
        {
          Id = reader.GetInt32(0),
          Rfc = reader.GetString(1),
          RazonSocial = reader.GetString(2),
          ComisionPorcentaje = reader.GetDecimal(3),
          EstadoActivo = reader.GetBoolean(4)
        };
      }
      else
      {
        return null;
      }
    }
  }
  public async Task<IEnumerable<OperadorCarretero>> ObtenerTodosAsync()
  {
    using (LogContext.PushProperty("Repositorio", nameof(OperadoresOracleRepository)))
    {

      List<OperadorCarretero> operadores = new List<OperadorCarretero>();
      using OracleConnection conn = new OracleConnection(_connectionString);
      using OracleCommand cmd = conn.CreateCommand();



      await conn.OpenAsync();

      cmd.CommandText = "select ID_OPERADOR, RFC_OPERADOR, RAZON_SOCIAL, COMISION_PORCENTAJE, ESTADO_ACTIVO from OPERADORES_CARRETEROS;";
      cmd.BindByName = true;

      var render = await cmd.ExecuteReaderAsync();
      while (await render.ReadAsync())
      {
        operadores.Add(new OperadorCarretero
        {
          Id = render.GetInt32(0),
          Rfc = render.GetString(1),
          RazonSocial = render.GetString(2),
          ComisionPorcentaje = render.GetDecimal(3),
          EstadoActivo = render.GetBoolean(4)
        });
      }

      return operadores;
    }
  }
  public async Task<OperadorCarretero?> ActualizarAsync(OperadorCarretero operador)
  {
    using (LogContext.PushProperty("Repositorio", nameof(OperadoresOracleRepository)))
    using (LogContext.PushProperty("RFC Operador", operador.Rfc))
    {
      using OracleConnection conn = new OracleConnection(_connectionString);
      using OracleCommand cmd = conn.CreateCommand();

      await conn.OpenAsync();

      cmd.CommandText = @"update OPERADORES_CARRETEROS SET (RAZON_SOCIAL = :razon, COMISION_PORCENTAJE = :comision, ESTADO_ACTIVO = :estado)
                          where RFC_OPERADOR = :rfc;";
      cmd.BindByName = true;
      cmd.Parameters.Add(new OracleParameter("rfc", OracleDbType.Varchar2, ParameterDirection.Input) { Value = operador.Rfc });
      cmd.Parameters.Add(new OracleParameter("razon", OracleDbType.Varchar2, ParameterDirection.Input) { Value = operador.RazonSocial });
      cmd.Parameters.Add(new OracleParameter("comision", OracleDbType.Decimal, ParameterDirection.Input) { Value = operador.ComisionPorcentaje });
      cmd.Parameters.Add(new OracleParameter("estado", OracleDbType.Boolean, ParameterDirection.Input) { Value = operador.EstadoActivo });

      var filasAfectadas = await cmd.ExecuteNonQueryAsync();

      if (filasAfectadas > 0)
      {
        return operador;
      }
      else
      {
        return null;
      }
    }
  }

  public async Task<OperadorCarretero> AgregarAsync(OperadorCarretero operador)
  {
    using (LogContext.PushProperty("Repositorio", nameof(OperadoresOracleRepository)))
    using (LogContext.PushProperty("RFC_OPERADOR", operador.Rfc))
    {
      using OracleConnection conn = new OracleConnection(_connectionString);
      using OracleCommand cmd = conn.CreateCommand();

      await conn.OpenAsync();
      // using var transaccion = await conn.BeginTransactionAsync();

      cmd.CommandText = @"insert into OPERADORES_CARRETEROS
                        (RFC_OPERADOR, RAZON_SOCIAL, COMISION_PORCENTAJE, ESTADO_ACTIVO)
                        VALUES (:rfc, :razon, :comision, :estado)
                        RETURNING ID_OPERADOR INTO :id;";
      cmd.BindByName = true;
      cmd.Parameters.Add(new OracleParameter("rfc", OracleDbType.Varchar2, ParameterDirection.Input) { Value = operador.Rfc });
      cmd.Parameters.Add(new OracleParameter("razon", OracleDbType.Varchar2, ParameterDirection.Input) { Value = operador.RazonSocial });
      cmd.Parameters.Add(new OracleParameter("comision", OracleDbType.Decimal, ParameterDirection.Input) { Value = operador.ComisionPorcentaje });
      cmd.Parameters.Add(new OracleParameter("estado", OracleDbType.Boolean, ParameterDirection.Input) { Value = operador.EstadoActivo });

      var newId = new OracleParameter("id", OracleDbType.Int64, ParameterDirection.Output);
      cmd.Parameters.Add(newId);

      await cmd.ExecuteNonQueryAsync();

      return new OperadorCarretero
      {
        ComisionPorcentaje = operador.ComisionPorcentaje,
        EstadoActivo = operador.EstadoActivo,
        Id = Convert.ToInt32(newId.Value.ToString()),
        Rfc = operador.Rfc,
        RazonSocial = operador.RazonSocial
      };

    }
  }

  public async Task<bool> EliminarAsync([Required][MinLength(13)][MaxLength(13)] string rfc)
  {
    using (LogContext.PushProperty("Repositorio", nameof(OperadoresOracleRepository)))
    using (LogContext.PushProperty("RFC", rfc))
    {
      using OracleConnection conn = new OracleConnection(_connectionString);
      using OracleCommand cmd = conn.CreateCommand();

      await conn.OpenAsync();

      cmd.CommandText = @"delete from OPERADORES_CARRETEROS where RFC_OPERADOR = :rfc;";
      cmd.BindByName = true;
      cmd.Parameters.Add(new OracleParameter("rfc", OracleDbType.Varchar2, ParameterDirection.Input) { Value = rfc });

      var filasAfectadas = await cmd.ExecuteNonQueryAsync();

      if (filasAfectadas > 0)
      {
        return true;
      }
      return false;
    }
  }


}