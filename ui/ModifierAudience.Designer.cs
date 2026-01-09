namespace CabineAvocat.ui
{
    partial class ModifierAudience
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModifierAudience));
            this.profil_btn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.accueil_btn = new System.Windows.Forms.Button();
            this.gestion_audience_btn = new System.Windows.Forms.Button();
            this.gestion_facture_btn = new System.Windows.Forms.Button();
            this.gestion_client_btn = new System.Windows.Forms.Button();
            this.gestion_dossier_btn = new System.Windows.Forms.Button();
            this.ajouter_utilisateur_btn = new System.Windows.Forms.Button();
            this.utilisateur_connecter_txt = new System.Windows.Forms.Label();
            this.tableauAudience = new System.Windows.Forms.DataGridView();
            this.modifier_btn = new System.Windows.Forms.Button();
            this.suprimer_btn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dateAudience = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.lieu_txt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.objectif_cbx = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.recherche_txt = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableauAudience)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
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
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(208, 1042);
            this.panel1.TabIndex = 16;
            // 
            // accueil_btn
            // 
            this.accueil_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.accueil_btn.ForeColor = System.Drawing.Color.Black;
            this.accueil_btn.Location = new System.Drawing.Point(15, 155);
            this.accueil_btn.Name = "accueil_btn";
            this.accueil_btn.Size = new System.Drawing.Size(176, 38);
            this.accueil_btn.TabIndex = 23;
            this.accueil_btn.Text = "🏠      Accueil";
            this.accueil_btn.UseVisualStyleBackColor = false;
            this.accueil_btn.Click += new System.EventHandler(this.accueil_btn_Click);
            // 
            // gestion_audience_btn
            // 
            this.gestion_audience_btn.BackColor = System.Drawing.Color.GreenYellow;
            this.gestion_audience_btn.Location = new System.Drawing.Point(15, 479);
            this.gestion_audience_btn.Name = "gestion_audience_btn";
            this.gestion_audience_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_audience_btn.TabIndex = 20;
            this.gestion_audience_btn.Text = "🧑‍🏭    Audience";
            this.gestion_audience_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_audience_btn.UseVisualStyleBackColor = false;
            this.gestion_audience_btn.Click += new System.EventHandler(this.gestion_audience_btn_Click);
            // 
            // gestion_facture_btn
            // 
            this.gestion_facture_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_facture_btn.Location = new System.Drawing.Point(15, 413);
            this.gestion_facture_btn.Name = "gestion_facture_btn";
            this.gestion_facture_btn.Size = new System.Drawing.Size(176, 38);
            this.gestion_facture_btn.TabIndex = 19;
            this.gestion_facture_btn.Text = "💵       Facture";
            this.gestion_facture_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.gestion_facture_btn.UseVisualStyleBackColor = false;
            this.gestion_facture_btn.Click += new System.EventHandler(this.gestion_facture_btn_Click);
            // 
            // gestion_client_btn
            // 
            this.gestion_client_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_client_btn.Location = new System.Drawing.Point(15, 283);
            this.gestion_client_btn.Name = "gestion_client_btn";
            this.gestion_client_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_client_btn.TabIndex = 18;
            this.gestion_client_btn.Text = "👥           Client";
            this.gestion_client_btn.UseVisualStyleBackColor = false;
            this.gestion_client_btn.Click += new System.EventHandler(this.gestion_client_btn_Click);
            // 
            // gestion_dossier_btn
            // 
            this.gestion_dossier_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gestion_dossier_btn.Location = new System.Drawing.Point(15, 347);
            this.gestion_dossier_btn.Name = "gestion_dossier_btn";
            this.gestion_dossier_btn.Size = new System.Drawing.Size(175, 38);
            this.gestion_dossier_btn.TabIndex = 17;
            this.gestion_dossier_btn.Text = "📁        Dossier";
            this.gestion_dossier_btn.UseVisualStyleBackColor = false;
            this.gestion_dossier_btn.Click += new System.EventHandler(this.gestion_dossier_btn_Click);
            // 
            // ajouter_utilisateur_btn
            // 
            this.ajouter_utilisateur_btn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ajouter_utilisateur_btn.ForeColor = System.Drawing.Color.Black;
            this.ajouter_utilisateur_btn.Location = new System.Drawing.Point(14, 219);
            this.ajouter_utilisateur_btn.Name = "ajouter_utilisateur_btn";
            this.ajouter_utilisateur_btn.Size = new System.Drawing.Size(176, 38);
            this.ajouter_utilisateur_btn.TabIndex = 16;
            this.ajouter_utilisateur_btn.Text = "➕   Utilisateur";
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
            // tableauAudience
            // 
            this.tableauAudience.AllowUserToOrderColumns = true;
            this.tableauAudience.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.tableauAudience.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableauAudience.Location = new System.Drawing.Point(696, 247);
            this.tableauAudience.Name = "tableauAudience";
            this.tableauAudience.RowHeadersWidth = 62;
            this.tableauAudience.RowTemplate.Height = 28;
            this.tableauAudience.Size = new System.Drawing.Size(1188, 710);
            this.tableauAudience.TabIndex = 15;
            this.tableauAudience.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableau_CellContentClick);
            // 
            // modifier_btn
            // 
            this.modifier_btn.BackColor = System.Drawing.Color.DarkOrange;
            this.modifier_btn.Location = new System.Drawing.Point(291, 427);
            this.modifier_btn.Name = "modifier_btn";
            this.modifier_btn.Size = new System.Drawing.Size(118, 42);
            this.modifier_btn.TabIndex = 17;
            this.modifier_btn.Text = "Modifier";
            this.modifier_btn.UseVisualStyleBackColor = false;
            this.modifier_btn.Click += new System.EventHandler(this.modifier_btn_Click);
            // 
            // suprimer_btn
            // 
            this.suprimer_btn.BackColor = System.Drawing.Color.Red;
            this.suprimer_btn.Location = new System.Drawing.Point(435, 427);
            this.suprimer_btn.Name = "suprimer_btn";
            this.suprimer_btn.Size = new System.Drawing.Size(117, 42);
            this.suprimer_btn.TabIndex = 19;
            this.suprimer_btn.Text = "Suprimmer";
            this.suprimer_btn.UseVisualStyleBackColor = false;
            this.suprimer_btn.Click += new System.EventHandler(this.suprimer_btn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(243, 225);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "Date";
            // 
            // dateAudience
            // 
            this.dateAudience.Location = new System.Drawing.Point(247, 247);
            this.dateAudience.Name = "dateAudience";
            this.dateAudience.Size = new System.Drawing.Size(381, 26);
            this.dateAudience.TabIndex = 21;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(243, 289);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 20);
            this.label2.TabIndex = 22;
            this.label2.Text = "Lieu";
            // 
            // lieu_txt
            // 
            this.lieu_txt.Location = new System.Drawing.Point(247, 312);
            this.lieu_txt.Name = "lieu_txt";
            this.lieu_txt.Size = new System.Drawing.Size(381, 26);
            this.lieu_txt.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(243, 349);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 24;
            this.label3.Text = "Abjectif";
            // 
            // objectif_cbx
            // 
            this.objectif_cbx.FormattingEnabled = true;
            this.objectif_cbx.Location = new System.Drawing.Point(247, 370);
            this.objectif_cbx.Name = "objectif_cbx";
            this.objectif_cbx.Size = new System.Drawing.Size(381, 28);
            this.objectif_cbx.TabIndex = 25;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(208, -2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1714, 111);
            this.panel2.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(58, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(1593, 54);
            this.label4.TabIndex = 0;
            this.label4.Text = "Liste des audience avec la possibilet de modifier et Supremier";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(208, 530);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(482, 427);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 35;
            this.pictureBox2.TabStop = false;
            // 
            // recherche_txt
            // 
            this.recherche_txt.Location = new System.Drawing.Point(849, 204);
            this.recherche_txt.Name = "recherche_txt";
            this.recherche_txt.Size = new System.Drawing.Size(1035, 26);
            this.recherche_txt.TabIndex = 37;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(700, 210);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 20);
            this.label12.TabIndex = 36;
            this.label12.Text = "Recherche Client";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(1067, 122);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(500, 64);
            this.label7.TabIndex = 44;
            this.label7.Text = "LISTE D\'AUDIENCE";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(224, 157);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(466, 44);
            this.label8.TabIndex = 46;
            this.label8.Text = "MODIFIER UN AUDIENCE";
            // 
            // ModifierAudience
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(1924, 1002);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.recherche_txt);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.objectif_cbx);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lieu_txt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateAudience);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.suprimer_btn);
            this.Controls.Add(this.modifier_btn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tableauAudience);
            this.Name = "ModifierAudience";
            this.Text = "ModifierAudience";
            this.Load += new System.EventHandler(this.ModifierAudience_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableauAudience)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button profil_btn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label utilisateur_connecter_txt;
        private System.Windows.Forms.DataGridView tableauAudience;
        private System.Windows.Forms.Button modifier_btn;
        private System.Windows.Forms.Button gestion_audience_btn;
        private System.Windows.Forms.Button gestion_facture_btn;
        private System.Windows.Forms.Button gestion_client_btn;
        private System.Windows.Forms.Button gestion_dossier_btn;
        private System.Windows.Forms.Button ajouter_utilisateur_btn;
        private System.Windows.Forms.Button suprimer_btn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateAudience;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox lieu_txt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox objectif_cbx;
        private System.Windows.Forms.Button accueil_btn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox recherche_txt;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}