using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TodoApi.Data;
using TodoApi.Services;
using TodoApi.Models;
using Xunit;

namespace TodoApi.Tests.Repository;

public class TodoRepositoryTests : IDisposable
{
    private readonly string _dbPath;
    private readonly string _connectionString;

    public TodoRepositoryTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        _connectionString = $"Data Source={_dbPath}";
    }

    [Fact]
    public async Task Create_Get_Update_Delete_Workflow()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new[] { new KeyValuePair<string, string>("ConnectionStrings:TodoDb", _connectionString) })
            .Build();

        // Initialize DB
        var initializer = new DatabaseInitializer(config, Microsoft.Extensions.Logging.Abstractions.NullLogger<DatabaseInitializer>.Instance);
        initializer.Initialize();

        var repo = new TodoRepository(config);

        // Create
        var created = await repo.CreateAsync(new TodoItem
        {
            Title = "Test",
            Description = "Desc",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        });

        Assert.True(created.Id > 0);

        // Get
        var fetched = await repo.GetByIdAsync(created.Id);
        Assert.NotNull(fetched);
        Assert.Equal("Test", fetched!.Title);

        // Update
        fetched.Title = "Updated";
        fetched.IsCompleted = true;
        var updated = await repo.UpdateAsync(fetched);
        Assert.True(updated);

        var afterUpdate = await repo.GetByIdAsync(fetched.Id);
        Assert.Equal("Updated", afterUpdate!.Title);
        Assert.True(afterUpdate.IsCompleted);

        // Delete
        var deleted = await repo.DeleteAsync(fetched.Id);
        Assert.True(deleted);

        var afterDelete = await repo.GetByIdAsync(fetched.Id);
        Assert.Null(afterDelete);
    }

    public void Dispose()
    {
        try
        {
            if (File.Exists(_dbPath)) File.Delete(_dbPath);
        }
        catch { }
    }
}
