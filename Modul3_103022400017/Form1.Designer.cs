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
            comboBox2 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            tbNilaiAwal = new TextBox();
            label3 = new Label();
            label4 = new Label();
            tbNilaiAkhir = new TextBox();
            btnConvert = new Button();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            comboBox2.Location = new Point(54, 163);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 1;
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
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Celcius", "Fahrenheit", "Kelvin", "Reamur" });
            comboBox1.Location = new Point(54, 81);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox1);
            Controls.Add(btnConvert);
            Controls.Add(tbNilaiAkhir);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(tbNilaiAwal);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox comboBox2;
        private Label label1;
        private Label label2;
        private TextBox tbNilaiAwal;
        private Label label3;
        private Label label4;
        private TextBox tbNilaiAkhir;
        private Button btnConvert;
        private ComboBox comboBox1;
    }
}
