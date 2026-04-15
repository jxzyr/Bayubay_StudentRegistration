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
    public partial class StudentList : Form
    {
        private HomePage homePage;

        public StudentList(HomePage home)
        {
            InitializeComponent();
            homePage = home;
            this.Load += StudentList_Load;
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                User selectedStudent = (User)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                StudentInformation info = new StudentInformation(selectedStudent, e.RowIndex);
                info.ShowDialog();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = DataHelper.LoadStudents();
            }
        }

        private void StudentList_Load(object? sender, EventArgs e)
        {
            List<User> students = DataHelper.LoadStudents();
            dataGridView1.DataSource = students;

            if (dataGridView1.Columns.Contains("MiddleInitial"))
                dataGridView1.Columns["MiddleInitial"].Visible = false;

            if (dataGridView1.Columns.Contains("Address"))
                dataGridView1.Columns["Address"].Visible = false;

            if (dataGridView1.Columns.Contains("Image"))
                dataGridView1.Columns["Image"].Visible = false;

            if (dataGridView1.Columns.Contains("Birthdate"))
                dataGridView1.Columns["Birthdate"].Visible = false;

            if (dataGridView1.Columns.Contains("Gender"))
                dataGridView1.Columns["Gender"].Visible = false;
        }


        private void backbutton_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void StudentList_Load_1(object sender, EventArgs e)
        {

        }
    }
}
