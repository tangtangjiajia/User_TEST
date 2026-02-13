using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Serial_Application.hard_Serial;
using System.IO.Ports; //添加串口类
namespace Serial_Application
{
    //private TcpModel tcpModel { set; get; }
     
    /**
     * Form1类，继承自Form，是应用程序的主界面窗体
     * 包含串口通信相关的功能实现
     */
    public partial class Form1 : Form
    {
        // 串口对象，用于串口通信
        private serial_port user_serial_port { set; get; }
        // 连接状态标志，true表示已连接，false表示未连接
        private bool isconnected = false;
        /**
         * 构造函数，初始化窗体组件并获取串口信息
         */
        public Form1()
        {
            InitializeComponent();
            get_info_from_winform();
        }
        /**
         * 从Windows窗体获取串口信息并初始化相关控件
         * 包括获取可用串口列表、设置波特率选项等
         */
        private void get_info_from_winform(  )
        {       
            // 创建串口对象实例
            user_serial_port=new serial_port();
            // 获取系统中所有可用的串口名称
            string[] portslist = System.IO.Ports.SerialPort.GetPortNames();
            // 将可用串口添加到下拉列表中
            for (int i = 0; i < portslist.Length; i++)
            {
                this.serial_comboBox_coms.Items.Add(portslist[i]);
            }
            // 注册串口接收事件处理程序
            user_serial_port.Serial_ReceiveEvent += Serial_workReceiveEvent;
            // 设置默认波特率并添加可选波特率
            this.serial_comboBox_baud.Text = "115200";
            this.serial_comboBox_baud.Items.Add( "115200");
            this.serial_comboBox_baud.Items.Add("921600");
            this.serial_comboBox_baud.Items.Add("937500");
            this.serial_comboBox_baud.Items.Add("1000000");
            this.serial_comboBox_baud.Items.Add("5000000");

            // 设置默认奇偶校验位并添加可选校验位
            this.serial_comboBox_coms_parity.Text = "None";
            this.serial_comboBox_coms_parity.Items.Add( "None");
            this.serial_comboBox_coms_parity.Items.Add("Odd");
            this.serial_comboBox_coms_parity.Items.Add("Even");
            // 设置默认停止位并添加可选停止位
            this.serial_comboBox_coms_stop_bit.Text = "1";
            this.serial_comboBox_coms_stop_bit.Items.Add("1");
            this.serial_comboBox_coms_stop_bit.Items.Add("1.5");
            this.serial_comboBox_coms_stop_bit.Items.Add("2");

            // 设置默认数据位并添加可选数据位
            this.serial_comboBox_data_bit.Text = "8";
            this.serial_comboBox_data_bit.Items.Add("5");
            this.serial_comboBox_data_bit.Items.Add("6");
            this.serial_comboBox_data_bit.Items.Add("7");
            this.serial_comboBox_data_bit.Items.Add("8");

        }

        /**
         * 打开/关闭串口按钮的点击事件处理程序
         * 根据当前连接状态执行打开或关闭串口操作
         */
        private void button_open_com_Click(object sender, EventArgs e)
        {
            bool status = false;
            // 获取串口配置参数
            string str_serial_name = (string)serial_comboBox_coms.Text;
            string str_serial_baud = (string)serial_comboBox_baud.Text;
            string str_serial_data_bit = (string)serial_comboBox_data_bit.Text;
            string str_serial_parity = (string)serial_comboBox_coms_parity.Text;
            string str_serial_stop_bit = (string)serial_comboBox_coms_stop_bit.Text;
            if (user_serial_port != null)
            {
                user_serial_port.serial_port_init(str_serial_name,
                                                 str_serial_baud,
                                                 str_serial_data_bit,
                                                 str_serial_parity,
                                                str_serial_stop_bit
                    );
                if (isconnected == false)
                {
                    status=user_serial_port.Open_SerialPort();
                    if (status == true)
                    {
                        this.button_open_com.Text="关闭串口";
                        isconnected = true;
                    }
                }
                else
                {
                    status=user_serial_port.close_SerialPort();
                    if (status == true)
                    {
                        this.button_open_com.Text = "开启串口";
                        isconnected = false;
                    }
                    else
                    {
                        isconnected = true;
                    }
                }
             

            }  else{

                return;
                }

        }
        private void user_send_serial_SendByte(byte[] msg)
    {
        string hexString = BitConverter.ToString(msg).Replace("-", " ");    
            // 2. 显示发送时间
            string timeStamp = DateTime.Now.ToString("HH:mm:ss.fff");
            string add_string =timeStamp+"\r\n"+ hexString+"\r\n"  ;
            // 3. 在RichTextBox中显示
            // 方法A：直接显示
            Console.WriteLine("{0}TCP发送: {1}\r\n", timeStamp, hexString);
            this.richTextBox_send.AppendText(add_string);
            this.user_serial_port.serial_send_data(msg);

    
    }

        private void button1_Click(object sender, EventArgs e)
        {    
              // 建议直接依赖串口对象的开关状态，或在设置isconnected时确保其严格同步
            if (!this.user_serial_port.mySerialPort.IsOpen) // 假设你的串口对象名为serialPort
    {
        MessageBox.Show("串口没有打开！");
        return;
    }

    // 根据实际协议构造数据，示例仅为演示
    byte[] send_buf = new byte[13];
    // 示例：构造一个简单的数据帧 [头标识, 命令, 数据..., 校验和]
    send_buf[0] = 0xAA; // 帧头
    send_buf[1] = 0x01; // 命令字
    send_buf[2] = 0x01; // 命令字
    send_buf[3] = 0x01; // 命令字
    send_buf[4] = 0x01; // 命令字
            
    send_buf[5] = 0x01; // 命令字
    send_buf[6] = 0x01; // 命令字

    send_buf[7] = 0x01; // 命令字

    send_buf[8] = 0x01; // 命令字
    // ... 填充实际数据
    // send_buf[12] = CalculateChecksum(send_buf); // 计算校验和（示例）

    try
    {
        // 假设user_send_serial_SendByte内部调用了SerialPort.Write方法
        user_send_serial_SendByte(send_buf);
        // 可以在这里添加发送成功的日志记录[2](@ref)
    }
    catch (InvalidOperationException ex)
    {
        // 捕获串口未打开等操作异常
        MessageBox.Show("发送失败：串口可能已关闭。详情：{0}", ex.Message);
    }
    catch (System.IO.IOException ex)
    {
        // 捕获底层I/O异常，如设备断开连接
        MessageBox.Show("发送失败：与设备的连接可能已丢失。详情：{ex.Message}");
    }
    catch (Exception ex)
    {
        // 捕获其他未预期的异常
        MessageBox.Show("发送数据时发生未知错误：{ex.Message}");
    }
        }

        void Serial_workReceiveEvent(byte[] msg, int len)
        {
            //string hexString = BitConverter.ToString(msg).Replace("-", " ");    
            string timeStamp = DateTime.Now.ToString("HH:mm:ss.fff") + "\r\n";//时间信息

            this.richTextBox_receive.Invoke((MethodInvoker)delegate
            {
                string msgStr = timeStamp;
                for (int i = 0; i < len; i++)
                {
                    msgStr += string.Format("{0:X2} ", msg[i]);
                }
                richTextBox_receive.AppendText(msgStr + "\n");
                Console.WriteLine(" TCP接收: {0}\r\n", msgStr);
            });
        }
      

      

      
    }
}
