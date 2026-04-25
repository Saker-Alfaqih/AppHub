using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AppHub
{
    public class ConnectDBButton:Button
    {
       
        public string DBName { set; get; } = "studentdb";
        public string DBuser { set; get; } = "saker";
        public string DBpassword { set; get; } = "saker12345";

        private MySqlConnection _connection;
        private string ConnectionString;
        public ConnectDBButton()
        {
            this.Text = "ConnectDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.LightGreen;
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (_connection?.State == ConnectionState.Open)
            {
                MessageBox.Show("YOU are Connected");
                return;
            }
            if (string.IsNullOrEmpty(DBuser) || string.IsNullOrEmpty(DBName)|| string.IsNullOrEmpty(DBpassword))
            {
                MessageBox.Show("Enter the DBuser , DBName , DBpassword ");
                return;
            }
            try
            {
                this.ConnectionString = $"server=localhost;database={DBName};user={DBuser};password={DBpassword};";
                _connection = new MySqlConnection(ConnectionString);
                _connection.Open();
                MessageBox.Show("connect database Successful");
                this.BackColor = Color.Green;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"NO connect database Error {ex.Message} ");
                this.BackColor = Color.Red;
            }
        }
        public MySqlConnection GetConnection() => _connection;




    }
}
