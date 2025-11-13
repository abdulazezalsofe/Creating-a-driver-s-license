using Businesslayers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Businesslayers.Busi_Login_User;
using static OrgenalProject.AddUsers_Form3;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OrgenalProject
{
    public partial class LocalDrivingLicense : Form
    {
        public LocalDrivingLicense()
        {
            InitializeComponent();
        }

        private void LocalDrivingLicense_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Businesslayers.LocalDrivingLicenseApplicationsBBB.ListItems();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch(comboBox1.SelectedIndex)

            {

                case 0:
                        comboBox2.Visible = false;

                    break;

                case 1:
                    comboBox2.Visible = false; 
                    break;

                case 2:
                    comboBox2.Visible = false;

                    break;

                case 3:
                    {
                        comboBox2.Visible = false;
                    }
                    break;
                case 4:
                    {
                        comboBox2.Visible = true;
                      
                    }
                    break;
                default:
                    break;
            }
       
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {

                case 0:
                     {
                        comboBox2.Visible = false;
                        dataGridView1.DataSource = Businesslayers.LocalDrivingLicenseApplicationsBBB.ListItems(); 
                     }
                    break;

                case 1:
                    comboBox2.Visible = false;
                    dataGridView1.DataSource = LocalDrivingLicenseApplicationsBBB.Fillter_bNationalNO(textBox1.Text);
                    if (textBox1.Text == "" || textBox1.Text == null)
                    {
                        dataGridView1.DataSource = Businesslayers.LocalDrivingLicenseApplicationsBBB.ListItems();
                    }
                    break;

                case 2:
                    {
                        comboBox2.Visible = false;
                        dataGridView1.DataSource = LocalDrivingLicenseApplicationsBBB.Fillter_FullName(textBox1.Text);
                        if (textBox1.Text == "" || textBox1.Text == null)
                        {
                            dataGridView1.DataSource = Businesslayers.LocalDrivingLicenseApplicationsBBB.ListItems();
                        }

                    }
                    break;

                case 3:
                    {
                        comboBox2.Visible = false;
                        try
                        {
                            dataGridView1.DataSource = LocalDrivingLicenseApplicationsBBB.Fillter_LocalDrivingLicenseApplicationID(int.Parse(textBox1.Text));
                        }
                        catch (Exception)
                        {
                            if (textBox1.Text == "" || textBox1.Text == null)
                            {
                              dataGridView1.DataSource = Businesslayers.LocalDrivingLicenseApplicationsBBB.ListItems();
                            }
                        }
                    }
                    break;

                
               default:

                    break;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBox1.SelectedIndex == 3)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true; 
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
                dataGridView1.DataSource = LocalDrivingLicenseApplicationsBBB.Fillter_Status("Completed");
            else
                dataGridView1.DataSource = LocalDrivingLicenseApplicationsBBB.Fillter_Status("New");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddUsers_Form3 fr = new AddUsers_Form3();
            fr.T = ENtype.Local;
            fr.ShowDialog();
        }

        private void cansleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Busi_Login_User frm = new Busi_Login_User();
            frm.EN_Cans = CanseMode.Cansel;
            int X = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            frm.UpDataItems(X);
        }

        private void completedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Busi_Login_User frm = new Busi_Login_User();
            frm.EN_Cans = CanseMode.Completed;
            int X = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            frm.UpDataItems(X);
        }
    }
}
