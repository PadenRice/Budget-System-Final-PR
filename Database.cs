using Microsoft.Data.Sqlite;
using System.Data;
using System.Security.Cryptography;

namespace BudgetSystem;

public interface IDataStore
{
    DataTable Read(string sql, params object[] values);

    void Write(string sql, params object[] values);
}

public class Database : IDataStore
{
    private SqliteConnection Open()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "BudgetSystem");

        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, "budget.db");

        if (!File.Exists(path))
        {
            File.Copy(
                Path.Combine(AppContext.BaseDirectory, "budget.db"),
                path);
        }

        var c = new SqliteConnection(
            new SqliteConnectionStringBuilder
            {
                DataSource = path
            }.ToString());

        c.Open();

        return c;
    }

    private SqliteCommand Command(
        SqliteConnection c, string sql, object[] values)
    {
        var cmd = c.CreateCommand();

        cmd.CommandText = sql;

        for (int i = 0; i < values.Length; i++)
        {
            cmd.Parameters.AddWithValue("$p" + i, values[i]);
        }

        return cmd;
    }

    public DataTable Read(string sql, params object[] values)
    {
        using var c = Open();
        using var cmd = Command(c, sql, values);
        using var r = cmd.ExecuteReader();

        var t = new DataTable();

        t.Load(r);

        return t;
    }

    public void Write(string sql, params object[] values)
    {
        using var c = Open();
        using var cmd = Command(c, sql, values);

        cmd.ExecuteNonQuery();
    }

    public bool Login(string name, string password)
    {
        var t = Read(
            "SELECT Salt,PasswordHash FROM Users WHERE Username=$p0",
            name);

        if (t.Rows.Count == 0)
        {
            return false;
        }

        var r = t.Rows[0];

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            Convert.FromHexString((string)r[0]),
            100000,
            HashAlgorithmName.SHA256,
            32);

        return CryptographicOperations.FixedTimeEquals(
            hash,
            Convert.FromHexString((string)r[1]));
    }
}

public abstract class Transaction
{
    public decimal Amount { get; set; }

    public abstract string Type { get; }
}

public class Income : Transaction
{
    public override string Type => "Income";
}

public class Expense : Transaction
{
    public override string Type => "Expense";
}