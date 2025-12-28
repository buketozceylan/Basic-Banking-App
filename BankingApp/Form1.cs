namespace BankingApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string pass = textBox2.Text.Trim();

            string error;

            var user = LoginManager.Authenticate(email, pass, out error);

            if (user != null)
            {
                if (user.ContainsKey("role") && user["role"] == "admin")
                {
                    AdminDashboard adminForm = new AdminDashboard(this);
                    this.Hide();
                    adminForm.Show();
                }
                else
                {
                    UserDashboard userForm = new UserDashboard(user, this);
                    this.Hide();
                    userForm.Show();
                }
            }
            else
            {

                MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Form1_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        }
    }
}


