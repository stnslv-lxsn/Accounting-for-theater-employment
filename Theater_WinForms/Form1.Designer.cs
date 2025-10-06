namespace Theater_WinForms
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tsddbTables = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.DropDownItems = new System.Windows.Forms.ToolStripDropDownButton();
            this.btnContracts = new System.Windows.Forms.ToolStripMenuItem();
            this.btnBonuses = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRehearsals = new System.Windows.Forms.ToolStripMenuItem();
            this.btnActors = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPlays = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRoles = new System.Windows.Forms.ToolStripMenuItem();
            this.btnWorkers = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLogin = new System.Windows.Forms.ToolStripButton();
            this.labelLogin = new System.Windows.Forms.ToolStripLabel();
            this.labelRole = new System.Windows.Forms.ToolStripLabel();
            this.npgsqlDataAdapter1 = new Npgsql.NpgsqlDataAdapter();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonEdit = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonToTxt = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tsddbTables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tsddbTables
            // 
            this.tsddbTables.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.DropDownItems,
            this.btnLogin,
            this.labelLogin,
            this.labelRole});
            this.tsddbTables.Location = new System.Drawing.Point(0, 0);
            this.tsddbTables.Name = "tsddbTables";
            this.tsddbTables.Size = new System.Drawing.Size(800, 26);
            this.tsddbTables.TabIndex = 0;
            this.tsddbTables.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(184, 23);
            this.toolStripLabel1.Text = "Учет занятости актеров";
            // 
            // DropDownItems
            // 
            this.DropDownItems.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.DropDownItems.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnContracts,
            this.btnBonuses,
            this.btnRehearsals,
            this.btnActors,
            this.btnPlays,
            this.btnRoles,
            this.btnWorkers});
            this.DropDownItems.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DropDownItems.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DropDownItems.Margin = new System.Windows.Forms.Padding(10, 1, 0, 2);
            this.DropDownItems.Name = "DropDownItems";
            this.DropDownItems.Size = new System.Drawing.Size(141, 23);
            this.DropDownItems.Text = "Просмотр таблиц";
            this.DropDownItems.ToolTipText = "Просмотр таблиц";
            this.DropDownItems.DropDownItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.DropDownItems_DropDownItemClicked);
            // 
            // btnContracts
            // 
            this.btnContracts.Name = "btnContracts";
            this.btnContracts.Size = new System.Drawing.Size(153, 24);
            this.btnContracts.Text = "Контракты";
            // 
            // btnBonuses
            // 
            this.btnBonuses.Name = "btnBonuses";
            this.btnBonuses.Size = new System.Drawing.Size(153, 24);
            this.btnBonuses.Text = "Премии";
            // 
            // btnRehearsals
            // 
            this.btnRehearsals.Name = "btnRehearsals";
            this.btnRehearsals.Size = new System.Drawing.Size(153, 24);
            this.btnRehearsals.Text = "Репетиции";
            // 
            // btnActors
            // 
            this.btnActors.Name = "btnActors";
            this.btnActors.Size = new System.Drawing.Size(153, 24);
            this.btnActors.Text = "Актеры";
            // 
            // btnPlays
            // 
            this.btnPlays.Name = "btnPlays";
            this.btnPlays.Size = new System.Drawing.Size(153, 24);
            this.btnPlays.Text = "Спектакли";
            // 
            // btnRoles
            // 
            this.btnRoles.Name = "btnRoles";
            this.btnRoles.Size = new System.Drawing.Size(153, 24);
            this.btnRoles.Text = "Роли";
            // 
            // btnWorkers
            // 
            this.btnWorkers.Name = "btnWorkers";
            this.btnWorkers.Size = new System.Drawing.Size(153, 24);
            this.btnWorkers.Text = "Работники";
            // 
            // btnLogin
            // 
            this.btnLogin.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnLogin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnLogin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLogin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 1, 20, 2);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(131, 23);
            this.btnLogin.Text = "Выйти с аккаунта";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // labelLogin
            // 
            this.labelLogin.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.RightToLeftAutoMirrorImage = true;
            this.labelLogin.Size = new System.Drawing.Size(0, 23);
            // 
            // labelRole
            // 
            this.labelRole.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(0, 23);
            // 
            // npgsqlDataAdapter1
            // 
            this.npgsqlDataAdapter1.DeleteCommand = null;
            this.npgsqlDataAdapter1.InsertCommand = null;
            this.npgsqlDataAdapter1.SelectCommand = null;
            this.npgsqlDataAdapter1.UpdateCommand = null;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAdd.Location = new System.Drawing.Point(12, 404);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(130, 34);
            this.buttonAdd.TabIndex = 2;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonEdit
            // 
            this.buttonEdit.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonEdit.Location = new System.Drawing.Point(160, 404);
            this.buttonEdit.Name = "buttonEdit";
            this.buttonEdit.Size = new System.Drawing.Size(130, 34);
            this.buttonEdit.TabIndex = 3;
            this.buttonEdit.Text = "Изменить";
            this.buttonEdit.UseVisualStyleBackColor = true;
            this.buttonEdit.Click += new System.EventHandler(this.buttonEdit_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDelete.Location = new System.Drawing.Point(317, 404);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(130, 34);
            this.buttonDelete.TabIndex = 4;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonToTxt
            // 
            this.buttonToTxt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonToTxt.Location = new System.Drawing.Point(648, 404);
            this.buttonToTxt.Name = "buttonToTxt";
            this.buttonToTxt.Size = new System.Drawing.Size(130, 34);
            this.buttonToTxt.TabIndex = 5;
            this.buttonToTxt.Text = "Экспорт в txt";
            this.buttonToTxt.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Location = new System.Drawing.Point(12, 29);
            this.dataGridView1.MaximumSize = new System.Drawing.Size(776, 370);
            this.dataGridView1.MinimumSize = new System.Drawing.Size(776, 370);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(776, 370);
            this.dataGridView1.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.NavajoWhite;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonToTxt);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonEdit);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.tsddbTables);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tsddbTables.ResumeLayout(false);
            this.tsddbTables.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsddbTables;
        private System.Windows.Forms.ToolStripDropDownButton DropDownItems;
        private System.Windows.Forms.ToolStripMenuItem btnContracts;
        private System.Windows.Forms.ToolStripMenuItem btnBonuses;
        private System.Windows.Forms.ToolStripMenuItem btnRehearsals;
        private System.Windows.Forms.ToolStripMenuItem btnActors;
        private System.Windows.Forms.ToolStripButton btnLogin;
        private System.Windows.Forms.ToolStripMenuItem btnPlays;
        private System.Windows.Forms.ToolStripMenuItem btnRoles;
        private Npgsql.NpgsqlDataAdapter npgsqlDataAdapter1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel labelLogin;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonEdit;
        private System.Windows.Forms.ToolStripMenuItem btnWorkers;
        private System.Windows.Forms.ToolStripLabel labelRole;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonToTxt;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

