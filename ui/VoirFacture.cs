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
    public partial class VoirFacture : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();

        public VoirFacture()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerTableau();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profile_btn.ContextMenuStrip = profile_menu;
        }
        private void ChargerTableau()
        {
            tableau.DataSource = FactureDAO.GetToutesFactures();
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Libellés personnalisés
            tableau.Columns["IdFacture"].Visible = false;
            tableau.Columns["NomClient"].HeaderText = "Nom";
            tableau.Columns["PrenomClient"].HeaderText = "Prénom";
            tableau.Columns["TitreDossier"].HeaderText = "Titre du dossier";
            tableau.Columns["TypeAffaire"].HeaderText = "Type d'affaire";
            tableau.Columns["Statut"].HeaderText = "Statut";
            tableau.Columns["Montant"].HeaderText = "Montant (FCFA)";
            tableau.Columns["EstPayee"].Visible = false;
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

        private void profile_btn_Click(object sender, EventArgs e)
        {
            profile_menu.Show(profile_btn, new Point(0, profile_btn.Height));
        }

        private void Deconnexion_Click(object sender, EventArgs e)
        {
            Session.UtilisateurConnecteId = 0;
            Session.UtilisateurConnecteRole = null;
            Application.Restart(); // 🚀 redémarre l’app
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

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Accueil());
        }
    }
}
