using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaseStudyA
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = "Host=localhost; port=5432; Username=postgres; password=postgres; Database=responsi";
        public Form1()
        {
            InitializeComponent();
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void  GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        public void Devname (string devname)
        { 
            InitializeComponent ();
        }

        private void InputDevName_TextChanged(object sender, EventArgs e)
        {
            Devname devname = new Devname();
            MessageBox.Show("Developer Name: " + devname.GetDevName());
        }

        private void DrpdwnProject_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Button4_Click(object sender, EventArgs e)
        {

        }

        private void DpdContractStatus_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void InputDeveloperName_TextChanged(object sender, EventArgs e)
        {

        }

        private void DgvTeamList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }
    }
}
