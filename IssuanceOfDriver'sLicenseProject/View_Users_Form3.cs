using Businesslayers;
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
   
    public partial class View_Users_Form3 : Form
    {
        public View_Users_Form3()
        {
            InitializeComponent();
        }

        public void View_Users_Form3_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;

            load();


        }
        public void load()
        {
            dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.UsersList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.UsersList();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex== 1)
            {
                try
                {
                    dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(int.Parse(textBox1.Text), "", "", -1);
                }
                catch (Exception ex)
                {
                    dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, "", "", -1);
                }
            }
            else if(comboBox1.SelectedIndex== 2)
            {
                 dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, textBox1.Text, "", -1);
            }
            else if (comboBox1.SelectedIndex== 3)
            {
                dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, "", textBox1.Text, -1);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedIndex == 0)
            {
                View_Users_Form3_Load(sender, e);
            }
            else if (comboBox1.SelectedIndex == 4)
            { 
                comboBox2.Visible = true;
                 
            }

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, "", "", 5);
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, "", "", 1);
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                dataGridView1.DataSource = Businesslayers.ContictWithLayerUSERS.Fillter(0, "", "", 0);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddUsers_Form3 frm = new AddUsers_Form3();  
            frm.ShowDialog();

        }

        private void upDateToolStripMenuItem_Click(object sender, EventArgs e)
        {

           

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private  void upDateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Cells[1].Value != null)
            {
                AddUsers_Form3 frm = new AddUsers_Form3();
                frm.ShowUserinfo(int.Parse(dataGridView1.CurrentRow.Cells[1].Value.ToString()));
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("ERROE");
            }
        }

        private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string UserId = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            if (Businesslayers.ContictWithLayerUSERS.DeleteUsers(int.Parse(UserId)))
            {
                MessageBox.Show("It Is Ok");
            }
            else
                MessageBox.Show("It Is Not Ok");
        }
    }
}
