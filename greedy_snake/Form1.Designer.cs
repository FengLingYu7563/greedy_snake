namespace greedy_snake
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            btn_start = new Button();
            timer_gametime = new System.Windows.Forms.Timer(components);
            comboBox_diff = new ComboBox();
            lbl_time = new Label();
            lbl_point = new Label();
            lbl_diffSelection = new Label();
            lbl_timeSelection = new Label();
            lbl_speedSelection = new Label();
            comboBox_time = new ComboBox();
            comboBox_speed = new ComboBox();
            timer_creatwall = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 150;
            timer1.Tick += timer1_Tick;
            // 
            // btn_start
            // 
            btn_start.Location = new Point(229, 373);
            btn_start.Name = "btn_start";
            btn_start.Size = new Size(75, 23);
            btn_start.TabIndex = 0;
            btn_start.Text = "Start";
            btn_start.UseVisualStyleBackColor = true;
            btn_start.Click += btn_start_Click;
            // 
            // timer_gametime
            // 
            timer_gametime.Interval = 1000;
            timer_gametime.Tick += timer_gametime_Tick;
            // 
            // comboBox_diff
            // 
            comboBox_diff.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_diff.FormattingEnabled = true;
            comboBox_diff.Items.AddRange(new object[] { "簡單", "普通", "困難" });
            comboBox_diff.Location = new Point(279, 165);
            comboBox_diff.Name = "comboBox_diff";
            comboBox_diff.Size = new Size(121, 23);
            comboBox_diff.TabIndex = 1;
            comboBox_diff.SelectedIndexChanged += comboBox_diff_SelectedIndexChanged;
            // 
            // lbl_time
            // 
            lbl_time.AutoSize = true;
            lbl_time.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            lbl_time.Location = new Point(18, 16);
            lbl_time.Name = "lbl_time";
            lbl_time.Size = new Size(94, 24);
            lbl_time.TabIndex = 2;
            lbl_time.Text = "時間:60秒";
            // 
            // lbl_point
            // 
            lbl_point.AutoSize = true;
            lbl_point.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            lbl_point.Location = new Point(448, 16);
            lbl_point.Name = "lbl_point";
            lbl_point.Size = new Size(64, 24);
            lbl_point.TabIndex = 3;
            lbl_point.Text = "得分:0";
            // 
            // lbl_diffSelection
            // 
            lbl_diffSelection.AutoSize = true;
            lbl_diffSelection.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_diffSelection.Location = new Point(188, 168);
            lbl_diffSelection.Name = "lbl_diffSelection";
            lbl_diffSelection.Size = new Size(48, 24);
            lbl_diffSelection.TabIndex = 4;
            lbl_diffSelection.Text = "難度";
            // 
            // lbl_timeSelection
            // 
            lbl_timeSelection.AutoSize = true;
            lbl_timeSelection.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            lbl_timeSelection.Location = new Point(188, 210);
            lbl_timeSelection.Name = "lbl_timeSelection";
            lbl_timeSelection.Size = new Size(48, 24);
            lbl_timeSelection.TabIndex = 5;
            lbl_timeSelection.Text = "時間";
            // 
            // lbl_speedSelection
            // 
            lbl_speedSelection.AutoSize = true;
            lbl_speedSelection.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            lbl_speedSelection.Location = new Point(188, 253);
            lbl_speedSelection.Name = "lbl_speedSelection";
            lbl_speedSelection.Size = new Size(48, 24);
            lbl_speedSelection.TabIndex = 6;
            lbl_speedSelection.Text = "速度";
            // 
            // comboBox_time
            // 
            comboBox_time.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_time.FormattingEnabled = true;
            comboBox_time.Items.AddRange(new object[] { "30秒", "60秒", "90秒", "無限" });
            comboBox_time.Location = new Point(279, 207);
            comboBox_time.Name = "comboBox_time";
            comboBox_time.Size = new Size(121, 23);
            comboBox_time.TabIndex = 7;
            comboBox_time.SelectedIndexChanged += comboBox_time_SelectedIndexChanged;
            // 
            // comboBox_speed
            // 
            comboBox_speed.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_speed.FormattingEnabled = true;
            comboBox_speed.Items.AddRange(new object[] { "慢", "正常", "微快", "快", "那是非常快" });
            comboBox_speed.Location = new Point(279, 253);
            comboBox_speed.Name = "comboBox_speed";
            comboBox_speed.Size = new Size(121, 23);
            comboBox_speed.TabIndex = 8;
            comboBox_speed.SelectedIndexChanged += comboBox_speed_SelectedIndexChanged;
            // 
            // timer_creatwall
            // 
            timer_creatwall.Interval = 1000;
            timer_creatwall.Tick += timer_creatwall_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 606);
            Controls.Add(comboBox_speed);
            Controls.Add(comboBox_time);
            Controls.Add(lbl_speedSelection);
            Controls.Add(lbl_timeSelection);
            Controls.Add(lbl_diffSelection);
            Controls.Add(lbl_point);
            Controls.Add(lbl_time);
            Controls.Add(comboBox_diff);
            Controls.Add(btn_start);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Button btn_start;
        private System.Windows.Forms.Timer timer_gametime;
        private ComboBox comboBox_diff;
        private Label lbl_time;
        private Label lbl_point;
        private Label lbl_diffSelection;
        private Label lbl_timeSelection;
        private Label lbl_speedSelection;
        private ComboBox comboBox_time;
        private ComboBox comboBox_speed;
        private System.Windows.Forms.Timer timer_creatwall;
    }
}
