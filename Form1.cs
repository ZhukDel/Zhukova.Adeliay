using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Zhukova.Adeliay
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(Program.conStr))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Select title from Film where ID=2", con);
                    string filmtitle = (string)cmd.ExecuteScalar();
                    MessageBox.Show("Фильм имеет название 2 имеет жанр" + filmtitle);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }
    }
}
