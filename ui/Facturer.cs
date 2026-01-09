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
    public partial class Facturer : Form
    {
        private int dossierSelectionneId = -1;
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public Facturer()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerTableau();
            tableau.CellFormatting += tableau_CellFormatting;
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            button1.ContextMenuStrip = profile_menu;
        }
        private void ChargerTableau()
        {
            tableau.DataSource = FactureDAO.GetDossiersNonFacturés();
            tableau.Columns["IdDossier"].HeaderText = "Numéro Dossier";
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.Columns["Statut"].Visible = false;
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


        private void valider_txt_Click(object sender, EventArgs e)
        {
            if (dossierSelectionneId <= 0)
            {
                MessageBox.Show("Veuillez sélectionner un dossier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(montant_txt.Text.Trim(), out decimal montant) || montant <= 0)
            {
                MessageBox.Show("Veuillez entrer un montant valide (supérieur à 0).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Facture f = new Facture
            {
                Montant = montant,
                EstPayee = payement_radio.Checked,
                IdDossier = dossierSelectionneId
            };

            if (FactureDAO.AjouterFacture(f))
            {
                MessageBox.Show("Facture enregistrée.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderFormulaire();
            }
            else
            {
                MessageBox.Show("Erreur lors de l'enregistrement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ViderFormulaire()
        {
            montant_txt.Text = "";
            payement_radio.Checked = false;
            recherche_txt.Text = "";
            tableau.ClearSelection();
            dossierSelectionneId = -1;
            ChargerTableau();
        }

        

        private void tableau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dossierSelectionneId = Convert.ToInt32(tableau.Rows[e.RowIndex].Cells["IdDossier"].Value);
            }
        }

        private void annulee_btn_Click(object sender, EventArgs e)
        {
            ViderFormulaire();
        }

        private void recherche_txt_TextChanged(object sender, EventArgs e)
        {
            string saisie = recherche_txt.Text.Trim().ToLower();
            string[] mots = saisie.Split(' ');
            string nom = mots[0];
            string prenom = mots.Length > 1 ? mots[1] : "";

            var dossiers = FactureDAO.GetDossiersNonFacturés().Where(d =>
                d.NomClient.ToLower().Contains(nom) &&
                (string.IsNullOrEmpty(prenom) || d.PrenomClient.ToLower().Contains(prenom))
            ).ToList();

            tableau.DataSource = dossiers;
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

        private void utilisateur_connecter_txt_Click(object sender, EventArgs e)
        {
            
        }

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new AccueilSecretaire());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            profile_menu.Show(button1, new Point(0, button1.Height));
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

        private void Facturer_Load(object sender, EventArgs e)
        {

        }
    }
}
