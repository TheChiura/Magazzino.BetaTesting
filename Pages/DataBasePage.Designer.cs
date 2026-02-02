namespace MagazzinoCode.Pages
{
    partial class DataBasePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataBasePage));
            this.lblMag = new System.Windows.Forms.Label();
            this.dGvMagazzino = new System.Windows.Forms.DataGridView();
            this.dGvCron = new System.Windows.Forms.DataGridView();
            this.btnRiordino = new System.Windows.Forms.Button();
            this.btnSuperUser = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.gbSearch = new System.Windows.Forms.GroupBox();
            this.tBgad = new System.Windows.Forms.TextBox();
            this.tBcodice = new System.Windows.Forms.TextBox();
            this.tBposizione = new System.Windows.Forms.TextBox();
            this.tBprodotto = new System.Windows.Forms.TextBox();
            this.lblGAD = new System.Windows.Forms.Label();
            this.lblCodice = new System.Windows.Forms.Label();
            this.lblPosizione = new System.Windows.Forms.Label();
            this.lblProdotto = new System.Windows.Forms.Label();
            this.btnPrelievo = new System.Windows.Forms.Button();
            this.btnDeposito = new System.Windows.Forms.Button();
            this.btnConArrivo = new System.Windows.Forms.Button();
            this.lblCronologia = new System.Windows.Forms.Label();
            this.lblVersione = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGvMagazzino)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGvCron)).BeginInit();
            this.gbSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMag
            // 
            this.lblMag.AutoSize = true;
            this.lblMag.BackColor = System.Drawing.Color.Transparent;
            this.lblMag.Location = new System.Drawing.Point(30, 15);
            this.lblMag.Name = "lblMag";
            this.lblMag.Size = new System.Drawing.Size(72, 16);
            this.lblMag.TabIndex = 0;
            this.lblMag.Text = "Magazzino";
            // 
            // dGvMagazzino
            // 
            this.dGvMagazzino.AllowUserToAddRows = false;
            this.dGvMagazzino.AllowUserToDeleteRows = false;
            this.dGvMagazzino.AllowUserToResizeColumns = false;
            this.dGvMagazzino.AllowUserToResizeRows = false;
            this.dGvMagazzino.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvMagazzino.Location = new System.Drawing.Point(25, 35);
            this.dGvMagazzino.MaximumSize = new System.Drawing.Size(1024, 768);
            this.dGvMagazzino.Name = "dGvMagazzino";
            this.dGvMagazzino.ReadOnly = true;
            this.dGvMagazzino.RowHeadersWidth = 51;
            this.dGvMagazzino.RowTemplate.Height = 24;
            this.dGvMagazzino.Size = new System.Drawing.Size(1024, 600);
            this.dGvMagazzino.TabIndex = 1;
            this.dGvMagazzino.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DGVMagazzino_DataBindingComplete);
            // 
            // dGvCron
            // 
            this.dGvCron.AllowUserToAddRows = false;
            this.dGvCron.AllowUserToDeleteRows = false;
            this.dGvCron.AllowUserToResizeColumns = false;
            this.dGvCron.AllowUserToResizeRows = false;
            this.dGvCron.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvCron.Location = new System.Drawing.Point(1055, 55);
            this.dGvCron.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.dGvCron.Name = "dGvCron";
            this.dGvCron.ReadOnly = true;
            this.dGvCron.RowHeadersWidth = 51;
            this.dGvCron.RowTemplate.Height = 24;
            this.dGvCron.Size = new System.Drawing.Size(495, 360);
            this.dGvCron.TabIndex = 2;
            this.dGvCron.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DGVLog_DataBindingComplete);
            // 
            // btnRiordino
            // 
            this.btnRiordino.Location = new System.Drawing.Point(1060, 420);
            this.btnRiordino.Name = "btnRiordino";
            this.btnRiordino.Size = new System.Drawing.Size(373, 77);
            this.btnRiordino.TabIndex = 3;
            this.btnRiordino.Text = "button1";
            this.btnRiordino.UseVisualStyleBackColor = true;
            this.btnRiordino.Click += new System.EventHandler(this.btnRiordino_Click);
            // 
            // btnSuperUser
            // 
            this.btnSuperUser.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSuperUser.BackgroundImage")));
            this.btnSuperUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSuperUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuperUser.Location = new System.Drawing.Point(1440, 420);
            this.btnSuperUser.Margin = new System.Windows.Forms.Padding(5);
            this.btnSuperUser.Name = "btnSuperUser";
            this.btnSuperUser.Size = new System.Drawing.Size(90, 77);
            this.btnSuperUser.TabIndex = 4;
            this.btnSuperUser.UseVisualStyleBackColor = false;
            this.btnSuperUser.Click += new System.EventHandler(this.btnSuperUser_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLogout.BackgroundImage")));
            this.btnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Location = new System.Drawing.Point(1420, 510);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(110, 95);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // gbSearch
            // 
            this.gbSearch.BackColor = System.Drawing.Color.Transparent;
            this.gbSearch.Controls.Add(this.tBgad);
            this.gbSearch.Controls.Add(this.tBcodice);
            this.gbSearch.Controls.Add(this.tBposizione);
            this.gbSearch.Controls.Add(this.tBprodotto);
            this.gbSearch.Controls.Add(this.lblGAD);
            this.gbSearch.Controls.Add(this.lblCodice);
            this.gbSearch.Controls.Add(this.lblPosizione);
            this.gbSearch.Controls.Add(this.lblProdotto);
            this.gbSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F);
            this.gbSearch.ForeColor = System.Drawing.SystemColors.Control;
            this.gbSearch.Location = new System.Drawing.Point(40, 666);
            this.gbSearch.Margin = new System.Windows.Forms.Padding(4);
            this.gbSearch.Name = "gbSearch";
            this.gbSearch.Padding = new System.Windows.Forms.Padding(4);
            this.gbSearch.Size = new System.Drawing.Size(999, 230);
            this.gbSearch.TabIndex = 6;
            this.gbSearch.TabStop = false;
            this.gbSearch.Text = "Ricerca:";
            // 
            // tBgad
            // 
            this.tBgad.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.tBgad.Location = new System.Drawing.Point(625, 150);
            this.tBgad.Name = "tBgad";
            this.tBgad.Size = new System.Drawing.Size(200, 39);
            this.tBgad.TabIndex = 7;
            this.tBgad.TextChanged += new System.EventHandler(this.tBgad_TextChanged);
            // 
            // tBcodice
            // 
            this.tBcodice.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.tBcodice.Location = new System.Drawing.Point(160, 150);
            this.tBcodice.Name = "tBcodice";
            this.tBcodice.Size = new System.Drawing.Size(200, 39);
            this.tBcodice.TabIndex = 6;
            this.tBcodice.TextChanged += new System.EventHandler(this.tBcodice_TextChanged_1);
            // 
            // tBposizione
            // 
            this.tBposizione.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.tBposizione.Location = new System.Drawing.Point(625, 80);
            this.tBposizione.Name = "tBposizione";
            this.tBposizione.Size = new System.Drawing.Size(200, 39);
            this.tBposizione.TabIndex = 5;
            this.tBposizione.TextChanged += new System.EventHandler(this.tBposizione_TextChanged_1);
            // 
            // tBprodotto
            // 
            this.tBprodotto.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.tBprodotto.Location = new System.Drawing.Point(160, 80);
            this.tBprodotto.Name = "tBprodotto";
            this.tBprodotto.Size = new System.Drawing.Size(200, 39);
            this.tBprodotto.TabIndex = 4;
            this.tBprodotto.TextChanged += new System.EventHandler(this.tBprodotto_TextChanged_1);
            // 
            // lblGAD
            // 
            this.lblGAD.AutoSize = true;
            this.lblGAD.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.lblGAD.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblGAD.Location = new System.Drawing.Point(423, 155);
            this.lblGAD.Name = "lblGAD";
            this.lblGAD.Size = new System.Drawing.Size(170, 31);
            this.lblGAD.TabIndex = 3;
            this.lblGAD.Text = "Ultimo G.A.D";
            // 
            // lblCodice
            // 
            this.lblCodice.AutoSize = true;
            this.lblCodice.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.lblCodice.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblCodice.Location = new System.Drawing.Point(40, 155);
            this.lblCodice.Name = "lblCodice";
            this.lblCodice.Size = new System.Drawing.Size(93, 31);
            this.lblCodice.TabIndex = 2;
            this.lblCodice.Text = "Codice";
            // 
            // lblPosizione
            // 
            this.lblPosizione.AutoSize = true;
            this.lblPosizione.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.lblPosizione.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblPosizione.Location = new System.Drawing.Point(470, 85);
            this.lblPosizione.Name = "lblPosizione";
            this.lblPosizione.Size = new System.Drawing.Size(123, 31);
            this.lblPosizione.TabIndex = 1;
            this.lblPosizione.Text = "Posizione";
            // 
            // lblProdotto
            // 
            this.lblProdotto.AutoSize = true;
            this.lblProdotto.Font = new System.Drawing.Font("Liberation Serif", 16.2F);
            this.lblProdotto.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblProdotto.Location = new System.Drawing.Point(40, 85);
            this.lblProdotto.Name = "lblProdotto";
            this.lblProdotto.Size = new System.Drawing.Size(111, 31);
            this.lblProdotto.TabIndex = 0;
            this.lblProdotto.Text = "Prodotto";
            // 
            // btnPrelievo
            // 
            this.btnPrelievo.BackColor = System.Drawing.Color.LightGray;
            this.btnPrelievo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrelievo.Location = new System.Drawing.Point(1080, 630);
            this.btnPrelievo.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrelievo.Name = "btnPrelievo";
            this.btnPrelievo.Size = new System.Drawing.Size(200, 120);
            this.btnPrelievo.TabIndex = 7;
            this.btnPrelievo.Text = "Preleva Quantità";
            this.btnPrelievo.UseVisualStyleBackColor = false;
            this.btnPrelievo.Click += new System.EventHandler(this.btnPrelievo_Click);
            // 
            // btnDeposito
            // 
            this.btnDeposito.BackColor = System.Drawing.Color.LightGray;
            this.btnDeposito.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnDeposito.Location = new System.Drawing.Point(1313, 630);
            this.btnDeposito.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeposito.Name = "btnDeposito";
            this.btnDeposito.Size = new System.Drawing.Size(200, 120);
            this.btnDeposito.TabIndex = 8;
            this.btnDeposito.Text = "Deposita Quantità";
            this.btnDeposito.UseVisualStyleBackColor = false;
            this.btnDeposito.Click += new System.EventHandler(this.btnDeposito_Click_1);
            // 
            // btnConArrivo
            // 
            this.btnConArrivo.BackColor = System.Drawing.Color.LightGray;
            this.btnConArrivo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnConArrivo.BackgroundImage")));
            this.btnConArrivo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnConArrivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConArrivo.Location = new System.Drawing.Point(1095, 767);
            this.btnConArrivo.Margin = new System.Windows.Forms.Padding(4);
            this.btnConArrivo.Name = "btnConArrivo";
            this.btnConArrivo.Size = new System.Drawing.Size(170, 110);
            this.btnConArrivo.TabIndex = 9;
            this.btnConArrivo.UseVisualStyleBackColor = false;
            this.btnConArrivo.Click += new System.EventHandler(this.btnConArrivo_Click_1);
            // 
            // lblCronologia
            // 
            this.lblCronologia.AutoSize = true;
            this.lblCronologia.BackColor = System.Drawing.Color.Transparent;
            this.lblCronologia.Location = new System.Drawing.Point(1060, 35);
            this.lblCronologia.Name = "lblCronologia";
            this.lblCronologia.Size = new System.Drawing.Size(73, 16);
            this.lblCronologia.TabIndex = 10;
            this.lblCronologia.Text = "Cronologia";
            // 
            // lblVersione
            // 
            this.lblVersione.AutoSize = true;
            this.lblVersione.BackColor = System.Drawing.Color.Transparent;
            this.lblVersione.Font = new System.Drawing.Font("Microsoft Yi Baiti", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersione.ForeColor = System.Drawing.SystemColors.Control;
            this.lblVersione.Location = new System.Drawing.Point(1345, 938);
            this.lblVersione.Name = "lblVersione";
            this.lblVersione.Size = new System.Drawing.Size(185, 30);
            this.lblVersione.TabIndex = 11;
            this.lblVersione.Text = "Versione 1.2.2";
            // 
            // DataBasePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1662, 977);
            this.Controls.Add(this.lblVersione);
            this.Controls.Add(this.lblCronologia);
            this.Controls.Add(this.btnConArrivo);
            this.Controls.Add(this.btnDeposito);
            this.Controls.Add(this.btnPrelievo);
            this.Controls.Add(this.gbSearch);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnSuperUser);
            this.Controls.Add(this.btnRiordino);
            this.Controls.Add(this.dGvCron);
            this.Controls.Add(this.dGvMagazzino);
            this.Controls.Add(this.lblMag);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DataBasePage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database";
            this.Load += new System.EventHandler(this.DataBasePage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGvMagazzino)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGvCron)).EndInit();
            this.gbSearch.ResumeLayout(false);
            this.gbSearch.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMag;
        private System.Windows.Forms.DataGridView dGvMagazzino;
        private System.Windows.Forms.DataGridView dGvCron;
        private System.Windows.Forms.Button btnRiordino;
        private System.Windows.Forms.Button btnSuperUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.GroupBox gbSearch;
        private System.Windows.Forms.Button btnPrelievo;
        private System.Windows.Forms.Button btnDeposito;
        private System.Windows.Forms.Button btnConArrivo;
        private System.Windows.Forms.Label lblGAD;
        private System.Windows.Forms.Label lblCodice;
        private System.Windows.Forms.Label lblPosizione;
        private System.Windows.Forms.Label lblProdotto;
        private System.Windows.Forms.TextBox tBgad;
        private System.Windows.Forms.TextBox tBcodice;
        private System.Windows.Forms.TextBox tBposizione;
        private System.Windows.Forms.TextBox tBprodotto;
        private System.Windows.Forms.Label lblCronologia;
        private System.Windows.Forms.Label lblVersione;
    }
}