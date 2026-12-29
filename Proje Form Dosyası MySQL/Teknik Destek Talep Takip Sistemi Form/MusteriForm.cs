
using System;
using System.Drawing;
using System.Windows.Forms;
using Teknik_Destek_Talep_Takip_Sistemi_Form.BLL;
using Teknik_Destek_Talep_Takip_Sistemi_Form.Models;
using Teknik_Destek_Talep_Takip_Sistemi_Form.DAL;

namespace Teknik_Destek_Talep_Takip_Sistemi_Form
{
    public partial class MusteriForm : Form
    {
        TalepYonetici sistem;

        public MusteriForm()
        {
            InitializeComponent();

            sistem = new TalepYonetici();

            // Baðlantý bilgileri için baþlangýç deðerleri
            txtSunucu.Text = "172.21.54.250";
            txtPort.Text = "30306";
            txtVeriTabani.Text = "db_132530048";

            // Baðlantý yapýlana kadar talep iþlemleri kapalý
            VeritabaniButonlariniAyarla(false);

            // Buton olaylarý
            btnBaglantiTest.Click += btnBaglantiTest_Click;
            btnTalepOlustur.Click += btnTalepOlustur_Click;
            btnAra.Click += btnAra_Click;
            btnTalepIlerlet.Click += btnTalepIlerlet_Click;
            btnTumTalepleriGoster.Click += btnTumTalepleriGoster_Click;
            btnTalepSil.Click += btnTalepSil_Click;

            FormuHazirla();
        }

        private void VeritabaniButonlariniAyarla(bool aktif)
        {
            btnTalepOlustur.Enabled = aktif;
            btnAra.Enabled = aktif;
            btnTalepIlerlet.Enabled = aktif;
            btnTumTalepleriGoster.Enabled = aktif;
            btnTalepSil.Enabled = aktif;
        }

        private void btnBaglantiTest_Click(object sender, EventArgs e)
        {
            string sunucu = txtSunucu.Text.Trim();
            string port = txtPort.Text.Trim();
            string veritabani = txtVeriTabani.Text.Trim();
            string kullanici = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;

            if (sunucu == "" || port == "" ||
                veritabani == "" || kullanici == "" || sifre == "")
            {
                MessageBox.Show("Lütfen baðlantý bilgilerini eksiksiz girin.");
                return;
            }

            VeriTabanýBaglanti.BaglantiBilgileriniAyarla(
                sunucu,
                port,
                veritabani,
                kullanici,
                sifre
            );

            if (VeritabaniTest.BaglantiyiTestEt())
            {
                lblBaglantiDurum.Text = "Baðlantý baþarýlý!";
                lblBaglantiDurum.ForeColor = Color.Green;

                VeritabaniButonlariniAyarla(true);

                MessageBox.Show("MySQL baðlantýsý baþarýlý!");

                TalepleriGoster();
            }
            else
            {
                lblBaglantiDurum.Text = "Baðlantý kurulamadý!";
                lblBaglantiDurum.ForeColor = Color.Red;

                VeritabaniButonlariniAyarla(false);

                MessageBox.Show(
                    "MySQL baðlantýsý kurulamadý. " +
                    "Baðlantý bilgilerini kontrol edin."
                );
            }
        }

        private void FormuHazirla()
        {
            cmbKategori.Items.Clear();

            cmbKategori.Items.Add("Bilgisayar");
            cmbKategori.Items.Add("Ýnternet ve Að");
            cmbKategori.Items.Add("Yazýlým");
            cmbKategori.Items.Add("Hesap ve Güvenlik");
            cmbKategori.Items.Add("Yazýcý ve Çevre Birimleri");
            cmbKategori.Items.Add("Diðer");

            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.SelectedIndex = -1;

            dgvTalepler.Columns.Clear();
            dgvTalepler.Rows.Clear();

            dgvTalepler.ReadOnly = true;
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AllowUserToDeleteRows = false;
            dgvTalepler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTalepler.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTalepler.MultiSelect = false;
            dgvTalepler.RowHeadersVisible = false;

            dgvTalepler.ColumnCount = 6;

            dgvTalepler.Columns[0].Name = "Talep No";
            dgvTalepler.Columns[1].Name = "Kategori";
            dgvTalepler.Columns[2].Name = "Açýklama";
            dgvTalepler.Columns[3].Name = "Durum";
            dgvTalepler.Columns[4].Name = "Atanan Personel";
            dgvTalepler.Columns[5].Name = "Çözüm Açýklamasý";
        }

        private void btnTalepOlustur_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kategori = cmbKategori.Text;
            string aciklama = txtAciklama.Text.Trim();

            if (adSoyad == "" || kategori == "" || aciklama == "")
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun.");
                return;
            }

            Talep? yeniTalep = sistem.YeniTalepOlustur(
                adSoyad,
                kategori,
                aciklama
            );

            if (yeniTalep != null)
            {
                MessageBox.Show(
                    "Talebiniz baþarýyla oluþturuldu.\n" +
                    "Talep Numaranýz: " + yeniTalep.TalepNo
                );

                txtAdSoyad.Clear();
                cmbKategori.SelectedIndex = -1;
                txtAciklama.Clear();

                TalepleriGoster();
            }
            else
            {
                MessageBox.Show(
                    "Bu sorun için mevcut bir talebiniz bulunmaktadýr."
                );
            }
        }

        private void TalepleriGoster()
        {
            dgvTalepler.Rows.Clear();

            foreach (Talep talep in sistem.TalepleriGetir())
            {
                SatirEkle(talep);
            }
        }

        private void SatirEkle(Talep talep)
        {
            string cozumAciklamasi = "-";
            string atananPersonel = "-";

            if (talep.Cozum != null)
            {
                cozumAciklamasi = talep.Cozum.CozumAciklamasi;
            }

            if (talep.AtananPersonel != null)
            {
                atananPersonel = talep.AtananPersonel.AdSoyad;
            }

            dgvTalepler.Rows.Add(
                talep.TalepNo,
                talep.UrunKategorisi,
                talep.Aciklama,
                talep.Durum,
                atananPersonel,
                cozumAciklamasi
            );
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string giris = txtTalepNo.Text.Trim();

            if (giris == "")
            {
                MessageBox.Show("Lütfen talep numarasý girin.");
                return;
            }

            int talepNo;

            if (int.TryParse(giris, out talepNo))
            {
                Talep? bulunanTalep = sistem.TalepAra(talepNo);

                dgvTalepler.Rows.Clear();

                if (bulunanTalep != null)
                {
                    SatirEkle(bulunanTalep);
                }
                else
                {
                    MessageBox.Show(
                        "Bu numarayla eþleþen talep bulunamadý."
                    );
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir talep numarasý girin.");
            }
        }

        private void btnTalepIlerlet_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen ilerletmek istediðiniz talebi seçin.");
                return;
            }

            int talepNo = Convert.ToInt32(
                dgvTalepler.SelectedRows[0].Cells[0].Value
            );

            Talep? talep = sistem.TalepAra(talepNo);

            if (talep != null)
            {
                if (talep.Durum == "Çözüldü")
                {
                    MessageBox.Show("Bu talep zaten çözüldü.");
                    return;
                }

                bool sonuc = sistem.SecilenTalebiIlerlet(talep);

                TalepleriGoster();

                if (sonuc)
                {
                    MessageBox.Show(
                        "Seçilen talep bir aþama ilerletildi."
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Bu kategori için uygun teknik personel bulunamadý."
                    );
                }
            }
        }

        private void btnTalepSil_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediðiniz talebi seçin.");
                return;
            }

            int talepNo = Convert.ToInt32(
                dgvTalepler.SelectedRows[0].Cells[0].Value
            );

            DialogResult cevap = MessageBox.Show(
                "Bu talebi silmek istediðinizden emin misiniz?",
                "Talep Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                sistem.TalepSil(talepNo);
                TalepleriGoster();

                MessageBox.Show("Talep silindi.");
            }
        }

        private void btnTumTalepleriGoster_Click(object sender, EventArgs e)
        {
            txtTalepNo.Clear();

            TalepleriGoster();
        }
    }
}


