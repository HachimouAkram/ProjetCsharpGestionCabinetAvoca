using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.dao;
using CabineAvocat.models;
using GestionBanc.Helpers;
using GestionBanc;
using CabineAvocat.utils;
using CabineAvocat.buton.Admin;
using Utils;

namespace CabineAvocat.ui
{
    public partial class AjouterUtilisateur : Form
    {
        
        ContextMenuStrip profile_menu = new ContextMenuStrip();
        private List<Utilisateur> utilisateurs = new List<Utilisateur>();
        public AjouterUtilisateur()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            ChargerRoles();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            profile_menu.Items.Add("Voir profil", null, VoirProfil_Click);
            profile_menu.Items.Add("Se déconnecter", null, Deconnexion_Click);

            button1.ContextMenuStrip = profile_menu;
            

            ChargerTableau();

        }
        private void ChargerTableau()
        {
            utilisateurs = UtilisateurDAO.GetTousLesUtilisateursSansMotDePasse();
            tableau_utilisateur.DataSource = utilisateurs;
            tableau_utilisateur.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau_utilisateur.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tableau_utilisateur.Columns["IdUtilisateur"].Visible = false;
            tableau_utilisateur.Columns["Nom"].HeaderText = "Nom complet";
            tableau_utilisateur.Columns["Email"].HeaderText = "Adresse email";
            tableau_utilisateur.Columns["MotDePasse"].Visible = false;
            tableau_utilisateur.Columns["Role"].HeaderText = "Fonction";
        }
        private void ChargerRoles()
        {
            
            role_cbx.DataSource = Enum.GetValues(typeof(Role));
        }

        private void valider_btn_Click(object sender, EventArgs e)
        {
            string nomCompletBrut = nom_txt.Text.Trim();
            string email = email_txt.Text.Trim();
            string motDePasse = "passer123"; // Mot de passe par défaut
            string role = role_cbx.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nomCompletBrut) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Séparer nom et prénom
            string[] parties = nomCompletBrut.Split(' ');
            if (parties.Length < 2)
            {
                MessageBox.Show("Veuillez entrer le nom suivi du prénom, séparés par un espace.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nomPart = parties[0];
            string prenomPart = string.Join(" ", parties.Skip(1)); // Gère les prénoms composés

            try
            {
                string nom = UtilsFonction.FormatNom(nomPart);
                string prenom = UtilsFonction.FormatPrenom(prenomPart);

                if (!UtilsFonction.IsValidEmail(email))
                {
                    MessageBox.Show("Adresse email invalide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string motDePasseCrypte = SecurityHelper.HashPassword(motDePasse);
                string nomComplet = nom + " " + prenom;

                string query = "INSERT INTO Utilisateur (Nom, Email, MotDePasse, Role) VALUES (@Nom, @Email, @MotDePasse, @Role)";
                SqlCommand cmd = new SqlCommand(query, DatabaseService.GetConnection());
                cmd.Parameters.AddWithValue("@Nom", nomComplet);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@MotDePasse", motDePasseCrypte);
                cmd.Parameters.AddWithValue("@Role", role);

                int lignes = cmd.ExecuteNonQuery();
                if (lignes > 0)
                {
                    MessageBox.Show("Utilisateur ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    nom_txt.Text = "";
                    email_txt.Text = "";
                    role_cbx.SelectedIndex = 0;

                    Role roleEnum = Enum.TryParse(role, out Role r) ? r : Role.SECRETAIRE;

                    utilisateurs.Add(new Utilisateur
                    {
                        IdUtilisateur = GetLastInsertedUtilisateurId(),
                        Nom = nomComplet,
                        Email = email,
                        MotDePasse = null,
                        Role = roleEnum
                    });

                    ChargerTableau();
                }
                else
                {
                    MessageBox.Show("Échec de l'ajout.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static int GetLastInsertedUtilisateurId()
        {
            string query = "SELECT TOP 1 IdUtilisateur FROM Utilisateur ORDER BY IdUtilisateur DESC";
            using (SqlDataReader reader = DatabaseService.ExecuteQuery(query, new Dictionary<string, object>()))
            {
                if (reader.Read())
                {
                    return (int)reader["IdUtilisateur"];
                }
            }
            return 0; // ou -1 si aucun trouvé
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

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Accueil());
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

    }
}
