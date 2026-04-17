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
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void addbutton_Click(object sender, EventArgs e)
        {
            StudentRegistration studentregForm = new StudentRegistration(this);
            studentregForm.Show();
        }

        private void listbutton_Click(object sender, EventArgs e)
        {
            StudentList studentrlistData = new StudentList(this);
            studentrlistData.Show();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
