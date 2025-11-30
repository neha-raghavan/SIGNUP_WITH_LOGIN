using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.SqlClient;

namespace SIGNUP_WITH_LOGIN
{
    public partial class SIGNUP : Form
    {
        string pattern = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$";
        string passPattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$";
        public SIGNUP()
        {
            InitializeComponent();
        }

        private void txtId_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)==true)
            {
                txtId.Focus();
                errorProvider1.SetError(this.txtId, "Please fill the Id");
            }
            else
            {
                errorProvider1.Clear();
            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch=e.KeyChar;
            if (char.IsDigit(ch) == true)
            {
                e.Handled = false;
            }
            else if(ch==8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtName_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) == true)
            {
                txtName.Focus();
                errorProvider2.SetError(this.txtName, "Please fill the Name");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsLetter(ch) == true)
            {
                e.Handled = false;
            }
            else if (ch == 8)
            {
                e.Handled = false;
            }
            else if(ch==32)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtfname_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtfname.Text) == true)
            {
                txtfname.Focus();
                errorProvider3.SetError(this.txtfname, "Please fill the Father Name");
            }
            else
            {
                errorProvider3.Clear();
            }
        }

        private void txtfname_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsLetter(ch) == true)
            {
                e.Handled = false;
            }
            else if (ch == 8)
            {
                e.Handled = false;
            }
            else if (ch == 32)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtMname_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsLetter(ch) == true)
            {
                e.Handled = false;
            }
            else if (ch == 8)
            {
                e.Handled = false;
            }
            else if (ch == 32)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtMname_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMname.Text) == true)
            {
                txtMname.Focus();
                errorProvider4.SetError(this.txtMname, "Please fill the Mother Name");
            }
            else
            {
                errorProvider4.Clear();
            }
        }

        private void cmbGender_Leave(object sender, EventArgs e)
        {
            if (cmbGender.SelectedItem==null)
            {
                cmbGender.Focus();
                errorProvider5.SetError(this.cmbGender, "Please select gender");
            }
            else
            {
                errorProvider5.Clear();
            }
        }

        private void numClass_Leave(object sender, EventArgs e)
        {
            if (numClass.Value == 0)
            {
                numClass.Focus();
                errorProvider6.SetError(this.numClass, "Please select a class");
            }
            else
            {
                errorProvider6.Clear();
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if(Regex.IsMatch(txtEmail.Text,pattern)==false)
            {
                txtEmail.Focus();
                errorProvider7.SetError(this.txtEmail, "Invalid EMail");
            }
            else
            {
                errorProvider7.Clear();
            }
        }

        private void txtPass_Leave(object sender, EventArgs e)
        {
            if (Regex.IsMatch(txtPass.Text, passPattern) == false)
            {
                txtPass.Focus();
                errorProvider8.SetError(this.txtPass, "UPPERCASE,LOWERCASE,SPECIAL CHARACTER,DIGIT");
            }
            else
            {
                errorProvider8.Clear();
            }
        }

        private void txtCpass_Leave(object sender, EventArgs e)
        {
            if (txtPass.Text != txtCpass.Text)
            {
                txtCpass.Focus();
                errorProvider9.SetError(this.txtCpass, "Password is not identical   ");
            }
            else
            {
                errorProvider9.Clear();
            }

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) == true)
            {
                txtId.Focus();
                errorProvider1.SetError(this.txtId, "Please fill the Id");
            }
            else if (string.IsNullOrEmpty(txtName.Text) == true)
            {
                txtName.Focus();
                errorProvider2.SetError(this.txtName, "Please fill the Name");
            }
            else if (string.IsNullOrEmpty(txtfname.Text) == true)
            {
                txtfname.Focus();
                errorProvider3.SetError(this.txtfname, "Please fill the Father Name");
            }
            else if (string.IsNullOrEmpty(txtMname.Text) == true)
            {
                txtMname.Focus();
                errorProvider4.SetError(this.txtMname, "Please fill the Mother Name");
            }
            else if (cmbGender.SelectedItem == null)
            {
                cmbGender.Focus();
                errorProvider5.SetError(this.cmbGender, "Please select gender");
            }
            else if (numClass.Value == 0)
            {
                numClass.Focus();
                errorProvider6.SetError(this.numClass, "Please select a class");
            }
            else if (Regex.IsMatch(txtEmail.Text, pattern) == false)
            {
                txtEmail.Focus();
                errorProvider7.SetError(this.txtEmail, "Invalid EMail");
            }
            else if (Regex.IsMatch(txtPass.Text, passPattern) == false)
            {
                txtPass.Focus();
                errorProvider8.SetError(this.txtPass, "UPPERCASE,LOWERCASE,SPECIAL CHARACTER,DIGIT");
            }
            else if (txtPass.Text != txtCpass.Text)
            {
                txtCpass.Focus();
                errorProvider9.SetError(this.txtCpass, "Password is not identical   ");
            }
            else
            {
                string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
                SqlConnection con = new SqlConnection(cs);

                string query2 = "select * from signup where ID=@id";
                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@id", txtId.Text);
                con.Open();
                SqlDataReader dr = cmd2.ExecuteReader();
                if (dr.HasRows == true)
                {
                    MessageBox.Show(txtId.Text + "Id Already Exists !!", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    con.Close();
                }

                else
                {
                    con.Close();
                    string query = "insert into signup values(@id,@name,@fname,@mname,@gender,@class," +
                    "@email,@pass)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@fname", txtfname.Text);
                    cmd.Parameters.AddWithValue("@mname", txtMname.Text);
                    cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem);
                    cmd.Parameters.AddWithValue("@class", numClass.Value);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPass.Text);
                    con.Open();
                    int a = cmd.ExecuteNonQuery();
                    if (a > 0)
                    {
                        MessageBox.Show("Registered Successfully !!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MessageBox.Show("Your Emal is : " + txtEmail.Text + "\n \n" + "Your Password is : " + txtPass.Text , "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        LOGIN lg = new LOGIN();
                        lg.Show();

                    }
                    else
                    {
                        MessageBox.Show("Registration Failed !!", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    con.Close();
                }

            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txtName.Clear();
            txtfname.Clear();
            txtMname.Clear();
            cmbGender.SelectedItem=null;
            numClass.Value = 0;
            txtEmail.Clear();
            txtPass.Clear();
            txtCpass.Clear();
        }
    }
}
