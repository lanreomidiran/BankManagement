using System.Windows.Forms;
using System.Data.SqlClient;

namespace BankManagement
{
    public partial class textUsername : Form
    {
        public textUsername()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BankDB;Integrated Security=True;Encrypt=False");
            con.Open();


        }
    }
}
