using HouseholdBudget.Application;
using HouseholdBudget.Domain;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace HouseholdBudget.Infrastructure;

public sealed class SqliteBudgetStore : IBudgetStore
{
    private readonly string connectionString;

    public SqliteBudgetStore(string path)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS entries (
              id TEXT PRIMARY KEY, description TEXT NOT NULL, category TEXT NOT NULL,
              amount TEXT NOT NULL, is_income INTEGER NOT NULL, start TEXT NOT NULL,
              frequency INTEGER NOT NULL, installments INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS budgets (
              year INTEGER NOT NULL, month INTEGER NOT NULL, amount TEXT NOT NULL,
              PRIMARY KEY(year, month)
            );
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public IReadOnlyList<SavedEntry> LoadEntries()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, description, category, amount, is_income, start, frequency, installments FROM entries";
        using var reader = command.ExecuteReader();
        var results = new List<SavedEntry>();
        while (reader.Read())
        {
            results.Add(new SavedEntry(Guid.Parse(reader.GetString(0)), new FinancialEntry(
                reader.GetString(1), reader.GetString(2),
                decimal.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                reader.GetInt64(4) != 0, DateOnly.ParseExact(reader.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                (Frequency)reader.GetInt32(6), reader.GetInt32(7))));
        }
        return results;
    }

    public void SaveEntry(SavedEntry entry)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO entries (id, description, category, amount, is_income, start, frequency, installments)
            VALUES ($id, $description, $category, $amount, $income, $start, $frequency, $installments)
            ON CONFLICT(id) DO UPDATE SET description=excluded.description, category=excluded.category,
            amount=excluded.amount, is_income=excluded.is_income, start=excluded.start,
            frequency=excluded.frequency, installments=excluded.installments;
            """;
        command.Parameters.AddWithValue("$id", entry.Id.ToString());
        command.Parameters.AddWithValue("$description", entry.Entry.Description);
        command.Parameters.AddWithValue("$category", entry.Entry.Category);
        command.Parameters.AddWithValue("$amount", entry.Entry.Amount.ToString(CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$income", entry.Entry.IsIncome ? 1 : 0);
        command.Parameters.AddWithValue("$start", entry.Entry.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$frequency", (int)entry.Entry.Frequency);
        command.Parameters.AddWithValue("$installments", entry.Entry.Installments);
        command.ExecuteNonQuery();
    }
    public void DeleteEntry(Guid id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM entries WHERE id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        command.ExecuteNonQuery();
    }
    public decimal LoadBudget(int year, int month)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT amount FROM budgets WHERE year = $year AND month = $month";
        command.Parameters.AddWithValue("$year", year);
        command.Parameters.AddWithValue("$month", month);
        var value = command.ExecuteScalar();
        return value is string text ? decimal.Parse(text, CultureInfo.InvariantCulture) : 0m;
    }

    public void SaveBudget(int year, int month, decimal budget)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO budgets (year, month, amount) VALUES ($year, $month, $amount)
            ON CONFLICT(year, month) DO UPDATE SET amount=excluded.amount;
            """;
        command.Parameters.AddWithValue("$year", year);
        command.Parameters.AddWithValue("$month", month);
        command.Parameters.AddWithValue("$amount", budget.ToString(CultureInfo.InvariantCulture));
        command.ExecuteNonQuery();
    }
}
