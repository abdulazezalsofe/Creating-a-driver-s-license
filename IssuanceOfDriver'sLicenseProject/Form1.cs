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
using static OrgenalProject.AddUsers_Form3;
namespace OrgenalProject
{
    public partial class Form1 : Form
    {
        View_Users_Form3 frm = new View_Users_Form3();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void menuStrip1_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {    
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Users_Form3 form3 = new Users_Form3();
            frm.Close();
            this.Close();
        }

        private void singUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Users_Form3 form3 = new Users_Form3();
            form3.ShowDialog();
        }

        private void manageToolStripMenuItem_Click(object sender, EventArgs e)
        {
        

        }

        private void applicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ManageTypes_Form3 fr = new ManageTypes_Form3();
            fr.ShowDialog();
        }

        private void manangeTestTupesToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ManageTypes_Form3 form3 = new ManageTypes_Form3();
            form3.ImagePath = @"C:\Users\User\Downloads\test.png";
            form3.dt = Businesslayers.clsTestTypes.List_Test_type();
            form3.ShowDialog();

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void internationalLicToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplivationsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reNewDrivingLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {



        }

        private void reTakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddUsers_Form3 fr = new AddUsers_Form3();
            fr.T = ENtype.Local;
            fr.ShowDialog();
        }

        private void localLicenseDrivingApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LocalDrivingLicense frm = new LocalDrivingLicense();
            frm.ShowDialog();
        }
    }
}
