namespace BudgetSystem;

public partial class TransactionForm : Form
{
    private readonly Database db = new();

    public TransactionForm()
    {
        InitializeComponent();
    }

    private void OnLoad(object? s, EventArgs e)
    {
        RefreshData();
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
            "TransactionID",
            "Date",
            "Amount",
            "Type",
            "Category",
            "Description"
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
                "SELECT TransactionID, Date, Amount/100.0 AS Amount, " +
                "Type, Category, Description FROM Transactions " +
                "ORDER BY Date DESC, TransactionID DESC"
            );
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private bool Valid(out decimal value)
    {
        bool ok = decimal.TryParse(amount.Text, out value)
            && value > 0
            && value <= 1000000000
            && decimal.Round(value, 2) == value;

        amount.BackColor = ok
            ? SystemColors.Window
            : Color.MistyRose;

        category.BackColor = string.IsNullOrWhiteSpace(category.Text)
            ? Color.MistyRose
            : SystemColors.Window;

        return ok && !string.IsNullOrWhiteSpace(category.Text);
    }

    private void ValidateInput(object? s, EventArgs e)
    {
        if (amount == null || category == null || status == null)
        {
            return;
        }

        status.Text = Valid(out _)
            ? ""
            : "Enter a positive amount (up to 2 decimals) and category.";
    }

    private long Selected()
    {
        return records.CurrentRow == null
            ? 0
            : Convert.ToInt64(records.CurrentRow.Cells[0].Value);
    }

    private void Save(bool update)
    {
        try
        {
            if (!Valid(out decimal value))
            {
                status.Text = "Correct required fields.";
                return;
            }

            long id = Selected();

            if (update && id == 0)
            {
                status.Text = "Select a transaction.";
                return;
            }

            Transaction t = type.Text == "Income"
                ? new Income()
                : new Expense();

            t.Amount = value;

            object[] args =
            {
                (long)(t.Amount * 100),
                date.Value.ToString("yyyy-MM-dd"),
                t.Type,
                category.Text.Trim(),
                description.Text.Trim()
            };

            if (update)
            {
                db.Write(
                    "UPDATE Transactions SET Amount=$p0, Date=$p1, " +
                    "Type=$p2, Category=$p3, Description=$p4 " +
                    "WHERE TransactionID=$p5",
                    args.Append((object)id).ToArray());
            }
            else
            {
                db.Write(
                    "INSERT INTO Transactions " +
                    "(Amount, Date, Type, Category, Description) " +
                    "VALUES($p0, $p1, $p2, $p3, $p4)",
                    args);
            }

            RefreshData();

            status.Text = "Transaction saved.";
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private void AddClick(object? s, EventArgs e)
    {
        Save(false);
    }

    private void EditClick(object? s, EventArgs e)
    {
        Save(true);
    }

    private void DeleteClick(object? s, EventArgs e)
    {
        try
        {
            long id = Selected();

            if (id == 0)
            {
                return;
            }

            if (MessageBox.Show(
                "Delete selected transaction?",
                "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            db.Write(
                "DELETE FROM Transactions WHERE TransactionID=$p0",
                id);

            RefreshData();

            status.Text = "Deleted.";
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private void PickClick(object? s, EventArgs e)
    {
        if (records.CurrentRow == null)
        {
            return;
        }

        var r = records.CurrentRow.Cells;

        date.Value = DateTime.Parse(r[1].Value.ToString()!);
        amount.Text = Convert.ToDecimal(r[2].Value).ToString("0.00");
        type.Text = r[3].Value.ToString();
        category.Text = r[4].Value.ToString();
        description.Text = r[5].Value.ToString();
    }
}