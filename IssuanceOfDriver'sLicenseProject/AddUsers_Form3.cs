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
    public partial class AddUsers_Form3 : Form
    {
        public static string retunPassword = "0000";
        public  enum ENtype { Local=1,defult=2 };
        public ENtype T =ENtype.defult;
        ContictWithLayerUSERS User = new ContictWithLayerUSERS();

        Busi_Login_User L_D_App = new Busi_Login_User();
        /*================================================================================================*/
        public bool Search_Items(String KeyWorld, int KeKeyWorl = -1)
        {
            bool It_Found = false;
            //if(Person>0)

            ContictWithLayerPerson Objec = new ContictWithLayerPerson();
            if (KeyWorld != "")
            {
                Objec = ContictWithLayerPerson.FindItemWithReturn(KeyWorld);
            }
            else if (KeKeyWorl != -1)
            {
                Objec = ContictWithLayerPerson.FindItemWithReturn(KeKeyWorl);
            }
            if (Objec != null)
            {
                AddPerson_Form3 fr = new AddPerson_Form3();
                It_Found = true;
                LabFullName.Text = Objec.FirstName + " " + Objec.LastName + " " + Objec.SecondName + " " + Objec.ThirdName;
                labAddress.Text = Objec.Address;
                labPerson.Text = Objec.PersonID.ToString();
                dateTimePicker1.Value = Objec.DateOfBirth;
                labEmail.Text = Objec.Email;
                comboBox1.SelectedIndex = Objec.NationalityCountryID;
                labelPhone.Text = Objec.Phone;
                labNational.Text = Objec.NationalNo;

                if (Objec.Gendor == 0)
                {
                    groBGendor.Enabled = RadButMale.Focus();
                    if (Objec.ImagePath == "" || Objec.ImagePath == null)
                    {
                        Objec.ImagePath = @"C:\Users\User\Downloads\person_woman.png";
                    }
                }
                else
                {
                    groBGendor.Enabled = RbutFemal.Focus();
                    if (Objec.ImagePath == "" || Objec.ImagePath == null)
                    {
                        Objec.ImagePath = @"C:\Users\User\Downloads\person_man.png";
                    }
                }

                pictureBox1.ImageLocation = Objec.ImagePath;
            }

            return It_Found;
        }
        public AddUsers_Form3()
        {
            InitializeComponent();
        }
        public bool SaveUser()
        {
            User= new ContictWithLayerUSERS();
            if (User != null)
            {
                User.UserName = textBox1.Text.ToString();
                User.Password = retunPassword;
                User.FullName = LabFullName.Text;
                User.PersonID = int.Parse(labPerson.Text);
                if (checkBox1.Checked)
                {
                    User.IsActive = 1;
                }
                else
                {
                    User.IsActive = 0;
                }
                //User._mode = _Mode.UpDatePerson;
                return (User.SaveUsers());
            }
            else return false;
        }
      
        public bool SaveD_LApp()
        {
            L_D_App.LastStatusDate = DateTime.Now;
            L_D_App.ApplicationDate = DateTime.Now ;
            L_D_App.ApplicantPersonID = int.Parse(labPerson.Text);
            L_D_App.ApplicationTypeID = 1;
            L_D_App.ApplicationStatus = 1;
            L_D_App.CreatedByUserID = 1;
            L_D_App.LicenseClasee = comboBox2.SelectedIndex+1;
            L_D_App.PaidFees = 15;
            L_D_App.NationalNO= labNational.Text;
           if( L_D_App.isExist())
                return false;   
           else 
            return (L_D_App.SaveItems() );
          
        }

        private void AddUsers_Form3_Load(object sender, EventArgs e)
        {
            
        }
        public void ShowUserinfo(int Person)
        {
            User = ContictWithLayerUSERS.IsFoundUsers(Person);
            if (User != null)
            {
                textBox1.Text = User.UserName;
                retunPassword = User.Password;
                LabFullName.Text = User.FullName;
                labPerson.Text = User.PersonID.ToString();

                if (User.IsActive == 1)
                {
                    checkBox1.Checked = true;
                }
                else
                {
                    checkBox1.Checked = true;
                }

                ContictWithLayerPerson Objec = new ContictWithLayerPerson();

                Objec = FindItemWithReturn(Person);

                if (Objec != null)
                {

                    Objec._mode = _Mode.UpDatePerson;

                    LabFullName.Text = Objec.FirstName + Objec.LastName + Objec.SecondName + Objec.ThirdName;
                    labAdderss.Text = Objec.Address;
                    labPerson.Text = Objec.PersonID.ToString();
                    dateTimePicker1.Value = Objec.DateOfBirth;
                    labEmail.Text = Objec.Email;
                    //texBNationalCountry.Text = Objec.NationalityCountryID.ToString();
                    comboBox1.SelectedIndex = Objec.NationalityCountryID;
                    labPhone.Text = Objec.Phone.ToString();
                    labNational.Text = Objec.NationalNo;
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
        private void texBserch_TextChanged(object sender, EventArgs e)
        {


        }
    
        private void texBserch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comBoserch.SelectedIndex == 1)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
     
        private void butSave_Click(object sender, EventArgs e)
        {
            bool bSave = false;
            switch(T)
            {
                    case ENtype.defult:
                    {
                       if(SaveUser())
                            bSave = true;
                       
                    }
                    break;
                    case ENtype.Local:
                    {
                       
                        if(SaveD_LApp())
                            bSave = true;
                        
                      

                    }
                    break;
            }
           
            if(bSave)
            {
                MessageBox.Show("It Is Ok+");

            }
            else
            {
                MessageBox.Show("It Is Not Ok -");
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            if (comBoserch.SelectedIndex == 1)
            {
                if (!Search_Items("", int.Parse(texBserch.Text)))
                {
                    MessageBox.Show("this  Nubmer Perosn Not here !!! ");
                }
            }
            else if (comBoserch.SelectedIndex == 0)
            {
                if (!Search_Items(texBserch.Text, 0))
                {
                    MessageBox.Show("this  National Numbers Not here !!! ");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);
           

            switch (T)
            {
                case ENtype.defult:
                    {
                        ShowUserinfo(int.Parse(labPerson.Text)); 
                    }
                    break;
                case ENtype.Local:
                    {
                        labAPPDa.Text = DateTime.Now.ToString();
                        laAppFees.Text = "15";
                        labCreBy.Text = "user4";
                        groupBox2.Visible = true;
                   
                    }
                    break;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddPerson_Form3 frm = new AddPerson_Form3();
            frm.ShowDialog();
        }

        private void RbutFemal_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void RadButMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
        private void butBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
        private void textBox3_Validating(object sender, CancelEventArgs e)
        {
            if (textBox2.Text != textBox3.Text)
            {
                e.Cancel = true;
                textBox2.Focus();
                errorProvider1.SetError(textBox3, "\"Is Not Courecte!!\"");
                butSave.Visible = false;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBox3, null);
                retunPassword= textBox3.Text.ToString();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            View_Users_Form3 frm = new View_Users_Form3();
            frm.ShowDialog();
            frm.View_Users_Form3_Load(sender, e);
            this.Close();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Close();
            View_Users_Form3 form3 = new View_Users_Form3();
             form3.load();

        }

        private void buBack_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void labPerson_Click(object sender, EventArgs e)
        {

        }

        private void texBserch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void texBserch_Validating(object sender, CancelEventArgs e)
        {

        }

      

        private void texBserch_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (comBoserch.SelectedIndex == 1)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    label3.Visible = true;
                    label3.Text = "Only Numbers!!!";
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

    }
}

