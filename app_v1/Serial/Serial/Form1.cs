using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Serial
{
    public partial class Form1 : Form
    {
        byte[] frm_head = { 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff,0xFF, 0xf0 };
        
        public Form1()
        {
            InitializeComponent();
        }
      
        private void Form1_Load(object sender, EventArgs e)
        {
           
            string[] portslist = System.IO.Ports.SerialPort.GetPortNames(); 
            for (int i = 0; i < portslist.Length; i++)
            {
                comboBox1.Items.Add(portslist[i]);                          
             }
            comboBox2.Items.Add(" ");
            comboBox2.Items.Add("115200");
            comboBox2.Items.Add("1000000");
            //comboBox2.Items.Add("2000000");
           
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str_serial_name = (string)comboBox1.SelectedItem;

            try
            {
                serialPort1.PortName = str_serial_name;
                serialPort1.Open();
                groupBox1.Enabled = true;
                //comboBox2.Enabled = true;
            }
            catch
            {
                MessageBox.Show("串口打开错误！");
                serialPort1.Close();
              

            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            serialPort1.Close();
        }

        private void serial_port_close_Click(object sender, EventArgs e)
        {
            serialPort1.Close();
        }
        
        private void send_n_20_Click(object sender, EventArgs e)
        {
            send_voltage(-20);          
        }

        private void send_voltage(float f)
        {

            byte[] data = new byte[40];                                
            for (int i = 0; i < 16; i++)
            {
                data[i] = frm_head[i];
            }
            UInt16 da = Convert.ToUInt16((f+ 120) / 240.0 * 65535);
            for (int i = 16; i <40; i = i + 2)
            {
                data[i + 1] = (byte)da;
                data[i ] = (byte)(da >> 8);
            }
            serialPort1.Write(data,0,40);
        }

        private void different_Click(object sender, EventArgs e)
        {
            byte[] data = new byte[40];                                 
            int k = 1;
            for (int i = 0; i < 16; i++)
            {
                data[i] = frm_head[i];
            }

          
            for (int i = 16; i < 40; i = i + 2)
            {
                UInt16 da = Convert.ToUInt16((k+120) / 240.0 * 65535);
                data[i + 1] = (byte)da;
                data[i] = (byte)(da >> 8);
                k++;
            }
            serialPort1.Write(data, 0, 40);
        }

        private void send_120_Click(object sender, EventArgs e)
        {
            send_voltage(120);
        }

        private void send_0_Click(object sender, EventArgs e)
        {
            send_voltage(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float bias = float.Parse(textBox1.Text);
            send_voltage(bias);
        }

        private void send_hex_Click(object sender, EventArgs e)
        {
            float hex = float.Parse(textBox2.Text) / 32768 * 10 - 10;
            send_voltage(hex);

        }

       
    }
}
