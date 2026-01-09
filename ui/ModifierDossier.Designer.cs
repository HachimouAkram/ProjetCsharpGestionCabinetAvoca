namespace CabineAvocat.ui
{
    partial class ModifierDossier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModifierDossier));
            this.gestion_audience_btn = new System.Windows.Forms.Button();
            this.gestion_facture_btn = new System.Windows.Forms.Button();
            this.payement_btn = new System.Windows.Forms.Button();
            this.gestion_client_btn = new System.Windows.Forms.Button();
            this.gestion_document_btn = new System.Windows.Forms.Button();
            this.gestion_dossier_btn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.accueil_btn = new System.Windows.Forms.Button();
            this.utilisateur_connecter_txt = new System.Windows.Forms.Label();
            this.profil_btn = new System.Windows.Forms.Button();
            this.tableau = new System.Windows.Forms.DataGridView();
            this.modifier_btn = new System.Windows.Forms.Button();
            this.annuler_btn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.statut_cbx = new System.Windows.Forms.ComboBox();
            this.typeafaire_cbx = new System.Windows.Forms.ComboBox();
            this.titre_txt = new System.Windows.Forms.TextBox();
            this.recherche_txt = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // gestion_audience_btn
            // 
            this.gestion_audience_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_audience_btn.Location = new System.Drawing.Point(14, 544);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 15;
            this.gestion_audience_btn.Text = "🧑‍🏭 Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_facture_btn.Location = new System.Drawing.Point(15, 490);
            this.gestion_facture_btn.Name = "gestion_facture_btn";
            this.gestion_facture_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_facture_btn.TabIndex = 14;
            this.gestion_facture_btn.Text = "💵    Facture";
            this.gestion_facture_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_facture_btn.UseVisualStyleBackColor = false;
            this.gestion_facture_btn.Click += new System.EventHandler(this.gestion_facture_btn_Click);
            // 
            // payement_btn
            // 
            this.payement_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.payement_btn.Location = new System.Drawing.Point(16, 431);
            this.payement_btn.Name = "payement_btn";
            this.payement_btn.Size = new System.Drawing.Size(176, 38);
            this.payement_btn.TabIndex = 13;
            this.payement_btn.Text = "💳  Paiement";
            this.payement_btn.UseVisualStyleBackColor = false;
            this.payement_btn.Click += new System.EventHandler(this.payement_btn_Click);
            // 
            // gestion_client_btn
            // 
            this.gestion_client_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_client_btn.Location = new System.Drawing.Point(16, 236);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 12;
            this.gestion_client_btn.Text = "👥         Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click);
            // 
            // gestion_document_btn
            // 
            this.gestion_document_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_document_btn.Location = new System.Drawing.Point(14, 367);
            this.gestion_document_btn.Name = "gestion_document_btn";
            this.gestion_document_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_document_btn.TabIndex = 11;
            this.gestion_document_btn.Text = "🧾 Document";
            this.gestion_document_btn.UseVisualStyleBackColor = false;
            this.gestion_document_btn.Click += new System.EventHandler(this.gestion_document_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(15, 300);
            this.gestion_dossier_btn.Name = "gestion_dossier_btn";
            this.gestion_dossier_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_dossier_btn.TabIndex = 10;
            this.gestion_dossier_btn.Text = "📁      Dossier";
            this.gestion_dossier_btn.UseVisualStyleBackColor = false;
            this.gestion_dossier_btn.Click += new System.EventHandler(this.gestion_dossier_btn_Click);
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
            this.panel1.TabIndex = 15;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(15, 171);
            this.accueil_btn.Name = "accueil_btn";
            this.accueil_btn.Size = new System.Drawing.Size(176, 38);
            this.accueil_btn.TabIndex = 23;
            this.accueil_btn.Text = "🏠      Accueil";
            this.accueil_btn.UseVisualStyleBackColor = false;
            this.accueil_btn.Click += new System.EventHandler(this.accueil_btn_Click);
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
            // tableau
            // 
            this.tableau.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableau.Location = new System.Drawing.Point(871, 267);
            this.tableau.Name = "tableau";
            this.tableau.RowHeadersWidth = 62;
            this.tableau.RowTemplate.Height = 28;
            this.tableau.Size = new System.Drawing.Size(1030, 682);
            this.tableau.TabIndex = 16;
            // 
            // modifier_btn
            // 
            this.modifier_btn.BackColor = System.Drawing.Color.DarkOrange;
            this.modifier_btn.Location = new System.Drawing.Point(327, 484);
            this.modifier_btn.Name = "modifier_btn";
            this.modifier_btn.Size = new System.Drawing.Size(174, 59);
            this.modifier_btn.TabIndex = 17;
            this.modifier_btn.Text = "Modifier";
            this.modifier_btn.UseVisualStyleBackColor = false;
            this.modifier_btn.Click += new System.EventHandler(this.modifier_btn_Click);
            // 
            // annuler_btn
            // 
            this.annuler_btn.BackColor = System.Drawing.Color.Red;
            this.annuler_btn.Location = new System.Drawing.Point(505, 484);
            this.annuler_btn.Name = "annuler_btn";
            this.annuler_btn.Size = new System.Drawing.Size(174, 59);
            this.annuler_btn.TabIndex = 18;
            this.annuler_btn.Text = "Annuler";
            this.annuler_btn.UseVisualStyleBackColor = false;
            this.annuler_btn.Click += new System.EventHandler(this.annuler_btn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(865, 228);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Recherche";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(287, 332);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 20;
            this.label2.Text = "Statut";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(287, 257);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 20);
            this.label3.TabIndex = 21;
            this.label3.Text = "Titre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(287, 403);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Type à faire";
            // 
            // statut_cbx
            // 
            this.statut_cbx.FormattingEnabled = true;
            this.statut_cbx.Location = new System.Drawing.Point(291, 355);
            this.statut_cbx.Name = "statut_cbx";
            this.statut_cbx.Size = new System.Drawing.Size(418, 28);
            this.statut_cbx.TabIndex = 23;
            // 
            // typeafaire_cbx
            // 
            this.typeafaire_cbx.FormattingEnabled = true;
            this.typeafaire_cbx.Location = new System.Drawing.Point(291, 426);
            this.typeafaire_cbx.Name = "typeafaire_cbx";
            this.typeafaire_cbx.Size = new System.Drawing.Size(418, 28);
            this.typeafaire_cbx.TabIndex = 24;
            // 
            // titre_txt
            // 
            this.titre_txt.Location = new System.Drawing.Point(291, 280);
            this.titre_txt.Name = "titre_txt";
            this.titre_txt.Size = new System.Drawing.Size(418, 26);
            this.titre_txt.TabIndex = 25;
            // 
            // recherche_txt
            // 
            this.recherche_txt.Location = new System.Drawing.Point(958, 224);
            this.recherche_txt.Name = "recherche_txt";
            this.recherche_txt.Size = new System.Drawing.Size(943, 26);
            this.recherche_txt.TabIndex = 26;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel2.Controls.Add(this.label13);
            this.panel2.Location = new System.Drawing.Point(208, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1714, 111);
            this.panel2.TabIndex = 28;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(217, 31);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1257, 54);
            this.label13.TabIndex = 0;
            this.label13.Text = "GESTION DES DOSSIER DES CLIENT (VOIRS ET MODIFIER)";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(215, 549);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(643, 427);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 34;
            this.pictureBox2.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1148, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(527, 64);
            this.label5.TabIndex = 41;
            this.label5.Text = "LISTE DES DOSSIER ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(220, 154);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(638, 64);
            this.label6.TabIndex = 44;
            this.label6.Text = "MODIFIER UN DOSSIER ";
            // 
            // ModifierDossier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1913, 999);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.recherche_txt);
            this.Controls.Add(this.titre_txt);
            this.Controls.Add(this.typeafaire_cbx);
            this.Controls.Add(this.statut_cbx);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.annuler_btn);
            this.Controls.Add(this.modifier_btn);
            this.Controls.Add(this.tableau);
            this.Controls.Add(this.panel1);
            this.Name = "ModifierDossier";
            this.Text = "ModifierDossier";
            this.Load += new System.EventHandler(this.ModifierDossier_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button gestion_audience_btn;
        private System.Windows.Forms.Button gestion_facture_btn;
        private System.Windows.Forms.Button payement_btn;
        private System.Windows.Forms.Button gestion_client_btn;
        private System.Windows.Forms.Button gestion_document_btn;
        private System.Windows.Forms.Button gestion_dossier_btn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label utilisateur_connecter_txt;
        private System.Windows.Forms.Button profil_btn;
        private System.Windows.Forms.DataGridView tableau;
        private System.Windows.Forms.Button modifier_btn;
        private System.Windows.Forms.Button annuler_btn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox statut_cbx;
        private System.Windows.Forms.ComboBox typeafaire_cbx;
        private System.Windows.Forms.TextBox titre_txt;
        private System.Windows.Forms.TextBox recherche_txt;
        private System.Windows.Forms.Button accueil_btn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}