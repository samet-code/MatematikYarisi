using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.Sqlite;

namespace MatematikYarisi
{
    public partial class GrafikRaporFormu : Form
    {
        private readonly Kullanici kullanici;
        private Chart grafik;
        private Series enYuksekSerisi;
        private Series ortalamaSerisi;

        public GrafikRaporFormu(Kullanici kullanici)
        {
            InitializeComponent();
            this.kullanici = kullanici;
            GrafigiOlustur();
        }

        private void GrafikRaporFormu_Load(object sender, EventArgs e)
        {
            RaporuGoster();
        }

        // İki seçenekten biri değişince bu olay bir kez çalışır.
        private void rdbBenimPuanlarim_CheckedChanged(object sender, EventArgs e)
        {
            RaporuGoster();
        }

        // Chart kontrolü tasarımcıda değil burada, kodla oluşturulup pnlGrafik içine yerleştiriliyor.
        private void GrafigiOlustur()
        {
            var alan = new ChartArea("alan");
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            alan.AxisY.Title = "Puan";
            alan.AxisY.Minimum = 0;

            enYuksekSerisi = SeriOlustur("En yüksek puan", Color.FromArgb(37, 125, 224));
            ortalamaSerisi = SeriOlustur("Ortalama puan", Color.FromArgb(244, 114, 48));

            grafik = new Chart();
            grafik.Dock = DockStyle.Fill;
            grafik.ChartAreas.Add(alan);
            grafik.Legends.Add(new Legend("aciklama") { Docking = Docking.Top, Alignment = StringAlignment.Center });
            grafik.Series.Add(enYuksekSerisi);
            grafik.Series.Add(ortalamaSerisi);
            pnlGrafik.Controls.Add(grafik);
        }

        private Series SeriOlustur(string ad, Color renk)
        {
            var seri = new Series(ad)
            {
                ChartType = SeriesChartType.Column,
                Color = renk,
                IsXValueIndexed = true, // bu olmazsa iki seviyenin sütunları üst üste çiziliyor
                IsValueShownAsLabel = true,
                LabelFormat = "0.#"
            };
            seri["PointWidth"] = "0.5";
            return seri;
        }

        private void RaporuGoster()
        {
            int kullaniciId = rdbBenimPuanlarim.Checked ? kullanici.Id : 0;

            enYuksekSerisi.Points.Clear();
            ortalamaSerisi.Points.Clear();
            dgvRapor.Rows.Clear();

            try
            {
                int toplamOyun = 0;
                int enYuksekPuan = 0;
                foreach (SeviyeRaporu rapor in Veritabani.SeviyeRaporuGetir(kullaniciId))
                {
                    enYuksekSerisi.Points.AddXY(rapor.SeviyeAdi, rapor.EnYuksekPuan);
                    ortalamaSerisi.Points.AddXY(rapor.SeviyeAdi, rapor.OrtalamaPuan);
                    dgvRapor.Rows.Add(rapor.SeviyeAdi, rapor.OyunSayisi, rapor.EnYuksekPuan,
                                      rapor.OrtalamaPuan, rapor.DogruSayisi, rapor.YanlisSayisi);
                    toplamOyun += rapor.OyunSayisi;
                    enYuksekPuan = Math.Max(enYuksekPuan, rapor.EnYuksekPuan);
                }

                // Bütün puanlar 0 ise eksen kendi ölçeğini hesaplayamıyor. NaN, otomatik ölçek demek.
                grafik.ChartAreas["alan"].AxisY.Maximum = enYuksekPuan == 0 ? 100 : double.NaN;

                lblDurum.Text = toplamOyun == 0
                    ? "Henüz oynanmış oyun yok, puanlar 0 görünür."
                    : "Toplam " + toplamOyun + " oyun hesaba katıldı.";
            }
            catch (SqliteException ex)
            {
                lblDurum.Text = "Rapor hazırlanamadı.";
                Mesaj.Hata("Rapor bilgileri okunamadı.\n\nAyrıntı: " + ex.Message);
            }
        }
    }
}
