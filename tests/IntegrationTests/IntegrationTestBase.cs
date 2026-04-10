using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MTwoMResrvationSystem.Application;
using MTwoMResrvationSystem.Application.Common.Interfaces;
using MTwoMResrvationSystem.Infrastructure.Data;
using MTwoMResrvationSystem.Infrastructure.Data.Repositories;

namespace MTwoMResrvationSystem.IntegrationTests;

/// <summary>
/// Base class for integration tests. Each test instance gets its own isolated
/// SQLite in-memory database that is seeded during construction and destroyed on dispose.
/// </summary>
public abstract class IntegrationTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _serviceProvider;

    protected IntegrationTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var services = new ServiceCollection();

        services.AddLogging();
        services.AddApplicationServices();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(_connection));

        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();

        _serviceProvider = services.BuildServiceProvider();

        // Create schema
        using var scope = _serviceProvider.CreateScope();
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
            .Database.EnsureCreated();
    }

    protected async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        using var scope = _serviceProvider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        return await sender.Send(request);
    }

    protected async Task SendAsync(object request)
    {
        using var scope = _serviceProvider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        await sender.Send(request);
    }

    protected async Task<T?> FindAsync<T>(int id) where T : class
    {
        using var scope = _serviceProvider.CreateScope();
        return await scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>()
            .FindAsync<T>(id);
    }

    public void Dispose()
    {
        _serviceProvider.Dispose();
        _connection.Close();
        _connection.Dispose();
    }
}
