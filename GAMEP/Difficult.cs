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
    public partial class Difficult : Form
    {
        public Difficult()
        {
            InitializeComponent();
        }
        private void EasyDiff_Click(object sender, EventArgs e)
        {
            GameEasy gameEasy = new GameEasy();
            gameEasy.Show();
            this.Close();
        }
        private void HardDiff_Click(object sender, EventArgs e)
        {
            GameHard gameHard = new GameHard();
            gameHard.Show();
            this.Close();
        }
    }
}
