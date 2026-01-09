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
    public partial class GestionAudience : Form
    {
        private int dossierSelectionneId = -1;
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public GestionAudience()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            InitialiserObjectifs();
            ChargerTableau();
            tableau.CellFormatting += tableau_CellFormatting;
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }
        private void InitialiserObjectifs()
        {
            objectif_cbx.Items.AddRange(new[] {
                "Délibération", "Instruction", "Conciliation", "Plaidoirie",
                "Audience préliminaire", "Référé", "Comparution du prévenu"
            });
        }

        private void ChargerTableau()
        {
            tableau.DataSource = DossierDAO.GetDossiersAvecClient();
            tableau.Columns["IdDossier"].HeaderText = "Numéro Dossier";
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.Columns["statut"].Visible = false;
        }
        private void tableau_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Vérifie si c’est la colonne "IdDossier"
            if (tableau.Columns[e.ColumnIndex].Name == "IdDossier" && e.Value != null)
            {
                try
                {
                    int id = Convert.ToInt32(e.Value);
                    e.Value = "Dos" + id.ToString("D3"); // Format Dos001, Dos012, Dos145
                    e.FormattingApplied = true;
                }
                catch
                {
                    // En cas d’erreur de conversion
                }
            }
        }


        private void valider_btn_Click(object sender, EventArgs e)
        {
            string lieu = lieu_txt.Text.Trim();
            string objectif = objectif_cbx.SelectedItem?.ToString();
            DateTime date = audience_date.Value;

            if (dossierSelectionneId <= 0 || string.IsNullOrEmpty(lieu) || string.IsNullOrEmpty(objectif))
            {
                MessageBox.Show("Veuillez remplir tous les champs et sélectionner un dossier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var audience = new Audience
            {
                DateAudience = date,
                Lieu = lieu,
                Objectif = objectif,
                IdDossier = dossierSelectionneId
            };

            if (AudienceDAO.AjouterAudience(audience))
            {
                MessageBox.Show("Audience programmée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderFormulaire();
            }
            else
            {
                MessageBox.Show("Échec de l'enregistrement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dossierSelectionneId = Convert.ToInt32(tableau.Rows[e.RowIndex].Cells["IdDossier"].Value);
            }
        }

        private void annuler_btn_Click(object sender, EventArgs e)
        {
            ViderFormulaire();
        }
        private void ViderFormulaire()
        {
            lieu_txt.Text = "";
            objectif_cbx.SelectedIndex = -1;
            audience_date.Value = DateTime.Today;
            recheche_dossier_txt.Text = "";
            tableau.ClearSelection();
            dossierSelectionneId = -1;
            ChargerTableau();
        }

        private void recherche_audience_txt_TextChanged(object sender, EventArgs e)
        {
            string saisie = recheche_dossier_txt.Text.Trim().ToLower();
            string[] mots = saisie.Split(' ');

            string nom = mots[0];
            string prenom = mots.Length > 1 ? mots[1] : "";

            var dossiers = DossierDAO.GetDossiersAvecClient().Where(d =>
                d.NomClient.ToLower().Contains(nom) &&
                (string.IsNullOrEmpty(prenom) || d.PrenomClient.ToLower().Contains(prenom))
            ).ToList();

            tableau.DataSource = dossiers;
        }

        private void ajouter_utilisateur_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new AjouterUtilisateur());
        }

        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {
            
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

        private void GestionAudience_Load(object sender, EventArgs e)
        {

        }
    }
}
