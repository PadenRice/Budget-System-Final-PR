namespace BudgetSystem;
public partial class DashboardForm : Form {
 private readonly Database db = new();
 public DashboardForm() { InitializeComponent(); }
 private void RefreshData() { try { var now=DateTime.Today; var t=db.Read("SELECT COALESCE(SUM(CASE WHEN Type='Income' THEN Amount ELSE 0 END),0), COALESCE(SUM(CASE WHEN Type='Expense' THEN Amount ELSE 0 END),0) FROM Transactions WHERE substr(Date,1,7)=$p0",now.ToString("yyyy-MM")); decimal i=Convert.ToDecimal(t.Rows[0][0])/100, e=Convert.ToDecimal(t.Rows[0][1])/100; var b=db.Read("SELECT Amount FROM Budgets WHERE Month=$p0 AND Year=$p1",now.Month,now.Year); heading.Text=now.ToString("MMMM yyyy"); income.Text=$"Total income: {i:C}"; expenses.Text=$"Total expenses: {e:C}"; budget.Text=b.Rows.Count==0?"Budget goal: Not set":$"Budget goal: {Convert.ToDecimal(b.Rows[0][0])/100:C}"; decimal max=Math.Max(1,Math.Max(i,e)); incomeBar.Value=(int)(i/max*100); expenseBar.Value=(int)(e/max*100); } catch(Exception ex){MessageBox.Show(ex.Message);} }
 private void OnLoad(object? s,EventArgs e)=>RefreshData();
 private void TransactionsClick(object? s,EventArgs e){using var f=new TransactionForm();f.ShowDialog();RefreshData();}
 private void BudgetsClick(object? s,EventArgs e){using var f=new BudgetForm();f.ShowDialog();RefreshData();}
 private void LogoutClick(object? s,EventArgs e)=>Close();
}