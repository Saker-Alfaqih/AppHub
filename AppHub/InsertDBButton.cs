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
    public class InsertDBButton:Button
    {
        public MySqlConnection Connection { set; get; }
        public Dictionary<string, Control> ColumsInpus { set; get; }
       // public DataGridView DataGridView { set; get; }
        public string TableName { set; get; }
        public InsertDBButton()
        {
            this.Text = "InsertDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.LightSalmon;
        }
        public InsertDBButton(MySqlConnection con,string tablename, Dictionary<string, Control>keyValues)
        {
            this.Text = "InsertDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.LightSalmon;
            this.Connection = con;
            this.ColumsInpus = keyValues;
            this.TableName = tablename;

        }
        public void setconnection_key_value(MySqlConnection con, string tablename, Dictionary<string, Control> keyValues)
        {
            this.Connection = con;
            this.ColumsInpus = keyValues;
            this.TableName = tablename;

            //insertDBButton1.setconnection_key_value(connectDBButton1.GetConnection(),
            //   new Dictionary<string, Control> { { "name", textBox1 }, { "age", textBox2 }, { "email", textBox3 } });
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Connection?.State != ConnectionState.Open)
            {
                MessageBox.Show("You are Not connection DataBase");
                return;
            }

            if (string.IsNullOrEmpty(this.TableName))
            {
                MessageBox.Show("enter the table name ");
                return;
            }

            foreach (var item in ColumsInpus )
            {
               
                if (string.IsNullOrEmpty(item.Value.Text))
                {
                    MessageBox.Show("The value is null or empty");
                    return;
                }
               
            }
           
          
            string colums = string.Join(",", ColumsInpus.Keys);
            string parvalue ="@"+string.Join(",@", ColumsInpus.Keys);
            string commandText = $"INSERT INTO {this.TableName} ({colums}) VALUES ({parvalue});";
            using (MySqlCommand com = new MySqlCommand(commandText, Connection))
            {
                foreach (var item in ColumsInpus)
                {
                    if(int.TryParse(item.Value.Text, out int n))
                    {
                        com.Parameters.AddWithValue($"@{item.Key}", n); 
                    }
                    else
                    {
                        com.Parameters.AddWithValue($"@{item.Key}", item.Value.Text);

                    }
                }

                try
                {
                    if (com.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Insert Successful ");
                       
                    }
                }
                catch(MySqlException ex)
                {
                    MessageBox.Show($" no Insert erorr {ex.Message} ");
                }
            }


        }
    }
}
