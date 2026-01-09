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
using CabineAvocat.buton.Secretaire;
using CabineAvocat.dao;
using CabineAvocat.models;
using CabineAvocat.utils;

namespace CabineAvocat.ui
{
    public partial class Accueil : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public Accueil()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            salutation.Text = "Bonjour "+nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }

        private void ajouter_utilisateur_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new AjouterUtilisateur());
        }

        private void gestion_client_btn_Click_1(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirClient());
        }

        private void OuvrirEtFermer(Form nouvellePage)
        {
            nouvellePage.StartPosition = FormStartPosition.CenterScreen;
            nouvellePage.Show();
            this.Close();
        }

        private void gestion_dossier_btn_Click(object sender, EventArgs e)
        {

            OuvrirEtFermer(new VoirDossier());
        }

        private void gestion_facture_btn_Click_1(object sender, EventArgs e)
        {

            OuvrirEtFermer(new VoirFacture());
        }

        private void gestion_audience_btn_Click(object sender, EventArgs e)
        {
            new BoutonAudience().ShowDialog();
            this.Close();
        }

        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {
            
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
