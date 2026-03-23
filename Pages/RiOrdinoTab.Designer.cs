namespace MagazzinoCode.Pages
{
    partial class RiOrdinoTab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RiOrdinoTab));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTransparentCustom1 = new Software_DieAttach.BtnTransparentCustom();
            this.btnMail = new System.Windows.Forms.Button();
            this.lblTextRic = new System.Windows.Forms.Label();
            this.tBsearch = new System.Windows.Forms.TextBox();
            this.dGvOrdini = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGvOrdini)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnTransparentCustom1);
            this.panel1.Controls.Add(this.btnMail);
            this.panel1.Controls.Add(this.lblTextRic);
            this.panel1.Controls.Add(this.tBsearch);
            this.panel1.Controls.Add(this.dGvOrdini);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(600, 366);
            this.panel1.TabIndex = 0;
            // 
            // btnTransparentCustom1
            // 
            this.btnTransparentCustom1.BackColor = System.Drawing.Color.Transparent;
            this.btnTransparentCustom1.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.btnTransparentCustom1.ColoreTesto = System.Drawing.Color.White;
            this.btnTransparentCustom1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransparentCustom1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.btnTransparentCustom1.Immagine = null;
            this.btnTransparentCustom1.Location = new System.Drawing.Point(430, 190);
            this.btnTransparentCustom1.Name = "btnTransparentCustom1";
            this.btnTransparentCustom1.Size = new System.Drawing.Size(150, 90);
            this.btnTransparentCustom1.TabIndex = 5;
            this.btnTransparentCustom1.Testo = "Invia Email Oggetti da Ordinare";
            this.btnTransparentCustom1.TestoMultiRiga = true;
            this.btnTransparentCustom1.Text = "btnTransparentCustom1";
            this.btnTransparentCustom1.Click += new System.EventHandler(this.btnTransparentCustom1_Click);
            // 
            // btnMail
            // 
            this.btnMail.BackColor = System.Drawing.Color.LightGray;
            this.btnMail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMail.Location = new System.Drawing.Point(446, 50);
            this.btnMail.Margin = new System.Windows.Forms.Padding(2);
            this.btnMail.Name = "btnMail";
            this.btnMail.Size = new System.Drawing.Size(116, 61);
            this.btnMail.TabIndex = 3;
            this.btnMail.Text = "Click per invio Mail oggetti da Ordinare";
            this.btnMail.UseVisualStyleBackColor = false;
            this.btnMail.Click += new System.EventHandler(this.btnMail_Click);
            // 
            // lblTextRic
            // 
            this.lblTextRic.AutoSize = true;
            this.lblTextRic.BackColor = System.Drawing.Color.Transparent;
            this.lblTextRic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTextRic.ForeColor = System.Drawing.Color.Snow;
            this.lblTextRic.Location = new System.Drawing.Point(428, 288);
            this.lblTextRic.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTextRic.Name = "lblTextRic";
            this.lblTextRic.Size = new System.Drawing.Size(60, 17);
            this.lblTextRic.TabIndex = 2;
            this.lblTextRic.Text = "Ricerca:";
            // 
            // tBsearch
            // 
            this.tBsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBsearch.Location = new System.Drawing.Point(424, 309);
            this.tBsearch.Margin = new System.Windows.Forms.Padding(2);
            this.tBsearch.Name = "tBsearch";
            this.tBsearch.Size = new System.Drawing.Size(158, 23);
            this.tBsearch.TabIndex = 1;
            this.tBsearch.TextChanged += new System.EventHandler(this.tBsearch_TextChanged);
            // 
            // dGvOrdini
            // 
            this.dGvOrdini.AllowUserToAddRows = false;
            this.dGvOrdini.AllowUserToDeleteRows = false;
            this.dGvOrdini.AllowUserToResizeColumns = false;
            this.dGvOrdini.AllowUserToResizeRows = false;
            this.dGvOrdini.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvOrdini.Location = new System.Drawing.Point(9, 10);
            this.dGvOrdini.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.dGvOrdini.Name = "dGvOrdini";
            this.dGvOrdini.RowHeadersWidth = 51;
            this.dGvOrdini.RowTemplate.Height = 24;
            this.dGvOrdini.Size = new System.Drawing.Size(400, 346);
            this.dGvOrdini.TabIndex = 0;
            // 
            // RiOrdinoTab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "RiOrdinoTab";
            this.Text = "RiOrdino";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGvOrdini)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dGvOrdini;
        private System.Windows.Forms.Label lblTextRic;
        private System.Windows.Forms.TextBox tBsearch;
        private System.Windows.Forms.Button btnMail;
        private Software_DieAttach.BtnTransparentCustom btnTransparentCustom1;
    }
}