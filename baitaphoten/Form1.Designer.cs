namespace baitaphoten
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
            this.btnho = new System.Windows.Forms.Button();
            this.btnten = new System.Windows.Forms.Button();
            this.btnhoten = new System.Windows.Forms.Button();
            this.btnketthuc = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txthoten = new System.Windows.Forms.TextBox();
            this.txtten = new System.Windows.Forms.TextBox();
            this.GHITEN = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnho
            // 
            this.btnho.Location = new System.Drawing.Point(101, 254);
            this.btnho.Name = "btnho";
            this.btnho.Size = new System.Drawing.Size(75, 23);
            this.btnho.TabIndex = 0;
            this.btnho.Text = "HO LOT";
            this.btnho.UseVisualStyleBackColor = true;
            this.btnho.Click += new System.EventHandler(this.btnho_Click);
            // 
            // btnten
            // 
            this.btnten.Location = new System.Drawing.Point(313, 254);
            this.btnten.Name = "btnten";
            this.btnten.Size = new System.Drawing.Size(75, 23);
            this.btnten.TabIndex = 1;
            this.btnten.Text = "TEN";
            this.btnten.UseVisualStyleBackColor = true;
            this.btnten.Click += new System.EventHandler(this.btnten_Click);
            // 
            // btnhoten
            // 
            this.btnhoten.Location = new System.Drawing.Point(511, 254);
            this.btnhoten.Name = "btnhoten";
            this.btnhoten.Size = new System.Drawing.Size(103, 23);
            this.btnhoten.TabIndex = 2;
            this.btnhoten.Text = "HO VA TEN";
            this.btnhoten.UseVisualStyleBackColor = true;
            this.btnhoten.Click += new System.EventHandler(this.btnhoten_Click);
            // 
            // btnketthuc
            // 
            this.btnketthuc.Location = new System.Drawing.Point(264, 314);
            this.btnketthuc.Name = "btnketthuc";
            this.btnketthuc.Size = new System.Drawing.Size(184, 23);
            this.btnketthuc.TabIndex = 3;
            this.btnketthuc.Text = "THOAT CHUONG TRINH";
            this.btnketthuc.UseVisualStyleBackColor = true;
            this.btnketthuc.Click += new System.EventHandler(this.btnketthuc_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(71, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "HO LOT";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(74, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "TEN";
            // 
            // txthoten
            // 
            this.txthoten.Location = new System.Drawing.Point(172, 99);
            this.txthoten.Name = "txthoten";
            this.txthoten.Size = new System.Drawing.Size(442, 22);
            this.txthoten.TabIndex = 6;
            this.txthoten.TextChanged += new System.EventHandler(this.txthoten_TextChanged);
            // 
            // txtten
            // 
            this.txtten.Location = new System.Drawing.Point(172, 151);
            this.txtten.Name = "txtten";
            this.txtten.Size = new System.Drawing.Size(442, 22);
            this.txtten.TabIndex = 7;
            this.txtten.TextChanged += new System.EventHandler(this.txtten_TextChanged);
            // 
            // GHITEN
            // 
            this.GHITEN.Location = new System.Drawing.Point(12, 9);
            this.GHITEN.Name = "GHITEN";
            this.GHITEN.Size = new System.Drawing.Size(776, 71);
            this.GHITEN.TabIndex = 8;
            this.GHITEN.Click += new System.EventHandler(this.label3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GHITEN);
            this.Controls.Add(this.txtten);
            this.Controls.Add(this.txthoten);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnketthuc);
            this.Controls.Add(this.btnhoten);
            this.Controls.Add(this.btnten);
            this.Controls.Add(this.btnho);
            this.Name = "Form1";
            this.Text = "BAI TAP HO TEN";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnho;
        private System.Windows.Forms.Button btnten;
        private System.Windows.Forms.Button btnhoten;
        private System.Windows.Forms.Button btnketthuc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txthoten;
        private System.Windows.Forms.TextBox txtten;
        private System.Windows.Forms.Label GHITEN;
    }
}

