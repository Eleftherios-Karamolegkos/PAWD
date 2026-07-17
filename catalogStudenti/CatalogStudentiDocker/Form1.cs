using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CatalogStudentiDocker
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=localhost;Database=ScoalaDB;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;";

        public Form1() { InitializeComponent(); }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            using(var con=new SqlConnection(connectionString))
            {
                con.Open();
                var cmd=new SqlCommand("INSERT INTO Studenti (Nume,Prenume,Nota1,Nota2) VALUES(@n,@p,@n1,@n2)",con);
                cmd.Parameters.AddWithValue("@n",txtNume.Text);
                cmd.Parameters.AddWithValue("@p",txtPrenume.Text);
                cmd.Parameters.AddWithValue("@n1",double.Parse(txtNota1.Text));
                cmd.Parameters.AddWithValue("@n2",double.Parse(txtNota2.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student adăugat!");
            }
        }
    }
}
