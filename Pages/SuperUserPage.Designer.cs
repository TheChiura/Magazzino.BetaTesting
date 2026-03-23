namespace MagazzinoCode.Pages
{
    partial class SuperUserPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SuperUserPage));
            this.dGvDataBase = new System.Windows.Forms.DataGridView();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.labelMagazzino = new System.Windows.Forms.Label();
            this.lblObject = new System.Windows.Forms.Label();
            this.tbUser = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.tbNominativo = new System.Windows.Forms.TextBox();
            this.lblShowUSR = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.BacKtoMagG = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dGvProdotti = new System.Windows.Forms.DataGridView();
            this.tbOggetto = new System.Windows.Forms.TextBox();
            this.lblOggetti = new System.Windows.Forms.Label();
            this.lblPosizione = new System.Windows.Forms.Label();
            this.lblCodice = new System.Windows.Forms.Label();
            this.tbPosizione = new System.Windows.Forms.TextBox();
            this.tbCodice = new System.Windows.Forms.TextBox();
            this.lblQuantità = new System.Windows.Forms.Label();
            this.tbQuantità = new System.Windows.Forms.TextBox();
            this.cBunitàMisura = new System.Windows.Forms.ComboBox();
            this.lblMisura = new System.Windows.Forms.Label();
            this.checkBoxRicerca = new System.Windows.Forms.CheckBox();
            this.txtDescrizione = new System.Windows.Forms.RichTextBox();
            this.lblDescrizione = new System.Windows.Forms.Label();
            this.btnAddObject = new System.Windows.Forms.Button();
            this.btnDeleteObject = new System.Windows.Forms.Button();
            this.btnAddQ = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.tBFornitore = new System.Windows.Forms.TextBox();
            this.tBcodiceFor = new System.Windows.Forms.TextBox();
            this.lblCdFornitore = new System.Windows.Forms.Label();
            this.lblFornitore = new System.Windows.Forms.Label();
            this.btnChangeMail = new System.Windows.Forms.Button();
            this.btnChangeRole = new System.Windows.Forms.Button();
            this.btnTransparentCustom1 = new Software_DieAttach.BtnTransparentCustom();
            this.buttonC2 = new Software_DieAttach.ButtonCustom();
            this.btnCrole = new Software_DieAttach.ButtonCustom();
            this.btnCmail = new Software_DieAttach.ButtonCustom();
            this.btnCdeleteUser = new Software_DieAttach.ButtonCustom();
            this.btnCnewUser = new Software_DieAttach.ButtonCustom();
            this.btnCaddQuantity = new Software_DieAttach.BtnTransparentCustom();
            this.btnCexcel = new Software_DieAttach.ButtonCustom();
            this.btnCdeleteObj = new Software_DieAttach.ButtonCustom();
            this.btnCnewObject = new Software_DieAttach.ButtonCustom();
            ((System.ComponentModel.ISupportInitialize)(this.dGvDataBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGvProdotti)).BeginInit();
            this.SuspendLayout();
            // 
            // dGvDataBase
            // 
            this.dGvDataBase.AllowUserToAddRows = false;
            this.dGvDataBase.AllowUserToDeleteRows = false;
            this.dGvDataBase.AllowUserToResizeColumns = false;
            this.dGvDataBase.AllowUserToResizeRows = false;
            this.dGvDataBase.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvDataBase.Location = new System.Drawing.Point(15, 484);
            this.dGvDataBase.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dGvDataBase.Name = "dGvDataBase";
            this.dGvDataBase.ReadOnly = true;
            this.dGvDataBase.RowHeadersWidth = 51;
            this.dGvDataBase.RowTemplate.Height = 24;
            this.dGvDataBase.Size = new System.Drawing.Size(548, 292);
            this.dGvDataBase.TabIndex = 0;
            // 
            // btnAddNew
            // 
            this.btnAddNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNew.Location = new System.Drawing.Point(785, 568);
            this.btnAddNew.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(125, 42);
            this.btnAddNew.TabIndex = 37;
            this.btnAddNew.TabStop = false;
            this.btnAddNew.Text = "Nuovo Utente";
            this.btnAddNew.UseVisualStyleBackColor = true;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // labelMagazzino
            // 
            this.labelMagazzino.AutoSize = true;
            this.labelMagazzino.BackColor = System.Drawing.Color.Transparent;
            this.labelMagazzino.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.labelMagazzino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.labelMagazzino.Location = new System.Drawing.Point(15, 6);
            this.labelMagazzino.Name = "labelMagazzino";
            this.labelMagazzino.Size = new System.Drawing.Size(81, 18);
            this.labelMagazzino.TabIndex = 3;
            this.labelMagazzino.Text = "Magazzino";
            // 
            // lblObject
            // 
            this.lblObject.BackColor = System.Drawing.Color.Transparent;
            this.lblObject.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblObject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblObject.Location = new System.Drawing.Point(575, 500);
            this.lblObject.Name = "lblObject";
            this.lblObject.Size = new System.Drawing.Size(90, 16);
            this.lblObject.TabIndex = 9;
            this.lblObject.Text = "username";
            this.lblObject.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbUser
            // 
            this.tbUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbUser.Location = new System.Drawing.Point(580, 530);
            this.tbUser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbUser.Name = "tbUser";
            this.tbUser.Size = new System.Drawing.Size(150, 23);
            this.tbUser.TabIndex = 7;
            this.tbUser.TabStop = false;
            // 
            // lblPosition
            // 
            this.lblPosition.BackColor = System.Drawing.Color.Transparent;
            this.lblPosition.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPosition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblPosition.Location = new System.Drawing.Point(575, 575);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(90, 16);
            this.lblPosition.TabIndex = 38;
            this.lblPosition.Text = "password";
            this.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbPassword
            // 
            this.tbPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbPassword.Location = new System.Drawing.Point(580, 605);
            this.tbPassword.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new System.Drawing.Size(150, 23);
            this.tbPassword.TabIndex = 44;
            this.tbPassword.TabStop = false;
            // 
            // lblCode
            // 
            this.lblCode.BackColor = System.Drawing.Color.Transparent;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblCode.Location = new System.Drawing.Point(575, 650);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(90, 16);
            this.lblCode.TabIndex = 10;
            this.lblCode.Text = "email";
            this.lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbNominativo
            // 
            this.tbNominativo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbNominativo.Location = new System.Drawing.Point(580, 680);
            this.tbNominativo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbNominativo.Name = "tbNominativo";
            this.tbNominativo.Size = new System.Drawing.Size(150, 23);
            this.tbNominativo.TabIndex = 45;
            this.tbNominativo.TabStop = false;
            // 
            // lblShowUSR
            // 
            this.lblShowUSR.BackColor = System.Drawing.Color.Transparent;
            this.lblShowUSR.Location = new System.Drawing.Point(285, 349);
            this.lblShowUSR.Name = "lblShowUSR";
            this.lblShowUSR.Size = new System.Drawing.Size(300, 23);
            this.lblShowUSR.TabIndex = 46;
            this.lblShowUSR.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(945, 568);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(125, 42);
            this.btnDelete.TabIndex = 47;
            this.btnDelete.Text = "Cancella Utente";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(811, 441);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(269, 58);
            this.button2.TabIndex = 48;
            this.button2.Text = "Torna a Magazzino Vetreria";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.BackToMagVet_Click);
            // 
            // BacKtoMagG
            // 
            this.BacKtoMagG.BackColor = System.Drawing.Color.LightGray;
            this.BacKtoMagG.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.BacKtoMagG.Location = new System.Drawing.Point(871, 698);
            this.BacKtoMagG.Name = "BacKtoMagG";
            this.BacKtoMagG.Size = new System.Drawing.Size(150, 98);
            this.BacKtoMagG.TabIndex = 49;
            this.BacKtoMagG.Text = "Torna a Magazzino Generale";
            this.BacKtoMagG.UseVisualStyleBackColor = false;
            this.BacKtoMagG.Click += new System.EventHandler(this.BacKtoMagG_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.label1.Location = new System.Drawing.Point(12, 464);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 18);
            this.label1.TabIndex = 50;
            this.label1.Text = "Utenti";
            // 
            // dGvProdotti
            // 
            this.dGvProdotti.AllowUserToAddRows = false;
            this.dGvProdotti.AllowUserToDeleteRows = false;
            this.dGvProdotti.AllowUserToResizeColumns = false;
            this.dGvProdotti.AllowUserToResizeRows = false;
            this.dGvProdotti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGvProdotti.Location = new System.Drawing.Point(15, 28);
            this.dGvProdotti.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dGvProdotti.Name = "dGvProdotti";
            this.dGvProdotti.RowHeadersWidth = 51;
            this.dGvProdotti.RowTemplate.Height = 24;
            this.dGvProdotti.Size = new System.Drawing.Size(750, 360);
            this.dGvProdotti.TabIndex = 51;
            this.dGvProdotti.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dGvProdotti_CellBeginEdit);
            this.dGvProdotti.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGvProdotti_CellEndEdit);
            // 
            // tbOggetto
            // 
            this.tbOggetto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbOggetto.Location = new System.Drawing.Point(785, 40);
            this.tbOggetto.Margin = new System.Windows.Forms.Padding(2);
            this.tbOggetto.Name = "tbOggetto";
            this.tbOggetto.Size = new System.Drawing.Size(150, 23);
            this.tbOggetto.TabIndex = 7;
            this.tbOggetto.TabStop = false;
            this.tbOggetto.TextChanged += new System.EventHandler(this.tbOggetto_TextChanged);
            // 
            // lblOggetti
            // 
            this.lblOggetti.AutoSize = true;
            this.lblOggetti.BackColor = System.Drawing.Color.Transparent;
            this.lblOggetti.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOggetti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblOggetti.Location = new System.Drawing.Point(780, 24);
            this.lblOggetti.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOggetti.Name = "lblOggetti";
            this.lblOggetti.Size = new System.Drawing.Size(51, 13);
            this.lblOggetti.TabIndex = 9;
            this.lblOggetti.Text = "Prodotti";
            // 
            // lblPosizione
            // 
            this.lblPosizione.AutoSize = true;
            this.lblPosizione.BackColor = System.Drawing.Color.Transparent;
            this.lblPosizione.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosizione.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblPosizione.Location = new System.Drawing.Point(960, 24);
            this.lblPosizione.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPosizione.Name = "lblPosizione";
            this.lblPosizione.Size = new System.Drawing.Size(61, 13);
            this.lblPosizione.TabIndex = 43;
            this.lblPosizione.Text = "Posizione";
            // 
            // lblCodice
            // 
            this.lblCodice.AutoSize = true;
            this.lblCodice.BackColor = System.Drawing.Color.Transparent;
            this.lblCodice.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblCodice.Location = new System.Drawing.Point(780, 80);
            this.lblCodice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCodice.Name = "lblCodice";
            this.lblCodice.Size = new System.Drawing.Size(46, 13);
            this.lblCodice.TabIndex = 10;
            this.lblCodice.Text = "Codice";
            // 
            // tbPosizione
            // 
            this.tbPosizione.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbPosizione.Location = new System.Drawing.Point(965, 40);
            this.tbPosizione.Margin = new System.Windows.Forms.Padding(2);
            this.tbPosizione.Name = "tbPosizione";
            this.tbPosizione.Size = new System.Drawing.Size(150, 23);
            this.tbPosizione.TabIndex = 44;
            this.tbPosizione.TabStop = false;
            this.tbPosizione.TextChanged += new System.EventHandler(this.tbPosizione_TextChanged);
            // 
            // tbCodice
            // 
            this.tbCodice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbCodice.Location = new System.Drawing.Point(785, 95);
            this.tbCodice.Margin = new System.Windows.Forms.Padding(2);
            this.tbCodice.Name = "tbCodice";
            this.tbCodice.Size = new System.Drawing.Size(150, 23);
            this.tbCodice.TabIndex = 8;
            this.tbCodice.TabStop = false;
            this.tbCodice.TextChanged += new System.EventHandler(this.tbCodice_TextChanged);
            // 
            // lblQuantità
            // 
            this.lblQuantità.AutoSize = true;
            this.lblQuantità.BackColor = System.Drawing.Color.Transparent;
            this.lblQuantità.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantità.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblQuantità.Location = new System.Drawing.Point(960, 80);
            this.lblQuantità.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQuantità.Name = "lblQuantità";
            this.lblQuantità.Size = new System.Drawing.Size(55, 13);
            this.lblQuantità.TabIndex = 52;
            this.lblQuantità.Text = "Quantità";
            // 
            // tbQuantità
            // 
            this.tbQuantità.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbQuantità.Location = new System.Drawing.Point(965, 95);
            this.tbQuantità.Margin = new System.Windows.Forms.Padding(2);
            this.tbQuantità.Name = "tbQuantità";
            this.tbQuantità.Size = new System.Drawing.Size(150, 23);
            this.tbQuantità.TabIndex = 53;
            // 
            // cBunitàMisura
            // 
            this.cBunitàMisura.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cBunitàMisura.FormattingEnabled = true;
            this.cBunitàMisura.Location = new System.Drawing.Point(965, 150);
            this.cBunitàMisura.Margin = new System.Windows.Forms.Padding(2);
            this.cBunitàMisura.Name = "cBunitàMisura";
            this.cBunitàMisura.Size = new System.Drawing.Size(150, 24);
            this.cBunitàMisura.TabIndex = 54;
            this.cBunitàMisura.SelectedIndexChanged += new System.EventHandler(this.cBunitàMisura_DropDown);
            // 
            // lblMisura
            // 
            this.lblMisura.AutoSize = true;
            this.lblMisura.BackColor = System.Drawing.Color.Transparent;
            this.lblMisura.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMisura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblMisura.Location = new System.Drawing.Point(960, 135);
            this.lblMisura.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMisura.Name = "lblMisura";
            this.lblMisura.Size = new System.Drawing.Size(44, 13);
            this.lblMisura.TabIndex = 55;
            this.lblMisura.Text = "Misura";
            // 
            // checkBoxRicerca
            // 
            this.checkBoxRicerca.AutoSize = true;
            this.checkBoxRicerca.BackColor = System.Drawing.Color.Transparent;
            this.checkBoxRicerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxRicerca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.checkBoxRicerca.Location = new System.Drawing.Point(19, 400);
            this.checkBoxRicerca.Margin = new System.Windows.Forms.Padding(2);
            this.checkBoxRicerca.Name = "checkBoxRicerca";
            this.checkBoxRicerca.Size = new System.Drawing.Size(80, 20);
            this.checkBoxRicerca.TabIndex = 56;
            this.checkBoxRicerca.Text = "Ricerca";
            this.checkBoxRicerca.UseVisualStyleBackColor = false;
            // 
            // txtDescrizione
            // 
            this.txtDescrizione.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtDescrizione.Location = new System.Drawing.Point(785, 255);
            this.txtDescrizione.Margin = new System.Windows.Forms.Padding(2);
            this.txtDescrizione.Name = "txtDescrizione";
            this.txtDescrizione.Size = new System.Drawing.Size(330, 129);
            this.txtDescrizione.TabIndex = 57;
            this.txtDescrizione.Text = "";
            // 
            // lblDescrizione
            // 
            this.lblDescrizione.AutoSize = true;
            this.lblDescrizione.BackColor = System.Drawing.Color.Transparent;
            this.lblDescrizione.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizione.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblDescrizione.Location = new System.Drawing.Point(780, 240);
            this.lblDescrizione.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescrizione.Name = "lblDescrizione";
            this.lblDescrizione.Size = new System.Drawing.Size(73, 13);
            this.lblDescrizione.TabIndex = 58;
            this.lblDescrizione.Text = "Descrizione";
            // 
            // btnAddObject
            // 
            this.btnAddObject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddObject.Location = new System.Drawing.Point(163, 398);
            this.btnAddObject.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddObject.Name = "btnAddObject";
            this.btnAddObject.Size = new System.Drawing.Size(125, 42);
            this.btnAddObject.TabIndex = 59;
            this.btnAddObject.TabStop = false;
            this.btnAddObject.Text = "Nuovo Oggetto";
            this.btnAddObject.UseVisualStyleBackColor = true;
            this.btnAddObject.Click += new System.EventHandler(this.btnAddObject_Click);
            // 
            // btnDeleteObject
            // 
            this.btnDeleteObject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteObject.Location = new System.Drawing.Point(315, 402);
            this.btnDeleteObject.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDeleteObject.Name = "btnDeleteObject";
            this.btnDeleteObject.Size = new System.Drawing.Size(125, 42);
            this.btnDeleteObject.TabIndex = 60;
            this.btnDeleteObject.TabStop = false;
            this.btnDeleteObject.Text = "Cancella Oggetto";
            this.btnDeleteObject.UseVisualStyleBackColor = true;
            this.btnDeleteObject.Click += new System.EventHandler(this.btnDeleteObject_Click);
            // 
            // btnAddQ
            // 
            this.btnAddQ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddQ.Location = new System.Drawing.Point(483, 402);
            this.btnAddQ.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAddQ.Name = "btnAddQ";
            this.btnAddQ.Size = new System.Drawing.Size(125, 42);
            this.btnAddQ.TabIndex = 61;
            this.btnAddQ.TabStop = false;
            this.btnAddQ.Text = "Aggiungi Quantità Ordinata";
            this.btnAddQ.UseVisualStyleBackColor = true;
            this.btnAddQ.Click += new System.EventHandler(this.btnAddQ_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.Location = new System.Drawing.Point(634, 414);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(125, 42);
            this.btnExcel.TabIndex = 62;
            this.btnExcel.TabStop = false;
            this.btnExcel.Text = "Portale Rifiuti";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // tBFornitore
            // 
            this.tBFornitore.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tBFornitore.Location = new System.Drawing.Point(785, 205);
            this.tBFornitore.Margin = new System.Windows.Forms.Padding(2);
            this.tBFornitore.Name = "tBFornitore";
            this.tBFornitore.Size = new System.Drawing.Size(150, 23);
            this.tBFornitore.TabIndex = 63;
            this.tBFornitore.TabStop = false;
            this.tBFornitore.TextChanged += new System.EventHandler(this.tBFornitore_TextChanged);
            // 
            // tBcodiceFor
            // 
            this.tBcodiceFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tBcodiceFor.Location = new System.Drawing.Point(785, 150);
            this.tBcodiceFor.Margin = new System.Windows.Forms.Padding(2);
            this.tBcodiceFor.Name = "tBcodiceFor";
            this.tBcodiceFor.Size = new System.Drawing.Size(150, 23);
            this.tBcodiceFor.TabIndex = 64;
            this.tBcodiceFor.TabStop = false;
            this.tBcodiceFor.TextChanged += new System.EventHandler(this.tBcodiceFor_TextChanged);
            // 
            // lblCdFornitore
            // 
            this.lblCdFornitore.AutoSize = true;
            this.lblCdFornitore.BackColor = System.Drawing.Color.Transparent;
            this.lblCdFornitore.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblCdFornitore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblCdFornitore.Location = new System.Drawing.Point(780, 135);
            this.lblCdFornitore.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCdFornitore.Name = "lblCdFornitore";
            this.lblCdFornitore.Size = new System.Drawing.Size(100, 13);
            this.lblCdFornitore.TabIndex = 65;
            this.lblCdFornitore.Text = "Codice Fornitore";
            // 
            // lblFornitore
            // 
            this.lblFornitore.AutoSize = true;
            this.lblFornitore.BackColor = System.Drawing.Color.Transparent;
            this.lblFornitore.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblFornitore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.lblFornitore.Location = new System.Drawing.Point(780, 190);
            this.lblFornitore.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFornitore.Name = "lblFornitore";
            this.lblFornitore.Size = new System.Drawing.Size(57, 13);
            this.lblFornitore.TabIndex = 66;
            this.lblFornitore.Text = "Fornitore";
            // 
            // btnChangeMail
            // 
            this.btnChangeMail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeMail.Location = new System.Drawing.Point(783, 631);
            this.btnChangeMail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChangeMail.Name = "btnChangeMail";
            this.btnChangeMail.Size = new System.Drawing.Size(125, 42);
            this.btnChangeMail.TabIndex = 67;
            this.btnChangeMail.TabStop = false;
            this.btnChangeMail.Text = "Cambia e-Mail";
            this.btnChangeMail.UseVisualStyleBackColor = true;
            this.btnChangeMail.Click += new System.EventHandler(this.btnChangeMail_Click);
            // 
            // btnChangeRole
            // 
            this.btnChangeRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeRole.Location = new System.Drawing.Point(945, 631);
            this.btnChangeRole.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChangeRole.Name = "btnChangeRole";
            this.btnChangeRole.Size = new System.Drawing.Size(125, 42);
            this.btnChangeRole.TabIndex = 68;
            this.btnChangeRole.TabStop = false;
            this.btnChangeRole.Text = "Cambia Ruolo";
            this.btnChangeRole.UseVisualStyleBackColor = true;
            this.btnChangeRole.Click += new System.EventHandler(this.btnChangeRole_Click);
            // 
            // btnTransparentCustom1
            // 
            this.btnTransparentCustom1.ColoreSfondo = System.Drawing.Color.White;
            this.btnTransparentCustom1.ColoreTesto = System.Drawing.Color.Black;
            this.btnTransparentCustom1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransparentCustom1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnTransparentCustom1.Immagine = null;
            this.btnTransparentCustom1.Location = new System.Drawing.Point(840, 670);
            this.btnTransparentCustom1.Name = "btnTransparentCustom1";
            this.btnTransparentCustom1.Size = new System.Drawing.Size(210, 130);
            this.btnTransparentCustom1.TabIndex = 80;
            this.btnTransparentCustom1.Testo = "Torna a Magazzino Generale";
            this.btnTransparentCustom1.TestoMultiRiga = true;
            this.btnTransparentCustom1.Text = "btnTransparentCustom1";
            this.btnTransparentCustom1.Click += new System.EventHandler(this.btnTransparentCustom1_Click);
            // 
            // buttonC2
            // 
            this.buttonC2.ColoreSfondo = System.Drawing.Color.White;
            this.buttonC2.ColoreTesto = System.Drawing.Color.Black;
            this.buttonC2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonC2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.buttonC2.Immagine = null;
            this.buttonC2.Location = new System.Drawing.Point(820, 414);
            this.buttonC2.Name = "buttonC2";
            this.buttonC2.Size = new System.Drawing.Size(269, 75);
            this.buttonC2.TabIndex = 79;
            this.buttonC2.Testo = "txt";
            this.buttonC2.Text = "buttonCustom1";
            this.buttonC2.Click += new System.EventHandler(this.buttonC2_Click);
            // 
            // btnCrole
            // 
            this.btnCrole.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCrole.ColoreTesto = System.Drawing.Color.White;
            this.btnCrole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCrole.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCrole.Immagine = null;
            this.btnCrole.Location = new System.Drawing.Point(945, 590);
            this.btnCrole.Name = "btnCrole";
            this.btnCrole.Size = new System.Drawing.Size(169, 69);
            this.btnCrole.TabIndex = 77;
            this.btnCrole.Testo = "Cambia Ruolo";
            this.btnCrole.Click += new System.EventHandler(this.btnCrole_Click);
            // 
            // btnCmail
            // 
            this.btnCmail.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCmail.ColoreTesto = System.Drawing.Color.White;
            this.btnCmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCmail.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCmail.Immagine = null;
            this.btnCmail.Location = new System.Drawing.Point(760, 590);
            this.btnCmail.Name = "btnCmail";
            this.btnCmail.Size = new System.Drawing.Size(169, 69);
            this.btnCmail.TabIndex = 76;
            this.btnCmail.Testo = "Cambia e-Mail";
            this.btnCmail.Click += new System.EventHandler(this.btnCmail_Click);
            // 
            // btnCdeleteUser
            // 
            this.btnCdeleteUser.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCdeleteUser.ColoreTesto = System.Drawing.Color.White;
            this.btnCdeleteUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCdeleteUser.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCdeleteUser.Immagine = null;
            this.btnCdeleteUser.Location = new System.Drawing.Point(945, 510);
            this.btnCdeleteUser.Name = "btnCdeleteUser";
            this.btnCdeleteUser.Size = new System.Drawing.Size(169, 69);
            this.btnCdeleteUser.TabIndex = 75;
            this.btnCdeleteUser.Testo = "Cancella Utente";
            this.btnCdeleteUser.Click += new System.EventHandler(this.btnCdeleteUser_Click);
            // 
            // btnCnewUser
            // 
            this.btnCnewUser.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCnewUser.ColoreTesto = System.Drawing.Color.White;
            this.btnCnewUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCnewUser.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCnewUser.Immagine = null;
            this.btnCnewUser.Location = new System.Drawing.Point(760, 510);
            this.btnCnewUser.Name = "btnCnewUser";
            this.btnCnewUser.Size = new System.Drawing.Size(169, 69);
            this.btnCnewUser.TabIndex = 74;
            this.btnCnewUser.Testo = "Nuovo Utente";
            this.btnCnewUser.Click += new System.EventHandler(this.btnCnewUser_Click);
            // 
            // btnCaddQuantity
            // 
            this.btnCaddQuantity.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCaddQuantity.ColoreTesto = System.Drawing.Color.White;
            this.btnCaddQuantity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCaddQuantity.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCaddQuantity.Immagine = null;
            this.btnCaddQuantity.Location = new System.Drawing.Point(475, 393);
            this.btnCaddQuantity.Name = "btnCaddQuantity";
            this.btnCaddQuantity.Size = new System.Drawing.Size(169, 69);
            this.btnCaddQuantity.TabIndex = 73;
            this.btnCaddQuantity.Testo = "Aggiungi Quantità Ordinata";
            this.btnCaddQuantity.TestoMultiRiga = true;
            this.btnCaddQuantity.Text = "btnTransparentCustom1";
            this.btnCaddQuantity.Click += new System.EventHandler(this.btnCaddQuantity_Click);
            // 
            // btnCexcel
            // 
            this.btnCexcel.ColoreSfondo = System.Drawing.Color.White;
            this.btnCexcel.ColoreTesto = System.Drawing.Color.Black;
            this.btnCexcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCexcel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCexcel.Immagine = null;
            this.btnCexcel.Location = new System.Drawing.Point(660, 393);
            this.btnCexcel.Name = "btnCexcel";
            this.btnCexcel.Size = new System.Drawing.Size(155, 69);
            this.btnCexcel.TabIndex = 72;
            this.btnCexcel.Testo = "Portale Rifiuti";
            this.btnCexcel.Click += new System.EventHandler(this.btnCexcel_Click);
            // 
            // btnCdeleteObj
            // 
            this.btnCdeleteObj.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCdeleteObj.ColoreTesto = System.Drawing.Color.White;
            this.btnCdeleteObj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCdeleteObj.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCdeleteObj.Immagine = null;
            this.btnCdeleteObj.Location = new System.Drawing.Point(290, 393);
            this.btnCdeleteObj.Name = "btnCdeleteObj";
            this.btnCdeleteObj.Size = new System.Drawing.Size(169, 69);
            this.btnCdeleteObj.TabIndex = 70;
            this.btnCdeleteObj.Testo = "Cancella Oggetto";
            this.btnCdeleteObj.Click += new System.EventHandler(this.btnCdeleteObj_Click);
            // 
            // btnCnewObject
            // 
            this.btnCnewObject.ColoreSfondo = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(175)))), ((int)(((byte)(215)))));
            this.btnCnewObject.ColoreTesto = System.Drawing.Color.White;
            this.btnCnewObject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCnewObject.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCnewObject.Immagine = null;
            this.btnCnewObject.Location = new System.Drawing.Point(104, 393);
            this.btnCnewObject.Name = "btnCnewObject";
            this.btnCnewObject.Size = new System.Drawing.Size(169, 69);
            this.btnCnewObject.TabIndex = 69;
            this.btnCnewObject.Testo = "Nuovo Oggetto";
            this.btnCnewObject.Click += new System.EventHandler(this.btnCnewObject_Click);
            // 
            // SuperUserPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(94)))));
            this.ClientSize = new System.Drawing.Size(1136, 825);
            this.Controls.Add(this.btnTransparentCustom1);
            this.Controls.Add(this.buttonC2);
            this.Controls.Add(this.btnCrole);
            this.Controls.Add(this.btnCmail);
            this.Controls.Add(this.btnCdeleteUser);
            this.Controls.Add(this.btnCnewUser);
            this.Controls.Add(this.btnCaddQuantity);
            this.Controls.Add(this.btnCexcel);
            this.Controls.Add(this.btnCdeleteObj);
            this.Controls.Add(this.btnCnewObject);
            this.Controls.Add(this.btnChangeRole);
            this.Controls.Add(this.btnChangeMail);
            this.Controls.Add(this.lblFornitore);
            this.Controls.Add(this.lblCdFornitore);
            this.Controls.Add(this.tBcodiceFor);
            this.Controls.Add(this.tBFornitore);
            this.Controls.Add(this.btnExcel);
            this.Controls.Add(this.btnAddQ);
            this.Controls.Add(this.btnDeleteObject);
            this.Controls.Add(this.btnAddObject);
            this.Controls.Add(this.lblDescrizione);
            this.Controls.Add(this.txtDescrizione);
            this.Controls.Add(this.checkBoxRicerca);
            this.Controls.Add(this.lblMisura);
            this.Controls.Add(this.cBunitàMisura);
            this.Controls.Add(this.tbQuantità);
            this.Controls.Add(this.lblQuantità);
            this.Controls.Add(this.tbCodice);
            this.Controls.Add(this.tbPosizione);
            this.Controls.Add(this.lblCodice);
            this.Controls.Add(this.lblPosizione);
            this.Controls.Add(this.lblOggetti);
            this.Controls.Add(this.tbOggetto);
            this.Controls.Add(this.dGvProdotti);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BacKtoMagG);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblShowUSR);
            this.Controls.Add(this.tbNominativo);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.tbUser);
            this.Controls.Add(this.lblObject);
            this.Controls.Add(this.labelMagazzino);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.dGvDataBase);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(1152, 864);
            this.Name = "SuperUserPage";
            this.Text = "SuperUserView";
            ((System.ComponentModel.ISupportInitialize)(this.dGvDataBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGvProdotti)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGvDataBase;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Label labelMagazzino;
        private System.Windows.Forms.Label lblObject;
        private System.Windows.Forms.TextBox tbUser;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox tbNominativo;
        private System.Windows.Forms.Label lblShowUSR;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button BacKtoMagG;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dGvProdotti;
        private System.Windows.Forms.TextBox tbOggetto;
        private System.Windows.Forms.Label lblOggetti;
        private System.Windows.Forms.Label lblCodice;
        private System.Windows.Forms.TextBox tbPosizione;
        private System.Windows.Forms.TextBox tbCodice;
        private System.Windows.Forms.Label lblPosizione;
        private System.Windows.Forms.Label lblQuantità;
        private System.Windows.Forms.TextBox tbQuantità;
        private System.Windows.Forms.ComboBox cBunitàMisura;
        private System.Windows.Forms.Label lblMisura;
        private System.Windows.Forms.CheckBox checkBoxRicerca;
        private System.Windows.Forms.RichTextBox txtDescrizione;
        private System.Windows.Forms.Label lblDescrizione;
        private System.Windows.Forms.Button btnAddObject;
        private System.Windows.Forms.Button btnDeleteObject;
        private System.Windows.Forms.Button btnAddQ;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.TextBox tBFornitore;
        private System.Windows.Forms.TextBox tBcodiceFor;
        private System.Windows.Forms.Label lblCdFornitore;
        private System.Windows.Forms.Label lblFornitore;
        private System.Windows.Forms.Button btnChangeMail;
        private System.Windows.Forms.Button btnChangeRole;
        private Software_DieAttach.ButtonCustom btnCnewObject;
        private Software_DieAttach.ButtonCustom btnCdeleteObj;
        private Software_DieAttach.ButtonCustom btnCexcel;
        private Software_DieAttach.BtnTransparentCustom btnCaddQuantity;
        private Software_DieAttach.ButtonCustom btnCnewUser;
        private Software_DieAttach.ButtonCustom btnCdeleteUser;
        private Software_DieAttach.ButtonCustom btnCmail;
        private Software_DieAttach.ButtonCustom btnCrole;
        private Software_DieAttach.ButtonCustom buttonC2;
        private Software_DieAttach.BtnTransparentCustom btnTransparentCustom1;
    }
}