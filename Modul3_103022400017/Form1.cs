using static System.Windows.Forms.AxHost;

namespace Modul3_103022400017
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (cbSatuanAwal.SelectedItem == null || cbSatuanAkhir.SelectedItem == null) {
                MessageBox.Show("Pilih satuan terlebih dahulu");
                return;
            }
            if (!double.TryParse(tbNilaiAwal.Text, out double nilaiAwal)) {
                MessageBox.Show("Masukkan angka yang valid");
                return;
            }

            string satuanAwal = cbSatuanAwal.SelectedItem.ToString();
            string satuanAkhir = cbSatuanAkhir.SelectedItem.ToString();
            double nilauCelcius = 0;
            double nilaiAkhir = 0;

            switch (satuanAwal)
            {
                case "Celcius":
                    if (nilauCelcius == nilaiAwal) ;
                    break;
                case "Fahrenheit":
                    if (nilauCelcius == (nilaiAwal - 32) * 5 /9) ;
                    break;
                case "kelvin":
                    if (nilauCelcius == (nilaiAwal - 32) * 5 / 9) ;
                    break;

            }

        }
    }
}
