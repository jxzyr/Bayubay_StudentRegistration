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
    public partial class StudentInformation : Form
    {
        private User student;
        private int studentIndex;

        public StudentInformation(User selectedStudent, int index)
        {
            InitializeComponent();
            student = selectedStudent;
            studentIndex = index;
            this.Load += StudentInformation_Load;
        }

        private void StudentInformation_Load(object? sender, EventArgs e)
        {
            lblFullName.Text = $"{student.FirstName} {student.MiddleInitial}. {student.LastName}";
            lblGender.Text = student.Gender;
            lblCourse.Text = student.Course;
            lblBirthdate.Text = student.Birthdate.ToShortDateString();
            lblAddress.Text = student.Address;
            lblYear.Text = student.Year.ToString();

            lblAge.Text = CalculateAge(student.Birthdate).ToString();

            if (!string.IsNullOrEmpty(student.Image))
            {
                pictureBox1.ImageLocation = student.Image;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private int CalculateAge(DateTime birthdate)
        {
            int age = DateTime.Now.Year - birthdate.Year;

            if (DateTime.Now < birthdate.AddYears(age))
                age--;

            return age;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void labelagevalue_Click(object sender, EventArgs e)
        {

        }

        private void lblGender_Click(object sender, EventArgs e)
        {

        }

        private void lblCourse_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void addresstext_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentRegistration editForm = new StudentRegistration(null!, student, studentIndex);
            editForm.ShowDialog();

            StudentInformation_Load(sender, e);



        }

        private void backbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void yeartext_Click(object sender, EventArgs e)
        {

        }

        private void lblYear_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click_1(object sender, EventArgs e)
        {

        }
    }
}
