using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports; //添加串口类
using System.Windows.Forms; 
/*
添加串口类，封装串口的打开、关闭、发送和接收功能，并通过事件机制将接收到的数据传递给调用者。

*/

namespace Serial_Application.hard_Serial
{
    /// <summary>
    /// 串口通信类，用于管理串口的打开、关闭、数据发送和接收
    /// </summary>
    class serial_port  
    {
        // 串口对象
        public SerialPort mySerialPort = new SerialPort();

        
        // 串口配置属性
        public string mySerialPort_name { set; get; }    // 串口号
        public string mySerialPort_baud { set; get; }    // 波特率
        public string mySerialPort_data_bit { set; get; } // 数据位
        public string mySerialPort_parity { set; get; }  // 校验位
        public string mySerialPort_stop_bit { set; get; } // 停止位

    public delegate void Serial_ReceiveEventHandler(byte[] msg, int len);      //创建委托
    public event Serial_ReceiveEventHandler Serial_ReceiveEvent;           //创建事件
        //public void serial_port( UInt16 sts)
        //{
        //    this.mySerialPort = new SerialPort();
        //    this.mySerialPort_name = "Com" ;// System.IO.Ports.SerialPort.GetPortNames();
        //    this.mySerialPort_baud = "115200";
        //    this.mySerialPort_data_bit = "115200";
        //    this.mySerialPort_parity = "115200";
        //    this.mySerialPort_stop_bit = "115200";
        //}
        public void serial_port_init(string port_name, string port_baud, string port_data_bit,
                                            string port_parity,
                                            string port_stop_bit
            )
        {



            this.mySerialPort_name = port_name;// System.IO.Ports.SerialPort.GetPortNames();
            this.mySerialPort_baud = port_baud;
            this.mySerialPort_data_bit = port_data_bit;
            this.mySerialPort_parity = port_parity;
            this.mySerialPort_stop_bit = port_stop_bit;
        }
            ////    // 获取可用串口
            ////cmbPortName.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());
            ////// 设置常用波特率
            ////cmbBaudRate.Items.AddRange(new object[] { 9600, 115200, 57600, 38400 });
            ////mySerialPort_baud=
            // 1. 首先进行参数校验，防止空值或无效值
    //if (string.IsNullOrEmpty(port_name)) throw new ArgumentException("串口号不能为空");
    
    //// 2. 配置端口名称（字符串直接赋值，这是正确的）
    //this.mySerialPort.PortName = port_name;

    //// 3. 波特率需要转换为int类型
    //if (int.TryParse(port_baud, out int baudRate))
    //{
    //    this.mySerialPort.BaudRate = baudRate;
    //}
    //else
    //{
    //    throw new ArgumentException($"无效的波特率: {port_baud}");
    //}

    //// 4. 数据位需要转换为int类型
    //if (int.TryParse(port_data_bit, out int dataBits) && dataBits >= 5 && dataBits <= 8)
    //{
    //    this.mySerialPort.DataBits = dataBits;
    //}
    //else
    //{
    //    throw new ArgumentException($"无效的数据位: {port_data_bit}");
    //}

    //// 5. 校验位是枚举类型，需要转换
    //try
    //{
    //    this.mySerialPort.Parity = (Parity)Enum.Parse(typeof(Parity), port_parity);
    //}
    //catch
    //{
    //    throw new ArgumentException($"无效的校验位: {port_parity}");
    //}

    //// 6. 停止位也是枚举，但需要特殊处理（数值1对应StopBits.One）
    //try
    //{
    //    // 将字符串转换为float来判断
    //    float stopBitValue = float.Parse(port_stop_bit);
    //    this.mySerialPort.StopBits = stopBitValue switch
    //    {
    //        1 => StopBits.One,
    //        1.5f => StopBits.OnePointFive,
    //        2 => StopBits.Two,
    //        _ => StopBits.None
    //    };
    //}
    //catch
    //{
    //    throw new ArgumentException($"无效的停止位: {port_stop_bit}");
    //}

    //// 7. 【重要】设置超时时间，避免程序卡死
    //this.mySerialPort.ReadTimeout = 1000;
    //this.mySerialPort.WriteTimeout = 1000;
    
    //// 8. 订阅数据接收事件
    //this.mySerialPort.DataReceived += SerialPort_DataReceived;


    //    }
        /// <summary>
        /// 打开串口并配置串口参数
        /// </summary>
        /// <returns>返回布尔值，表示串口是否成功打开</returns>
        public bool Open_SerialPort()
        {
            try
            {
                // 设置串口名称
                mySerialPort.PortName = this.mySerialPort_name;
                mySerialPort.BaudRate = Convert.ToInt32(this.mySerialPort_baud);//(int) (this.mySerialPort_baud); 
                mySerialPort.DataBits =  Convert.ToInt32(this.mySerialPort_data_bit);// ;(int)Enum.Parse(typeof(int), this.mySerialPort_data_bit); // 例如：8
                mySerialPort.Parity = (Parity)Enum.Parse(typeof(Parity), this.mySerialPort_parity); // 例如：None
                mySerialPort.StopBits = (StopBits)Enum.Parse(typeof(StopBits), this.mySerialPort_stop_bit); // 例如：One
                mySerialPort.Handshake = Handshake.None; // 通常设置为无[1](@ref)

                // 设置超时和时间间隔属性很重要，可以避免程序无响应[2](@ref)
                mySerialPort.ReadTimeout = 500;
                mySerialPort.WriteTimeout = 500;

                // 订阅数据接收事件
                mySerialPort.DataReceived += new SerialDataReceivedEventHandler(SerialPort_DataReceived);

                mySerialPort.Open();
                // 更新界面状态，例如按钮变为“关闭串口”
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("串口打开失败: " + ex.Message);
                return false;
            }

        }

        public void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
        SerialPort sp = (SerialPort)sender;
    
            try
            {
                // 方式1：读取所有现有数据（字符串）
               // string receivedString = sp.ReadExisting();    
                // 方式2：按字节读取
                int bytesToRead = sp.BytesToRead;
                byte[] buffer = new byte[bytesToRead];
                sp.Read(buffer, 0, bytesToRead);
              
                string receivedString = Encoding.ASCII.GetString(buffer); // 按需选择编码
                if (this.Serial_ReceiveEvent != null)
                {
                    this.Serial_ReceiveEvent(buffer,bytesToRead);
                }
          

            }
                catch (Exception ex)
                {
                    // 处理读取异常
                    //this.Invoke(new Action(() => MessageBox.Show("接收数据错误: " + ex.Message)));
                }


}
        public bool close_SerialPort()
        {
            if (!mySerialPort.IsOpen)
            {
                Open_SerialPort();
                return false;
            }
            else
            {
                mySerialPort.Close();
                return true;
                // 更新界面状态
            }


        }
        public void serial_send_data(byte[] msg)
        {
            if (mySerialPort.IsOpen)
            {
                try
                {
                    // 发送文本框中的字符串
                    mySerialPort.Write(msg,0,msg.Length);
                    // 或者发送字节数组
                    // byte[] data = { 0x41, 0x42, 0x43 }; // ABC
                    // mySerialPort.Write(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("发送失败: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("请先打开串口！");
            }
        
        }



    }
}
