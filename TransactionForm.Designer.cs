namespace BudgetSystem;
partial class TransactionForm {
 private System.ComponentModel.IContainer? components = null;
 protected override void Dispose(bool disposing) { if(disposing) components?.Dispose(); base.Dispose(disposing); }
 private Label l1 = null!;
 private DateTimePicker date = null!;
 private Label l2 = null!;
 private TextBox amount = null!;
 private Label l3 = null!;
 private ComboBox type = null!;
 private Label l4 = null!;
 private TextBox category = null!;
 private Label l5 = null!;
 private TextBox description = null!;
 private Button add = null!;
 private Button edit = null!;
 private Button delete = null!;
 private Button pick = null!;
 private Label status = null!;
 private DataGridView records = null!;
    private void InitializeComponent()
    {
        l1 = new Label();
        date = new DateTimePicker();
        l2 = new Label();
        amount = new TextBox();
        l3 = new Label();
        type = new ComboBox();
        l4 = new Label();
        category = new TextBox();
        l5 = new Label();
        description = new TextBox();
        add = new Button();
        edit = new Button();
        delete = new Button();
        pick = new Button();
        status = new Label();
        records = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)records).BeginInit();
        SuspendLayout();
        // 
        // l1
        // 
        l1.Location = new Point(20, 15);
        l1.Name = "l1";
        l1.Size = new Size(200, 30);
        l1.TabIndex = 0;
        l1.Text = "Date *";
        // 
        // date
        // 
        date.Checked = false;
        date.Format = DateTimePickerFormat.Short;
        date.Location = new Point(20, 45);
        date.Name = "date";
        date.Size = new Size(190, 25);
        date.TabIndex = 1;
        // 
        // l2
        // 
        l2.Location = new Point(230, 15);
        l2.Name = "l2";
        l2.Size = new Size(174, 30);
        l2.TabIndex = 2;
        l2.Text = "Amount *";
        // 
        // amount
        // 
        amount.Location = new Point(230, 45);
        amount.Name = "amount";
        amount.Size = new Size(160, 25);
        amount.TabIndex = 3;
        amount.TextChanged += ValidateInput;
        // 
        // l3
        // 
        l3.Location = new Point(410, 15);
        l3.Name = "l3";
        l3.Size = new Size(174, 30);
        l3.TabIndex = 4;
        l3.Text = "Type *";
        // 
        // type
        // 
        type.DropDownStyle = ComboBoxStyle.DropDownList;
        type.Items.AddRange(new object[] { "Income", "Expense" });
        type.Location = new Point(410, 45);
        type.Name = "type";
        type.Size = new Size(160, 25);
        type.TabIndex = 5;
        // 
        // l4
        // 
        l4.Location = new Point(590, 15);
        l4.Name = "l4";
        l4.Size = new Size(200, 30);
        l4.TabIndex = 6;
        l4.Text = "Category *";
        // 
        // category
        // 
        category.Location = new Point(590, 45);
        category.Name = "category";
        category.Size = new Size(240, 25);
        category.TabIndex = 7;
        category.TextChanged += ValidateInput;
        // 
        // l5
        // 
        l5.Location = new Point(20, 85);
        l5.Name = "l5";
        l5.Size = new Size(200, 30);
        l5.TabIndex = 8;
        l5.Text = "Description (optional)";
        // 
        // description
        // 
        description.Location = new Point(20, 115);
        description.Name = "description";
        description.Size = new Size(810, 25);
        description.TabIndex = 9;
        // 
        // add
        // 
        add.Location = new Point(20, 160);
        add.Name = "add";
        add.Size = new Size(130, 35);
        add.TabIndex = 10;
        add.Text = "Add";
        add.Click += AddClick;
        // 
        // edit
        // 
        edit.Location = new Point(165, 160);
        edit.Name = "edit";
        edit.Size = new Size(160, 35);
        edit.TabIndex = 11;
        edit.Text = "Update selected";
        edit.Click += EditClick;
        // 
        // delete
        // 
        delete.Location = new Point(340, 160);
        delete.Name = "delete";
        delete.Size = new Size(160, 35);
        delete.TabIndex = 12;
        delete.Text = "Delete selected";
        delete.Click += DeleteClick;
        // 
        // pick
        // 
        pick.Location = new Point(515, 160);
        pick.Name = "pick";
        pick.Size = new Size(160, 35);
        pick.TabIndex = 13;
        pick.Text = "Load selected";
        pick.Click += PickClick;
        // 
        // status
        // 
        status.Location = new Point(20, 205);
        status.Name = "status";
        status.Size = new Size(810, 35);
        status.TabIndex = 14;
        // 
        // records
        // 
        records.AllowUserToAddRows = false;
        records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        records.Location = new Point(20, 245);
        records.MultiSelect = false;
        records.Name = "records";
        records.ReadOnly = true;
        records.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        records.Size = new Size(810, 280);
        records.TabIndex = 15;
        // 
        // TransactionForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 570);
        Controls.Add(l1);
        Controls.Add(date);
        Controls.Add(l2);
        Controls.Add(amount);
        Controls.Add(l3);
        Controls.Add(type);
        Controls.Add(l4);
        Controls.Add(category);
        Controls.Add(l5);
        Controls.Add(description);
        Controls.Add(add);
        Controls.Add(edit);
        Controls.Add(delete);
        Controls.Add(pick);
        Controls.Add(status);
        Controls.Add(records);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "TransactionForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Transaction Management";
        Load += OnLoad;
        ((System.ComponentModel.ISupportInitialize)records).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}