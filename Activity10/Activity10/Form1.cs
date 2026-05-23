using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserNamespace;

namespace Activity10
{
    public partial class Form1 : Form
    {

        Administrator admin = new Administrator("JJ", "Test", "123");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username.Text) || string.IsNullOrEmpty(password.Text)) {
                MessageBox.Show("Please enter your account.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (admin.verifyLogin(username.Text, password.Text))
            {
                MessageBox.Show("Login successfully. Welcome " + admin.getAdminName(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("No account exists that you enter. Please try again.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            username.Clear();
            password.Clear();
        }

        private void newPasswordBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newPassword.Text)) {
                MessageBox.Show("Please enter your password to change.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            admin.updatePassword(newPassword.Text);

            MessageBox.Show("Update password successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            newPassword.Clear();
        }

        private void newPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void newNameBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newName.Text))
            {
                MessageBox.Show("Please enter your name to change.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            admin.updatePassword(newName.Text);

            MessageBox.Show("Update name successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            newName.Clear();
        }
    }
    
}
