using Dapper;
using GraphQLExample.Repositories.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace GraphQLExample.Repositories.DapperImplementations;

public abstract class DapperBase
{
    private readonly IDbConfiguration dbConfiguration;

    protected DapperBase(IDbConfiguration dbConfiguration)
    {
        this.dbConfiguration = dbConfiguration;
    }

    public async Task<IEnumerable<T>> ObtenerListaAsync<T>(string consulta, CommandType commandType, object parameters = null)
    {
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);

        try
        {
            connection.Open();
            var result = await connection.QueryAsync<T>(
                consulta, 
                parameters, 
                null, 
                null, 
                commandType
            );

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<Dictionary<string, object>> ObtenerMultiplesListas(string consulta, string[] objetos, object parameters = null)
    {
        Dictionary<string, object> responseList = new Dictionary<string, object>();
        int contador = 0;
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);

        try
        {
            connection.Open();

            var multyQueryResult =  await connection.QueryMultipleAsync(
                consulta, 
                parameters, 
                null, 
                null, 
                CommandType.Text);

            while (!multyQueryResult.IsConsumed)
            {
                var queryResult = await multyQueryResult.ReadAsync();
                if (queryResult != null)
                {
                    responseList.Add(objetos[contador], queryResult);
                }

                contador++;
            }

            return responseList;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<T> ObtenerObjetoAsync<T>(string consulta, CommandType commandType, object parameters = null)
    {
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);

        try
        {
            connection.Open();
            var result = await connection.QueryFirstOrDefaultAsync<T>(
                consulta, 
                parameters, 
                null, 
                null, 
                commandType
            );

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<int> EjecutarComandoAsync(string comando, CommandType commandType, object parameters)
    {
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);

        try
        {
            connection.Open();
            int result = await connection.ExecuteAsync(
                comando, 
                parameters, 
                null, 
                null, 
                commandType
            );

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task<int> EjecutarComandoScalarAsync(string comando, CommandType commandType, object parameters)
    {
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);

        try
        {
            connection.Open();
            int result = await connection.ExecuteScalarAsync<int>(
                comando, 
                parameters, 
                null, 
                null, 
                commandType
            );

            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            connection.Close();
        }
    }

    public async Task EjecutarAccionesConTransaccionAsync(Func<IDbConnection, IDbTransaction, Task> action)
    {
        using var connection = new SqlConnection(dbConfiguration.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            await action(connection, transaction);
            transaction.Commit();
        }
        catch (Exception)
        {
            transaction.Rollback();
            throw;
        }
        finally
        {
            connection.Close();
        }
    }
}
