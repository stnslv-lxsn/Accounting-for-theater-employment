using Npgsql;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Theater_WinForms
{
    public partial class FormAdd : Form
    {
        private string tableName;
        private List<string> columns;
        private Dictionary<string, TextBox> inputs = new Dictionary<string, TextBox>();

        public FormAdd(string tableName, List<string> columns)
        {
            InitializeComponent();
            this.tableName = tableName;
            this.columns = columns;
            BuildForm();
        }

        private void BuildForm()
        {
            this.SuspendLayout();
            int y = 20;

            foreach (var column in columns)
            {
                Label lbl = new Label
                {
                    Text = column,
                    Location = new Point(20, y),
                    Width = 120
                };

                TextBox txt = new TextBox
                {
                    Name = column,
                    Location = new Point(150, y),
                    Width = 200
                };

                this.Controls.Add(lbl);
                this.Controls.Add(txt);
                inputs.Add(column, txt);

                y += 40;
            }

            Button btnAdd = new Button { Text = "Добавить", DialogResult = DialogResult.OK };
            Button btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };

            btnAdd.Location = new Point(150, y + 20);
            btnCancel.Location = new Point(250, y + 20);

            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnCancel);

            this.Height = y + 100;
            this.ResumeLayout();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(Form1.ConnectionString))
                {
                    conn.Open();

                    List<string> columnNames = new List<string>();
                    List<string> paramNames = new List<string>();
                    List<NpgsqlParameter> parameters = new List<NpgsqlParameter>();

                    foreach (var column in columns)
                    {
                        columnNames.Add($"\"{column}\"");
                        paramNames.Add($"@{column}");
                        parameters.Add(new NpgsqlParameter($"@{column}", inputs[column].Text));
                    }

                    string query = $@"INSERT INTO public.""{tableName}"" 
                               ({string.Join(", ", columnNames)})
                               VALUES ({string.Join(", ", paramNames)})";

                    NpgsqlCommand cmd = new NpgsqlCommand(query, conn);
                    cmd.Parameters.AddRange(parameters.ToArray());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
