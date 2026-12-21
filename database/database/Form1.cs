using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace database
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //create varibale to store constring
        string constring = "data source=localhost\\SQLEXPRESS;initial catalog=schoolAPI;integrated security= true";
        private void btnread_Click(object sender, EventArgs e)
        {
            //prepare the sql connection
            SqlConnection cnn = new SqlConnection(constring);

            // prapere query = read all student 
            string query = "select *from students";

            // load data source to sql data adapter
            SqlDataAdapter da = new SqlDataAdapter(query, cnn);

            // create obljebt dataset or data table 
            DataTable dt = new DataTable();

            //fill data to datatable using fill method
            da.Fill(dt);
            // disply data into grid view
            dataGridView1.DataSource = dt;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            //create sqlconnection
            SqlConnection cnn = new SqlConnection(constring);

            //conection open 
            cnn.Open();
            

            // prapere query
            string query = "insert into students values (@std,@fullname,@dada,@telphone)";

            //create objebt sqlcommend\
            SqlCommand cmd = new SqlCommand(query, cnn);

            //readinding
            cmd.Parameters.AddWithValue("@std", txtid.Text);
            cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
            cmd.Parameters.AddWithValue("@dada", txtage.Text);
            cmd.Parameters.AddWithValue("@telphone", txtmobile.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("xogtan wala xareye");

            cnn.Close();

        }
    }
}
