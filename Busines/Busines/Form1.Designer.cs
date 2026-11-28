namespace Busines
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.idaccountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iduserDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.balanceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.accountsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.бДDataSet = new Busines.БДDataSet();
            this.accountsTableAdapter = new Busines.БДDataSetTableAdapters.AccountsTableAdapter();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.categoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.categoriesTableAdapter = new Busines.БДDataSetTableAdapters.CategoriesTableAdapter();
            this.idcategoryDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categorynameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operationtypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.savingsGoalsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.savings_GoalsTableAdapter = new Busines.БДDataSetTableAdapters.Savings_GoalsTableAdapter();
            this.idgoalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iduserDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.goalnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetamountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentamountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deadlinedateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.dataGridView5 = new System.Windows.Forms.DataGridView();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.usersTableAdapter = new Busines.БДDataSetTableAdapters.UsersTableAdapter();
            this.iduserDataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.monthlylimitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.passwordDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.transactionsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.transactionsTableAdapter = new Busines.БДDataSetTableAdapters.TransactionsTableAdapter();
            this.idtransactionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.iduserDataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idcategoryDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.operationdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.бДDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.savingsGoalsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.transactionsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Location = new System.Drawing.Point(2, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(798, 197);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(790, 168);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Accounts";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(790, 168);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Categories";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dataGridView3);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(790, 168);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Saving_goals";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dataGridView4);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(790, 168);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Transaction";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.dataGridView5);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(790, 168);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Users";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idaccountDataGridViewTextBoxColumn,
            this.iduserDataGridViewTextBoxColumn,
            this.accountnameDataGridViewTextBoxColumn,
            this.balanceDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.accountsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(0, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(790, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // idaccountDataGridViewTextBoxColumn
            // 
            this.idaccountDataGridViewTextBoxColumn.DataPropertyName = "Id_account";
            this.idaccountDataGridViewTextBoxColumn.HeaderText = "Id_account";
            this.idaccountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idaccountDataGridViewTextBoxColumn.Name = "idaccountDataGridViewTextBoxColumn";
            this.idaccountDataGridViewTextBoxColumn.Width = 125;
            // 
            // iduserDataGridViewTextBoxColumn
            // 
            this.iduserDataGridViewTextBoxColumn.DataPropertyName = "Id_user";
            this.iduserDataGridViewTextBoxColumn.HeaderText = "Id_user";
            this.iduserDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.iduserDataGridViewTextBoxColumn.Name = "iduserDataGridViewTextBoxColumn";
            this.iduserDataGridViewTextBoxColumn.Width = 125;
            // 
            // accountnameDataGridViewTextBoxColumn
            // 
            this.accountnameDataGridViewTextBoxColumn.DataPropertyName = "account_name";
            this.accountnameDataGridViewTextBoxColumn.HeaderText = "account_name";
            this.accountnameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.accountnameDataGridViewTextBoxColumn.Name = "accountnameDataGridViewTextBoxColumn";
            this.accountnameDataGridViewTextBoxColumn.Width = 125;
            // 
            // balanceDataGridViewTextBoxColumn
            // 
            this.balanceDataGridViewTextBoxColumn.DataPropertyName = "balance";
            this.balanceDataGridViewTextBoxColumn.HeaderText = "balance";
            this.balanceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.balanceDataGridViewTextBoxColumn.Name = "balanceDataGridViewTextBoxColumn";
            this.balanceDataGridViewTextBoxColumn.Width = 125;
            // 
            // accountsBindingSource
            // 
            this.accountsBindingSource.DataMember = "Accounts";
            this.accountsBindingSource.DataSource = this.бДDataSet;
            // 
            // бДDataSet
            // 
            this.бДDataSet.DataSetName = "БДDataSet";
            this.бДDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // accountsTableAdapter
            // 
            this.accountsTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idcategoryDataGridViewTextBoxColumn,
            this.categorynameDataGridViewTextBoxColumn,
            this.operationtypeDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.categoriesBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(3, 3);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(784, 150);
            this.dataGridView2.TabIndex = 0;
            // 
            // categoriesBindingSource
            // 
            this.categoriesBindingSource.DataMember = "Categories";
            this.categoriesBindingSource.DataSource = this.бДDataSet;
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // idcategoryDataGridViewTextBoxColumn
            // 
            this.idcategoryDataGridViewTextBoxColumn.DataPropertyName = "Id_category";
            this.idcategoryDataGridViewTextBoxColumn.HeaderText = "Id_category";
            this.idcategoryDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idcategoryDataGridViewTextBoxColumn.Name = "idcategoryDataGridViewTextBoxColumn";
            this.idcategoryDataGridViewTextBoxColumn.Width = 125;
            // 
            // categorynameDataGridViewTextBoxColumn
            // 
            this.categorynameDataGridViewTextBoxColumn.DataPropertyName = "category_name";
            this.categorynameDataGridViewTextBoxColumn.HeaderText = "category_name";
            this.categorynameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.categorynameDataGridViewTextBoxColumn.Name = "categorynameDataGridViewTextBoxColumn";
            this.categorynameDataGridViewTextBoxColumn.Width = 125;
            // 
            // operationtypeDataGridViewTextBoxColumn
            // 
            this.operationtypeDataGridViewTextBoxColumn.DataPropertyName = "operation_type";
            this.operationtypeDataGridViewTextBoxColumn.HeaderText = "operation_type";
            this.operationtypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.operationtypeDataGridViewTextBoxColumn.Name = "operationtypeDataGridViewTextBoxColumn";
            this.operationtypeDataGridViewTextBoxColumn.Width = 125;
            // 
            // dataGridView3
            // 
            this.dataGridView3.AutoGenerateColumns = false;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idgoalDataGridViewTextBoxColumn,
            this.iduserDataGridViewTextBoxColumn1,
            this.goalnameDataGridViewTextBoxColumn,
            this.targetamountDataGridViewTextBoxColumn,
            this.currentamountDataGridViewTextBoxColumn,
            this.deadlinedateDataGridViewTextBoxColumn});
            this.dataGridView3.DataSource = this.savingsGoalsBindingSource;
            this.dataGridView3.Location = new System.Drawing.Point(3, 3);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(784, 150);
            this.dataGridView3.TabIndex = 0;
            // 
            // savingsGoalsBindingSource
            // 
            this.savingsGoalsBindingSource.DataMember = "Savings_Goals";
            this.savingsGoalsBindingSource.DataSource = this.бДDataSet;
            // 
            // savings_GoalsTableAdapter
            // 
            this.savings_GoalsTableAdapter.ClearBeforeFill = true;
            // 
            // idgoalDataGridViewTextBoxColumn
            // 
            this.idgoalDataGridViewTextBoxColumn.DataPropertyName = "Id_goal";
            this.idgoalDataGridViewTextBoxColumn.HeaderText = "Id_goal";
            this.idgoalDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idgoalDataGridViewTextBoxColumn.Name = "idgoalDataGridViewTextBoxColumn";
            this.idgoalDataGridViewTextBoxColumn.Width = 125;
            // 
            // iduserDataGridViewTextBoxColumn1
            // 
            this.iduserDataGridViewTextBoxColumn1.DataPropertyName = "Id_user";
            this.iduserDataGridViewTextBoxColumn1.HeaderText = "Id_user";
            this.iduserDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.iduserDataGridViewTextBoxColumn1.Name = "iduserDataGridViewTextBoxColumn1";
            this.iduserDataGridViewTextBoxColumn1.Width = 125;
            // 
            // goalnameDataGridViewTextBoxColumn
            // 
            this.goalnameDataGridViewTextBoxColumn.DataPropertyName = "goal_name";
            this.goalnameDataGridViewTextBoxColumn.HeaderText = "goal_name";
            this.goalnameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.goalnameDataGridViewTextBoxColumn.Name = "goalnameDataGridViewTextBoxColumn";
            this.goalnameDataGridViewTextBoxColumn.Width = 125;
            // 
            // targetamountDataGridViewTextBoxColumn
            // 
            this.targetamountDataGridViewTextBoxColumn.DataPropertyName = "target_amount";
            this.targetamountDataGridViewTextBoxColumn.HeaderText = "target_amount";
            this.targetamountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.targetamountDataGridViewTextBoxColumn.Name = "targetamountDataGridViewTextBoxColumn";
            this.targetamountDataGridViewTextBoxColumn.Width = 125;
            // 
            // currentamountDataGridViewTextBoxColumn
            // 
            this.currentamountDataGridViewTextBoxColumn.DataPropertyName = "current_amount";
            this.currentamountDataGridViewTextBoxColumn.HeaderText = "current_amount";
            this.currentamountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.currentamountDataGridViewTextBoxColumn.Name = "currentamountDataGridViewTextBoxColumn";
            this.currentamountDataGridViewTextBoxColumn.Width = 125;
            // 
            // deadlinedateDataGridViewTextBoxColumn
            // 
            this.deadlinedateDataGridViewTextBoxColumn.DataPropertyName = "deadline_date";
            this.deadlinedateDataGridViewTextBoxColumn.HeaderText = "deadline_date";
            this.deadlinedateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.deadlinedateDataGridViewTextBoxColumn.Name = "deadlinedateDataGridViewTextBoxColumn";
            this.deadlinedateDataGridViewTextBoxColumn.Width = 125;
            // 
            // dataGridView4
            // 
            this.dataGridView4.AutoGenerateColumns = false;
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idtransactionDataGridViewTextBoxColumn,
            this.iduserDataGridViewTextBoxColumn3,
            this.idcategoryDataGridViewTextBoxColumn1,
            this.titleDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn,
            this.operationdateDataGridViewTextBoxColumn});
            this.dataGridView4.DataSource = this.transactionsBindingSource;
            this.dataGridView4.Location = new System.Drawing.Point(0, 3);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(794, 150);
            this.dataGridView4.TabIndex = 0;
            // 
            // dataGridView5
            // 
            this.dataGridView5.AutoGenerateColumns = false;
            this.dataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iduserDataGridViewTextBoxColumn2,
            this.usernameDataGridViewTextBoxColumn,
            this.monthlylimitDataGridViewTextBoxColumn,
            this.passwordDataGridViewTextBoxColumn});
            this.dataGridView5.DataSource = this.usersBindingSource;
            this.dataGridView5.Location = new System.Drawing.Point(3, 0);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.RowHeadersWidth = 51;
            this.dataGridView5.RowTemplate.Height = 24;
            this.dataGridView5.Size = new System.Drawing.Size(791, 150);
            this.dataGridView5.TabIndex = 0;
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "Users";
            this.usersBindingSource.DataSource = this.бДDataSet;
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // iduserDataGridViewTextBoxColumn2
            // 
            this.iduserDataGridViewTextBoxColumn2.DataPropertyName = "Id_user";
            this.iduserDataGridViewTextBoxColumn2.HeaderText = "Id_user";
            this.iduserDataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.iduserDataGridViewTextBoxColumn2.Name = "iduserDataGridViewTextBoxColumn2";
            this.iduserDataGridViewTextBoxColumn2.Width = 125;
            // 
            // usernameDataGridViewTextBoxColumn
            // 
            this.usernameDataGridViewTextBoxColumn.DataPropertyName = "username";
            this.usernameDataGridViewTextBoxColumn.HeaderText = "username";
            this.usernameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.usernameDataGridViewTextBoxColumn.Name = "usernameDataGridViewTextBoxColumn";
            this.usernameDataGridViewTextBoxColumn.Width = 125;
            // 
            // monthlylimitDataGridViewTextBoxColumn
            // 
            this.monthlylimitDataGridViewTextBoxColumn.DataPropertyName = "monthly_limit";
            this.monthlylimitDataGridViewTextBoxColumn.HeaderText = "monthly_limit";
            this.monthlylimitDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.monthlylimitDataGridViewTextBoxColumn.Name = "monthlylimitDataGridViewTextBoxColumn";
            this.monthlylimitDataGridViewTextBoxColumn.Width = 125;
            // 
            // passwordDataGridViewTextBoxColumn
            // 
            this.passwordDataGridViewTextBoxColumn.DataPropertyName = "password";
            this.passwordDataGridViewTextBoxColumn.HeaderText = "password";
            this.passwordDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.passwordDataGridViewTextBoxColumn.Name = "passwordDataGridViewTextBoxColumn";
            this.passwordDataGridViewTextBoxColumn.Width = 125;
            // 
            // transactionsBindingSource
            // 
            this.transactionsBindingSource.DataMember = "Transactions";
            this.transactionsBindingSource.DataSource = this.бДDataSet;
            // 
            // transactionsTableAdapter
            // 
            this.transactionsTableAdapter.ClearBeforeFill = true;
            // 
            // idtransactionDataGridViewTextBoxColumn
            // 
            this.idtransactionDataGridViewTextBoxColumn.DataPropertyName = "Id_transaction";
            this.idtransactionDataGridViewTextBoxColumn.HeaderText = "Id_transaction";
            this.idtransactionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idtransactionDataGridViewTextBoxColumn.Name = "idtransactionDataGridViewTextBoxColumn";
            this.idtransactionDataGridViewTextBoxColumn.Width = 125;
            // 
            // iduserDataGridViewTextBoxColumn3
            // 
            this.iduserDataGridViewTextBoxColumn3.DataPropertyName = "Id_user";
            this.iduserDataGridViewTextBoxColumn3.HeaderText = "Id_user";
            this.iduserDataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.iduserDataGridViewTextBoxColumn3.Name = "iduserDataGridViewTextBoxColumn3";
            this.iduserDataGridViewTextBoxColumn3.Width = 125;
            // 
            // idcategoryDataGridViewTextBoxColumn1
            // 
            this.idcategoryDataGridViewTextBoxColumn1.DataPropertyName = "Id_category";
            this.idcategoryDataGridViewTextBoxColumn1.HeaderText = "Id_category";
            this.idcategoryDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.idcategoryDataGridViewTextBoxColumn1.Name = "idcategoryDataGridViewTextBoxColumn1";
            this.idcategoryDataGridViewTextBoxColumn1.Width = 125;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            this.titleDataGridViewTextBoxColumn.DataPropertyName = "title";
            this.titleDataGridViewTextBoxColumn.HeaderText = "title";
            this.titleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            this.titleDataGridViewTextBoxColumn.Width = 125;
            // 
            // amountDataGridViewTextBoxColumn
            // 
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "amount";
            this.amountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.Width = 125;
            // 
            // operationdateDataGridViewTextBoxColumn
            // 
            this.operationdateDataGridViewTextBoxColumn.DataPropertyName = "operation_date";
            this.operationdateDataGridViewTextBoxColumn.HeaderText = "operation_date";
            this.operationdateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.operationdateDataGridViewTextBoxColumn.Name = "operationdateDataGridViewTextBoxColumn";
            this.operationdateDataGridViewTextBoxColumn.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.accountsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.бДDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.savingsGoalsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.transactionsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private БДDataSet бДDataSet;
        private System.Windows.Forms.BindingSource accountsBindingSource;
        private БДDataSetTableAdapters.AccountsTableAdapter accountsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idaccountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iduserDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn accountnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn balanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.BindingSource categoriesBindingSource;
        private БДDataSetTableAdapters.CategoriesTableAdapter categoriesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idcategoryDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn categorynameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn operationtypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.BindingSource savingsGoalsBindingSource;
        private БДDataSetTableAdapters.Savings_GoalsTableAdapter savings_GoalsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idgoalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iduserDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn goalnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn targetamountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentamountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deadlinedateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.DataGridView dataGridView5;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private БДDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn iduserDataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn monthlylimitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn passwordDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource transactionsBindingSource;
        private БДDataSetTableAdapters.TransactionsTableAdapter transactionsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn idtransactionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn iduserDataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn idcategoryDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn operationdateDataGridViewTextBoxColumn;
    }
}

