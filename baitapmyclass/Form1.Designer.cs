namespace baitapmyclass
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TXTHOTEN = new System.Windows.Forms.TextBox();
            this.checkBoxNAM = new System.Windows.Forms.CheckBox();
            this.checkBoxNU = new System.Windows.Forms.CheckBox();
            this.checkBoxPA = new System.Windows.Forms.CheckBox();
            this.checkBoxTT = new System.Windows.Forms.CheckBox();
            this.checkBoxDL = new System.Windows.Forms.CheckBox();
            this.BTNXUATTT = new System.Windows.Forms.Button();
            this.DATE = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "THONG TIN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "HO TEN";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "GIOI TINH";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(425, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "NGAY SINH";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(425, 140);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "SO THICH";
            // 
            // TXTHOTEN
            // 
            this.TXTHOTEN.Location = new System.Drawing.Point(131, 78);
            this.TXTHOTEN.Name = "TXTHOTEN";
            this.TXTHOTEN.Size = new System.Drawing.Size(252, 22);
            this.TXTHOTEN.TabIndex = 5;
            this.TXTHOTEN.TextChanged += new System.EventHandler(this.TXTHOTEN_TextChanged);
            // 
            // checkBoxNAM
            // 
            this.checkBoxNAM.AutoSize = true;
            this.checkBoxNAM.Location = new System.Drawing.Point(131, 140);
            this.checkBoxNAM.Name = "checkBoxNAM";
            this.checkBoxNAM.Size = new System.Drawing.Size(59, 20);
            this.checkBoxNAM.TabIndex = 7;
            this.checkBoxNAM.Text = "NAM";
            this.checkBoxNAM.UseVisualStyleBackColor = true;
            this.checkBoxNAM.CheckedChanged += new System.EventHandler(this.checkBoxNAM_CheckedChanged);
            // 
            // checkBoxNU
            // 
            this.checkBoxNU.AutoSize = true;
            this.checkBoxNU.Location = new System.Drawing.Point(231, 140);
            this.checkBoxNU.Name = "checkBoxNU";
            this.checkBoxNU.Size = new System.Drawing.Size(49, 20);
            this.checkBoxNU.TabIndex = 8;
            this.checkBoxNU.Text = "NU";
            this.checkBoxNU.UseVisualStyleBackColor = true;
            this.checkBoxNU.CheckedChanged += new System.EventHandler(this.checkBoxNU_CheckedChanged);
            // 
            // checkBoxPA
            // 
            this.checkBoxPA.AutoSize = true;
            this.checkBoxPA.Location = new System.Drawing.Point(638, 136);
            this.checkBoxPA.Name = "checkBoxPA";
            this.checkBoxPA.Size = new System.Drawing.Size(94, 20);
            this.checkBoxPA.TabIndex = 10;
            this.checkBoxPA.Text = "PHIM ANH";
            this.checkBoxPA.UseVisualStyleBackColor = true;
            this.checkBoxPA.CheckedChanged += new System.EventHandler(this.checkBoxPA_CheckedChanged);
            // 
            // checkBoxTT
            // 
            this.checkBoxTT.AutoSize = true;
            this.checkBoxTT.Location = new System.Drawing.Point(502, 136);
            this.checkBoxTT.Name = "checkBoxTT";
            this.checkBoxTT.Size = new System.Drawing.Size(98, 20);
            this.checkBoxTT.TabIndex = 9;
            this.checkBoxTT.Text = "THE THAO";
            this.checkBoxTT.UseVisualStyleBackColor = true;
            this.checkBoxTT.CheckedChanged += new System.EventHandler(this.checkBoxTT_CheckedChanged);
            // 
            // checkBoxDL
            // 
            this.checkBoxDL.AutoSize = true;
            this.checkBoxDL.Location = new System.Drawing.Point(763, 136);
            this.checkBoxDL.Name = "checkBoxDL";
            this.checkBoxDL.Size = new System.Drawing.Size(81, 20);
            this.checkBoxDL.TabIndex = 11;
            this.checkBoxDL.Text = "DU LICH";
            this.checkBoxDL.UseVisualStyleBackColor = true;
            this.checkBoxDL.CheckedChanged += new System.EventHandler(this.checkBoxDL_CheckedChanged);
            // 
            // BTNXUATTT
            // 
            this.BTNXUATTT.Location = new System.Drawing.Point(658, 240);
            this.BTNXUATTT.Name = "BTNXUATTT";
            this.BTNXUATTT.Size = new System.Drawing.Size(164, 23);
            this.BTNXUATTT.TabIndex = 12;
            this.BTNXUATTT.Text = "XUAT THONG TIN";
            this.BTNXUATTT.UseVisualStyleBackColor = true;
            this.BTNXUATTT.Click += new System.EventHandler(this.BTNXUATTT_Click);
            // 
            // DATE
            // 
            this.DATE.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DATE.Location = new System.Drawing.Point(538, 75);
            this.DATE.Name = "DATE";
            this.DATE.Size = new System.Drawing.Size(275, 22);
            this.DATE.TabIndex = 13;
            this.DATE.ValueChanged += new System.EventHandler(this.DATE_ValueChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 289);
            this.Controls.Add(this.DATE);
            this.Controls.Add(this.BTNXUATTT);
            this.Controls.Add(this.checkBoxDL);
            this.Controls.Add(this.checkBoxPA);
            this.Controls.Add(this.checkBoxTT);
            this.Controls.Add(this.checkBoxNU);
            this.Controls.Add(this.checkBoxNAM);
            this.Controls.Add(this.TXTHOTEN);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TXTHOTEN;
        private System.Windows.Forms.CheckBox checkBoxNAM;
        private System.Windows.Forms.CheckBox checkBoxNU;
        private System.Windows.Forms.CheckBox checkBoxPA;
        private System.Windows.Forms.CheckBox checkBoxTT;
        private System.Windows.Forms.CheckBox checkBoxDL;
        private System.Windows.Forms.Button BTNXUATTT;
        private System.Windows.Forms.DateTimePicker DATE;
    }
}

