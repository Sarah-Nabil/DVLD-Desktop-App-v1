using DVLD_Business;
using DVLD_Project_V1.Global_Classes;
using DVLD_Project_V1.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project_V1.People
{
    public partial class frmAddUpdatePerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);
        public event DataBackEventHandler DataBack;
        public enum enMode { Add=0,Update=1 };
        public enum enGender { Male=0,Female=1};

        private enMode _Mode;
        private int _PersonID;
        private clsPerson _Person;
      

        public frmAddUpdatePerson()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }


        public frmAddUpdatePerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            _Mode = enMode.Update;
        }
        private void _FillCountriesInCombobox()
        {
            DataTable dt=clsCountry.GetAllCountries();
            foreach(DataRow row in dt.Rows)
            {
                cbCountry.Items.Add(row["CountryName"]);
            }

        }
        private void _ResetDefaultValues()
        {
            _FillCountriesInCombobox();
            cbCountry.SelectedIndex = cbCountry.FindString("Egypt");
            if(_Mode == enMode.Add)
            {
                lblTitle.Text = "Add New Person";
                
                _Person=new clsPerson();
            }
            else
            {
                lblTitle.Text = "Update Person";
           
            }

            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }


            llRemoveImage.Visible=(pbPersonImage.ImageLocation!=null);

            //معناه: أقصى تاريخ ميلاد مسموح = مواليد 2007 (عمر 18 سنة النهاردة)
            //لان بعد كدا هيكون عندك اقل من 18 سنة يعني مثلا لو مواليد 2008 مش مسموح لان هيبقي عندك 17 سنة 
            //
            //كدا ف ال datetimepaker   يعني انا من النهاردة منقصة 18 سنة 
            dtpDateOfBirth.MaxDate=DateTime.Now.AddYears(-18);
            // أقل تاريخ ميلاد مسموح = مواليد 1925 (عمر 100 سنة كحد أقصى)
            //اقل تاريخ ميلاد هو دا لان لو مثلا مواليد 1924 مثلا هيبقي عندك 101 سنة ودا مرفوض 
            dtpDateOfBirth.MinDate  =DateTime.Now.AddYears(-100);

            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;


            //كدا ف ال datetimepaker ..مكتوب اقصي تاريخ اتولدت فيه بيحيث تكون على الاقل 18 سنة النهاردة  واقل تاريخ بحيث تكون علي الاكثر متعديش 100 سنة

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";





        }

        private void _LoadData()
        {

            _Person = clsPerson.Find(_PersonID);
            if(_Person==null)
            {
                MessageBox.Show("There Is No Person With ID = "+_PersonID,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);   
                return;
            }


            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
           if(_Person.Gendor==0)
            {
                rbMale.Checked=true;
            }
            else
            {
                rbFemale.Checked=true;   
            }
                txtPhone.Text = _Person.Phone;
            txtEmail.Text =_Person.Email;
            txtAddress.Text =_Person.Address;
            dtpDateOfBirth.Value = _Person.DateOfBirth; 
            if(_Person.ImagePath!="")
            {
                pbPersonImage.ImageLocation=_Person.ImagePath;
            }



            llRemoveImage.Visible = (_Person.ImagePath != "");




        }
        private void frmAddUpdatePerson_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if(_Mode==enMode.Update)
            {
                _LoadData();    
            }
        }
      

        private bool _HandlePersonImage()
        {

            //this procedure will handle the person image,
            //it will take care of deleting the old image from the folder
            //in case the image changed. and it will rename the new image with guid and 
            // place it in the images folder.


            //_Person.ImagePath contains the old Image, we check if it changed then we copy the new image
            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {
                    //first we delete the old image from the folder in case there is any.

                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {
                        // We could not delete the file.
                        //log it later   
                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    //then we copy the new image to the image folder after we rename it
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToPrjectImagesFolder (ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }




        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if(!_HandlePersonImage())
            {
                return;
            }

            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;

            if(rbMale.Checked)
            {
                _Person.Gendor=(short) enGender.Male;
            }
            else
            {
                _Person.Gendor=(short)enGender.Female;
            }
            int NationalityCountryID=clsCountry.Find(cbCountry.Text).ID;
            _Person.NationalityCountryID = NationalityCountryID;    

            if(pbPersonImage.ImageLocation!=null)
            {
                _Person.ImagePath = pbPersonImage.ImageLocation.ToString();
            }
            else
            {
                _Person.ImagePath="";
            }


            if(_Person.Save())
            {
               _PersonID=_Person.PersonID;
                _Mode = enMode.Update;
                lblTitle.Text = "Update Person";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter= "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex=1;
            openFileDialog1.RestoreDirectory=true;  
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string Sourcename = openFileDialog1.FileName;   
                pbPersonImage.Load(Sourcename);
                llRemoveImage.Visible=true;
            }


        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            pbPersonImage.Image = null;
            pbPersonImage.ImageLocation = null;

            //// ده المهم جدًا
            //_Person.ImagePath = "";


            if (rbMale.Checked)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
            else
            {
                pbPersonImage.Image = Resources.Female_512;
            }

            llRemoveImage.Visible = false;

        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
            {
                pbPersonImage.Image = Resources.Male_512;
            }
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
          if(  pbPersonImage.ImageLocation== null)
            {
                pbPersonImage.Image = Resources.Female_512;
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if(txtEmail.Text=="")
            {
                return;
            }

            if(!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, " Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail,null);
            }


        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This Feild Is Required!");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

            if(txtNationalNo.Text!=_Person.NationalNo&&clsPerson.isPersonExist(txtNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This National Number Is used By Another Person !");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = ((TextBox)sender);
            if(string.IsNullOrEmpty(Temp.Text) )
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This Feild Is Required!");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }


        }










    }
}
