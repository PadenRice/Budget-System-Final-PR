namespace BudgetSystem;

public partial class BudgetForm : Form
{
    private readonly Database db = new();

    public BudgetForm()
    {
        InitializeComponent();
    }

    private void OnLoad(object? s, EventArgs e)
    {
        RefreshData();
    }

    private bool Valid(out decimal v)
    {
        bool ok = decimal.TryParse(amount.Text, out v)
            && v > 0
            && v <= 1000000000
            && decimal.Round(v, 2) == v;

        amount.BackColor = ok
            ? SystemColors.Window
            : Color.MistyRose;

        return ok;
    }

    private void ValidateInput(object? s, EventArgs e)
    {
        if (status != null)
        {
            status.Text = Valid(out _)
                ? ""
                : "Enter a positive amount with up to two decimals.";
        }
    }

    private void SaveClick(object? s, EventArgs e)
    {
        try
        {
            if (!Valid(out decimal v))
            {
                status.Text = "Invalid amount.";
                return;
            }

            db.Write(
                "INSERT INTO Budgets(Amount, Month, Year) " +
                "VALUES($p0, $p1, $p2) " +
                "ON CONFLICT(Month, Year) " +
                "DO UPDATE SET Amount=excluded.Amount",
                (long)(v * 100),
                month.Value.Month,
                month.Value.Year);

            RefreshData();

            status.Text = "Budget saved.";
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private void RefreshData()
    {
        try
        {
            records.DataSource = null;
            records.Columns.Clear();
            records.AutoGenerateColumns = false;

            string[] columns =
            {
            "BudgetID",
            "Year",
            "Month",
            "Budgeted",
            "Spent",
            "Difference"
        };

            foreach (string column in columns)
            {
                records.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = column,
                    HeaderText = column,
                    DataPropertyName = column
                });
            }

            records.DataSource = db.Read(
                "SELECT BudgetID, Year, Month, " +
                "Amount/100.0 AS Budgeted, " +
                "Spent/100.0 AS Spent, " +
                "(Amount-Spent)/100.0 AS Difference " +
                "FROM (SELECT b.*, COALESCE(" +
                "(SELECT SUM(t.Amount) FROM Transactions t " +
                "WHERE t.Type='Expense' AND substr(t.Date,1,7)=" +
                "printf('%04d-%02d',b.Year,b.Month)),0) " +
                "AS Spent FROM Budgets b) " +
                "ORDER BY Year DESC, Month DESC"
            );
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }
}