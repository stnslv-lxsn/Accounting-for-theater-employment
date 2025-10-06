using System;
using System.Windows.Forms;
using Npgsql;

namespace Theater_WinForms
{
    public partial class Authorization : Form
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=theatre;Username=postgres;Password=;";

        public string UserPassword { get; private set; }
        public string UserLogin { get; private set; }

        public Authorization()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string query = @"
                SELECT 
                    ""Login"", 
                    ""Password""
                FROM public.""Workers"" 
                WHERE ""Login"" = @Login 
                AND ""Password"" = @Password";

            using (var conn = new NpgsqlConnection(ConnectionString))
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                conn.Open();

                cmd.Parameters.AddWithValue("@Login", txtLogin.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        UserLogin = reader.GetString(0);
                        UserPassword = reader.GetString(1);

                        MessageBox.Show("Успешная авторизация!", "Успешно");

                        Form1 f = new Form1();
                        f.currentRole = UserLogin;
                        f.Show();

                        Hide();
                    }
                    else
                        MessageBox.Show("Неверные учетные данные!", "Ошибка");
                }
            }
        }
    }
}