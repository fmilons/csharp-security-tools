using System;
using System.Collections.Generic;
using System.Text;

using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Threading;


namespace Port_scan
{
    class MyReceive
    {

        RichTextBox display;

        int ID;
        int port;
        string message = "";

        Socket newsock;

    

        public MyReceive(int ID1, RichTextBox r1,
            int port1, string message1)
        {
            ID = ID1;
            display = r1;

            port = port1;
            message = message1;

           
        }

     
        void UDP1()
        {
            try
            {

                IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, port);
                newsock = new Socket(AddressFamily.InterNetwork,
                                   SocketType.Stream, ProtocolType.Tcp);
                newsock.Bind(localEndPoint);
                newsock.Listen  (10);
               
            }
            catch (Exception ex)
            {
                AppendText ( ex.ToString()  );
            }
        }


        public void start(object o)
        {
            Random r = new Random();
            for (int i = 0; i < 1; i++)
            {
                AppendText("Iteration " + i + "\n");
                UDP1();

                Thread.Sleep(r.Next(0, 100));
            }
        }

        //Delegate ---- carry a function
        //Delegate calss --- define the type of functions
        //delegate object --- carry a function

        delegate void AppendTextCallback(string text);

        void AppendText(string text)
        {
            if (display.InvokeRequired) //different thread as display
            {
                AppendTextCallback d = new AppendTextCallback(AppendText);
                display.Invoke(d, new object[] { text });
            }
            else //same thread as display
            {
                display.AppendText(text);
                display.Refresh();
            }
        }

    }
}
