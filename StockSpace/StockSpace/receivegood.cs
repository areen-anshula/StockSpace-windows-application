using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace StockSpace
{
    public partial class receivegood : Form
    {
        public receivegood()
        {
            InitializeComponent();

            guna2ComboBox1.Items.Clear();
            guna2ComboBox1.Items.Add("ABC Suppliers");
            guna2ComboBox1.Items.Add("Global Traders");
            guna2ComboBox1.Items.Add("Metro Wholesale");
            guna2ComboBox4.Items.Clear();
            guna2ComboBox4.Items.Add("Storage A");
            guna2ComboBox4.Items.Add("Storage B");
            guna2ComboBox4.Items.Add("Storage C");

            guna2Button2.Click += ReceiveGoods_Click;
            Stored_Goods.Click += Stored_Goods_Click;
            DashboardNavigation.WireSectionPages(this, Transfer_Goods, Release_Goods, History, Reports, Settings);
        }

        private void Dashboard_Click(object sender, EventArgs e)
        {
            Dashboardp d1 = new Dashboardp();
            d1.Show();
            d1.WindowState = FormWindowState.Maximized;
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void Total_Storages_Click(object sender, EventArgs e)
        {

        }

        private void Storages_Click(object sender, EventArgs e)
        {
            storages s1 = new storages();
            s1.Show();
            s1.WindowState = FormWindowState.Maximized;
            this.Hide();
        }

        private void Stored_Goods_Click(object sender, EventArgs e)
        {
            StoredGoods storedGoods = new StoredGoods();
            storedGoods.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            guna2ComboBox1.SelectedItem = null;
            guna2TextBox1.Clear();
            guna2TextBox2.Clear();
            guna2TextBox3.Clear();
            guna2ComboBox4.SelectedItem = null;
        }

        private void ReceiveGoods_Click(object sender, EventArgs e)
        {
            
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            var clientName = guna2ComboBox1.SelectedItem as string;
            var stockName = guna2TextBox2.Text.Trim();
            var storage = guna2ComboBox4.SelectedItem as string;

            decimal volumePerItem;
            if (string.IsNullOrWhiteSpace(clientName) ||
                string.IsNullOrWhiteSpace(stockName) ||
                string.IsNullOrWhiteSpace(storage) ||
                !decimal.TryParse(guna2TextBox1.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out volumePerItem) ||
                volumePerItem <= 0)
            {
                MessageBox.Show(
                    "Select a client and storage, enter a stock name, and enter a volume per item greater than zero.",
                    "Check received goods",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int quantity;
            if (!int.TryParse(guna2TextBox3.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show(
                    "Enter a whole-number quantity greater than zero.",
                    "Check received goods",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var receivedDate = guna2DateTimePicker1.Value.Date;
            var releaseDate = guna2DateTimePicker2.Value.Date;
            if (releaseDate < receivedDate)
            {
                MessageBox.Show(
                    "The release date cannot be earlier than the received date.",
                    "Check received goods",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StoredGoods.SaveReceivedGood(
                    clientName,
                    stockName,
                    storage,
                    volumePerItem,
                    quantity,
                    receivedDate,
                    releaseDate);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "The goods could not be saved to the database: " + ex.Message,
                    "Receive goods failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Receive goods failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            StoredGoods storedGoods;
            try
            {
                storedGoods = new StoredGoods();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "The goods were saved, but Stored Goods could not be refreshed: " + ex.Message,
                    "Stored Goods unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Goods received successfully and saved to stock.",
                "Goods received",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            storedGoods.Show();
            Hide();
        }
    }
}