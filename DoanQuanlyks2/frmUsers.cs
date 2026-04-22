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

namespace DoanQuanlyks2
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }
        private void setContol(bool check)
        {
            txtUserID.Enabled = false;
            txtUsername.Enabled = check;
            txtFullName.Enabled = check;
            txtPassword.Enabled = check;
            txtPhone.Enabled = check;
            txtEmail.Enabled = check;

            cbbRole.Enabled = check;
            txtCreatedDate.Enabled = check;
            btnSave.Enabled = check;
            btnCancel.Enabled = check;
            btnAdd.Enabled = !check;
            btnEdit.Enabled = !check;
            btnDelete.Enabled = !check;
            btnExcel.Enabled = !check;
            btnExit.Enabled = !check;
            dgvUsers.Enabled = !check;
        }
        private void LoadGridData()
        {
            DBServices db = new DBServices();
            string sql = "SELECT * FORM tblU.sers";
            dgvUsers.DataSource = db.GetData(sql);
            setContol(false);
        }
        private void frmUsers_Load(object sender, EventArgs e)
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.AllowUserToAddRows = false;
            loadGridData();
        }


    }
}
