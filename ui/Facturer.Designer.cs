namespace CabineAvocat.ui
{
    partial class Facturer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Facturer));
            this.label1 = new System.Windows.Forms.Label();
            this.montant_txt = new System.Windows.Forms.TextBox();
            this.payement_radio = new System.Windows.Forms.RadioButton();
            this.tableau = new System.Windows.Forms.DataGridView();
            this.valider_txt = new System.Windows.Forms.Button();
            this.annulee_btn = new System.Windows.Forms.Button();
            this.recherche_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.accueil_btn = new System.Windows.Forms.Button();
            this.gestion_audience_btn = new System.Windows.Forms.Button();
            this.utilisateur_connecter_txt = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.gestion_facture_btn = new System.Windows.Forms.Button();
            this.payement_btn = new System.Windows.Forms.Button();
            this.gestion_client_btn = new System.Windows.Forms.Button();
            this.gestion_document_btn = new System.Windows.Forms.Button();
            this.gestion_dossier_btn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(263, 265);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Montant";
            // 
            // montant_txt
            // 
            this.montant_txt.Location = new System.Drawing.Point(350, 262);
            this.montant_txt.Name = "montant_txt";
            this.montant_txt.Size = new System.Drawing.Size(303, 26);
            this.montant_txt.TabIndex = 1;
            // 
            // payement_radio
            // 
            this.payement_radio.AutoSize = true;
            this.payement_radio.Location = new System.Drawing.Point(495, 326);
            this.payement_radio.Name = "payement_radio";
            this.payement_radio.Size = new System.Drawing.Size(58, 24);
            this.payement_radio.TabIndex = 3;
            this.payement_radio.TabStop = true;
            this.payement_radio.Text = "Oui";
            this.payement_radio.UseVisualStyleBackColor = true;
            // 
            // tableau
            // 
            this.tableau.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableau.Location = new System.Drawing.Point(842, 262);
            this.tableau.Name = "tableau";
            this.tableau.RowHeadersWidth = 62;
            this.tableau.RowTemplate.Height = 28;
            this.tableau.Size = new System.Drawing.Size(1033, 722);
            this.tableau.TabIndex = 4;
            this.tableau.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableau_CellContentClick);
            // 
            // valider_txt
            // 
            this.valider_txt.BackColor = System.Drawing.Color.Lime;
            this.valider_txt.Location = new System.Drawing.Point(300, 377);
            this.valider_txt.Name = "valider_txt";
            this.valider_txt.Size = new System.Drawing.Size(156, 55);
            this.valider_txt.TabIndex = 5;
            this.valider_txt.Text = "Valider";
            this.valider_txt.UseVisualStyleBackColor = false;
            this.valider_txt.Click += new System.EventHandler(this.valider_txt_Click);
            // 
            // annulee_btn
            // 
            this.annulee_btn.BackColor = System.Drawing.Color.Red;
            this.annulee_btn.Location = new System.Drawing.Point(478, 377);
            this.annulee_btn.Name = "annulee_btn";
            this.annulee_btn.Size = new System.Drawing.Size(156, 55);
            this.annulee_btn.TabIndex = 6;
            this.annulee_btn.Text = "Annuler";
            this.annulee_btn.UseVisualStyleBackColor = false;
            this.annulee_btn.Click += new System.EventHandler(this.annulee_btn_Click);
            // 
            // recherche_txt
            // 
            this.recherche_txt.Location = new System.Drawing.Point(935, 218);
            this.recherche_txt.Name = "recherche_txt";
            this.recherche_txt.Size = new System.Drawing.Size(940, 26);
            this.recherche_txt.TabIndex = 8;
            this.recherche_txt.TextChanged += new System.EventHandler(this.recherche_txt_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(838, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Recherche";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.Controls.Add(this.accueil_btn);
            this.panel1.Controls.Add(this.gestion_audience_btn);
            this.panel1.Controls.Add(this.utilisateur_connecter_txt);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.gestion_facture_btn);
            this.panel1.Controls.Add(this.payement_btn);
            this.panel1.Controls.Add(this.gestion_client_btn);
            this.panel1.Controls.Add(this.gestion_document_btn);
            this.panel1.Controls.Add(this.gestion_dossier_btn);
            this.panel1.Location = new System.Drawing.Point(-2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(212, 1038);
            this.panel1.TabIndex = 13;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(15, 168);
            this.accueil_btn.Name = "accueil_btn";
            this.accueil_btn.Size = new System.Drawing.Size(176, 38);
            this.accueil_btn.TabIndex = 22;
            this.accueil_btn.Text = "🏠      Accueil";
            this.accueil_btn.UseVisualStyleBackColor = false;
            this.accueil_btn.Click += new System.EventHandler(this.accueil_btn_Click);
            // 
            // gestion_audience_btn
            // 
            this.gestion_audience_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_audience_btn.Location = new System.Drawing.Point(16, 527);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 8;
            this.gestion_audience_btn.Text = "🧑‍🏭     Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click);
            // 
            // utilisateur_connecter_txt
            // 
            this.utilisateur_connecter_txt.AutoSize = true;
            this.utilisateur_connecter_txt.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.utilisateur_connecter_txt.Location = new System.Drawing.Point(59, 22);
            this.utilisateur_connecter_txt.Name = "utilisateur_connecter_txt";
            this.utilisateur_connecter_txt.Size = new System.Drawing.Size(131, 20);
            this.utilisateur_connecter_txt.TabIndex = 7;
            this.utilisateur_connecter_txt.Text = "Hachimou Akram";
            this.utilisateur_connecter_txt.Click += new System.EventHandler(this.utilisateur_connecter_txt_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button1.Location = new System.Drawing.Point(9, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(35, 38);
            this.button1.TabIndex = 6;
            this.button1.Text = "👤";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_facture_btn.Location = new System.Drawing.Point(16, 469);
            this.gestion_facture_btn.Name = "gestion_facture_btn";
            this.gestion_facture_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_facture_btn.TabIndex = 5;
            this.gestion_facture_btn.Text = "💵       Facture";
            this.gestion_facture_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_facture_btn.UseVisualStyleBackColor = false;
            this.gestion_facture_btn.Click += new System.EventHandler(this.gestion_facture_btn_Click);
            // 
            // payement_btn
            // 
            this.payement_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.payement_btn.Location = new System.Drawing.Point(15, 407);
            this.payement_btn.Name = "payement_btn";
            this.payement_btn.Size = new System.Drawing.Size(176, 38);
            this.payement_btn.TabIndex = 4;
            this.payement_btn.Text = "💳    Paiement";
            this.payement_btn.UseVisualStyleBackColor = false;
            this.payement_btn.Click += new System.EventHandler(this.payement_btn_Click);
            // 
            // gestion_client_btn
            // 
            this.gestion_client_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_client_btn.Location = new System.Drawing.Point(16, 228);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 3;
            this.gestion_client_btn.Text = "👥        Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click);
            // 
            // gestion_document_btn
            // 
            this.gestion_document_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_document_btn.Location = new System.Drawing.Point(14, 347);
            this.gestion_document_btn.Name = "gestion_document_btn";
            this.gestion_document_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_document_btn.TabIndex = 2;
            this.gestion_document_btn.Text = "🧾  Document";
            this.gestion_document_btn.UseVisualStyleBackColor = false;
            this.gestion_document_btn.Click += new System.EventHandler(this.gestion_document_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(16, 288);
            this.gestion_dossier_btn.Name = "gestion_dossier_btn";
            this.gestion_dossier_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_dossier_btn.TabIndex = 1;
            this.gestion_dossier_btn.Text = "📁      Dossier";
            this.gestion_dossier_btn.UseVisualStyleBackColor = false;
            this.gestion_dossier_btn.Click += new System.EventHandler(this.gestion_dossier_btn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(263, 330);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Vous payer maintenant";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel2.Controls.Add(this.label13);
            this.panel2.Location = new System.Drawing.Point(209, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1714, 111);
            this.panel2.TabIndex = 33;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(183, 22);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1269, 54);
            this.label13.TabIndex = 0;
            this.label13.Text = "GESTION DE FACTURATION (FACTURER LES DOSSIER ICI)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(896, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(931, 64);
            this.label4.TabIndex = 38;
            this.label4.Text = "LISTE DES DOSSIER NON FACTURER";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(216, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(581, 49);
            this.label5.TabIndex = 39;
            this.label5.Text = "SAISIRE LE MONTANT (FCFA)";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(216, 585);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(627, 427);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 40;
            this.pictureBox2.TabStop = false;
            // 
            // Facturer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1924, 998);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.recherche_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.annulee_btn);
            this.Controls.Add(this.valider_txt);
            this.Controls.Add(this.tableau);
            this.Controls.Add(this.payement_radio);
            this.Controls.Add(this.montant_txt);
            this.Controls.Add(this.label1);
            this.Name = "Facturer";
            this.Text = "Payement";
            this.Load += new System.EventHandler(this.Facturer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox montant_txt;
        private System.Windows.Forms.RadioButton payement_radio;
        private System.Windows.Forms.DataGridView tableau;
        private System.Windows.Forms.Button valider_txt;
        private System.Windows.Forms.Button annulee_btn;
        private System.Windows.Forms.TextBox recherche_txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label utilisateur_connecter_txt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button gestion_facture_btn;
        private System.Windows.Forms.Button payement_btn;
        private System.Windows.Forms.Button gestion_client_btn;
        private System.Windows.Forms.Button gestion_document_btn;
        private System.Windows.Forms.Button gestion_dossier_btn;
        private System.Windows.Forms.Button gestion_audience_btn;
        private System.Windows.Forms.Button accueil_btn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}