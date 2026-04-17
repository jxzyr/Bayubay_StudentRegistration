using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bayubay
{
    public partial class StudentRegistration : Form
    {
        string imagePath = "";

        private HomePage homePage;

        private User? editStudent = null;
        private int editIndex = -1;

        public StudentRegistration(HomePage home, User? student = null, int index = -1)
        {
            InitializeComponent();


            homePage = home;
            editStudent = student;
            editIndex = index;

            this.Load += StudentRegistration_Load;
        }
        private void StudentRegistration_Load(object? sender, EventArgs e)
        {
            genderbox.Items.Clear();
            genderbox.Items.Add("");
            genderbox.Items.Add("Male (M)");
            genderbox.Items.Add("Female (F)");

            coursebox.Items.Clear();
            coursebox.Items.Add("");
            coursebox.Items.Add("Bachelor of Science in Information Technology (BSIT)");
            coursebox.Items.Add("Bachelor of Science in Mechanical Engineering (BSME)");
            coursebox.Items.Add("Bachelor of Technical-Vocational Teacher Education (BTVTEd)");

            if (editStudent != null)
            {
                firstnamebox.Text = editStudent.FirstName;
                lastnamebox.Text = editStudent.LastName;
                middleinitialbox.Text = editStudent.MiddleInitial;
                birthdatepickerbox.Value = editStudent.Birthdate;
                genderbox.Text = editStudent.Gender;
                addressbox.Text = editStudent.Address;
                coursebox.Text = editStudent.Course;
                yearbox.Text = editStudent.Year.ToString();

                imagePath = editStudent.Image;
                pictureBox1.ImageLocation = imagePath;
            }
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select an image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                    pictureBox1.ImageLocation = openFileDialog.FileName;
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }



        private void backbutton_Click(object sender, EventArgs e)
        {
            if (homePage != null)
                homePage.Show();

            this.Close();
        }

        private string ProperCase(string text)
        {
            if (text == "")
                return "";

            string[] words = text.ToLower().Split(' ');
            string result = "";

            foreach (string word in words)
            {
                if (word != "")
                {
                    string firstLetter = word.Substring(0, 1).ToUpper();
                    string rest = word.Substring(1);

                    result += firstLetter + rest + " ";
                }
            }

            return result.Trim();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                User student = new User()
                {
                    FirstName = ProperCase(firstnamebox.Text),
                    LastName = ProperCase(lastnamebox.Text),
                    MiddleInitial = ProperCase(middleinitialbox.Text),
                    Birthdate = birthdatepickerbox.Value,
                    Gender = genderbox.Text,
                    Address = ProperCase(addressbox.Text),
                    Course = coursebox.Text,
                    Year = int.Parse(yearbox.Text),
                    Image = imagePath
                };

                if (editStudent != null)
                {
                    DataHelper.UpdateStudent(student, editIndex);
                    MessageBox.Show("Student updated!");
                }
                else
                {
                    DataHelper.SaveStudent(student);
                    MessageBox.Show("Student saved successfully!");
                    this.Close();
                }
            }
            catch
            {
                MessageBox.Show("Please fill all information needed.");
            }
        }

        private string NormalCase(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            text = text.Trim().ToLower();
            return char.ToUpper(text[0]) + text.Substring(1);
        }



        private void firstnamebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void lastnamebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void middleinitialbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void StudentRegistration_Load_1(object sender, EventArgs e)
        {

        }
    }
}
