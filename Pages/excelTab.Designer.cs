using System.Windows.Forms;

namespace MagazzinoCode.Pages
{
    partial class excelTab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(excelTab));
            this.panelAncor = new System.Windows.Forms.Panel();
            this.btnCanc = new System.Windows.Forms.Button();
            this.cBpericolo = new System.Windows.Forms.ComboBox();
            this.bntDati = new System.Windows.Forms.Button();
            this.lblCarett = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPeso = new System.Windows.Forms.Label();
            this.lblStato = new System.Windows.Forms.Label();
            this.lblCodice = new System.Windows.Forms.Label();
            this.cBimballaggi = new System.Windows.Forms.ComboBox();
            this.cBstFisico = new System.Windows.Forms.ComboBox();
            this.cBcodice = new System.Windows.Forms.ComboBox();
            this.tBpeso = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.dGvExcel = new System.Windows.Forms.DataGridView();
            this.lblExcel = new System.Windows.Forms.Label();
            this.btnCexport = new Software_DieAttach.BtnTransparentCustom();
            this.btnCcanDati = new Software_DieAttach.BtnTransparentCustom();
            this.btnCDatiIn = new Software_DieAttach.BtnTransparentCustom();
            this.panelAncor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGvExcel)).BeginInit();
            this.SuspendLayout();
            // 
            // panelAncor
            // 
            this.panelAncor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelAncor.BackgroundImage")));
            this.panelAncor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelAncor.Controls.Add(this.btnCexport);
            this.panelAncor.Controls.Add(this.btnCcanDati);
            this.panelAncor.Controls.Add(this.btnCDatiIn);
            this.panelAncor.Controls.Add(this.btnCanc);
            this.panelAncor.Controls.Add(this.cBpericolo);
            this.panelAncor.Controls.Add(this.bntDati);
            this.panelAncor.Controls.Add(this.lblCarett);
            this.panelAncor.Controls.Add(this.label4);
            this.panelAncor.Controls.Add(this.lblPeso);
            this.panelAncor.Controls.Add(this.lblStato);
            this.panelAncor.Controls.Add(this.lblCodice);
            this.panelAncor.Controls.Add(this.cBimballaggi);
            this.panelAncor.Controls.Add(this.cBstFisico);
            this.panelAncor.Controls.Add(this.cBcodice);
            this.panelAncor.Controls.Add(this.tBpeso);
            this.panelAncor.Controls.Add(this.btnExport);
            this.panelAncor.Controls.Add(this.dGvExcel);
            this.panelAncor.Controls.Add(this.lblExcel);
            this.panelAncor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAncor.Location = new System.Drawing.Point(0, 0);
            this.panelAncor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelAncor.Name = "panelAncor";
            this.panelAncor.Size = new System.Drawing.Size(1180, 693);
            this.panelAncor.TabIndex = 0;
            // 
            // btnCanc
            // 
            this.btnCanc.Location = new System.Drawing.Point(966, 512);
            this.btnCanc.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCanc.Name = "btnCanc";
            this.btnCanc.Size = new System.Drawing.Size(125, 42);
            this.btnCanc.TabIndex = 67;
            this.btnCanc.Text = "Canc. Dati";
            this.btnCanc.UseVisualStyleBackColor = true;
            this.btnCanc.Click += new System.EventHandler(this.btnCanc_Click);
            // 
            // cBpericolo
            // 
            this.cBpericolo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.cBpericolo.FormattingEnabled = true;
            this.cBpericolo.Location = new System.Drawing.Point(920, 360);
            this.cBpericolo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cBpericolo.Name = "cBpericolo";
            this.cBpericolo.Size = new System.Drawing.Size(230, 33);
            this.cBpericolo.TabIndex = 66;
            // 
            // bntDati
            // 
            this.bntDati.Location = new System.Drawing.Point(966, 441);
            this.bntDati.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.bntDati.Name = "bntDati";
            this.bntDati.Size = new System.Drawing.Size(125, 42);
            this.bntDati.TabIndex = 65;
            this.bntDati.Text = "Ins. Dati";
            this.bntDati.UseVisualStyleBackColor = true;
            this.bntDati.Click += new System.EventHandler(this.bntDati_Click);
            // 
            // lblCarett
            // 
            this.lblCarett.AutoSize = true;
            this.lblCarett.BackColor = System.Drawing.Color.Transparent;
            this.lblCarett.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCarett.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.lblCarett.Location = new System.Drawing.Point(915, 335);
            this.lblCarett.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCarett.Name = "lblCarett";
            this.lblCarett.Size = new System.Drawing.Size(211, 21);
            this.lblCarett.TabIndex = 64;
            this.lblCarett.Text = "Caratteristiche di Pericolo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.label4.Location = new System.Drawing.Point(915, 185);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 21);
            this.label4.TabIndex = 63;
            this.label4.Text = "Inf. Imballaggio:";
            // 
            // lblPeso
            // 
            this.lblPeso.AutoSize = true;
            this.lblPeso.BackColor = System.Drawing.Color.Transparent;
            this.lblPeso.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPeso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.lblPeso.Location = new System.Drawing.Point(915, 260);
            this.lblPeso.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPeso.Name = "lblPeso";
            this.lblPeso.Size = new System.Drawing.Size(124, 21);
            this.lblPeso.TabIndex = 62;
            this.lblPeso.Text = "Peso Stimanto:";
            // 
            // lblStato
            // 
            this.lblStato.AutoSize = true;
            this.lblStato.BackColor = System.Drawing.Color.Transparent;
            this.lblStato.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStato.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.lblStato.Location = new System.Drawing.Point(915, 110);
            this.lblStato.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStato.Name = "lblStato";
            this.lblStato.Size = new System.Drawing.Size(101, 21);
            this.lblStato.TabIndex = 61;
            this.lblStato.Text = "Stato Fisico:";
            // 
            // lblCodice
            // 
            this.lblCodice.AutoSize = true;
            this.lblCodice.BackColor = System.Drawing.Color.Transparent;
            this.lblCodice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCodice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.lblCodice.Location = new System.Drawing.Point(915, 35);
            this.lblCodice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodice.Name = "lblCodice";
            this.lblCodice.Size = new System.Drawing.Size(106, 21);
            this.lblCodice.TabIndex = 60;
            this.lblCodice.Text = "Codice E.E.R:";
            // 
            // cBimballaggi
            // 
            this.cBimballaggi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.cBimballaggi.FormattingEnabled = true;
            this.cBimballaggi.Location = new System.Drawing.Point(920, 210);
            this.cBimballaggi.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cBimballaggi.Name = "cBimballaggi";
            this.cBimballaggi.Size = new System.Drawing.Size(230, 33);
            this.cBimballaggi.TabIndex = 59;
            // 
            // cBstFisico
            // 
            this.cBstFisico.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.cBstFisico.FormattingEnabled = true;
            this.cBstFisico.Location = new System.Drawing.Point(920, 135);
            this.cBstFisico.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cBstFisico.Name = "cBstFisico";
            this.cBstFisico.Size = new System.Drawing.Size(230, 33);
            this.cBstFisico.TabIndex = 9;
            // 
            // cBcodice
            // 
            this.cBcodice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBcodice.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.cBcodice.FormattingEnabled = true;
            this.cBcodice.Location = new System.Drawing.Point(920, 60);
            this.cBcodice.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cBcodice.Name = "cBcodice";
            this.cBcodice.Size = new System.Drawing.Size(230, 33);
            this.cBcodice.TabIndex = 8;
            this.cBcodice.SelectedIndexChanged += new System.EventHandler(this.cBcodice_SelectedIndexChanged);
            // 
            // tBpeso
            // 
            this.tBpeso.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.tBpeso.Location = new System.Drawing.Point(920, 285);
            this.tBpeso.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tBpeso.Name = "tBpeso";
            this.tBpeso.Size = new System.Drawing.Size(230, 32);
            this.tBpeso.TabIndex = 5;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnExport.Location = new System.Drawing.Point(966, 569);
            this.btnExport.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(142, 57);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Export File";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.button1_Click);
            // 
            // dGvExcel
            // 
            this.dGvExcel.AllowUserToAddRows = false;
            this.dGvExcel.AllowUserToDeleteRows = false;
            this.dGvExcel.AllowUserToResizeColumns = false;
            this.dGvExcel.AllowUserToResizeRows = false;
            this.dGvExcel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvExcel.Location = new System.Drawing.Point(19, 25);
            this.dGvExcel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dGvExcel.Name = "dGvExcel";
            this.dGvExcel.RowHeadersWidth = 51;
            this.dGvExcel.RowTemplate.Height = 24;
            this.dGvExcel.Size = new System.Drawing.Size(884, 657);
            this.dGvExcel.TabIndex = 1;
            // 
            // lblExcel
            // 
            this.lblExcel.AutoSize = true;
            this.lblExcel.BackColor = System.Drawing.Color.Transparent;
            this.lblExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(108)))), ((int)(((byte)(143)))));
            this.lblExcel.Location = new System.Drawing.Point(20, 10);
            this.lblExcel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblExcel.Name = "lblExcel";
            this.lblExcel.Size = new System.Drawing.Size(71, 13);
            this.lblExcel.TabIndex = 0;
            this.lblExcel.Text = "Tabella Excel";
            // 
            // btnCexport
            // 
            this.btnCexport.BackColor = System.Drawing.Color.Transparent;
            this.btnCexport.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(104)))), ((int)(((byte)(210)))));
            this.btnCexport.ColoreTesto = System.Drawing.Color.White;
            this.btnCexport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCexport.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnCexport.Immagine = null;
            this.btnCexport.Location = new System.Drawing.Point(945, 585);
            this.btnCexport.Name = "btnCexport";
            this.btnCexport.Size = new System.Drawing.Size(180, 90);
            this.btnCexport.TabIndex = 70;
            this.btnCexport.Testo = "Export File";
            this.btnCexport.TestoMultiRiga = true;
            this.btnCexport.Text = "btnTransparentCustom1";
            this.btnCexport.Click += new System.EventHandler(this.btnCexport_Click);
            // 
            // btnCcanDati
            // 
            this.btnCcanDati.BackColor = System.Drawing.Color.Transparent;
            this.btnCcanDati.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(169)))), ((int)(((byte)(220)))));
            this.btnCcanDati.ColoreTesto = System.Drawing.Color.White;
            this.btnCcanDati.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCcanDati.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnCcanDati.Immagine = null;
            this.btnCcanDati.Location = new System.Drawing.Point(945, 494);
            this.btnCcanDati.Name = "btnCcanDati";
            this.btnCcanDati.Size = new System.Drawing.Size(180, 90);
            this.btnCcanDati.TabIndex = 69;
            this.btnCcanDati.Testo = "Canc. Dati";
            this.btnCcanDati.TestoMultiRiga = true;
            this.btnCcanDati.Text = "btnTransparentCustom1";
            this.btnCcanDati.Click += new System.EventHandler(this.btnCcanDati_Click);
            // 
            // btnCDatiIn
            // 
            this.btnCDatiIn.BackColor = System.Drawing.Color.Transparent;
            this.btnCDatiIn.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(169)))), ((int)(((byte)(220)))));
            this.btnCDatiIn.ColoreTesto = System.Drawing.Color.White;
            this.btnCDatiIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCDatiIn.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnCDatiIn.Immagine = null;
            this.btnCDatiIn.Location = new System.Drawing.Point(945, 404);
            this.btnCDatiIn.Name = "btnCDatiIn";
            this.btnCDatiIn.Size = new System.Drawing.Size(180, 90);
            this.btnCDatiIn.TabIndex = 68;
            this.btnCDatiIn.Testo = "Ins. Dati";
            this.btnCDatiIn.TestoMultiRiga = true;
            this.btnCDatiIn.Text = "btnTransparentCustom1";
            this.btnCDatiIn.Click += new System.EventHandler(this.btnCDatiIn_Click);
            // 
            // excelTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1180, 693);
            this.Controls.Add(this.panelAncor);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "excelTab";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "excelTab";
            this.panelAncor.ResumeLayout(false);
            this.panelAncor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGvExcel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelAncor;
        private System.Windows.Forms.DataGridView dGvExcel;
        private System.Windows.Forms.Label lblExcel;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.TextBox tBpeso;
        private System.Windows.Forms.ComboBox cBstFisico;
        private System.Windows.Forms.ComboBox cBcodice;
        private System.Windows.Forms.ComboBox cBimballaggi;
        private System.Windows.Forms.Label lblStato;
        private System.Windows.Forms.Label lblCodice;
        private System.Windows.Forms.Label lblCarett;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.Button bntDati;
        private ComboBox cBpericolo;
        private Button btnCanc;
        private Software_DieAttach.BtnTransparentCustom btnCDatiIn;
        private Software_DieAttach.BtnTransparentCustom btnCcanDati;
        private Software_DieAttach.BtnTransparentCustom btnCexport;
    }
}