using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Serial_Application
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]  // 指示应用程序使用单线程单元模型 (STA) 运行，这对于 Windows 窗体应用程序是必需的
        static void Main()  // 程序的入口点方法，当应用程序启动时调用
        {
            Application.EnableVisualStyles();  // 启用应用程序的可视化样式，使控件具有操作系统原生外观
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
            // 如果串口对象存在
                // 初始化串口配置
