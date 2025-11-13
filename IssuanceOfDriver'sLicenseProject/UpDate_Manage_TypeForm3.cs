using Businesslayers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrgenalProject
{
    public partial class UpDate_Manage_TypeForm3 : Form
    {
        Businesslayers.clsManageType P = new Businesslayers.clsManageType();
        Businesslayers.clsTestTypes testTypes = new Businesslayers.clsTestTypes();
        public int X = 0;
        public UpDate_Manage_TypeForm3()
        {
            InitializeComponent();
        }
        public void ViewItems(int PID)
        {
            if (X==5)
            {
                P = Businesslayers.clsManageType.FindByID(PID);
                if (P != null)
                {
                    label1.Text = "ApplicationTypeID";
                    label2.Text = "ApplicationTypeTitle";
                    label3.Text = " ApplicationFees";


                    textBox1.Text = P.ID.ToString();
                    textBox3.Text = P.Fees.ToString();
                    textBox2.Text = P.Titel;
                }
                else
                {
                    MessageBox.Show("It Is NULL");
                }
            }
            else if(X==-1)
            {
               testTypes = Businesslayers.clsTestTypes.FindByID(PID);
                if (testTypes != null)
                {
                    textBox1.ReadOnly =false;
                    label1.Text = "TestTypeTitle";
                    label2.Text = "TestTypeDescription";
                    label3.Text = "TestTypeFees";
                    label4.Visible = true;
                    label4.Text = testTypes.TestTypeID.ToString();
                    textBox1.Text = testTypes.TestTypeTitle;
                    textBox2.Text = testTypes.TestTypeDescription;
                    textBox3.Text = testTypes.TestTypeFees.ToString();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (X == 5)
            {
                P.Fees = int.Parse(textBox3.Text);
                P.Titel = textBox2.Text;
                P.ID = int.Parse(textBox1.Text);
                if (P.save())
                {
                    MessageBox.Show("It Is OK");
                }
                else
                    MessageBox.Show("It Is Not Ok");
            }
            else if(X==-1)
            {
                testTypes.TestTypeTitle = textBox1.Text;
                testTypes.TestTypeDescription = textBox2.Text;
                testTypes.TestTypeFees = int.Parse(textBox3.Text);
                if(testTypes.save())
                {
                    MessageBox.Show("It Is OK");
                }
                else
                    MessageBox.Show("It Is Not Ok");
            }

        }

        private void UpDate_Manage_TypeForm3_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
