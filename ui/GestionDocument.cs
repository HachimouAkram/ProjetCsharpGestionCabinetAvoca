using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
    
    public partial class GestionDocument : Form
    {
        private int dossierSelectionneId = -1;
        private string cheminFichierLocal = "";
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public GestionDocument()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            InitialiserTypeDocument();
            ChargerTableau();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
            tableau.CellFormatting += tableau_CellFormatting;

        }
        private void InitialiserTypeDocument()
        {
            type_document_cbx.Items.AddRange(new[] {
                "Pièce d'identité", "Contrat", "Attestation", "Rapport", "Jugement", "Courrier", "Image", "PDF", "Audio", "Autre"
            });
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




        private void ChargerTableau()
        {
            tableau.DataSource = DossierDAO.GetDossiersAvecClient();
            tableau.Columns["IdDossier"].HeaderText = "Num Dossier";
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.Columns["statut"].Visible = false;
        }

        private void valider_btn_Click(object sender, EventArgs e)
        {
            if (dossierSelectionneId <= 0)
            {
                MessageBox.Show("Sélectionnez un dossier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nomFichier = nom_fichier_txt.Text.Trim();
            string type = type_document_cbx.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nomFichier) || string.IsNullOrEmpty(type) || string.IsNullOrEmpty(cheminFichierLocal))
            {
                MessageBox.Show("Remplissez tous les champs et téléversez un fichier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string destination = Path.Combine(Application.StartupPath, "Documents", fichier_txt.Text);
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(cheminFichierLocal, destination, true);

            var doc = new Document
            {
                NomFichier = nomFichier,
                TypeDocument = type,
                CheminFichier = destination,
                IdDossier = dossierSelectionneId
            };

            if (DocumentDAO.AjouterDocument(doc))
            {
                MessageBox.Show("Document enregistré.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderChamps();
            }
            else
            {
                MessageBox.Show("Erreur lors de l'enregistrement.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void televersser_btn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    fichier_txt.Text = ofd.SafeFileName;
                    cheminFichierLocal = ofd.FileName;
                }
            }
        }

        private void tableau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dossierSelectionneId = Convert.ToInt32(tableau.Rows[e.RowIndex].Cells["IdDossier"].Value);
            }
        }

        private void anniler_btn_Click(object sender, EventArgs e)
        {
            ViderChamps();
            dossierSelectionneId = -1;
            tableau.ClearSelection();
        }

        private void ViderChamps()
        {
            nom_fichier_txt.Text = "";
            fichier_txt.Text = "";
            type_document_cbx.SelectedIndex = -1;
            recherch_txt.Text = "";
            cheminFichierLocal = "";
            ChargerTableau();
        }

        private void recherch_txt_TextChanged(object sender, EventArgs e)
        {
            string saisie = recherch_txt.Text.Trim().ToLower();
            string[] mots = saisie.Split(' ');
            string nom = mots[0];
            string prenom = mots.Length > 1 ? mots[1] : "";

            var dossiers = DossierDAO.GetDossiersAvecClient().Where(d =>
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

        private void gestion_facture_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Facturer());
        }

        private void payement_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Payer());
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
