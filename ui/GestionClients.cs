using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.buton.Secretaire;
using CabineAvocat.dao;
using CabineAvocat.models;
using CabineAvocat.utils;
using GestionBanc;
using Utils;

namespace CabineAvocat.ui
{
    public partial class GestionClients : Form
    {
        List<Client> clients = new List<Client>();
        bool initialisationEnCours = true;
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public GestionClients()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            tableau.SelectionChanged += (s, e) => tableau_SelectionChanged();

            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;

            clients = ClientDAO.GetTousLesClients();
            tableau.DataSource = clients;
            tableau.ClearSelection();
            tableau.Columns["IdClient"].Visible = false; // 🔒 cacher l'ID
            
            initialisationEnCours = false;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }

        private void tableau_SelectionChanged()
        {
            if (initialisationEnCours) return;

            if (tableau.SelectedRows.Count == 0)
            {
                modifier_btn.Enabled = false; // 🔒 désactive le bouton
                return;
            }

            var client = tableau.SelectedRows[0].DataBoundItem as Client;
            if (client == null)
            {
                modifier_btn.Enabled = false;
                return;
            }

            // Remplissage des champs
            nom_txt.Text = client.Nom;
            prenom_txt.Text = client.Prenom;
            email_txt.Text = client.Email;
            tetelephone_txt.Text = client.Telephone;
            adresse_txt.Text = client.Adresse;

            modifier_btn.Enabled = true; // ✅ active le bouton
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

        private void modifier_btn_Click(object sender, EventArgs e)
        {
            if (tableau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un client à modifier.", "Alerte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var client = tableau.SelectedRows[0].DataBoundItem as Client;
            if (client == null) return;

            string nom = nom_txt.Text.Trim();
            string prenom = prenom_txt.Text.Trim();
            string email = email_txt.Text.Trim();
            string telephone = tetelephone_txt.Text.Trim();
            string adresse = adresse_txt.Text.Trim();

            try
            {
                // Validation des champs
                if (!UtilsFonction.IsValidEmail(email))
                    throw new ArgumentException("L'email saisi est invalide.");

                if (!UtilsFonction.IsValidPhoneNumber(telephone))
                    throw new ArgumentException("Le numéro de téléphone n'est pas valide pour le Sénégal.");

                // Formatage des champs
                nom = UtilsFonction.FormatNom(nom);
                prenom = UtilsFonction.FormatPrenom(prenom);
                telephone = UtilsFonction.FormatInternationalPhoneNumber(telephone);

                var parameters = new Dictionary<string, object>
                {
                    { "@IdClient", client.IdClient },
                    { "@Nom", nom },
                    { "@Prenom", prenom },
                    { "@Email", email },
                    { "@Telephone", telephone },
                    { "@Adresse", adresse }
                };

                string query = "UPDATE Client SET Nom = @Nom, Prenom = @Prenom, Email = @Email, Telephone = @Telephone, Adresse = @Adresse WHERE IdClient = @IdClient";

                int affected = DatabaseService.ExecuteUpdate(query, parameters);
                if (affected > 0)
                {
                    MessageBox.Show("Client modifié avec succès 🎯", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RafraichirTableau();
                }
                else
                {
                    MessageBox.Show("Aucune modification effectuée.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RafraichirTableau()
        {
            clients = ClientDAO.GetTousLesClients();
            tableau.DataSource = clients;
            tableau.ClearSelection();

            nom_txt.Clear();
            prenom_txt.Clear();
            email_txt.Clear();
            tetelephone_txt.Clear();
            adresse_txt.Clear();
        }

        private void GestionClients_Load(object sender, EventArgs e)
        {

        }

        private void annuler_btn_Click(object sender, EventArgs e)
        {
            tableau.ClearSelection(); // ❌ désélectionne toutes les lignes

            // 🔄 vide les champs
            nom_txt.Clear();
            prenom_txt.Clear();
            email_txt.Clear();
            tetelephone_txt.Clear();
            adresse_txt.Clear();
        }

        private void recherche_txt_TextChanged(object sender, EventArgs e)
        {
            string filtre = recherche_txt.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtre))
            {
                tableau.DataSource = clients;
                return;
            }

            // ⚡ Séparation en mots (ex: "diop aïcha")
            var termes = filtre.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var filtrés = clients.Where(c =>
                // 🧠 Si un seul mot → filtre par nom ou prénom
                (termes.Length == 1 &&
                 (c.Nom.ToLower().Contains(termes[0]) || c.Prenom.ToLower().Contains(termes[0])))

                // 🔍 Si deux mots → filtre par nom suivi de prénom (ordre souple)
                || (termes.Length >= 2 &&
                    ((c.Nom.ToLower().Contains(termes[0]) && c.Prenom.ToLower().Contains(termes[1])) ||
                     (c.Nom.ToLower().Contains(termes[1]) && c.Prenom.ToLower().Contains(termes[0]))))
            ).ToList();

            tableau.DataSource = filtrés;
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
