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
using static Businesslayers.ContictWithLayerPerson;
namespace OrgenalProject
{
    public partial class Form2 : Form
    {

        private ContictWithLayerPerson Objec = new ContictWithLayerPerson();
        public Form2()
        {
            InitializeComponent();
        }
        public void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Businesslayers.ContictWithLayerPerson.PeopleList();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();

           this.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            AddPerson_Form3 frm = new AddPerson_Form3();    
            frm.ShowDialog();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            MessageBox.Show("the NationlaNO is oredy FoundD");
        }
        private void upDateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("the NationlaNO is oredy FoundU");
        }
        private void contextMenuStrip1_MouseUp(object sender, MouseEventArgs e)
        {
             
        }
        private void Edite_Opening(object sender, CancelEventArgs e)
        {

        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        public void TsmUpDate_Click(object sender, EventArgs e)
        {
            ViewFound_Form3 frm = new ViewFound_Form3( );
           
            if (dataGridView1.CurrentRow.Cells[1].Value.ToString()!= null)
            {
               if (frm.Search_Items(dataGridView1.CurrentRow.Cells[1].Value.ToString(),0));
                //frm.ViewItems();
                frm.ShowDialog();

               
            }

            else
            {
                MessageBox.Show("ERROE");
            }
        }
        private void tsmDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete contact [" + dataGridView1.CurrentRow.Cells[1].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
               if( ContictWithLayerPerson.DeletePersons(dataGridView1.CurrentRow.Cells[1].Value.ToString() ))
               {
                    MessageBox.Show("We  delete This[" + dataGridView1.CurrentRow.Cells[0].Value + "]"+ " By Seccefully"  );
               }
               else
                    MessageBox.Show("We Can NOT delete This[" + dataGridView1.CurrentRow.Cells[0].Value + "]" + " This LProceess Is Faled");

                Form2_Load(sender, e);


            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
         void textFInd_TextChanged(object sender, EventArgs e)
         {
           
            
         }
        private void button3_Click(object sender, EventArgs e)
        {
           
            ViewFound_Form3 frm = new ViewFound_Form3();
            
            if (comboBox1.SelectedIndex == 0)
            {
                if (frm.Search_Items(textBox1.Text))
                {
                    frm.ShowDialog();
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                int X = int.Parse(textBox1.Text);

                if (frm.Search_Items("", X))
                {
                    frm.ShowDialog();
                }
            }
        }
        private void button3_KeyDown(object sender, KeyEventArgs e)
        {
            //ViewFound_Form3 frm = new ViewFound_Form3();
            //if (comboBox1.SelectedIndex == 0)
            //{
            //    if (frm.Search_Items(textBox1.Text))
            //    {
            //        frm.ShowDialog();
            //    }
            //}
            //else if (comboBox1.SelectedIndex == 1)
            //{
            //    int X = int.Parse(textBox1.Text);

            //    if (frm.Search_Items("", X))
            //    {
            //        frm.ShowDialog();
            //    }
            //}
        }
        private void textBox1_Enter(object sender, EventArgs e)
        {

        }
        private void textBox1_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (comboBox1.SelectedIndex == 1)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
