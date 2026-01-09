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
    public partial class Payer : Form
    {
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public Payer()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerTableau();
            tableau.CellFormatting += tableau_CellFormatting;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;

            tableau.DataError += (s, e) =>
            {
                MessageBox.Show("Erreur d'affichage dans le tableau : " + e.Exception.Message,
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            };
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;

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
            tableau.Columns["EstPayee"].HeaderText = "Payée";

            // Optionnel : rendre la colonne "Payée" non modifiable
            tableau.Columns["EstPayee"].ReadOnly = true;
        }

        private void payer_btn_Click(object sender, EventArgs e)
        {
            if (tableau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une facture.", "Alerte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idFacture = (int)tableau.SelectedRows[0].Cells["IdFacture"].Value;

            // Lecture booléenne sécurisée
            bool estPayee = false;
            var rawValue = tableau.SelectedRows[0].Cells["EstPayee"].Value;
            if (rawValue is bool b) estPayee = b;
            else if (rawValue is string s) estPayee = s == "Oui";

            if (estPayee)
            {
                MessageBox.Show("❌ Cette facture est déjà payée.\n\nPour effectuer un paiement, sélectionnez une facture non payée.",
                                "Paiement impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (FactureDAO.MarquerCommePayee(idFacture))
            {
                MessageBox.Show("Facture marquée comme payée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RafraîchirFactures();
            }
            else
            {
                MessageBox.Show("Erreur lors de la mise à jour.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RafraîchirFactures()
        {
            tableau.DataSource = FactureDAO.GetToutesFactures();
            tableau.ClearSelection();
        }

        private void tableau_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= tableau.Rows.Count)
                return;

            var facture = tableau.Rows[e.RowIndex].DataBoundItem as FactureAvecDossierClient;
            if (facture == null) return;

            // Couleur selon état de paiement
            tableau.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                facture.EstPayee ? Color.LightGreen : Color.LightCoral;

            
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

        private void gestion_document_btn_Click(object sender, EventArgs e)
        {
            new ButonDocument().ShowDialog();
            this.Close();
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
