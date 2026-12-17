namespace BudgetSystem;
partial class LoginForm {
 private System.ComponentModel.IContainer? components = null;
 protected override void Dispose(bool disposing) { if(disposing) components?.Dispose(); base.Dispose(disposing); }
 private Label heading = null!;
 private Label l1 = null!;
 private TextBox username = null!;
 private Label l2 = null!;
 private TextBox password = null!;
 private Button login = null!;
 private Label status = null!;
 private void InitializeComponent() {
  components = new System.ComponentModel.Container();
  SuspendLayout();
  heading = new Label();
  heading.Location = new Point(30,25);
  heading.Size = new Size(350,30);
  heading.Text = "Personal Budget System";
  Controls.Add(heading);
  l1 = new Label();
  l1.Location = new Point(30,80);
  l1.Size = new Size(200,30);
  l1.Text = "Username *";
  Controls.Add(l1);
  username = new TextBox();
  username.Location = new Point(30,110);
  username.Size = new Size(300,30);
  username.Text = "";
  Controls.Add(username);
  l2 = new Label();
  l2.Location = new Point(30,155);
  l2.Size = new Size(200,30);
  l2.Text = "Password *";
  Controls.Add(l2);
  password = new TextBox();
  password.Location = new Point(30,185);
  password.Size = new Size(300,30);
  password.Text = "";
  password.UseSystemPasswordChar = true;
  Controls.Add(password);
  login = new Button();
  login.Location = new Point(30,235);
  login.Size = new Size(130,35);
  login.Text = "Login";
  login.Click += LoginClick;
  Controls.Add(login);
  status = new Label();
  status.Location = new Point(30,280);
  status.Size = new Size(330,65);
  status.Text = "";
  Controls.Add(status);
  AutoScaleMode = AutoScaleMode.Font;
  ClientSize = new Size(380,365);
  Font = new Font("Segoe UI",10F);
  Text = "Budget System - Login";
  StartPosition = FormStartPosition.CenterScreen;
  FormBorderStyle = FormBorderStyle.FixedSingle;
  MaximizeBox = false;
  
  ResumeLayout(false);
 }
}