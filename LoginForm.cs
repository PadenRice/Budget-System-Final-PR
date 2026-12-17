namespace BudgetSystem;

public partial class LoginForm : Form
{
    private readonly Database db = new();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void LoginClick(object? s, EventArgs e)
    {
        try
        {
            if (username.Text.Trim() == "" || password.Text == "")
            {
                status.Text = "Both fields are required.";
                return;
            }

            if (!db.Login(username.Text.Trim(), password.Text))
            {
                status.Text = "Invalid username or password.";
                return;
            }

            password.Clear();
            status.Text = "";

            Hide();

            using var f = new DashboardForm();

            f.ShowDialog();

            Show();
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }
}