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
    public class SelectDBButton:Button
    {
        public MySqlConnection Connection { set; get; }
        public DataGridView DataGridViews { set; get; } 
        public string TableName { set; get; }
        public string[] SColumName { set; get; } = new string[60];
        public Dictionary<string, Control> SCondition { set; get; } = new Dictionary<string, Control>();
        public SelectDBButton()
        {
            this.Text = "SelectDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.LightBlue;
            
        }
        public SelectDBButton(MySqlConnection con, string tablename, DataGridView dataGrid)
        {
            this.Text = "SelectDB";
            this.Size = new Size(120, 40);
            this.BackColor = Color.LightBlue;
            this.Connection = con;
            this.TableName = tablename;
            this.DataGridViews = dataGrid;

        }
        public void set_connection_key(MySqlConnection con, string tablename, DataGridView dataGrid)
        {
            this.Connection = con;
            this.TableName = tablename;
            this.DataGridViews = dataGrid;

        }
        //public object GetDataGridView() => this.DataGridViews.DataSource;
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
            string query = "";
            //string[] key = new string[20];
            //if (SColumName.Length > 0)
            //{
            //    string colums = string.Join(",", SColumName);
            //    if (this.SCondition.Count > 0)
            //    {

            //        foreach (var i in this.SCondition)
            //        {
            //            key.Append(i.Key.ToString() + "=@" + i.Key.ToString());
            //        }
            //        string va = string.Join(",", key);
            //        query = $"SELECT {colums} FROM {this.TableName} WHERE {va}";
            //    }
            //    else
            //    {
            //        query = $"SELECT {colums} FROM {this.TableName}";
            //    }

            //}
            //else
            //{
            //    query = $"SELECT * FROM {this.TableName}";
            //}

            //if (key.Length > 0)
            //{
            //    using (MySqlCommand cmd = new MySqlCommand(query, this.Connection))
            //    {
            //        foreach (var item in this.SCondition)
            //        {
            //            if (int.TryParse(item.Value.Text, out int n))
            //            {
            //                cmd.Parameters.AddWithValue($"@{item.Key}", n);
            //            }
            //            else
            //            {
            //                cmd.Parameters.AddWithValue($"@{item.Key}", item.Value.Text);

            //            }
            //        }

            //        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
            //        {
            //            DataTable data = new DataTable();
            //            adapter.Fill(data);
            //            DataGridViews.DataSource = data;
            //            MessageBox.Show("Select SucessFull");
            //        }
            //    }
            //}
            //else
            //{
                query = $"SELECT * FROM {this.TableName}";
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, this.Connection))
                {
                    DataTable data = new DataTable();
                    adapter.Fill(data);
                    this.DataGridViews.DataSource = data;
                    MessageBox.Show("Select SucessFull");
                }

           // }
        }
        
    }
}
