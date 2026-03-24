namespace Buổi_1_Bảo
{
    partial class txtHoGiaBao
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
            this.components = new System.ComponentModel.Container();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblistHoGiaBao = new System.Windows.Forms.ListBox();
            this.btntdd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(12, 27);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(306, 20);
            this.txtHoTen.TabIndex = 2;
            this.txtHoTen.TextChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lblistHoGiaBao
            // 
            this.lblistHoGiaBao.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblistHoGiaBao.ForeColor = System.Drawing.Color.Green;
            this.lblistHoGiaBao.FormattingEnabled = true;
            this.lblistHoGiaBao.ItemHeight = 16;
            this.lblistHoGiaBao.Location = new System.Drawing.Point(12, 82);
            this.lblistHoGiaBao.Name = "lblistHoGiaBao";
            this.lblistHoGiaBao.Size = new System.Drawing.Size(340, 212);
            this.lblistHoGiaBao.TabIndex = 3;
            this.lblistHoGiaBao.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // btntdd
            // 
            this.btntdd.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btntdd.Location = new System.Drawing.Point(324, 27);
            this.btntdd.Name = "btntdd";
            this.btntdd.Size = new System.Drawing.Size(70, 24);
            this.btntdd.TabIndex = 4;
            this.btntdd.Text = "Nhấn";
            this.btntdd.UseVisualStyleBackColor = false;
            this.btntdd.Click += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            this.btntdd.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btntdd_MouseClick);
            // 
            // txtHoGiaBao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 337);
            this.Controls.Add(this.btntdd);
            this.Controls.Add(this.lblistHoGiaBao);
            this.Controls.Add(this.txtHoTen);
            this.Name = "txtHoGiaBao";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.txtHoGiaBao_FormClosing_1);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ListBox lblistHoGiaBao;
        private System.Windows.Forms.Button btntdd;
    }
}

