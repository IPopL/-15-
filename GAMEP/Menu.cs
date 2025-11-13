using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace GAMEP
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Playbtn_Click(object sender, EventArgs e)
        {
            Difficult difficult = new Difficult();
            difficult.Show();

        }
        
        private void Exitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Refbtn_Click(object sender, EventArgs e)
        {
           
             Ref refForm = new Ref();
            refForm.Show();
            
        }
    }
}
