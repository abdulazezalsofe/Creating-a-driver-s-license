using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrgenalProject
{
    public partial class ManageTypes_Form3 : Form
    {
        public string ImagePath = @"C:\Users\User\Downloads\copy2.png";
        public  DataTable dt = Businesslayers.clsManageType.List_Manage_Application();
        public ManageTypes_Form3()
        {
            InitializeComponent();
        }

        private void ManageTypes_Form3_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dt;
            pictureBox1.Image = System.Drawing.Image.FromFile(ImagePath);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void uPDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpDate_Manage_TypeForm3 frm = new UpDate_Manage_TypeForm3();
            if (ImagePath == (@"C:\Users\User\Downloads\copy2.png"))
            {
                if (dataGridView1.CurrentRow.Cells[0].Value != null)
                {

                    frm.X = 5;
                    frm.ViewItems(int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()));
                    frm.ShowDialog();
                }
            }
            else
            {
            
                if (dataGridView1.CurrentRow.Cells[0].Value != null)
                {
                    frm.X = -1;
                    frm.ViewItems(int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()));
                    frm.ShowDialog();
                }

            }
        }



        private PictureBox GetPictureBox1()
        {
            return pictureBox1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {  
          
        }

     
    }
}
