using Library.Models;
using Microsoft.Data.SqlClient;

namespace Library.Services;

public class SqlCategoryRepository : ICategoryRepository
{
    private readonly string _connectionString;

    public SqlCategoryRepository(string connectionString) => _connectionString = connectionString;

    public Task<IReadOnlyList<Category>> GetAllAsync() =>
        SqlGuard.RunAsync<IReadOnlyList<Category>>(async () =>
        {
            var list = new List<Category>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand("SELECT Id, Name FROM dbo.Categories ORDER BY Id", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(new Category { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        });
}
