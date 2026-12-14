using Microsoft.Data.SqlClient;

namespace Library.Services;

internal static class SqlGuard
{
    public static async Task<T> RunAsync<T>(Func<Task<T>> action)
    {
        try { return await action(); }
        catch (SqlException ex)
        {
            throw new DataAccessException($"Database error ({ex.Number}): {ex.Message}", ex);
        }
    }

    public static async Task RunAsync(Func<Task> action)
    {
        try { await action(); }
        catch (SqlException ex)
        {
            throw new DataAccessException($"Database error ({ex.Number}): {ex.Message}", ex);
        }
    }
}
