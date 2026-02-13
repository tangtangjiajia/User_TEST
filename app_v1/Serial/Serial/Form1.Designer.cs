namespace Serial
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
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.serial_port_close = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.send_n_20 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.different = new System.Windows.Forms.Button();
            this.send_120 = new System.Windows.Forms.Button();
            this.send_0 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.send_hex = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(137, 99);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 26);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // serialPort1
            // 
            this.serialPort1.BaudRate = 115200;
            // 
            // serial_port_close
            // 
            this.serial_port_close.Location = new System.Drawing.Point(285, 94);
            this.serial_port_close.Name = "serial_port_close";
            this.serial_port_close.Size = new System.Drawing.Size(112, 36);
            this.serial_port_close.TabIndex = 1;
            this.serial_port_close.Text = "关闭串口";
            this.serial_port_close.UseVisualStyleBackColor = true;
            this.serial_port_close.Click += new System.EventHandler(this.serial_port_close_Click);
            // 
            // comboBox2
            // 
            this.comboBox2.Enabled = false;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(566, 100);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 26);
            this.comboBox2.TabIndex = 2;
            this.comboBox2.Text = "115200";
            this.comboBox2.Visible = false;
            // 
            // send_n_20
            // 
            this.send_n_20.Location = new System.Drawing.Point(23, 119);
            this.send_n_20.Name = "send_n_20";
            this.send_n_20.Size = new System.Drawing.Size(132, 50);
            this.send_n_20.TabIndex = 3;
            this.send_n_20.Text = "-20V";
            this.send_n_20.UseVisualStyleBackColor = true;
            this.send_n_20.Click += new System.EventHandler(this.send_n_20_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "串口选择：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(498, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "波特率：";
            this.label2.Visible = false;
            // 
            // different
            // 
            this.different.Location = new System.Drawing.Point(524, 119);
            this.different.Name = "different";
            this.different.Size = new System.Drawing.Size(132, 50);
            this.different.TabIndex = 6;
            this.different.Text = "通道电压标识";
            this.different.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.different.UseVisualStyleBackColor = true;
            this.different.Click += new System.EventHandler(this.different_Click);
            // 
            // send_120
            // 
            this.send_120.Location = new System.Drawing.Point(190, 119);
            this.send_120.Name = "send_120";
            this.send_120.Size = new System.Drawing.Size(132, 50);
            this.send_120.TabIndex = 7;
            this.send_120.Text = "120V";
            this.send_120.UseVisualStyleBackColor = true;
            this.send_120.Click += new System.EventHandler(this.send_120_Click);
            // 
            // send_0
            // 
            this.send_0.Location = new System.Drawing.Point(357, 119);
            this.send_0.Name = "send_0";
            this.send_0.Size = new System.Drawing.Size(132, 50);
            this.send_0.TabIndex = 8;
            this.send_0.Text = "0V";
            this.send_0.UseVisualStyleBackColor = true;
            this.send_0.Click += new System.EventHandler(this.send_0_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(107, 56);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(76, 28);
            this.textBox1.TabIndex = 9;
            this.textBox1.Text = "10";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 18);
            this.label3.TabIndex = 10;
            this.label3.Text = "电压设置：";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(210, 52);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 36);
            this.button1.TabIndex = 11;
            this.button1.Text = "偏置输出";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.send_hex);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.send_0);
            this.groupBox1.Controls.Add(this.send_120);
            this.groupBox1.Controls.Add(this.different);
            this.groupBox1.Controls.Add(this.send_n_20);
            this.groupBox1.Enabled = false;
            this.groupBox1.Location = new System.Drawing.Point(35, 153);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(692, 207);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "输出电压：";
            // 
            // send_hex
            // 
            this.send_hex.Location = new System.Drawing.Point(544, 53);
            this.send_hex.Name = "send_hex";
            this.send_hex.Size = new System.Drawing.Size(112, 36);
            this.send_hex.TabIndex = 14;
            this.send_hex.Text = "输出";
            this.send_hex.UseVisualStyleBackColor = true;
            this.send_hex.Visible = false;
            this.send_hex.Click += new System.EventHandler(this.send_hex_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(447, 56);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(76, 28);
            this.textBox2.TabIndex = 12;
            this.textBox2.Text = "10";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox2.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(360, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 18);
            this.label4.TabIndex = 13;
            this.label4.Text = "十六进制：";
            this.label4.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("隶书", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label5.Location = new System.Drawing.Point(100, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(554, 52);
            this.label5.TabIndex = 13;
            this.label5.Text = "24通道驱动器调试专用";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(602, 377);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 18);
            this.label6.TabIndex = 14;
            this.label6.Text = "by zzq 2022-04";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(757, 409);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.serial_port_close);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "24通道驱动器调试";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Button serial_port_close;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button send_n_20;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button different;
        private System.Windows.Forms.Button send_120;
        private System.Windows.Forms.Button send_0;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button send_hex;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}

