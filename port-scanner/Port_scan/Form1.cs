using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


using System.Net .Sockets ;
using System.Net;
using System.Threading;

namespace Port_scan
{
    public partial class Form1 : Form
    {

        private static string IP = "";

    

    void PortScan()
    {
       
        TcpClient Scan = new TcpClient();
        foreach(int s in Ports)
        {
            try
            {
                Scan.Connect(IP, s);
                richTextBox1 .AppendText ( s + " open \n") ;
            }
            catch 
            {
                richTextBox1.AppendText(s + " closed \n");
            }
        }//foreach
    }

     int[] Ports = new int[]
    {
        8080,
        51372,
        31146,
        4145
    };
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IP = textBox1.Text;
            richTextBox1.AppendText  ("IP Address:" + IP + "\n");
            PortScan();
        }



      
        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int port = int.Parse(textBox2.Text);
            MyReceive p2 = new MyReceive(2, richTextBox1, port, "");
            ThreadPool.QueueUserWorkItem(new WaitCallback(p2.start));
        }
    }
}
