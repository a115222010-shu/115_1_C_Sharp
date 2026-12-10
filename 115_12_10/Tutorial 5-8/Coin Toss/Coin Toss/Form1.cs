using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int sideUp = 0;
            int side_1 = 0;

            Random rand = new Random();

            sideUp = rand.Next(2);
            side_1 = rand.Next(2);

            if (sideUp == 0)
            {
                headsPictureBox.Visible = false;
                tailsPictureBox.Visible = true;
            }
            else
            {
                tailsPictureBox.Visible=false;
                headsPictureBox.Visible=true;
            }

            if (side_1 == 0)
            {
                pictureBox1.Visible = true; 
                pictureBox2.Visible = false;
            }
            else
            {
                pictureBox2.Visible=true;
                pictureBox1.Visible=false;
            }
         }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void headsPictureBox_Click(object sender, EventArgs e)
        {

        }
    }
}
