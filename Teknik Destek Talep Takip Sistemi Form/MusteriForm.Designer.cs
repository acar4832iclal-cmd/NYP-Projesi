namespace Teknik_Destek_Talep_Takip_Sistemi_Form
{
    partial class MusteriForm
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
            lblBaslik = new Label();
            grpYeniTalep = new GroupBox();
            btnTalepOlustur = new Button();
            lblAdSoyad = new Label();
            txtAciklama = new TextBox();
            txtAdSoyad = new TextBox();
            lblAciklama = new Label();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            grpTaleplerim = new GroupBox();
            btnTumTalepleriGoster = new Button();
            btnTalepIlerlet = new Button();
            btnAra = new Button();
            dgvTalepler = new DataGridView();
            txtTalepNo = new TextBox();
            lblTalepNo = new Label();
            btnTalepSil = new Button();
            grpYeniTalep.SuspendLayout();
            grpTaleplerim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Impact", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblBaslik.Location = new Point(12, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(415, 42);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "\tTEKNİK DESTEK TALEP SİSTEMİ";
            // 
            // grpYeniTalep
            // 
            grpYeniTalep.Controls.Add(btnTalepOlustur);
            grpYeniTalep.Controls.Add(lblAdSoyad);
            grpYeniTalep.Controls.Add(txtAciklama);
            grpYeniTalep.Controls.Add(txtAdSoyad);
            grpYeniTalep.Controls.Add(lblAciklama);
            grpYeniTalep.Controls.Add(lblKategori);
            grpYeniTalep.Controls.Add(cmbKategori);
            grpYeniTalep.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            grpYeniTalep.Location = new Point(12, 65);
            grpYeniTalep.Name = "grpYeniTalep";
            grpYeniTalep.Size = new Size(977, 271);
            grpYeniTalep.TabIndex = 1;
            grpYeniTalep.TabStop = false;
            grpYeniTalep.Text = "Yeni Talep Oluştur";
            // 
            // btnTalepOlustur
            // 
            btnTalepOlustur.Location = new Point(736, 220);
            btnTalepOlustur.Name = "btnTalepOlustur";
            btnTalepOlustur.Size = new Size(153, 41);
            btnTalepOlustur.TabIndex = 8;
            btnTalepOlustur.Text = "Talep Oluştur";
            btnTalepOlustur.UseVisualStyleBackColor = true;
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Location = new Point(32, 34);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(78, 17);
            lblAdSoyad.TabIndex = 2;
            lblAdSoyad.Text = "Ad Soyad :";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(164, 86);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(681, 113);
            txtAciklama.TabIndex = 7;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(116, 31);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(320, 25);
            txtAdSoyad.TabIndex = 3;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(32, 86);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(128, 17);
            lblAciklama.TabIndex = 6;
            lblAciklama.Text = "Sorun Açıklaması :";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(457, 31);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(62, 17);
            lblKategori.TabIndex = 4;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(525, 24);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(320, 25);
            cmbKategori.TabIndex = 5;
            // 
            // grpTaleplerim
            // 
            grpTaleplerim.Controls.Add(btnTalepSil);
            grpTaleplerim.Controls.Add(btnTumTalepleriGoster);
            grpTaleplerim.Controls.Add(btnTalepIlerlet);
            grpTaleplerim.Controls.Add(btnAra);
            grpTaleplerim.Controls.Add(dgvTalepler);
            grpTaleplerim.Controls.Add(txtTalepNo);
            grpTaleplerim.Controls.Add(lblTalepNo);
            grpTaleplerim.Location = new Point(12, 342);
            grpTaleplerim.Name = "grpTaleplerim";
            grpTaleplerim.Size = new Size(977, 351);
            grpTaleplerim.TabIndex = 2;
            grpTaleplerim.TabStop = false;
            grpTaleplerim.Text = "Taleplerim";
            // 
            // btnTumTalepleriGoster
            // 
            btnTumTalepleriGoster.Location = new Point(682, 37);
            btnTumTalepleriGoster.Name = "btnTumTalepleriGoster";
            btnTumTalepleriGoster.Size = new Size(185, 29);
            btnTumTalepleriGoster.TabIndex = 7;
            btnTumTalepleriGoster.Text = "Tüm Talepleri Göster";
            btnTumTalepleriGoster.UseVisualStyleBackColor = true;
            // 
            // btnTalepIlerlet
            // 
            btnTalepIlerlet.Location = new Point(682, 307);
            btnTalepIlerlet.Name = "btnTalepIlerlet";
            btnTalepIlerlet.Size = new Size(185, 29);
            btnTalepIlerlet.TabIndex = 3;
            btnTalepIlerlet.Text = "Seçilen Talebi İlerlet";
            btnTalepIlerlet.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(301, 35);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(65, 29);
            btnAra.TabIndex = 6;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // dgvTalepler
            // 
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTalepler.Location = new Point(20, 85);
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.ReadOnly = true;
            dgvTalepler.RowHeadersWidth = 51;
            dgvTalepler.Size = new Size(938, 206);
            dgvTalepler.TabIndex = 3;
            // 
            // txtTalepNo
            // 
            txtTalepNo.Location = new Point(149, 37);
            txtTalepNo.Name = "txtTalepNo";
            txtTalepNo.Size = new Size(109, 27);
            txtTalepNo.TabIndex = 5;
            // 
            // lblTalepNo
            // 
            lblTalepNo.AutoSize = true;
            lblTalepNo.Location = new Point(32, 40);
            lblTalepNo.Name = "lblTalepNo";
            lblTalepNo.Size = new Size(111, 20);
            lblTalepNo.TabIndex = 4;
            lblTalepNo.Text = "Talep Numarası";
            // 
            // btnTalepSil
            // 
            btnTalepSil.Location = new Point(44, 307);
            btnTalepSil.Name = "btnTalepSil";
            btnTalepSil.Size = new Size(185, 29);
            btnTalepSil.TabIndex = 8;
            btnTalepSil.Text = "Seçilen Talebi Sil";
            btnTalepSil.UseVisualStyleBackColor = true;
            // 
            // MusteriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1001, 767);
            Controls.Add(grpTaleplerim);
            Controls.Add(grpYeniTalep);
            Controls.Add(lblBaslik);
            Name = "MusteriForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Talep Takip Sistemi";
            grpYeniTalep.ResumeLayout(false);
            grpYeniTalep.PerformLayout();
            grpTaleplerim.ResumeLayout(false);
            grpTaleplerim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private GroupBox grpYeniTalep;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblKategori;
        private TextBox txtAciklama;
        private Label lblAciklama;
        private ComboBox cmbKategori;
        private Button btnTalepOlustur;
        private GroupBox grpTaleplerim;
        private DataGridView dgvTalepler;
        private Label lblTalepNo;
        private TextBox txtTalepNo;
        private Button btnAra;
        private Button btnTalepIlerlet;
        private Button btnTumTalepleriGoster;
        private Button btnTalepSil;
    }
}
