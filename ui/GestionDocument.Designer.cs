namespace CabineAvocat.ui
{
    partial class GestionDocument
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionDocument));
            this.label1 = new System.Windows.Forms.Label();
            this.nom_fichier_txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.type_document_cbx = new System.Windows.Forms.ComboBox();
            this.fichier_txt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.televersser_btn = new System.Windows.Forms.Button();
            this.tableau = new System.Windows.Forms.DataGridView();
            this.recherch_txt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.valider_btn = new System.Windows.Forms.Button();
            this.anniler_btn = new System.Windows.Forms.Button();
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
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(306, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nom du fichier";
            // 
            // nom_fichier_txt
            // 
            this.nom_fichier_txt.Location = new System.Drawing.Point(310, 260);
            this.nom_fichier_txt.Name = "nom_fichier_txt";
            this.nom_fichier_txt.Size = new System.Drawing.Size(391, 26);
            this.nom_fichier_txt.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(306, 312);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Type de document";
            // 
            // type_document_cbx
            // 
            this.type_document_cbx.FormattingEnabled = true;
            this.type_document_cbx.Location = new System.Drawing.Point(310, 335);
            this.type_document_cbx.Name = "type_document_cbx";
            this.type_document_cbx.Size = new System.Drawing.Size(391, 28);
            this.type_document_cbx.TabIndex = 3;
            // 
            // fichier_txt
            // 
            this.fichier_txt.Location = new System.Drawing.Point(310, 409);
            this.fichier_txt.Name = "fichier_txt";
            this.fichier_txt.Size = new System.Drawing.Size(241, 26);
            this.fichier_txt.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(307, 386);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Fichier";
            // 
            // televersser_btn
            // 
            this.televersser_btn.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.televersser_btn.Location = new System.Drawing.Point(577, 406);
            this.televersser_btn.Name = "televersser_btn";
            this.televersser_btn.Size = new System.Drawing.Size(124, 33);
            this.televersser_btn.TabIndex = 6;
            this.televersser_btn.Text = "+ Televerser";
            this.televersser_btn.UseVisualStyleBackColor = false;
            this.televersser_btn.Click += new System.EventHandler(this.televersser_btn_Click);
            // 
            // tableau
            // 
            this.tableau.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableau.Location = new System.Drawing.Point(831, 260);
            this.tableau.Name = "tableau";
            this.tableau.RowHeadersWidth = 62;
            this.tableau.RowTemplate.Height = 28;
            this.tableau.Size = new System.Drawing.Size(1052, 683);
            this.tableau.TabIndex = 7;
            this.tableau.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableau_CellContentClick);
            // 
            // recherch_txt
            // 
            this.recherch_txt.Location = new System.Drawing.Point(942, 216);
            this.recherch_txt.Name = "recherch_txt";
            this.recherch_txt.Size = new System.Drawing.Size(926, 26);
            this.recherch_txt.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(826, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Recherche";
            // 
            // valider_btn
            // 
            this.valider_btn.BackColor = System.Drawing.Color.LawnGreen;
            this.valider_btn.Location = new System.Drawing.Point(357, 474);
            this.valider_btn.Name = "valider_btn";
            this.valider_btn.Size = new System.Drawing.Size(133, 56);
            this.valider_btn.TabIndex = 10;
            this.valider_btn.Text = "Valider";
            this.valider_btn.UseVisualStyleBackColor = false;
            this.valider_btn.Click += new System.EventHandler(this.valider_btn_Click);
            // 
            // anniler_btn
            // 
            this.anniler_btn.BackColor = System.Drawing.Color.Red;
            this.anniler_btn.Location = new System.Drawing.Point(496, 474);
            this.anniler_btn.Name = "anniler_btn";
            this.anniler_btn.Size = new System.Drawing.Size(133, 56);
            this.anniler_btn.TabIndex = 11;
            this.anniler_btn.Text = "Annuler";
            this.anniler_btn.UseVisualStyleBackColor = false;
            this.anniler_btn.Click += new System.EventHandler(this.anniler_btn_Click);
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
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(209, 1011);
            this.panel1.TabIndex = 12;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(14, 176);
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
            this.gestion_audience_btn.Location = new System.Drawing.Point(15, 546);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 15;
            this.gestion_audience_btn.Text = "🧑‍🏭     Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click_1);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_facture_btn.Location = new System.Drawing.Point(15, 488);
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
            this.payement_btn.Location = new System.Drawing.Point(15, 431);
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
            this.gestion_client_btn.Location = new System.Drawing.Point(15, 244);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 12;
            this.gestion_client_btn.Text = "👥          Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click_1);
            // 
            // gestion_document_btn
            // 
            this.gestion_document_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_document_btn.Location = new System.Drawing.Point(14, 370);
            this.gestion_document_btn.Name = "gestion_document_btn";
            this.gestion_document_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_document_btn.TabIndex = 11;
            this.gestion_document_btn.Text = "🧾  Document";
            this.gestion_document_btn.UseVisualStyleBackColor = false;
            this.gestion_document_btn.Click += new System.EventHandler(this.gestion_document_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(15, 305);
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
            this.panel2.TabIndex = 30;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(38, 21);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1576, 54);
            this.label13.TabIndex = 0;
            this.label13.Text = "GESTION DES DOCUMENT (AJOUTER DES DOCUMENT DANS UN DOSSIER)";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(215, 545);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(610, 427);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 34;
            this.pictureBox2.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1131, 136);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(515, 64);
            this.label7.TabIndex = 43;
            this.label7.Text = "LISTE DES DOSSIER";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(282, 168);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(471, 44);
            this.label8.TabIndex = 45;
            this.label8.Text = "AJOUTER UN DOCUMENT";
            // 
            // GestionDocument
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1912, 999);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.anniler_btn);
            this.Controls.Add(this.valider_btn);
            this.Controls.Add(this.recherch_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tableau);
            this.Controls.Add(this.televersser_btn);
            this.Controls.Add(this.fichier_txt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.type_document_cbx);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nom_fichier_txt);
            this.Controls.Add(this.label1);
            this.Name = "GestionDocument";
            this.Text = "GestionDocument";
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
        private System.Windows.Forms.TextBox nom_fichier_txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox type_document_cbx;
        private System.Windows.Forms.TextBox fichier_txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button televersser_btn;
        private System.Windows.Forms.DataGridView tableau;
        private System.Windows.Forms.TextBox recherch_txt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button valider_btn;
        private System.Windows.Forms.Button anniler_btn;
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
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}