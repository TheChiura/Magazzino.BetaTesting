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
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cBimballaggi = new System.Windows.Forms.ComboBox();
            this.cBstFisico = new System.Windows.Forms.ComboBox();
            this.cBcodice = new System.Windows.Forms.ComboBox();
            this.tBpeso = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.dGvExcel = new System.Windows.Forms.DataGridView();
            this.lblExcel = new System.Windows.Forms.Label();
            this.panelAncor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGvExcel)).BeginInit();
            this.SuspendLayout();
            // 
            // panelAncor
            // 
            this.panelAncor.Controls.Add(this.btnCanc);
            this.panelAncor.Controls.Add(this.cBpericolo);
            this.panelAncor.Controls.Add(this.bntDati);
            this.panelAncor.Controls.Add(this.label5);
            this.panelAncor.Controls.Add(this.label4);
            this.panelAncor.Controls.Add(this.label3);
            this.panelAncor.Controls.Add(this.label2);
            this.panelAncor.Controls.Add(this.label1);
            this.panelAncor.Controls.Add(this.cBimballaggi);
            this.panelAncor.Controls.Add(this.cBstFisico);
            this.panelAncor.Controls.Add(this.cBcodice);
            this.panelAncor.Controls.Add(this.tBpeso);
            this.panelAncor.Controls.Add(this.btnExport);
            this.panelAncor.Controls.Add(this.dGvExcel);
            this.panelAncor.Controls.Add(this.lblExcel);
            this.panelAncor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAncor.Location = new System.Drawing.Point(0, 0);
            this.panelAncor.Name = "panelAncor";
            this.panelAncor.Size = new System.Drawing.Size(1582, 853);
            this.panelAncor.TabIndex = 0;
            // 
            // btnCanc
            // 
            this.btnCanc.Location = new System.Drawing.Point(1326, 690);
            this.btnCanc.Name = "btnCanc";
            this.btnCanc.Size = new System.Drawing.Size(167, 52);
            this.btnCanc.TabIndex = 67;
            this.btnCanc.Text = "Canc. Dati";
            this.btnCanc.UseVisualStyleBackColor = true;
            this.btnCanc.Click += new System.EventHandler(this.btnCanc_Click);
            // 
            // cBpericolo
            // 
            this.cBpericolo.Font = new System.Drawing.Font("Liberation Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBpericolo.FormattingEnabled = true;
            this.cBpericolo.Location = new System.Drawing.Point(840, 690);
            this.cBpericolo.Name = "cBpericolo";
            this.cBpericolo.Size = new System.Drawing.Size(250, 30);
            this.cBpericolo.TabIndex = 66;
            // 
            // bntDati
            // 
            this.bntDati.Location = new System.Drawing.Point(1122, 690);
            this.bntDati.Name = "bntDati";
            this.bntDati.Size = new System.Drawing.Size(167, 52);
            this.bntDati.TabIndex = 65;
            this.bntDati.Text = "Ins. Dati";
            this.bntDati.UseVisualStyleBackColor = true;
            this.bntDati.Click += new System.EventHandler(this.bntDati_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(838, 666);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(208, 20);
            this.label5.TabIndex = 64;
            this.label5.Text = "Caratteristiche di Pericolo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(477, 750);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 20);
            this.label4.TabIndex = 63;
            this.label4.Text = "Inf. Imballaggio:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(477, 666);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 20);
            this.label3.TabIndex = 62;
            this.label3.Text = "Peso Stimanto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(88, 750);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 61;
            this.label2.Text = "Stato Fisico:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(88, 666);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 60;
            this.label1.Text = "Codice E.E.R:";
            // 
            // cBimballaggi
            // 
            this.cBimballaggi.Font = new System.Drawing.Font("Liberation Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBimballaggi.FormattingEnabled = true;
            this.cBimballaggi.Location = new System.Drawing.Point(480, 777);
            this.cBimballaggi.Name = "cBimballaggi";
            this.cBimballaggi.Size = new System.Drawing.Size(310, 30);
            this.cBimballaggi.TabIndex = 59;
            // 
            // cBstFisico
            // 
            this.cBstFisico.Font = new System.Drawing.Font("Liberation Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBstFisico.FormattingEnabled = true;
            this.cBstFisico.Location = new System.Drawing.Point(90, 777);
            this.cBstFisico.Name = "cBstFisico";
            this.cBstFisico.Size = new System.Drawing.Size(250, 30);
            this.cBstFisico.TabIndex = 9;
            // 
            // cBcodice
            // 
            this.cBcodice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cBcodice.Font = new System.Drawing.Font("Liberation Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBcodice.FormattingEnabled = true;
            this.cBcodice.Location = new System.Drawing.Point(90, 690);
            this.cBcodice.Name = "cBcodice";
            this.cBcodice.Size = new System.Drawing.Size(250, 30);
            this.cBcodice.TabIndex = 8;
            this.cBcodice.SelectedIndexChanged += new System.EventHandler(this.cBcodice_SelectedIndexChanged);
            // 
            // tBpeso
            // 
            this.tBpeso.Font = new System.Drawing.Font("Liberation Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBpeso.Location = new System.Drawing.Point(480, 690);
            this.tBpeso.Name = "tBpeso";
            this.tBpeso.Size = new System.Drawing.Size(250, 30);
            this.tBpeso.TabIndex = 5;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnExport.Location = new System.Drawing.Point(1213, 760);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(190, 70);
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
            this.dGvExcel.Location = new System.Drawing.Point(15, 30);
            this.dGvExcel.Name = "dGvExcel";
            this.dGvExcel.RowHeadersWidth = 51;
            this.dGvExcel.RowTemplate.Height = 24;
            this.dGvExcel.Size = new System.Drawing.Size(1554, 606);
            this.dGvExcel.TabIndex = 1;
            // 
            // lblExcel
            // 
            this.lblExcel.AutoSize = true;
            this.lblExcel.Location = new System.Drawing.Point(12, 12);
            this.lblExcel.Name = "lblExcel";
            this.lblExcel.Size = new System.Drawing.Size(90, 16);
            this.lblExcel.TabIndex = 0;
            this.lblExcel.Text = "Tabella Excel";
            // 
            // excelTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1582, 853);
            this.Controls.Add(this.panelAncor);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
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
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bntDati;
        private ComboBox cBpericolo;
        private Button btnCanc;
    }
}