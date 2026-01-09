using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.buton.Admin;
using CabineAvocat.dao;
using CabineAvocat.models;
using CabineAvocat.utils;

namespace CabineAvocat.ui
{
    public partial class VoirClient : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public VoirClient()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            tableau.CellFormatting += tableau_CellFormatting;
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            ChargerClients();
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);
            profil_btn.ContextMenuStrip = profile_menu;
        }
        private void ChargerClients()
        {
            // ... Remplir tableau.DataSource ou ajouter les lignes manuellement ...
            tableau.DataSource = ClientDAO.GetClientsAvecStats();
            tableau.Columns["IdClient"].Visible = false;
            tableau.Columns["Nom"].HeaderText = "Nom";
            tableau.Columns["Prenom"].HeaderText = "Prénom";
            tableau.Columns["NombreDossiers"].HeaderText = "Dossiers";
            tableau.Columns["NombreAudiences"].HeaderText = "Audiences";

            
        }

        private void tableau_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (tableau.Columns[e.ColumnIndex].Name == "NombreAudiences")
            {
                int nbAudiences;
                if (e.Value != null && int.TryParse(e.Value.ToString(), out nbAudiences))
                {
                    DataGridViewRow row = tableau.Rows[e.RowIndex];

                    // 🎨 Appliquer la couleur selon le nombre d’audiences
                    if (nbAudiences >= 0 && nbAudiences <= 2)
                        row.DefaultCellStyle.BackColor = Color.LightGreen;

                    else if (nbAudiences >= 3 && nbAudiences <= 6)
                        row.DefaultCellStyle.BackColor = Color.LightBlue;

                    else if (nbAudiences >= 7 && nbAudiences <= 10)
                        row.DefaultCellStyle.BackColor = Color.MistyRose;

                    else if (nbAudiences >= 11 && nbAudiences <= 16)
                        row.DefaultCellStyle.BackColor = Color.Orange;

                    else if (nbAudiences > 16)
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                }
            }
        }


        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {

        }

        private void ajouter_utilisateur_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new AjouterUtilisateur());
        }

        private void gestion_client_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirClient());
        }

        private void gestion_dossier_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirDossier());
        }

        private void gestion_facture_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirFacture());
        }

        private void gestion_audience_btn_Click(object sender, EventArgs e)
        {
            new BoutonAudience().ShowDialog();
            this.Close();
        }
        private void OuvrirEtFermer(Form nouvellePage)
        {
            nouvellePage.StartPosition = FormStartPosition.CenterScreen;
            nouvellePage.Show();
            this.Close();
        }

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Accueil());
        }

        private void profil_btn_Click(object sender, EventArgs e)
        {
            profile_menu.Show(profil_btn, new Point(0, profil_btn.Height));
        }
        private void Deconnexion_Click(object sender, EventArgs e)
        {
            Session.UtilisateurConnecteId = 0;
            Session.UtilisateurConnecteRole = null;
            OuvrirEtFermer(new Connexion());
        }
        private void VoirProfil_Click(object sender, EventArgs e)
        {
            int id = Session.UtilisateurConnecteId;
            Utilisateur utilisateur = UtilisateurDAO.GetUtilisateurById(id);

            Form profilForm = new Form
            {
                Text = "Profil utilisateur",
                Size = new Size(350, 300),
                StartPosition = FormStartPosition.CenterScreen
            };

            Label nom_lbl = new Label { Text = $"Nom :  {utilisateur.Nom}", Location = new Point(20, 30), AutoSize = true };
            Label email_lbl = new Label { Text = $"Email : {utilisateur.Email}", Location = new Point(20, 60), AutoSize = true };
            Label role_lbl = new Label { Text = $"Rôle : {utilisateur.Role}", Location = new Point(20, 120), AutoSize = true };

            profilForm.Controls.Add(nom_lbl);
            profilForm.Controls.Add(email_lbl);
            profilForm.Controls.Add(role_lbl);

            profilForm.ShowDialog();
        }
    }
}
