using System.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Globalization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockSpace
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.CurrentUserId = null;
            string connectionString =
                ConfigurationManager.ConnectionStrings["StockSpaceDb"].ConnectionString;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                using (var command = new MySqlCommand(
                    "SELECT User_ID, Password FROM user WHERE Username = @username LIMIT 1",
                    connection))
                {
                    command.Parameters.Add("@username", MySqlDbType.VarChar, 100)
                        .Value = textBox1.Text.Trim();

                    connection.Open();
                    int? userId = null;
                    string storedHash = null;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["User_ID"] != DBNull.Value)
                            {
                                userId = Convert.ToInt32(
                                    reader["User_ID"],
                                    CultureInfo.InvariantCulture);
                            }

                            storedHash = reader["Password"] == DBNull.Value
                                ? null
                                : Convert.ToString(reader["Password"]);
                        }
                    }

                    if (userId.HasValue &&
                        storedHash != null &&
                        BCrypt.Net.BCrypt.Verify(textBox2.Text, storedHash))
                    {
                        Program.CurrentUserId = userId.Value;
                        new Dashboardp().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username or password is incorrect.");
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message);
            }
        }
    }
}
