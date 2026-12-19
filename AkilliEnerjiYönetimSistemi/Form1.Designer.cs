namespace AkilliEnerjiYönetimSistemi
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
            cmbYetki = new ComboBox();
            cmbTur = new ComboBox();
            txtAd = new TextBox();
            txtWatt = new TextBox();
            txtSaat = new TextBox();
            txtEkOzellik = new TextBox();
            btnEkle = new Button();
            dgvCihazlar = new DataGridView();
            btnSil = new Button();
            btnTasarruf = new Button();
            lblToplamTuketim = new Label();
            panel1 = new Panel();
            label7 = new Label();
            groupBox1 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvCihazlar).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // cmbYetki
            // 
            cmbYetki.FormattingEnabled = true;
            cmbYetki.Items.AddRange(new object[] { "Yönetici", "Standart Kullanıcı" });
            cmbYetki.Location = new Point(198, 45);
            cmbYetki.Name = "cmbYetki";
            cmbYetki.Size = new Size(151, 28);
            cmbYetki.TabIndex = 0;
            cmbYetki.SelectedIndexChanged += cmbYetki_SelectedIndexChanged;
            // 
            // cmbTur
            // 
            cmbTur.FormattingEnabled = true;
            cmbTur.Items.AddRange(new object[] { "Beyaz Eşya", "Aydınlatma" });
            cmbTur.Location = new Point(198, 79);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(151, 28);
            cmbTur.TabIndex = 1;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(224, 134);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 2;
            txtAd.TextChanged += txtAd_TextChanged;
            // 
            // txtWatt
            // 
            txtWatt.Location = new Point(224, 201);
            txtWatt.Name = "txtWatt";
            txtWatt.Size = new Size(125, 27);
            txtWatt.TabIndex = 3;
            // 
            // txtSaat
            // 
            txtSaat.Location = new Point(224, 264);
            txtSaat.Name = "txtSaat";
            txtSaat.Size = new Size(125, 27);
            txtSaat.TabIndex = 4;
            // 
            // txtEkOzellik
            // 
            txtEkOzellik.Location = new Point(233, 333);
            txtEkOzellik.Name = "txtEkOzellik";
            txtEkOzellik.Size = new Size(125, 27);
            txtEkOzellik.TabIndex = 5;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.SeaGreen;
            btnEkle.Location = new Point(72, 402);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(247, 58);
            btnEkle.TabIndex = 6;
            btnEkle.Text = " ➕Cihaz Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // dgvCihazlar
            // 
            dgvCihazlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCihazlar.BackgroundColor = Color.White;
            dgvCihazlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCihazlar.Location = new Point(407, 56);
            dgvCihazlar.Name = "dgvCihazlar";
            dgvCihazlar.RowHeadersVisible = false;
            dgvCihazlar.RowHeadersWidth = 51;
            dgvCihazlar.Size = new Size(565, 305);
            dgvCihazlar.TabIndex = 7;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Crimson;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(668, 374);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(219, 56);
            btnSil.TabIndex = 8;
            btnSil.Text = "Secili Cihazı Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnTasarruf
            // 
            btnTasarruf.BackColor = Color.DodgerBlue;
            btnTasarruf.FlatStyle = FlatStyle.Flat;
            btnTasarruf.ForeColor = Color.White;
            btnTasarruf.Location = new Point(407, 374);
            btnTasarruf.Name = "btnTasarruf";
            btnTasarruf.Size = new Size(219, 56);
            btnTasarruf.TabIndex = 9;
            btnTasarruf.Text = "Tasarruf Modunu Aç/Kapat";
            btnTasarruf.UseVisualStyleBackColor = false;
            btnTasarruf.Click += btnTasarruf_Click;
            // 
            // lblToplamTuketim
            // 
            lblToplamTuketim.AutoSize = true;
            lblToplamTuketim.Font = new Font("Segoe UI", 12F);
            lblToplamTuketim.ForeColor = Color.DarkGreen;
            lblToplamTuketim.Location = new Point(14, 34);
            lblToplamTuketim.Name = "lblToplamTuketim";
            lblToplamTuketim.Size = new Size(230, 28);
            lblToplamTuketim.TabIndex = 10;
            lblToplamTuketim.Text = "Günlük Toplam=0.00 KW";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(24, 58, 74);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(978, 50);
            panel1.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13F);
            label7.ForeColor = Color.White;
            label7.Location = new Point(276, 9);
            label7.Name = "label7";
            label7.Size = new Size(306, 30);
            label7.TabIndex = 0;
            label7.Tag = "";
            label7.Text = "⚡Akıllı Enerji Yönetim Sistemi";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbYetki);
            groupBox1.Controls.Add(cmbTur);
            groupBox1.Controls.Add(btnEkle);
            groupBox1.Controls.Add(txtAd);
            groupBox1.Controls.Add(txtEkOzellik);
            groupBox1.Controls.Add(txtWatt);
            groupBox1.Controls.Add(txtSaat);
            groupBox1.Location = new Point(0, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(401, 479);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cihaz & Yetki Yönetimi";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(0, 340);
            label6.Name = "label6";
            label6.Size = new Size(224, 20);
            label6.TabIndex = 12;
            label6.Text = "Enerji Sınıfı (A++)/Ampul Adedi:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 271);
            label5.Name = "label5";
            label5.Size = new Size(195, 20);
            label5.TabIndex = 11;
            label5.Text = "Günlük Çalışma Süresi(Saat):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 208);
            label4.Name = "label4";
            label4.Size = new Size(139, 20);
            label4.TabIndex = 10;
            label4.Text = "Güç Tüketimi(Watt):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 134);
            label3.Name = "label3";
            label3.Size = new Size(180, 20);
            label3.TabIndex = 9;
            label3.Text = "Cihaz Adı(Örn Buzdolabı):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 82);
            label2.Name = "label2";
            label2.Size = new Size(119, 20);
            label2.TabIndex = 8;
            label2.Text = "Cihaz Kategorisi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 53);
            label1.Name = "label1";
            label1.Size = new Size(152, 20);
            label1.TabIndex = 7;
            label1.Text = "Kullanıcı Yetkisi Secin:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Honeydew;
            panel2.Controls.Add(lblToplamTuketim);
            panel2.Location = new Point(407, 436);
            panel2.Name = "panel2";
            panel2.Size = new Size(565, 99);
            panel2.TabIndex = 19;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 653);
            Controls.Add(panel2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(btnTasarruf);
            Controls.Add(btnSil);
            Controls.Add(dgvCihazlar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Enerji Yönetim Sistemi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCihazlar).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbYetki;
        private ComboBox cmbTur;
        private TextBox txtAd;
        private TextBox txtWatt;
        private TextBox txtSaat;
        private TextBox txtEkOzellik;
        private Button btnEkle;
        private DataGridView dgvCihazlar;
        private Button btnSil;
        private Button btnTasarruf;
        private Label lblToplamTuketim;
        private Panel panel1;
        private Label label7;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label6;
        private Label label5;
        private Panel panel2;
    }
}
