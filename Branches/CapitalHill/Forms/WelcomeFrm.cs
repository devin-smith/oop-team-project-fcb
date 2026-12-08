using OliveBranchBakes___Fisher.Forms;

namespace OliveBranchBakes___Fisher
{
    public partial class frmWelcome : Form
    {
        public frmWelcome()
        {
            InitializeComponent();
        }

        private void BtnStartOrder_Click(object sender, EventArgs e)
        {
            FrmCustomerOrder orderform = new FrmCustomerOrder();

            this.Hide();

            orderform.ShowDialog(this);

            this.Show();
        }

        private void BtnMyAccount_Click(object sender, EventArgs e)
        {
            FrmCustomerAccount accountform = new FrmCustomerAccount();

            this.Hide();

            accountform.ShowDialog(this);

            this.Show();
        }

        private void BtnAdminLogin_Click(object sender, EventArgs e)
        {
            FrmAdminLogin frmAdminLogin = new FrmAdminLogin();

            this.Hide();

            frmAdminLogin.ShowDialog(this);

            this.Show();
        }
    }
}
