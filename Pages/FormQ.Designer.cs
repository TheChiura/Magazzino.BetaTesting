namespace MagazzinoCode.Pages
{
    partial class FormQ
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
            this.lblTxT = new System.Windows.Forms.Label();
            this.tBinput = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTxT
            // 
            this.lblTxT.AutoSize = true;
            this.lblTxT.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTxT.Location = new System.Drawing.Point(30, 69);
            this.lblTxT.Name = "lblTxT";
            this.lblTxT.Size = new System.Drawing.Size(58, 45);
            this.lblTxT.TabIndex = 0;
            this.lblTxT.Text = "txt";
            // 
            // tBinput
            // 
            this.tBinput.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.tBinput.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.tBinput.Location = new System.Drawing.Point(40, 150);
            this.tBinput.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tBinput.Name = "tBinput";
            this.tBinput.Size = new System.Drawing.Size(420, 45);
            this.tBinput.TabIndex = 1;
            // 
            // btnOK
            // 
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnOK.Location = new System.Drawing.Point(160, 340);
            this.btnOK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(160, 45);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            // 
            // FormQ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(502, 433);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tBinput);
            this.Controls.Add(this.lblTxT);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormQ";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTxT;
        private System.Windows.Forms.Button btnOK;
        public System.Windows.Forms.TextBox tBinput;
    }
}