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
using GestionBanc;

namespace CabineAvocat.ui
{

    public partial class ModifierAudience : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public ModifierAudience()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            InitialiserObjectifs();
            tableauAudience.SelectionChanged += tableauAudience_SelectionChanged;
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            tableauAudience.DataSource = AudienceDAO.GetToutesAudiences(); // méthode déjà conçue
            tableauAudience.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            

            tableauAudience.Columns["DateAudience"].HeaderText = "Date";
            tableauAudience.Columns["Lieu"].HeaderText = "Lieu";
            tableauAudience.Columns["NomClient"].HeaderText = "Nom du client";
            tableauAudience.Columns["PrenomClient"].HeaderText = "Prénom";
            tableauAudience.Columns["TitreDossier"].HeaderText = "Titre du dossier";
            tableauAudience.Columns["TypeAffaire"].HeaderText = "Type d'affaire";
            tableauAudience.Columns["IdAudience"].Visible = false; // masqué mais nécessaire

            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }

        private void tableauAudience_SelectionChanged(object sender, EventArgs e)
        {
            if (tableauAudience.SelectedRows.Count == 0) return;

            var audience = tableauAudience.SelectedRows[0].DataBoundItem as AudienceAvecClient;
            if (audience == null) return;

            // 🗓️ Remplir la date
            dateAudience.Value = audience.DateAudience;

            // 📍 Remplir le lieu
            lieu_txt.Text = audience.Lieu;

            // 🎯 Remplir l’objectif depuis le ComboBox
            if (!string.IsNullOrEmpty(audience.Objectif) && objectif_cbx.Items.Contains(audience.Objectif))
            {
                objectif_cbx.SelectedItem = audience.Objectif;
            }
            else
            {
                objectif_cbx.SelectedIndex = 0; // ou valeur vide par défaut
            }

        }


        private void InitialiserObjectifs()
        {
            objectif_cbx.Items.AddRange(new[] {
                "Délibération", "Instruction", "Conciliation", "Plaidoirie",
                "Audience préliminaire", "Référé", "Comparution du prévenu"
            });
        }

        private void ModifierAudience_Load(object sender, EventArgs e)
        {

        }

        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {

        }
        private void modifier_btn_Click(object sender, EventArgs e)
        {
            if (tableauAudience.SelectedRows.Count == 0) return;

            var audience = tableauAudience.SelectedRows[0].DataBoundItem as AudienceAvecClient;
            if (audience == null) return;

            var parameters = new Dictionary<string, object>
            {
                { "@Id", audience.IdAudience },
                { "@DateAudience", dateAudience.Value },
                { "@Lieu", lieu_txt.Text.Trim() },
                { "@Objectif", objectif_cbx.SelectedItem?.ToString() ?? "" }
            };


            string query = "UPDATE Audience SET DateAudience = @DateAudience, Lieu = @Lieu, Objectif = @Objectif WHERE IdAudience = @Id";

            int affected = DatabaseService.ExecuteUpdate(query, parameters);

            if (affected > 0)
            {
                MessageBox.Show("Audience modifiée avec succès 🎯", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ModifierAudience_Load(null, null); // recharger
            }
        }

        private void annuler_btn_Click(object sender, EventArgs e)
        {

        }

        private void tableau_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void suprimer_btn_Click(object sender, EventArgs e)
        {
            if (tableauAudience.SelectedRows.Count == 0) return;

            var audience = tableauAudience.SelectedRows[0].DataBoundItem as AudienceAvecClient;
            if (audience == null) return;

            DialogResult confirm = MessageBox.Show("Voulez-vous vraiment supprimer cette audience ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            var parameters = new Dictionary<string, object>
            {
                { "@Id", audience.IdAudience }
            };

            string query = "DELETE FROM Audience WHERE IdAudience = @Id";

            int affected = DatabaseService.ExecuteUpdate(query, parameters);

            if (affected > 0)
            {
                MessageBox.Show("Audience supprimée ✔️", "Supprimé", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ModifierAudience_Load(null, null); // rafraîchir
            }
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
