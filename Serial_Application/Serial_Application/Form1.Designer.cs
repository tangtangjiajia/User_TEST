namespace Serial_Application
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.serial_comboBox_coms_stop_bit = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.serial_comboBox_coms_parity = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.serial_comboBox_data_bit = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.serial_comboBox_baud = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.serial_comboBox_coms = new System.Windows.Forms.ComboBox();
            this.button_open_com = new System.Windows.Forms.Button();
            this.richTextBox_send = new System.Windows.Forms.RichTextBox();
            this.richTextBox_receive = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.serial_comboBox_coms_stop_bit);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.serial_comboBox_coms_parity);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.serial_comboBox_data_bit);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.serial_comboBox_baud);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.serial_comboBox_coms);
            this.groupBox1.Controls.Add(this.button_open_com);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(338, 379);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口信息配置";
            // 
            // serial_comboBox_coms_stop_bit
            // 
            this.serial_comboBox_coms_stop_bit.FormattingEnabled = true;
            this.serial_comboBox_coms_stop_bit.Location = new System.Drawing.Point(107, 227);
            this.serial_comboBox_coms_stop_bit.Name = "serial_comboBox_coms_stop_bit";
            this.serial_comboBox_coms_stop_bit.Size = new System.Drawing.Size(121, 23);
            this.serial_comboBox_coms_stop_bit.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(39, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "停止位";
            // 
            // serial_comboBox_coms_parity
            // 
            this.serial_comboBox_coms_parity.FormattingEnabled = true;
            this.serial_comboBox_coms_parity.Location = new System.Drawing.Point(107, 172);
            this.serial_comboBox_coms_parity.Name = "serial_comboBox_coms_parity";
            this.serial_comboBox_coms_parity.Size = new System.Drawing.Size(121, 23);
            this.serial_comboBox_coms_parity.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 175);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "校验位";
            // 
            // serial_comboBox_data_bit
            // 
            this.serial_comboBox_data_bit.FormattingEnabled = true;
            this.serial_comboBox_data_bit.Location = new System.Drawing.Point(107, 131);
            this.serial_comboBox_data_bit.Name = "serial_comboBox_data_bit";
            this.serial_comboBox_data_bit.Size = new System.Drawing.Size(121, 23);
            this.serial_comboBox_data_bit.TabIndex = 6;
            this.serial_comboBox_data_bit.Text = "8";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "数据位";
            // 
            // serial_comboBox_baud
            // 
            this.serial_comboBox_baud.FormattingEnabled = true;
            this.serial_comboBox_baud.Location = new System.Drawing.Point(107, 90);
            this.serial_comboBox_baud.Name = "serial_comboBox_baud";
            this.serial_comboBox_baud.Size = new System.Drawing.Size(121, 23);
            this.serial_comboBox_baud.TabIndex = 4;
            this.serial_comboBox_baud.Text = "115200";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "波特率";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "串口号";
            // 
            // serial_comboBox_coms
            // 
            this.serial_comboBox_coms.FormattingEnabled = true;
            this.serial_comboBox_coms.Location = new System.Drawing.Point(107, 50);
            this.serial_comboBox_coms.Name = "serial_comboBox_coms";
            this.serial_comboBox_coms.Size = new System.Drawing.Size(121, 23);
            this.serial_comboBox_coms.TabIndex = 1;
            // 
            // button_open_com
            // 
            this.button_open_com.Location = new System.Drawing.Point(107, 277);
            this.button_open_com.Name = "button_open_com";
            this.button_open_com.Size = new System.Drawing.Size(121, 23);
            this.button_open_com.TabIndex = 0;
            this.button_open_com.Text = "打开串口";
            this.button_open_com.UseVisualStyleBackColor = true;
            this.button_open_com.Click += new System.EventHandler(this.button_open_com_Click);
            // 
            // richTextBox_send
            // 
            this.richTextBox_send.Location = new System.Drawing.Point(442, 12);
            this.richTextBox_send.Name = "richTextBox_send";
            this.richTextBox_send.Size = new System.Drawing.Size(314, 212);
            this.richTextBox_send.TabIndex = 1;
            this.richTextBox_send.Text = "";
            // 
            // richTextBox_receive
            // 
            this.richTextBox_receive.Location = new System.Drawing.Point(442, 269);
            this.richTextBox_receive.Name = "richTextBox_receive";
            this.richTextBox_receive.Size = new System.Drawing.Size(314, 212);
            this.richTextBox_receive.TabIndex = 2;
            this.richTextBox_receive.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(119, 439);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1185, 655);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextBox_receive);
            this.Controls.Add(this.richTextBox_send);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "串口控制软件创世版本";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox serial_comboBox_coms;
        private System.Windows.Forms.Button button_open_com;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox serial_comboBox_data_bit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox serial_comboBox_baud;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox serial_comboBox_coms_stop_bit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox serial_comboBox_coms_parity;
        private System.Windows.Forms.RichTextBox richTextBox_send;
        private System.Windows.Forms.RichTextBox richTextBox_receive;
        private System.Windows.Forms.Button button1;
    }
}

