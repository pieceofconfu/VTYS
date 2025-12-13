namespace SanayiUyg
{
    partial class AracIslem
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
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnBul = new System.Windows.Forms.Button();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvGecmis = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSikayet = new System.Windows.Forms.TextBox();
            this.btnYeniIsEmri = new System.Windows.Forms.Button();
            this.dgvDetay = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.rdbParca = new System.Windows.Forms.RadioButton();
            this.rdbHizmet = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.numAdet = new System.Windows.Forms.NumericUpDown();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).BeginInit();
            this.SuspendLayout();
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(131, 49);
            this.txtArama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(100, 22);
            this.txtArama.TabIndex = 0;
            // 
            // btnBul
            // 
            this.btnBul.Location = new System.Drawing.Point(269, 49);
            this.btnBul.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBul.Name = "btnBul";
            this.btnBul.Size = new System.Drawing.Size(75, 47);
            this.btnBul.TabIndex = 1;
            this.btnBul.Text = "Bul";
            this.btnBul.UseVisualStyleBackColor = true;
            // 
            // dgvAraclar
            // 
            this.dgvAraclar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAraclar.Location = new System.Drawing.Point(492, 41);
            this.dgvAraclar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvAraclar.Name = "dgvAraclar";
            this.dgvAraclar.RowHeadersWidth = 51;
            this.dgvAraclar.RowTemplate.Height = 24;
            this.dgvAraclar.Size = new System.Drawing.Size(1396, 411);
            this.dgvAraclar.TabIndex = 2;
            this.dgvAraclar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAraclar_CellContentClick);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 9;
            // 
            // dgvGecmis
            // 
            this.dgvGecmis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGecmis.Location = new System.Drawing.Point(12, 502);
            this.dgvGecmis.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvGecmis.Name = "dgvGecmis";
            this.dgvGecmis.RowHeadersWidth = 51;
            this.dgvGecmis.RowTemplate.Height = 24;
            this.dgvGecmis.Size = new System.Drawing.Size(705, 365);
            this.dgvGecmis.TabIndex = 4;
            this.dgvGecmis.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGecmis_CellClick);
            this.dgvGecmis.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGecmis_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(724, 516);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Araç Şikayeti:";
            // 
            // txtSikayet
            // 
            this.txtSikayet.Location = new System.Drawing.Point(819, 514);
            this.txtSikayet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSikayet.Multiline = true;
            this.txtSikayet.Name = "txtSikayet";
            this.txtSikayet.Size = new System.Drawing.Size(229, 217);
            this.txtSikayet.TabIndex = 6;
            // 
            // btnYeniIsEmri
            // 
            this.btnYeniIsEmri.Location = new System.Drawing.Point(863, 765);
            this.btnYeniIsEmri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnYeniIsEmri.Name = "btnYeniIsEmri";
            this.btnYeniIsEmri.Size = new System.Drawing.Size(133, 26);
            this.btnYeniIsEmri.TabIndex = 7;
            this.btnYeniIsEmri.Text = "İş Emri Oluştur";
            this.btnYeniIsEmri.UseVisualStyleBackColor = true;
            // 
            // dgvDetay
            // 
            this.dgvDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetay.Location = new System.Drawing.Point(1352, 502);
            this.dgvDetay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvDetay.Name = "dgvDetay";
            this.dgvDetay.RowHeadersWidth = 51;
            this.dgvDetay.RowTemplate.Height = 24;
            this.dgvDetay.Size = new System.Drawing.Size(572, 365);
            this.dgvDetay.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 41);
            this.label3.TabIndex = 10;
            this.label3.Text = "Plaka veya Şase No Giriniz:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // rdbParca
            // 
            this.rdbParca.AutoSize = true;
            this.rdbParca.Checked = true;
            this.rdbParca.Location = new System.Drawing.Point(1121, 502);
            this.rdbParca.Name = "rdbParca";
            this.rdbParca.Size = new System.Drawing.Size(64, 20);
            this.rdbParca.TabIndex = 11;
            this.rdbParca.TabStop = true;
            this.rdbParca.Text = "Parça";
            this.rdbParca.UseVisualStyleBackColor = true;
            this.rdbParca.CheckedChanged += new System.EventHandler(this.rdbParca_CheckedChanged);
            // 
            // rdbHizmet
            // 
            this.rdbHizmet.AutoSize = true;
            this.rdbHizmet.Location = new System.Drawing.Point(1198, 502);
            this.rdbHizmet.Name = "rdbHizmet";
            this.rdbHizmet.Size = new System.Drawing.Size(106, 20);
            this.rdbHizmet.TabIndex = 12;
            this.rdbHizmet.Text = "İşçilik/Hizmet";
            this.rdbHizmet.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(-30, 470);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(2183, 10);
            this.label4.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(1081, 480);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(10, 527);
            this.label5.TabIndex = 14;
            // 
            // cmbPersonel
            // 
            this.cmbPersonel.FormattingEnabled = true;
            this.cmbPersonel.Location = new System.Drawing.Point(1198, 545);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(148, 24);
            this.cmbPersonel.TabIndex = 15;
            // 
            // cmbUrun
            // 
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(1198, 588);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(148, 24);
            this.cmbUrun.TabIndex = 16;
            this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.cmbUrun_SelectedIndexChanged);
            // 
            // numAdet
            // 
            this.numAdet.Location = new System.Drawing.Point(1198, 630);
            this.numAdet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAdet.Name = "numAdet";
            this.numAdet.Size = new System.Drawing.Size(148, 22);
            this.numAdet.TabIndex = 17;
            this.numAdet.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtFiyat
            // 
            this.txtFiyat.Enabled = false;
            this.txtFiyat.Location = new System.Drawing.Point(1197, 667);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(149, 22);
            this.txtFiyat.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1112, 548);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "Personel:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1097, 596);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "Parça/İşlem:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1135, 636);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 16);
            this.label8.TabIndex = 21;
            this.label8.Text = "Adet:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1133, 673);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(39, 16);
            this.label9.TabIndex = 22;
            this.label9.Text = "Fiyat:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1188, 717);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 23;
            this.button1.Text = "Ekle";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AracIslem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 899);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.numAdet);
            this.Controls.Add(this.cmbUrun);
            this.Controls.Add(this.cmbPersonel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.rdbHizmet);
            this.Controls.Add(this.rdbParca);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvDetay);
            this.Controls.Add(this.btnYeniIsEmri);
            this.Controls.Add(this.txtSikayet);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvGecmis);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvAraclar);
            this.Controls.Add(this.btnBul);
            this.Controls.Add(this.txtArama);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AracIslem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AracIslem";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AracIslem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecmis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAdet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnBul;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvGecmis;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSikayet;
        private System.Windows.Forms.Button btnYeniIsEmri;
        private System.Windows.Forms.DataGridView dgvDetay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rdbParca;
        private System.Windows.Forms.RadioButton rdbHizmet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.NumericUpDown numAdet;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}