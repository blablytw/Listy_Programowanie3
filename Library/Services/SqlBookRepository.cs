using System.Data;
using Library.Models;
using Microsoft.Data.SqlClient;

namespace Library.Services;

public class SqlBookRepository : IBookRepository
{
    private const string SelectSql =
        "SELECT b.Id, b.Title, b.Author, b.PublishYear, b.CategoryId, b.IsRead, c.Name " +
        "FROM dbo.Books b JOIN dbo.Categories c ON c.Id = b.CategoryId";

    private readonly string _connectionString;

    public SqlBookRepository(string connectionString) => _connectionString = connectionString;

    private static Book Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Title = r.GetString(1),
        Author = r.GetString(2),
        PublishYear = r.IsDBNull(3) ? (int?)null : r.GetInt32(3),
        CategoryId = r.GetInt32(4),
        IsRead = r.GetBoolean(5),
        CategoryName = r.GetString(6)
    };

    private static void AddParams(SqlCommand cmd, Book b)
    {
        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = b.Title;
        cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 150).Value = b.Author;
        cmd.Parameters.Add("@Year", SqlDbType.Int).Value = (object?)b.PublishYear ?? DBNull.Value;
        cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = b.CategoryId;
        cmd.Parameters.Add("@IsRead", SqlDbType.Bit).Value = b.IsRead;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync() =>
        SqlGuard.RunAsync<IReadOnlyList<Book>>(async () =>
        {
            var list = new List<Book>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(SelectSql + " ORDER BY b.Id", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) list.Add(Map(reader));
            return list;
        });

    public Task<Book?> GetByIdAsync(int id) =>
        SqlGuard.RunAsync<Book?>(async () =>
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(SelectSql + " WHERE b.Id = @Id", conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Map(reader) : null;
        });

    public Task<int> AddAsync(Book book) =>
        SqlGuard.RunAsync(async () =>
        {
            const string sql =
                "INSERT INTO dbo.Books (Title, Author, PublishYear, CategoryId, IsRead) " +
                "OUTPUT INSERTED.Id VALUES (@Title, @Author, @Year, @CategoryId, @IsRead)";
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(sql, conn);
            AddParams(cmd, book);
            return (int)(await cmd.ExecuteScalarAsync())!;
        });

    public Task UpdateAsync(Book book) =>
        SqlGuard.RunAsync(async () =>
        {
            const string sql =
                "UPDATE dbo.Books SET Title = @Title, Author = @Author, PublishYear = @Year, " +
                "CategoryId = @CategoryId, IsRead = @IsRead WHERE Id = @Id";
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(sql, conn);
            AddParams(cmd, book);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = book.Id;
            await cmd.ExecuteNonQueryAsync();
        });

    public Task DeleteAsync(int id) =>
        SqlGuard.RunAsync(async () =>
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new SqlCommand("DELETE FROM dbo.Books WHERE Id = @Id", conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await cmd.ExecuteNonQueryAsync();
        });
}
