namespace CabineAvocat.ui
{
    partial class GestionDossier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionDossier));
            this.tableClient = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.nom_client_txt = new System.Windows.Forms.TextBox();
            this.prenom_client_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.adresse_client_txt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.telephone_client_txt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.email_txt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.type_client_cbx = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.statut_cbx = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.titre_txt = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.typeaffaire_cbx = new System.Windows.Forms.ComboBox();
            this.valider_btn = new System.Windows.Forms.Button();
            this.annuler_btn = new System.Windows.Forms.Button();
            this.recherche_txt = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.accueil_btn = new System.Windows.Forms.Button();
            this.gestion_audience_btn = new System.Windows.Forms.Button();
            this.gestion_facture_btn = new System.Windows.Forms.Button();
            this.payement_btn = new System.Windows.Forms.Button();
            this.gestion_client_btn = new System.Windows.Forms.Button();
            this.gestion_document_btn = new System.Windows.Forms.Button();
            this.gestion_dossier_btn = new System.Windows.Forms.Button();
            this.utilisateur_connecter_txt = new System.Windows.Forms.Label();
            this.profil_btn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.tableClient)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tableClient
            // 
            this.tableClient.AllowUserToOrderColumns = true;
            this.tableClient.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableClient.Location = new System.Drawing.Point(866, 202);
            this.tableClient.Name = "tableClient";
            this.tableClient.RowHeadersWidth = 62;
            this.tableClient.RowTemplate.Height = 28;
            this.tableClient.Size = new System.Drawing.Size(1024, 778);
            this.tableClient.TabIndex = 0;
            this.tableClient.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableClient_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(240, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nom Client";
            // 
            // nom_client_txt
            // 
            this.nom_client_txt.Location = new System.Drawing.Point(244, 206);
            this.nom_client_txt.Name = "nom_client_txt";
            this.nom_client_txt.Size = new System.Drawing.Size(266, 26);
            this.nom_client_txt.TabIndex = 2;
            // 
            // prenom_client_txt
            // 
            this.prenom_client_txt.Location = new System.Drawing.Point(530, 205);
            this.prenom_client_txt.Name = "prenom_client_txt";
            this.prenom_client_txt.Size = new System.Drawing.Size(285, 26);
            this.prenom_client_txt.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(526, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Prenom Client";
            // 
            // adresse_client_txt
            // 
            this.adresse_client_txt.Location = new System.Drawing.Point(244, 343);
            this.adresse_client_txt.Name = "adresse_client_txt";
            this.adresse_client_txt.Size = new System.Drawing.Size(266, 26);
            this.adresse_client_txt.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(240, 320);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Adresse Client";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(526, 315);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "Type  Client";
            // 
            // telephone_client_txt
            // 
            this.telephone_client_txt.Location = new System.Drawing.Point(530, 275);
            this.telephone_client_txt.Name = "telephone_client_txt";
            this.telephone_client_txt.Size = new System.Drawing.Size(285, 26);
            this.telephone_client_txt.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(526, 252);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Telephone Client";
            // 
            // email_txt
            // 
            this.email_txt.Location = new System.Drawing.Point(242, 276);
            this.email_txt.Name = "email_txt";
            this.email_txt.Size = new System.Drawing.Size(268, 26);
            this.email_txt.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(240, 253);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 20);
            this.label6.TabIndex = 7;
            this.label6.Text = "Email Client";
            // 
            // type_client_cbx
            // 
            this.type_client_cbx.FormattingEnabled = true;
            this.type_client_cbx.Location = new System.Drawing.Point(530, 343);
            this.type_client_cbx.Name = "type_client_cbx";
            this.type_client_cbx.Size = new System.Drawing.Size(285, 28);
            this.type_client_cbx.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(324, 144);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(377, 22);
            this.label7.TabIndex = 13;
            this.label7.Text = "Saisir un client si c est un nouveau client";
            // 
            // statut_cbx
            // 
            this.statut_cbx.FormattingEnabled = true;
            this.statut_cbx.Location = new System.Drawing.Point(253, 519);
            this.statut_cbx.Name = "statut_cbx";
            this.statut_cbx.Size = new System.Drawing.Size(257, 28);
            this.statut_cbx.TabIndex = 19;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(249, 496);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 20);
            this.label8.TabIndex = 18;
            this.label8.Text = "Statut";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(526, 429);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 20);
            this.label9.TabIndex = 16;
            this.label9.Text = "Type à faire";
            // 
            // titre_txt
            // 
            this.titre_txt.Location = new System.Drawing.Point(253, 454);
            this.titre_txt.Name = "titre_txt";
            this.titre_txt.Size = new System.Drawing.Size(257, 26);
            this.titre_txt.TabIndex = 15;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(249, 429);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(40, 20);
            this.label10.TabIndex = 14;
            this.label10.Text = "Titre";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label11.Location = new System.Drawing.Point(349, 388);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(314, 22);
            this.label11.TabIndex = 20;
            this.label11.Text = "Saisire les information de dossier ";
            // 
            // typeaffaire_cbx
            // 
            this.typeaffaire_cbx.FormattingEnabled = true;
            this.typeaffaire_cbx.Location = new System.Drawing.Point(530, 454);
            this.typeaffaire_cbx.Name = "typeaffaire_cbx";
            this.typeaffaire_cbx.Size = new System.Drawing.Size(274, 28);
            this.typeaffaire_cbx.TabIndex = 21;
            // 
            // valider_btn
            // 
            this.valider_btn.BackColor = System.Drawing.Color.Chartreuse;
            this.valider_btn.Location = new System.Drawing.Point(298, 565);
            this.valider_btn.Name = "valider_btn";
            this.valider_btn.Size = new System.Drawing.Size(168, 52);
            this.valider_btn.TabIndex = 22;
            this.valider_btn.Text = "Valider";
            this.valider_btn.UseVisualStyleBackColor = false;
            this.valider_btn.Click += new System.EventHandler(this.valider_btn_Click);
            // 
            // annuler_btn
            // 
            this.annuler_btn.BackColor = System.Drawing.Color.Red;
            this.annuler_btn.Location = new System.Drawing.Point(545, 565);
            this.annuler_btn.Name = "annuler_btn";
            this.annuler_btn.Size = new System.Drawing.Size(168, 52);
            this.annuler_btn.TabIndex = 23;
            this.annuler_btn.Text = "Annuler";
            this.annuler_btn.UseVisualStyleBackColor = false;
            this.annuler_btn.Click += new System.EventHandler(this.annuler_btn_Click);
            // 
            // recherche_txt
            // 
            this.recherche_txt.Location = new System.Drawing.Point(1016, 154);
            this.recherche_txt.Name = "recherche_txt";
            this.recherche_txt.Size = new System.Drawing.Size(861, 26);
            this.recherche_txt.TabIndex = 25;
            this.recherche_txt.TextChanged += new System.EventHandler(this.recherche_txt_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(867, 160);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 20);
            this.label12.TabIndex = 24;
            this.label12.Text = "Recherche Client";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.Controls.Add(this.accueil_btn);
            this.panel1.Controls.Add(this.gestion_audience_btn);
            this.panel1.Controls.Add(this.gestion_facture_btn);
            this.panel1.Controls.Add(this.payement_btn);
            this.panel1.Controls.Add(this.gestion_client_btn);
            this.panel1.Controls.Add(this.gestion_document_btn);
            this.panel1.Controls.Add(this.gestion_dossier_btn);
            this.panel1.Controls.Add(this.utilisateur_connecter_txt);
            this.panel1.Controls.Add(this.profil_btn);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(209, 1033);
            this.panel1.TabIndex = 26;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(15, 164);
            this.accueil_btn.Name = "accueil_btn";
            this.accueil_btn.Size = new System.Drawing.Size(176, 38);
            this.accueil_btn.TabIndex = 23;
            this.accueil_btn.Text = "🏠      Accueil";
            this.accueil_btn.UseVisualStyleBackColor = false;
            this.accueil_btn.Click += new System.EventHandler(this.accueil_btn_Click);
            // 
            // gestion_audience_btn
            // 
            this.gestion_audience_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_audience_btn.Location = new System.Drawing.Point(14, 545);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 15;
            this.gestion_audience_btn.Text = "🧑‍🏭      Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click_1);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_facture_btn.Location = new System.Drawing.Point(14, 485);
            this.gestion_facture_btn.Name = "gestion_facture_btn";
            this.gestion_facture_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_facture_btn.TabIndex = 14;
            this.gestion_facture_btn.Text = "💵        Facture";
            this.gestion_facture_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_facture_btn.UseVisualStyleBackColor = false;
            this.gestion_facture_btn.Click += new System.EventHandler(this.gestion_facture_btn_Click_1);
            // 
            // payement_btn
            // 
            this.payement_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.payement_btn.Location = new System.Drawing.Point(14, 423);
            this.payement_btn.Name = "payement_btn";
            this.payement_btn.Size = new System.Drawing.Size(176, 38);
            this.payement_btn.TabIndex = 13;
            this.payement_btn.Text = "💳    Paiement";
            this.payement_btn.UseVisualStyleBackColor = false;
            this.payement_btn.Click += new System.EventHandler(this.payement_btn_Click_1);
            // 
            // gestion_client_btn
            // 
            this.gestion_client_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_client_btn.Location = new System.Drawing.Point(15, 227);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 12;
            this.gestion_client_btn.Text = "👥         Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click_1);
            // 
            // gestion_document_btn
            // 
            this.gestion_document_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_document_btn.Location = new System.Drawing.Point(14, 357);
            this.gestion_document_btn.Name = "gestion_document_btn";
            this.gestion_document_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_document_btn.TabIndex = 11;
            this.gestion_document_btn.Text = "🧾  Document";
            this.gestion_document_btn.UseVisualStyleBackColor = false;
            this.gestion_document_btn.Click += new System.EventHandler(this.gestion_document_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(15, 292);
            this.gestion_dossier_btn.Name = "gestion_dossier_btn";
            this.gestion_dossier_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_dossier_btn.TabIndex = 10;
            this.gestion_dossier_btn.Text = "📁       Dossier";
            this.gestion_dossier_btn.UseVisualStyleBackColor = false;
            this.gestion_dossier_btn.Click += new System.EventHandler(this.gestion_dossier_btn_Click_1);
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
            // profil_btn
            // 
            this.profil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.profil_btn.Location = new System.Drawing.Point(9, 13);
            this.profil_btn.Name = "profil_btn";
            this.profil_btn.Size = new System.Drawing.Size(35, 38);
            this.profil_btn.TabIndex = 6;
            this.profil_btn.Text = "👤";
            this.profil_btn.UseVisualStyleBackColor = false;
            this.profil_btn.Click += new System.EventHandler(this.profil_btn_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel2.Controls.Add(this.label13);
            this.panel2.Location = new System.Drawing.Point(208, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1714, 111);
            this.panel2.TabIndex = 27;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(217, 31);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1296, 54);
            this.label13.TabIndex = 0;
            this.label13.Text = "GESTION DES DOSSIER DES CLIENT (NOUVEAU OU ANCIEN)";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(215, 618);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(645, 427);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 34;
            this.pictureBox2.TabStop = false;
            // 
            // GestionDossier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1914, 1007);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.recherche_txt);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.annuler_btn);
            this.Controls.Add(this.valider_btn);
            this.Controls.Add(this.typeaffaire_cbx);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.statut_cbx);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.titre_txt);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.type_client_cbx);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.telephone_client_txt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.email_txt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.adresse_client_txt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.prenom_client_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nom_client_txt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tableClient);
            this.Name = "GestionDossier";
            this.Text = "GestionDossier";
            ((System.ComponentModel.ISupportInitialize)(this.tableClient)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView tableClient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox nom_client_txt;
        private System.Windows.Forms.TextBox prenom_client_txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox adresse_client_txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox telephone_client_txt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox email_txt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox type_client_cbx;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox statut_cbx;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox titre_txt;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox typeaffaire_cbx;
        private System.Windows.Forms.Button valider_btn;
        private System.Windows.Forms.Button annuler_btn;
        private System.Windows.Forms.TextBox recherche_txt;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label utilisateur_connecter_txt;
        private System.Windows.Forms.Button profil_btn;
        private System.Windows.Forms.Button gestion_audience_btn;
        private System.Windows.Forms.Button gestion_facture_btn;
        private System.Windows.Forms.Button payement_btn;
        private System.Windows.Forms.Button gestion_client_btn;
        private System.Windows.Forms.Button gestion_document_btn;
        private System.Windows.Forms.Button gestion_dossier_btn;
        private System.Windows.Forms.Button accueil_btn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}