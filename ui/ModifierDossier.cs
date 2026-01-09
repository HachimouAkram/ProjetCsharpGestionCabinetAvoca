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
using GestionBanc;

namespace CabineAvocat.ui
{
    public partial class ModifierDossier : Form
    {
        private List<DossierAvecClient> dossiers = new List<DossierAvecClient>();
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public ModifierDossier()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerComboBox();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            recherche_txt.TextChanged += recherche_txt_TextChanged;
            tableau.SelectionChanged += tableau_SelectionChanged;
            dossiers = DossierDAO.GetTousLesDossiers();
            tableau.DataSource = dossiers;
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.Columns["IdDossier"].HeaderText = "Numéro Dossier";
            tableau.Columns["NomClient"].HeaderText = "Nom";
            tableau.Columns["PrenomClient"].HeaderText = "Prénom";
            tableau.Columns["Titre"].HeaderText = "Titre";
            tableau.Columns["Statut"].HeaderText = "Statut";
            tableau.Columns["TypeAffaire"].HeaderText = "Type d'affaire";
            tableau.Columns["DateCreation"].Visible = false;
            tableau.CellFormatting += tableau_CellFormatting;

            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }
        private void recherche_txt_TextChanged(object sender, EventArgs e)
        {
            string filtre = recherche_txt.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtre))
            {
                tableau.DataSource = dossiers;
                return;
            }

            // 🧠 Découpe des mots (ex: "diop aïcha")
            var termes = filtre.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var filtrés = dossiers.Where(d =>
                // Un seul mot → filtre par nom ou prénom
                (termes.Length == 1 &&
                 (d.NomClient.ToLower().Contains(termes[0]) || d.PrenomClient.ToLower().Contains(termes[0])))

                // Deux mots ou plus → filtre souple nom + prénom
                || (termes.Length >= 2 &&
                    ((d.NomClient.ToLower().Contains(termes[0]) && d.PrenomClient.ToLower().Contains(termes[1])) ||
                     (d.NomClient.ToLower().Contains(termes[1]) && d.PrenomClient.ToLower().Contains(termes[0]))))
            ).ToList();

            tableau.DataSource = filtrés;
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

        private void ChargerComboBox()
        {   
            typeafaire_cbx.Items.AddRange(new[] { "Pénale", "Civile", "Commerciale", "Famille", "Sociale", "Immobilière", "Administrative", "Douane", "Fiscalité" });
            statut_cbx.Items.AddRange(new[] { "En cours", "Clôturé", "Suspendu", "Archivé" });
        }

        public void RafraichirTableau()
        {
            tableau.DataSource = DossierDAO.GetTousLesDossiers();
            tableau.ClearSelection();

            // Tu peux aussi vider les champs si tu veux :
            titre_txt.Clear();
            statut_cbx.SelectedIndex = -1;
            typeafaire_cbx.SelectedIndex = -1;
        }

        private void tableau_SelectionChanged(object sender, EventArgs e)
        {
            if (tableau.SelectedRows.Count == 0) return;

            var dossier = tableau.SelectedRows[0].DataBoundItem as DossierAvecClient;
            if (dossier == null) return;

            titre_txt.Text = dossier.Titre;
            statut_cbx.SelectedItem = dossier.Statut;
            typeafaire_cbx.SelectedItem = dossier.TypeAffaire;
        }

        private void gestion_client_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new GestionClients());
        }

        private void gestion_dossier_btn_Click(object sender, EventArgs e)
        {
            new FormPopupDossier().ShowDialog();
            this.Close();
        }

        private void gestion_document_btn_Click(object sender, EventArgs e)
        {
            new ButonDocument().ShowDialog();
            this.Close();
        }

        private void payement_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Payer());
        }

        private void gestion_facture_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Facturer());
        }

        private void gestion_audience_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new VoirAudience());
        }

        private void OuvrirEtFermer(Form nouvellePage)
        {
            nouvellePage.StartPosition = FormStartPosition.CenterScreen;
            nouvellePage.Show();
            this.Close();
        }

        private void modifier_btn_Click(object sender, EventArgs e)
        {
            if (tableau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un dossier à modifier.", "Alerte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dossier = tableau.SelectedRows[0].DataBoundItem as DossierAvecClient;
            if (dossier == null) return;

            var parameters = new Dictionary<string, object>
            {
                { "@Id", dossier.IdDossier },
                { "@Titre", titre_txt.Text.Trim() },
                { "@Statut", statut_cbx.SelectedItem?.ToString() ?? "" },
                { "@TypeAffaire", typeafaire_cbx.SelectedItem?.ToString() ?? "" }
            };

            string query = "UPDATE Dossier SET Titre = @Titre, Statut = @Statut, TypeAffaire = @TypeAffaire WHERE IdDossier = @Id";

            int affected = DatabaseService.ExecuteUpdate(query, parameters);
            if (affected > 0)
            {
                MessageBox.Show("Dossier modifié ✔️", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RafraichirTableau(); 
            }
            
        }

        private void annuler_btn_Click(object sender, EventArgs e)
        {
            titre_txt.Clear();
            statut_cbx.SelectedIndex = -1;
            typeafaire_cbx.SelectedIndex = -1;
            tableau.ClearSelection();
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

        private void ModifierDossier_Load(object sender, EventArgs e)
        {

        }
    }
}
