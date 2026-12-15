using HouseholdBudget.Application;
using HouseholdBudget.Application.UseCases;
using HouseholdBudget.Domain;
using Microsoft.Data.Sqlite;
using System.Globalization;

namespace HouseholdBudget.Infrastructure;

public sealed class SqliteBudgetQueries(string path) : IBudgetQueries
{
    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        connection.Open();
        return connection;
    }

    public IReadOnlyList<SavedEntry> ReadEntries()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, description, category, amount, is_income, start, frequency, installments FROM entries";
        using var reader = command.ExecuteReader();
        var entries = new List<SavedEntry>();
        while (reader.Read())
        {
            entries.Add(new SavedEntry(Guid.Parse(reader.GetString(0)), new FinancialEntry(
                reader.GetString(1), reader.GetString(2),
                decimal.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                reader.GetInt64(4) != 0, DateOnly.ParseExact(reader.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                (Frequency)reader.GetInt32(6), reader.GetInt32(7))));
        }
        return entries;
    }

    public decimal ReadBudget(int year, int month)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT amount FROM budgets WHERE year = $year AND month = $month";
        command.Parameters.AddWithValue("$year", year);
        command.Parameters.AddWithValue("$month", month);
        var value = command.ExecuteScalar();
        return value is string text ? decimal.Parse(text, CultureInfo.InvariantCulture) : 0m;
    }
}
