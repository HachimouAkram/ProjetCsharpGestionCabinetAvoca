using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.buton.Secretaire;
using CabineAvocat.dao;
using CabineAvocat.models;
using CabineAvocat.utils;

namespace CabineAvocat.ui
{
    public partial class VoirAudience : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        private List<AudienceAvecClient> audiences = new List<AudienceAvecClient>();
        public VoirAudience()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            audiences = AudienceDAO.GetToutesAudiences();
            tableau.DataSource = audiences;
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recherche_txt.TextChanged += recherche_txt_TextChanged;
            tableau.Columns["IdAudience"].Visible = false;
            tableau.Columns["DateAudience"].HeaderText = "Date";
            tableau.Columns["Lieu"].HeaderText = "Lieu";
            tableau.Columns["NomClient"].HeaderText = "Nom du client";
            tableau.Columns["PrenomClient"].HeaderText = "Prénom";
            tableau.Columns["TitreDossier"].HeaderText = "Titre du dossier";
            tableau.Columns["TypeAffaire"].HeaderText = "Type d'affaire";
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }
        private void recherche_txt_TextChanged(object sender, EventArgs e)
        {
            string filtre = recherche_txt.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtre))
            {
                tableau.DataSource = audiences; // ← liste originale
                return;
            }

            var mots = filtre.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var filtrés = audiences.Where(a =>
                (mots.Length == 1 &&
                    (a.NomClient.ToLower().Contains(mots[0]) || a.PrenomClient.ToLower().Contains(mots[0])))
                ||
                (mots.Length >= 2 &&
                    ((a.NomClient.ToLower().Contains(mots[0]) && a.PrenomClient.ToLower().Contains(mots[1])) ||
                     (a.NomClient.ToLower().Contains(mots[1]) && a.PrenomClient.ToLower().Contains(mots[0]))))
            ).ToList();

            tableau.DataSource = filtrés;
        }

        private void OuvrirEtFermer(Form nouvellePage)
        {
            nouvellePage.StartPosition = FormStartPosition.CenterScreen;
            nouvellePage.Show();
            this.Close();
        }

        private void gestion_client_btn_Click_1(object sender, EventArgs e)
        {
            OuvrirEtFermer(new GestionClients());
        }

        private void gestion_dossier_btn_Click_1(object sender, EventArgs e)
        {
            new FormPopupDossier().ShowDialog();
            this.Close();
        }

        private void gestion_document_btn_Click(object sender, EventArgs e)
        {
            new ButonDocument().ShowDialog();
            this.Close();
        }

        private void payement_btn_Click_1(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Payer());
        }

        private void gestion_facture_btn_Click_1(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Facturer());
        }

        private void gestion_audience_btn_Click_1(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirAudience());
        }

        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {

        }

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new AccueilSecretaire());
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
