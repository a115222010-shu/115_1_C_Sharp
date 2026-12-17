using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The GetFileName method gets a filename from the
        // user and assigns it to the variable passed as
        // an argument.

        // The GetCountries method accpets a filename as an
        // argument. It opens the specified file and displays
        // its contents in the countriesListBox control.
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename; // To hold the filename

            GetFileName(out filename);
            GetCountries(filename);
        }


        private void GetFileName(out string filename)
        {
            if(openFile.ShowDialog() == DialogResult.OK)
            {
                filename = openFile.FileName;
            }
            else
            {
                filename = string.Empty;
            }
        }

        private void GetCountries(string filename)
        {

            try
            {
                string country; // To hold a country name
                StreamReader inputFile = File.OpenText(filename);
                
                countriesListBox.Items.Clear(); 

                while (!inputFile.EndOfStream)
                {
                    country = inputFile.ReadLine();
                    countriesListBox.Items.Add(country);
                }
                inputFile.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

    }
}
