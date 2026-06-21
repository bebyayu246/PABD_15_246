using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CRUDMahasiswaADO
{
    public partial class Dashboard : Form
    {
        DAL dbLogic = new DAL();


        public Dashboard()
        {
            InitializeComponent();

            dtpTanggalMasuk.MinDate = new DateTime(2000, 1, 1);
            dtpTanggalMasuk.Format = DateTimePickerFormat.Custom;
            dtpTanggalMasuk.CustomFormat = "yyyy";
            dtpTanggalMasuk.ShowUpDown = true;
            dtpTanggalMasuk.MaxDate = DateTime.Now;

            cmbTipe.DropDownStyle = ComboBoxStyle.DropDownList;
            var items = new List<KeyValuePair<string, SeriesChartType>>
        {
            new KeyValuePair<string, SeriesChartType>("Kolom", SeriesChartType.Column),
            new KeyValuePair<string, SeriesChartType>("Pie", SeriesChartType.Pie)
        };
            cmbTipe.DataSource = items;
            cmbTipe.DisplayMember = "Key";
            cmbTipe.ValueMember = "Value";
            cmbTipe.SelectedIndex = 0;

            loadDataChart();


            btnLoad.Click += btnLoad_Click;
            btnReset.Click += buttonReset_Click;
            btnDataMahasiswa.Click += btnDataMahasiswa_Click;
            cmbTipe.SelectedIndexChanged += cmbTipe_SelectedIndexChanged;
        }

        private void loadDataChart()
        {
            try
            {
                DataTable dt = dbLogic.getAllDataChart();

                chartProdi.Series.Clear();

                Series series = new Series("Jumlah Mahasiswa");
                series.ChartType = SeriesChartType.Bar;

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY(
                        row[0].ToString(),
                        Convert.ToInt32(row[1]));
                }

                chartProdi.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void loadDataChartByTahun()
        {
            try
            {
                DataTable dt = dbLogic.getDataChartByTahun(dtpTanggalMasuk.Value);

                chartProdi.Series.Clear();

                Series series = new Series("Jumlah Mahasiswa");

                switch (cmbTipe.Text)
                {
                    case "Pie":
                        series.ChartType = SeriesChartType.Pie;
                        break;

                    case "Kolom":  // ✅ FIXED: sesuai dengan dropdown
                        series.ChartType = SeriesChartType.Column;
                        break;

                    default:
                        series.ChartType = SeriesChartType.Column;  // ✅ Default jadi Column juga (lebih konsisten)
                        break;
                }

                foreach (DataRow row in dt.Rows)
                {
                    series.Points.AddXY(
                        row[0].ToString(),
                        Convert.ToInt32(row[1]));
                }

                chartProdi.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            loadDataChartByTahun();
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            cmbTipe.SelectedIndex = 0;
            loadDataChart();
        }

        private void btnDataMahasiswa_Click(object sender, EventArgs e)
        {
            // Cek dulu apakah FormMahasiswa sudah terbuka
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is FormMahasiswa)
                {
                    openForm.BringToFront();  // Bawa ke depan, tidak buat baru
                    return;
                }
            }

            // Kalau belum ada, baru buat baru
            FormMahasiswa frm = new FormMahasiswa();
            frm.Show();
            this.Hide();
        }

        private void cmbTipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDataChartByTahun();
        }

        private void chartProdi_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

    }
}