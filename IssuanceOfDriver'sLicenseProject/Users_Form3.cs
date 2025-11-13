using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Businesslayers;
namespace OrgenalProject
{
    public partial class Users_Form3 : Form
    {
        public Users_Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int IsActive = 0;
            if(cheBISActiv.Checked)
            {
                IsActive = 1;
            }
           if (Businesslayers.ContictWithLayerUSERS.ISExist(TeBUserNa.Text, TeBPassword.Text, IsActive))
            {
                this.Hide();
                Form1 form1 = new Form1();
                form1.ShowDialog();
               
            }
            else
            {
                MessageBox.Show("Is NOt OK");
            }
        }

        private void Users_Form3_Load(object sender, EventArgs e)
        {

        }

        private void cheBISActiv_CheckedChanged(object sender, EventArgs e)
        {
            if(cheBISActiv.Checked) 
            pictureBox2.ImageLocation = (@"C:\Users\User\Downloads\arrows.png");
            else
                pictureBox2.ImageLocation = @"C:\Users\User\Downloads\flash_off.png";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
 

    }
}
