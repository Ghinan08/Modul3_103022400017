namespace Modul3_103022400017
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
            cbSatuanAkhir = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            tbNilaiAwal = new TextBox();
            label3 = new Label();
            label4 = new Label();
            tbNilaiAkhir = new TextBox();
            btnConvert = new Button();
            cbSatuanAwal = new ComboBox();
            SuspendLayout();
            // 
            // cbSatuanAkhir
            // 
            cbSatuanAkhir.FormattingEnabled = true;
            cbSatuanAkhir.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbSatuanAkhir.Location = new Point(54, 163);
            cbSatuanAkhir.Name = "cbSatuanAkhir";
            cbSatuanAkhir.Size = new Size(121, 23);
            cbSatuanAkhir.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 53);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 2;
            label1.Text = "Satuan Awal";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 136);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 3;
            label2.Text = "Satuan Akhir";
            // 
            // tbNilaiAwal
            // 
            tbNilaiAwal.Location = new Point(218, 81);
            tbNilaiAwal.Name = "tbNilaiAwal";
            tbNilaiAwal.Size = new Size(232, 23);
            tbNilaiAwal.TabIndex = 4;
            tbNilaiAwal.TextChanged += textBox1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(218, 53);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 5;
            label3.Text = "Nilai Awal";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(218, 136);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 6;
            label4.Text = "Nilai Akhir";
            // 
            // tbNilaiAkhir
            // 
            tbNilaiAkhir.Location = new Point(218, 163);
            tbNilaiAkhir.Name = "tbNilaiAkhir";
            tbNilaiAkhir.ReadOnly = true;
            tbNilaiAkhir.Size = new Size(232, 23);
            tbNilaiAkhir.TabIndex = 7;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(487, 81);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(75, 23);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // cbSatuanAwal
            // 
            cbSatuanAwal.FormattingEnabled = true;
            cbSatuanAwal.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            cbSatuanAwal.Location = new Point(54, 81);
            cbSatuanAwal.Name = "cbSatuanAwal";
            cbSatuanAwal.Size = new Size(121, 23);
            cbSatuanAwal.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbSatuanAwal);
            Controls.Add(btnConvert);
            Controls.Add(tbNilaiAkhir);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(tbNilaiAwal);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbSatuanAkhir);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cbSatuanAkhir;
        private Label label1;
        private Label label2;
        private TextBox tbNilaiAwal;
        private Label label3;
        private Label label4;
        private TextBox tbNilaiAkhir;
        private Button btnConvert;
        private ComboBox cbSatuanAwal;
    }
}
