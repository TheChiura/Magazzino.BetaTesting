namespace MagazzinoCode
{
    partial class LoginPage
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnChangeDirect = new System.Windows.Forms.Button();
            this.tBpercorsi = new System.Windows.Forms.TextBox();
            this.btnLog = new System.Windows.Forms.Button();
            this.tBpwd = new System.Windows.Forms.TextBox();
            this.tBusr = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnTransparentCustom1 = new Software_DieAttach.BtnTransparentCustom();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnTransparentCustom1);
            this.panel1.Controls.Add(this.btnChangeDirect);
            this.panel1.Controls.Add(this.tBpercorsi);
            this.panel1.Controls.Add(this.btnLog);
            this.panel1.Controls.Add(this.tBpwd);
            this.panel1.Controls.Add(this.tBusr);
            this.panel1.Controls.Add(this.lblPass);
            this.panel1.Controls.Add(this.lblUser);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(494, 465);
            this.panel1.TabIndex = 0;
            // 
            // btnChangeDirect
            // 
            this.btnChangeDirect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnChangeDirect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.btnChangeDirect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeDirect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeDirect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.btnChangeDirect.Location = new System.Drawing.Point(333, 414);
            this.btnChangeDirect.Margin = new System.Windows.Forms.Padding(2);
            this.btnChangeDirect.Name = "btnChangeDirect";
            this.btnChangeDirect.Size = new System.Drawing.Size(150, 33);
            this.btnChangeDirect.TabIndex = 6;
            this.btnChangeDirect.Text = "Cambio percorso";
            this.btnChangeDirect.UseVisualStyleBackColor = false;
            this.btnChangeDirect.Click += new System.EventHandler(this.btnChangeDirect_Click);
            // 
            // tBpercorsi
            // 
            this.tBpercorsi.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tBpercorsi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.tBpercorsi.Location = new System.Drawing.Point(14, 419);
            this.tBpercorsi.Margin = new System.Windows.Forms.Padding(2);
            this.tBpercorsi.Name = "tBpercorsi";
            this.tBpercorsi.Size = new System.Drawing.Size(313, 23);
            this.tBpercorsi.TabIndex = 5;
            // 
            // btnLog
            // 
            this.btnLog.BackColor = System.Drawing.Color.Silver;
            this.btnLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnLog.Location = new System.Drawing.Point(335, 202);
            this.btnLog.Margin = new System.Windows.Forms.Padding(5);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(90, 35);
            this.btnLog.TabIndex = 4;
            this.btnLog.Text = "Sign in";
            this.btnLog.UseVisualStyleBackColor = false;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // tBpwd
            // 
            this.tBpwd.Location = new System.Drawing.Point(170, 240);
            this.tBpwd.Name = "tBpwd";
            this.tBpwd.Size = new System.Drawing.Size(121, 20);
            this.tBpwd.TabIndex = 3;
            // 
            // tBusr
            // 
            this.tBusr.Location = new System.Drawing.Point(170, 180);
            this.tBusr.Name = "tBusr";
            this.tBusr.Size = new System.Drawing.Size(121, 20);
            this.tBusr.TabIndex = 2;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.BackColor = System.Drawing.Color.Transparent;
            this.lblPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.ForeColor = System.Drawing.Color.GhostWhite;
            this.lblPass.Location = new System.Drawing.Point(60, 240);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(90, 20);
            this.lblPass.TabIndex = 1;
            this.lblPass.Text = "password:";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.Color.GhostWhite;
            this.lblUser.Location = new System.Drawing.Point(60, 180);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(93, 20);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "username:";
            // 
            // btnTransparentCustom1
            // 
            this.btnTransparentCustom1.BackColor = System.Drawing.Color.Transparent;
            this.btnTransparentCustom1.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(180)))), ((int)(((byte)(250)))));
            this.btnTransparentCustom1.ColoreTesto = System.Drawing.Color.White;
            this.btnTransparentCustom1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransparentCustom1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnTransparentCustom1.Immagine = null;
            this.btnTransparentCustom1.Location = new System.Drawing.Point(330, 191);
            this.btnTransparentCustom1.Name = "btnTransparentCustom1";
            this.btnTransparentCustom1.Size = new System.Drawing.Size(130, 69);
            this.btnTransparentCustom1.TabIndex = 7;
            this.btnTransparentCustom1.Testo = "Sign in";
            this.btnTransparentCustom1.TestoMultiRiga = false;
            this.btnTransparentCustom1.Text = "btnTransparentCustom1";
            this.btnTransparentCustom1.Click += new System.EventHandler(this.btnTransparentCustom1_Click);
            // 
            // LoginPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(494, 465);
            this.Controls.Add(this.panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(512, 512);
            this.MinimumSize = new System.Drawing.Size(375, 375);
            this.Name = "LoginPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Get_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox tBpwd;
        private System.Windows.Forms.TextBox tBusr;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.TextBox tBpercorsi;
        private System.Windows.Forms.Button btnChangeDirect;
        private Software_DieAttach.BtnTransparentCustom btnTransparentCustom1;
    }
}

