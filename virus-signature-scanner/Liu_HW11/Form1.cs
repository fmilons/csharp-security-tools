using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Liu_HW11
{
    public partial class Form1 : Form
    {

        string [] files;  // --- FileStyleUriParser to be scanned
        string [] samples;  //   --- sample virus files
        string [] sampleSigntures;  // sample signatures

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = folderBrowserDialog1.SelectedPath;  //selected folder
            }
            else
                return;

            files = System.IO.Directory.GetFiles(folderBrowserDialog1.SelectedPath); //files in the folder

            richTextBox1.Clear();

            foreach ( string s in files )  // loop through files
            {
                richTextBox1.AppendText(s + "\n");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog2.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = folderBrowserDialog2.SelectedPath;  //selected folder
            }
            else
                return;

            samples = System.IO.Directory.GetFiles(folderBrowserDialog2.SelectedPath); //files in the folder
            sampleSigntures = new string[samples.Length];

            richTextBox1.Clear();

            int i = 0;
            foreach (string s in samples )  // loop through files
            {
                sampleSigntures[i] = System.IO.File.ReadAllText(s); // get into file, read signature

                richTextBox1.AppendText(s + "\n");
                richTextBox1.AppendText(sampleSigntures[i]  + "\n\n");

                i++;

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            foreach ( string s in files)  // scan files
            {
                richTextBox1.AppendText(s + "\n");

                string sFile = System.IO.File.ReadAllText(s); //read file


                foreach ( string signature in sampleSigntures )  //virus signature list
                {
                    if (sFile.Contains(signature))
                        richTextBox1.AppendText("Infected\n");
                }


            }//scan files
        }




    }//class
}//name
