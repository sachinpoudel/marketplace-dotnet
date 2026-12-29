using Testcontainers.PostgreSql;

namespace MarketPlace.Infrastructure.IntegrationTests.Fixtures;

public class PostgresFixture : IAsyncLifetime
{

    private readonly PostgreSqlContainer _postgresContainer = new PostgreSqlBuilder().WithDatabase("marketplace_test_db").WithUsername("postgres").WithPassword("postgres").Build(); 

    public string ConnectionString => _postgresContainer.GetConnectionString();
    public Task DisposeAsync()
    {
        throw new NotImplementedException();
    }

    public Task InitializeAsync()
    {
        throw new NotImplementedException();
    }
}