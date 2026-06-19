namespace GraphQLExample.Repositories.Configuration;

public class DbConfiguration : IDbConfiguration
{
    private readonly IConfiguration _configuration;

    public DbConfiguration(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string ConnectionString => _configuration.GetConnectionString("DapperConn");
}
