using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Businesslayers;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Drawing.Imaging;
using static Businesslayers.ContictWithLayerPerson;
using System.Security.Cryptography;
 

namespace OrgenalProject
{
    public partial class AddPerson_Form3 : Form
    {
        private ContictWithLayerPerson Objec = new ContictWithLayerPerson();
        public AddPerson_Form3()
        {

            InitializeComponent();
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);

        }

        public string NationalNO = "";
        public int PersonID = 0;
        public string ImagePath = "";
       
        public void ViewItems()
        {
            ContictWithLayerPerson Objec = new ContictWithLayerPerson();

            if (NationalNO != null || NationalNO != "")
            {
                Objec = FindItemWithReturn(NationalNO);
                if (Objec == null)
                {
                    Objec._mode = _Mode.UpDatePerson;
                    texBName.Text = Objec.FirstName;
                    texBLastName.Text = Objec.LastName;
                    texBTeerdName.Text = Objec.ThirdName;
                    texBSecoundNmae.Text = Objec.SecondName;
                    texBAddress.Text = Objec.Address;
                    texBPersonID.Text = Objec.PersonID.ToString();
                    dateTimePicker1.Value = Objec.DateOfBirth;
                    texBEmail.Text = Objec.Email;
                    //texBNationalCountry.Text = Objec.NationalityCountryID.ToString();
                    comboBox1.SelectedIndex = Objec.NationalityCountryID;
                    texBPhone.Text = Objec.Phone.ToString();
                    texBNationalNO.Text = Objec.NationalNo;
                    if (Objec.Gendor == 0)
                    {
                        RadButMale.Checked = true;
                    }
                    else
                    {
                        RbutFemal.Checked = true;
                    }

                    if (Objec.ImagePath != null || Objec.ImagePath != "")
                    {
                        pictureBox1.ImageLocation = Objec.ImagePath;
                    }
                    else
                    {
                        pictureBox1.ImageLocation = (@"C:\Users\User\Downloads\ares.png");
                    }
                }
            }



        }
        public ContictWithLayerPerson LoadDate()
        {
            AddPerson_Form3 frm= new AddPerson_Form3();
            try
            {
                Objec .FirstName = texBName.Text;
                Objec .LastName = texBLastName.Text;
                Objec .ThirdName = texBTeerdName.Text;
                Objec .SecondName = texBSecoundNmae.Text;
                Objec .Address = texBAddress.Text;
                Objec .PersonID = int.Parse(texBPersonID.Text);
                Objec .DateOfBirth = dateTimePicker1.Value;
                Objec .Email = texBEmail.Text;
                Objec.ImagePath = ImagePath;
                Objec .NationalNo = texBNationalNO.Text;
                Objec .NationalityCountryID = comboBox1.SelectedIndex;
                Objec .Phone = labPhone.Text;

                if (groBGendor.Enabled == RadButMale.Checked)
                {
                    Objec.Gendor = 0;
                }
                else
                {
                    Objec.Gendor = 1;
                }
 
               return Objec ;
            }
            catch (Exception EX)
            {
                Console.WriteLine("\a");
                MessageBox.Show(" ERROR : " + EX.Message);
            }         
            return null;
        }
        private static void _Refrish(object sender, EventArgs e)
        {
            Form2 REfrch = new Form2();
            REfrch.Form2_Load( sender, e);
            //OrgenalProject.Form2dataGridView1.DataSource = Businesslayers.ContictWithLayerPerson.PeopleList();
        }
        private void AddPerson_Form3_Load(object sender, EventArgs e)
        {

       
        }
        private void labNationalCountry_Click(object sender, EventArgs e)
        {

        }
        private void RbutFemal_CheckedChanged(object sender, EventArgs e)
        {
            if(pictureBox1.Image != System.Drawing.Image.FromFile(@"C:\Users\User\Downloads\profile (3).png") ||  pictureBox1.Image==null )
            {        
                if (RbutFemal.Checked)
                {
                    pictureBox1.Image = System.Drawing.Image.FromFile(@"C:\Users\User\Downloads\person_man.png");               
                }
                else
                {
                    pictureBox1.Image = System.Drawing.Image.FromFile(@"C:\Users\User\Downloads\profile.png");                 
                }
            }         
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

           
        }
        private void RadButMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pictureBox1.Image != System.Drawing.Image.FromFile(@"C:\Users\User\Downloads\profile (3).png") || pictureBox1.Image == null)
            {
               
                if (RadButMale.Checked)
                {
                    pictureBox1.Image = System.Drawing.Image.FromFile(@"C:\Users\User\Downloads\person_woman.png");
                }
            }
           
        }
        private void ButSave_Click(object sender, EventArgs e)
        {
           
                Form2 frm = new Form2();
          
            if (LoadDate().SavePerson())
            {
                frm.Form2_Load(sender, e);
                MessageBox.Show(" The Person Is Saved :) ");
                frm.Show();
            }
            else
            {
                MessageBox.Show(" the Person IS Not save :( ");
            }

               Close();
        }
        private void texBNationalNO_TextChanged(object sender, EventArgs e)
        {
          
        }
        private void texBNationalNO_TextAlignChanged(object sender, EventArgs e)
        {
            //if (ContictWithLayerPerson.Is_Exit())
            //{
            //  
            //    texBNationalNO.BackColor= Color.Red;
            //}
          
        }
        private void groBGendor_Enter(object sender, EventArgs e)
        {
          
        }
        private void texBNationalNO_Validating(object sender, CancelEventArgs e)
        {
            if (ContictWithLayerPerson.Is_Exit(texBNationalNO.Text))
            {
                e.Cancel = true;
                texBNationalNO.Focus();
                errorProvider1.SetError(texBNationalNO,"is oredy Found");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(texBNationalNO, null);
            }
        }

        private void LabFirstName_Click(object sender, EventArgs e)
        {

        }

        private void texBEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBPersonID_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBNationalCountry_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBSecoundNmae_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBTeerdName_TextChanged(object sender, EventArgs e)
        {

        }

        private void texBName_TextChanged(object sender, EventArgs e)
        {

        }

        private void labDateOFBirth_Click(object sender, EventArgs e)
        {

        }

        private void labImagePath_Click(object sender, EventArgs e)
        {

        }

        private void labPersonid_Click(object sender, EventArgs e)
        {

        }

        private void labNationalNO_Click(object sender, EventArgs e)
        {

        }

        private void labSecoundName_Click(object sender, EventArgs e)
        {

        }

        private void labPhone_Click(object sender, EventArgs e)
        {

        }

        private void labEmail_Click(object sender, EventArgs e)
        {

        }

        private void labAdderss_Click(object sender, EventArgs e)
        {

        }

        private void labtheerdName_Click(object sender, EventArgs e)
        {

        }

        private void labLastName_Click(object sender, EventArgs e)
        {

        }

        private void labName_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {    
          string ImgPath = "";
            try
            {
                OpenFileDialog OFD = new OpenFileDialog();
                DialogResult result = OFD.ShowDialog();
                OFD.Filter = "Chose image (*.jpg;*.Png;*.gif)|*.jpg;*.Png;*.gif";
                if (result == DialogResult.OK)
                {
                    ImgPath = OFD.FileName;
                    pictureBox1.Image = System.Drawing.Image.FromFile(OFD.FileName);
                }
                FileInfo info = new FileInfo(ImgPath);
                ImagePath = Path.GetFullPath(ImgPath);
            }
            catch (Exception)
            {
                 ImgPath = "";
            }
          
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }
        public void CombINdex(int c)
        {
            comboBox1.SelectedIndex = c;
        }

        public void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }
    }
}
