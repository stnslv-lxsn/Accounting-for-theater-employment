using System.Data;
using System;
using System.Windows.Forms;
using Npgsql;
using System.Collections.Generic;

namespace Theater_WinForms
{
    public partial class Form1 : Form
    {
        public string currentRole;
        public string currentTable;

        public const string ConnectionString = "Host=localhost;Username=postgres;Password=;Database=theatre";

        public Form1()
        {
            InitializeComponent();
            UpdateMenuVisibility();

        }

        private void UpdateMenuVisibility()
        {
            switch (currentRole)
            {
                case "Бухгалтер":
                    DropDownItems.DropDownItems.Add("Контракты");
                    DropDownItems.DropDownItems.Add("Премии");
                    break;

                case "Постановщик":
                    DropDownItems.DropDownItems.Add("Актеры");
                    DropDownItems.DropDownItems.Add("Роли");
                    DropDownItems.DropDownItems.Add("Спектакли");
                    DropDownItems.DropDownItems.Add("Репетиции");
                    break;

                case "Админ":
                    DropDownItems.DropDownItems.Add("Работники");
                    break;
            }

            DropDownItems.DropDownItemClicked += DropDownItems_DropDownItemClicked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Authorization a = new Authorization();
            a.Show();
            Hide();
        }
        
        private void ShowData(string tableName)
        {
            if (dataGridView1 != null)
            {
                Controls.Remove(dataGridView1);
                dataGridView1.Dispose();
            }

            dataGridView1 = new DataGridView
            {
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Top = 30,
                Left = 15,
                Height = 370,
                Width = 776,
                DataSource = GetData(tableName)
            };

            Controls.Add(dataGridView1);
        }

        private DataTable GetData(string tableName)
        {
            var dt = new DataTable();

            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                try
                {
                    conn.Open();
                    var cmd = new NpgsqlCommand($"SELECT * FROM public.\"{tableName}\"", conn);
                    var da = new NpgsqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (NpgsqlException ex)
                {
                    MessageBox.Show($"Ошибка БД: {ex.Message}");
                }
            }

            return dt;
        }

        private void DropDownItems_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            var tableMappings = new Dictionary<string, string>
            {
                { "Актеры", "Actors" },
                { "Премии", "Awards" },
                { "Контракты", "Contracts" },
                { "Роли", "Roles" },
                { "Спектакли", "Shows" },
                { "Репетиции", "Rehearsals" },
                { "Работники", "Workers" }
            };

            if (e.ClickedItem != null && tableMappings.TryGetValue(e.ClickedItem.Text, out var tableName))
            {
                currentTable = tableName;
                ShowData(tableName);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentTable))
            {
                MessageBox.Show("Сначала выберите таблицу из меню!");
                return;
            }

            List<string> columns = new List<string>();
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                columns.Add(col.Name);
            }

            using (FormAdd addForm = new FormAdd(currentTable, columns))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    ShowData(currentTable);
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            FormEdit edit = new FormEdit();
            edit.Show();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {

        }

        private void buttonToTxt_Click(object sender, EventArgs e)
        {
            FormToTxt formToTxt = new FormToTxt();
            formToTxt.Show();
        }
    }
}
