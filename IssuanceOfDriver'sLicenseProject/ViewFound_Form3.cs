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
using static Businesslayers.ContictWithLayerPerson;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OrgenalProject
{
    public partial class ViewFound_Form3 : Form
    {
        public ViewFound_Form3()
        {
            InitializeComponent();
        }
     

       // private
        public  bool Search_Items( String KeyWorld , int KeKeyWorl= -1 )
        {
            bool It_Found = false;

            ContictWithLayerPerson Objec= new ContictWithLayerPerson(); 
            if (KeyWorld != "")
            {
                 Objec = ContictWithLayerPerson.FindItemWithReturn(KeyWorld);
            }
            else if(KeKeyWorl != -1) 
            {
                 Objec = ContictWithLayerPerson.FindItemWithReturn(KeKeyWorl);
            }


            if (Objec != null)
            {
                AddPerson_Form3 fr = new AddPerson_Form3();
                It_Found = true;
                texBName.Text = Objec.FirstName;
                texBLastName.Text = Objec.LastName;
                texBTeerdName.Text = Objec.ThirdName;
                texBSecoundNmae.Text = Objec.SecondName;
                texBAddress.Text = Objec.Address;
                texBPersonID.Text = Objec.PersonID.ToString();
                dateTimePicker1.Value =  Objec.DateOfBirth;
                texBEmail.Text = Objec.Email;
                // fr.CombINdex(Objec.NationalityCountryID)  ;\
                comboBox1.SelectedIndex = Objec.NationalityCountryID;
                texBPhone.Text = Objec.Phone;
                texBNationalNO.Text = Objec.NationalNo;
                pictureBox1.ImageLocation= Objec.ImagePath;

                if (Objec.Gendor == 0)
                {
                   groBGendor.Enabled = RadButMale.Focus();
                }
                else
                {
                    groBGendor.Enabled = RbutFemal.Focus();
                }
            }

            return It_Found;
        }
        private void ButSave_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void texBName_TextChanged(object sender, EventArgs e)
        {

        }

        private void ViewFound_Form3_Load(object sender, EventArgs e)
        {
           
        }

        private void texBLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 form2 = new Form2();
            //form2.TsmUpDate_Click(sender, e);
            AddPerson_Form3 frm = new AddPerson_Form3();
            this.Hide();

            if (texBNationalNO != null)
            {
                frm.NationalNO = texBNationalNO.Text;
                frm.ViewItems();
                frm.ShowDialog();
            }
        }

        private void labNationalNO_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
            
        }
    }
}
