namespace CabineAvocat.ui
{
    partial class GestionAudience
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionAudience));
            this.label1 = new System.Windows.Forms.Label();
            this.audience_date = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.lieu_txt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.objectif_cbx = new System.Windows.Forms.ComboBox();
            this.tableau = new System.Windows.Forms.DataGridView();
            this.recheche_dossier_txt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.valider_btn = new System.Windows.Forms.Button();
            this.annuler_btn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.accueil_btn = new System.Windows.Forms.Button();
            this.gestion_audience_btn = new System.Windows.Forms.Button();
            this.gestion_facture_btn = new System.Windows.Forms.Button();
            this.gestion_client_btn = new System.Windows.Forms.Button();
            this.gestion_dossier_btn = new System.Windows.Forms.Button();
            this.ajouter_utilisateur_btn = new System.Windows.Forms.Button();
            this.utilisateur_connecter_txt = new System.Windows.Forms.Label();
            this.profil_btn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(241, 214);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Date D\'Audience";
            // 
            // audience_date
            // 
            this.audience_date.Location = new System.Drawing.Point(245, 237);
            this.audience_date.Name = "audience_date";
            this.audience_date.Size = new System.Drawing.Size(275, 26);
            this.audience_date.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(551, 213);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Lieu";
            // 
            // lieu_txt
            // 
            this.lieu_txt.Location = new System.Drawing.Point(555, 239);
            this.lieu_txt.Name = "lieu_txt";
            this.lieu_txt.Size = new System.Drawing.Size(275, 26);
            this.lieu_txt.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(241, 292);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Objectif";
            // 
            // objectif_cbx
            // 
            this.objectif_cbx.FormattingEnabled = true;
            this.objectif_cbx.Location = new System.Drawing.Point(245, 315);
            this.objectif_cbx.Name = "objectif_cbx";
            this.objectif_cbx.Size = new System.Drawing.Size(275, 28);
            this.objectif_cbx.TabIndex = 5;
            // 
            // tableau
            // 
            this.tableau.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableau.Location = new System.Drawing.Point(881, 234);
            this.tableau.Name = "tableau";
            this.tableau.RowHeadersWidth = 62;
            this.tableau.RowTemplate.Height = 28;
            this.tableau.Size = new System.Drawing.Size(1028, 759);
            this.tableau.TabIndex = 6;
            this.tableau.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableau_CellContentClick);
            // 
            // recheche_dossier_txt
            // 
            this.recheche_dossier_txt.Location = new System.Drawing.Point(1031, 198);
            this.recheche_dossier_txt.Name = "recheche_dossier_txt";
            this.recheche_dossier_txt.Size = new System.Drawing.Size(873, 26);
            this.recheche_dossier_txt.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(880, 201);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Recherche Dossier";
            // 
            // valider_btn
            // 
            this.valider_btn.BackColor = System.Drawing.Color.SpringGreen;
            this.valider_btn.Location = new System.Drawing.Point(307, 362);
            this.valider_btn.Name = "valider_btn";
            this.valider_btn.Size = new System.Drawing.Size(155, 61);
            this.valider_btn.TabIndex = 9;
            this.valider_btn.Text = "Valider";
            this.valider_btn.UseVisualStyleBackColor = false;
            this.valider_btn.Click += new System.EventHandler(this.valider_btn_Click);
            // 
            // annuler_btn
            // 
            this.annuler_btn.BackColor = System.Drawing.Color.Crimson;
            this.annuler_btn.Location = new System.Drawing.Point(534, 362);
            this.annuler_btn.Name = "annuler_btn";
            this.annuler_btn.Size = new System.Drawing.Size(155, 61);
            this.annuler_btn.TabIndex = 10;
            this.annuler_btn.Text = "Annuler";
            this.annuler_btn.UseVisualStyleBackColor = false;
            this.annuler_btn.Click += new System.EventHandler(this.annuler_btn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panel1.Controls.Add(this.accueil_btn);
            this.panel1.Controls.Add(this.gestion_audience_btn);
            this.panel1.Controls.Add(this.gestion_facture_btn);
            this.panel1.Controls.Add(this.gestion_client_btn);
            this.panel1.Controls.Add(this.gestion_dossier_btn);
            this.panel1.Controls.Add(this.ajouter_utilisateur_btn);
            this.panel1.Controls.Add(this.utilisateur_connecter_txt);
            this.panel1.Controls.Add(this.profil_btn);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(209, 1060);
            this.panel1.TabIndex = 13;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(14, 163);
            this.accueil_btn.Name = "accueil_btn";
            this.accueil_btn.Size = new System.Drawing.Size(176, 38);
            this.accueil_btn.TabIndex = 22;
            this.accueil_btn.Text = "🏠      Accueil";
            this.accueil_btn.UseVisualStyleBackColor = false;
            this.accueil_btn.Click += new System.EventHandler(this.accueil_btn_Click);
            // 
            // gestion_audience_btn
            // 
            this.gestion_audience_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_audience_btn.Location = new System.Drawing.Point(14, 493);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 15;
            this.gestion_audience_btn.Text = "🧑‍🏭       Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_facture_btn.Location = new System.Drawing.Point(14, 426);
            this.gestion_facture_btn.Name = "gestion_facture_btn";
            this.gestion_facture_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_facture_btn.TabIndex = 14;
            this.gestion_facture_btn.Text = "💵         Facture";
            this.gestion_facture_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_facture_btn.UseVisualStyleBackColor = false;
            this.gestion_facture_btn.Click += new System.EventHandler(this.gestion_facture_btn_Click);
            // 
            // gestion_client_btn
            // 
            this.gestion_client_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_client_btn.Location = new System.Drawing.Point(14, 294);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 12;
            this.gestion_client_btn.Text = "👥           Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.SystemColors.Highlight;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(14, 361);
            this.gestion_dossier_btn.Name = "gestion_dossier_btn";
            this.gestion_dossier_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_dossier_btn.TabIndex = 10;
            this.gestion_dossier_btn.Text = "📁        Dossier";
            this.gestion_dossier_btn.UseVisualStyleBackColor = false;
            this.gestion_dossier_btn.Click += new System.EventHandler(this.gestion_dossier_btn_Click);
            // 
            // ajouter_utilisateur_btn
            // 
            this.ajouter_utilisateur_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ajouter_utilisateur_btn.ForeColor = System.Drawing.Color.Black;
            this.ajouter_utilisateur_btn.Location = new System.Drawing.Point(14, 227);
            this.ajouter_utilisateur_btn.Name = "ajouter_utilisateur_btn";
            this.ajouter_utilisateur_btn.Size = new System.Drawing.Size(176, 38);
            this.ajouter_utilisateur_btn.TabIndex = 9;
            this.ajouter_utilisateur_btn.Text = "➕ Utilisateur";
            this.ajouter_utilisateur_btn.UseVisualStyleBackColor = false;
            this.ajouter_utilisateur_btn.Click += new System.EventHandler(this.ajouter_utilisateur_btn_Click);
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
            this.panel2.Location = new System.Drawing.Point(208, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1714, 111);
            this.panel2.TabIndex = 30;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(578, 23);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(503, 54);
            this.label13.TabIndex = 0;
            this.label13.Text = "GESTION D\'AUDIENCE ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(1020, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(835, 64);
            this.label5.TabIndex = 42;
            this.label5.Text = "SELECTIONNER UN DOSSIER ICI";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(252, 136);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(546, 44);
            this.label6.TabIndex = 43;
            this.label6.Text = "PROGRAMMER UN AUDIENCE";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(215, 429);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(648, 564);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 44;
            this.pictureBox1.TabStop = false;
            // 
            // GestionAudience
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1921, 1050);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.annuler_btn);
            this.Controls.Add(this.valider_btn);
            this.Controls.Add(this.recheche_dossier_txt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tableau);
            this.Controls.Add(this.objectif_cbx);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lieu_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.audience_date);
            this.Controls.Add(this.label1);
            this.Name = "GestionAudience";
            this.Text = "GestionAudience";
            this.Load += new System.EventHandler(this.GestionAudience_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableau)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker audience_date;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox lieu_txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox objectif_cbx;
        private System.Windows.Forms.DataGridView tableau;
        private System.Windows.Forms.TextBox recheche_dossier_txt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button valider_btn;
        private System.Windows.Forms.Button annuler_btn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label utilisateur_connecter_txt;
        private System.Windows.Forms.Button profil_btn;
        private System.Windows.Forms.Button gestion_audience_btn;
        private System.Windows.Forms.Button gestion_facture_btn;
        private System.Windows.Forms.Button gestion_client_btn;
        private System.Windows.Forms.Button gestion_dossier_btn;
        private System.Windows.Forms.Button ajouter_utilisateur_btn;
        private System.Windows.Forms.Button accueil_btn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}