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
using Utils;

namespace CabineAvocat.ui
{
    public partial class GestionDossier : Form
    {
        private int clientSelectionneId = -1;
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        public GestionDossier()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerComboBox();
            ChargerClients();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            profil_btn.ContextMenuStrip = profile_menu;
        }
        private void ChargerComboBox()
        {
            type_client_cbx.Items.AddRange(new[] { "Particulier", "Entreprise", "Association" });
            typeaffaire_cbx.Items.AddRange(new[] { "Pénale", "Civile", "Commerciale", "Famille", "Sociale", "Immobilière", "Administrative", "Douane", "Fiscalité" });
            statut_cbx.Items.AddRange(new[] { "En cours", "En attente" });
        }

        private void ChargerClients()
        {
            tableClient.DataSource = ClientDAO.GetAllClients();
            tableClient.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableClient.Columns["IdClient"].Visible = false;
        }
        


        private void valider_btn_Click(object sender, EventArgs e)
        {
            valider_btn.Enabled = false;

            try
            {
                Console.WriteLine("valider_btn_Click exécuté");

                string nom = nom_client_txt.Text.Trim();
                string prenom = prenom_client_txt.Text.Trim();
                string email = email_txt.Text.Trim();
                string telephone = telephone_client_txt.Text.Trim();
                string adresse = adresse_client_txt.Text.Trim();
                string typeClient = type_client_cbx.SelectedItem?.ToString();

                string titre = titre_txt.Text.Trim();
                string typeAffaire = typeaffaire_cbx.SelectedItem?.ToString();
                string statut = statut_cbx.SelectedItem?.ToString();

                // Vérification des champs du dossier
                if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(typeAffaire) || string.IsNullOrWhiteSpace(statut))
                    throw new ArgumentException("Tous les champs du dossier sont obligatoires.");

                // Vérifie si un client est sélectionné dans le tableau
                if (tableClient.SelectedRows.Count > 0)
                {
                    // Cas 1 : Un client est sélectionné → ajouter uniquement un dossier
                    int idClient = Convert.ToInt32(tableClient.SelectedRows[0].Cells["idClient"].Value);

                    bool dossierOk = DossierDAO.AjouterDossier(titre, typeAffaire, statut, idClient);
                    if (!dossierOk)
                        throw new Exception("Erreur lors de l’ajout du dossier.");

                    MessageBox.Show("Dossier ajouté avec succès ✅", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Cas 2 : Aucun client sélectionné → ajouter un nouveau client puis un dossier

                    // Validation des champs client
                    if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(typeClient))
                        throw new ArgumentException("Le nom et le type de client sont obligatoires.");

                    if (!UtilsFonction.IsValidName(nom))
                        throw new ArgumentException("Le nom ne doit contenir que des lettres.");

                    if (!string.IsNullOrWhiteSpace(prenom) && !UtilsFonction.IsValidName(prenom))
                        throw new ArgumentException("Le prénom ne doit contenir que des lettres.");

                    if (!string.IsNullOrWhiteSpace(email) && !UtilsFonction.IsValidEmail(email))
                        throw new ArgumentException("Email invalide.");

                    if (!string.IsNullOrWhiteSpace(telephone) && !UtilsFonction.IsValidPhoneNumber(telephone))
                        throw new ArgumentException("Numéro de téléphone invalide (9 chiffres pour le Sénégal).");

                    // Formatage
                    nom = UtilsFonction.FormatNom(nom);
                    prenom = UtilsFonction.FormatPrenom(prenom);
                    telephone = UtilsFonction.FormatInternationalPhoneNumber(telephone);

                    Client nouveauClient = new Client
                    {
                        Nom = nom,
                        Prenom = prenom,
                        Email = email,
                        Telephone = telephone,
                        Adresse = adresse,
                        TypeClient = typeClient
                    };

                    bool clientOk = ClientDAO.AjouterClient(nouveauClient);
                    if (!clientOk)
                        throw new Exception("Erreur lors de l’ajout du client.");

                    // Récupérer l'ID du client ajouté
                    List<Client> tous = ClientDAO.GetAllClients();
                    Client dernier = tous.Last();

                    bool dossierOk = DossierDAO.AjouterDossier(titre, typeAffaire, statut, dernier.IdClient);
                    if (!dossierOk)
                        throw new Exception("Erreur lors de l’ajout du dossier.");

                    MessageBox.Show("Client et dossier ajoutés avec succès ✅", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ViderChamps();
                ChargerClients();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                valider_btn.Enabled = true;
            }
        }
        private void ViderChamps()
        {
            nom_client_txt.Text = prenom_client_txt.Text = email_txt.Text = telephone_client_txt.Text = adresse_client_txt.Text = titre_txt.Text = "";
            type_client_cbx.SelectedIndex = -1;
            typeaffaire_cbx.SelectedIndex = -1;
            statut_cbx.SelectedIndex = -1;
        }

        private void tableClient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                clientSelectionneId = Convert.ToInt32(tableClient.Rows[e.RowIndex].Cells["IdClient"].Value);
            }
        }

        private void annuler_btn_Click(object sender, EventArgs e)
        {
            nom_client_txt.Text = "";
            prenom_client_txt.Text = "";
            adresse_client_txt.Text = "";
            email_txt.Text = "";
            telephone_client_txt.Text = "";
            titre_txt.Text = "";
            type_client_cbx.SelectedIndex = -1;
            typeaffaire_cbx.SelectedIndex = -1;
            statut_cbx.SelectedIndex = -1;
            tableClient.ClearSelection();
            clientSelectionneId = -1;
        }

        private void recherche_txt_TextChanged(object sender, EventArgs e)
        {
            string saisie = recherche_txt.Text.Trim();
            string[] mots = saisie.Split(' ');

            string nomRecherche = mots[0];
            string prenomRecherche = mots.Length > 1 ? mots[1] : "";

            List<Client> clients = ClientDAO.GetAllClients();

            var filtrés = clients.Where(c =>
                c.Nom.ToLower().Contains(nomRecherche.ToLower()) &&
                (string.IsNullOrEmpty(prenomRecherche) || c.Prenom.ToLower().Contains(prenomRecherche.ToLower()))
            ).ToList();

            tableClient.DataSource = filtrés;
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
