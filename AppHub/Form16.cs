using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHub
{
    public partial class Form16 : Form
    {
        TextBox[,] arry1 = new TextBox[10, 10];
        TextBox[,] arry2 = new TextBox[10, 10];
        TextBox[,] arryopreation=new TextBox[10,10];
        delegate C opreation<T, B, C>(T x, B y);
        public Form16()
        {
            InitializeComponent();
        }

        private void Form16_Load(object sender, EventArgs e)
        {

        }
        void drawArray(Panel p, TextBox[,] t, int row, int col, opreation<int, int, int> op)
        {
            disposed(p);
            if (row > 0 && col > 0)
            {
               //if(t==null)
               //t = new TextBox[row, col];
                int x = 10, y = 10;
                for (int i = 0; i < row; i++)
                {
                    int j = 0;
                    for ( j = 0; j < col; j++)
                    {

                        t[i, j] = new TextBox
                        {
                            Size = new Size(40, 20),
                            Location = new Point(x, y),
                            Text = op(i, j).ToString(),
                            ReadOnly = true,
                        };
                        x += 40 + 5;
                        p.Controls.Add(t[i, j]);
                    }
                    y += 25;
                    x = 10;

                }
            }
        }
        void disposed(Panel panel)
        {
            //foreach (TextBox t in panel.Controls.OfType<TextBox>())
            //{
            //    t.Dispose();
            //}
            panel.Controls.Clear();
           
        }
       
        int RandomArray(int x,int y)
        {
            return (new Random().Next(1, 10));
        }
        private void button1_Click(object sender, EventArgs e)
        {
            drawArray(panel1,arry1,Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), RandomArray);
            drawArray(panel2, arry2, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), RandomArray);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            drawArray(panel3, arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), (x, y) => { return Convert.ToInt32(arry1[x, y].Text) - Convert.ToInt32(arry2[x, y].Text); });


        }

        private void button2_Click(object sender, EventArgs e)
        {
            drawArray(panel3, arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), (x, y) => { return Convert.ToInt32(arry1[x, y].Text) + Convert.ToInt32(arry2[x, y].Text); });

        }

        private void button3_Click(object sender, EventArgs e)
        {
            drawArray(panel3, arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), (x, y) => { return Convert.ToInt32(arry1[x, y].Text) * Convert.ToInt32(arry2[x, y].Text); });

        }

        void darwtwo(TextBox[,] t,int row,int col,int dr)
        {
            disposed(panel3);
            if (row > 0 && col > 0)
            {
                //if(t==null)
                // t = new TextBox[row, col];
                int x = 10, y = 10;
                for (int i = 0; i < row; i++)
                {
                    
                    for (int j = 0; j < col; j++)
                    {
                        switch (dr)
                        {
                            case 1:
                                {
                                       if (i == j)
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 2:
                                {
                                    if (i < j)
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 3:
                                {
                                    if (i > j)
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 4:
                                {
                                    if (i + j==row-1)
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 5:
                                {
                                    if (i + j < row )
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 6:
                                {
                                    if (i + j >= row )
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                            case 7:
                                {
                                    if (i==j|| i + j == row - 1)
                                        panel3.Controls.Add(t[i, j]);
                                }
                                break;
                        }
                      
                    }


                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text),1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 2);

        }

        private void button7_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 3);

        }

        private void button8_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 4);

        }

        private void button9_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 5);

        }

        private void button10_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 6);

        }

        private void button11_Click(object sender, EventArgs e)
        {
            darwtwo(arryopreation, Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), 7);

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form16_copy f = new Form16_copy(arry2);
            f.Show();
        }
    }
}
