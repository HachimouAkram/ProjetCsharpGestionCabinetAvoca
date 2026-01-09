using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.dao;
using CabineAvocat.models;
using CabineAvocat.utils;
using GestionBanc.Helpers;

namespace CabineAvocat.ui
{
    public partial class Connexion : Form
    {
        
        public Connexion()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            password_txt.UseSystemPasswordChar = true;

        }

        public static string ConnectionString { get; internal set; }

        public static string Prompt(string message)
        {
            Form form = new Form();
            form.Width = 300;
            form.Height = 150;
            form.Text = message;

            Label label = new Label() { Left = 10, Top = 10, Text = message, Width = 250 };
            TextBox textBox = new TextBox() { Left = 10, Top = 40, Width = 250, PasswordChar = '*' };
            Button buttonOk = new Button() { Text = "OK", Left = 10, Width = 100, Top = 70, DialogResult = DialogResult.OK };

            form.Controls.Add(label);
            form.Controls.Add(textBox);
            form.Controls.Add(buttonOk);
            form.AcceptButton = buttonOk;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
        }
        private void connexion_btn_Click(object sender, EventArgs e)
        {
            string email = email_txt.Text.Trim();
            string motDePasse = password_txt.Text.Trim();

            Utilisateur utilisateur = UtilisateurDAO.Connexion(email, motDePasse);

            if (utilisateur != null)
            {
                Session.UtilisateurConnecteId = utilisateur.IdUtilisateur;

                bool motDePasseParDefaut = utilisateur.MotDePasse == SecurityHelper.HashPassword("passer123");

                if (motDePasseParDefaut)
                {
                    string nouveau = Prompt("Saisir nouveau mot de passe:");
                    string confirmer = Prompt("Confirmer le nouveau mot de passe:");

                    if (!string.IsNullOrEmpty(nouveau) && nouveau == confirmer)
                    {
                        UtilisateurDAO.ChangerMotDePasse(utilisateur.IdUtilisateur, nouveau);
                        MessageBox.Show("Mot de passe mis à jour.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Erreur : Les mots de passe ne correspondent pas ou sont vides.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (utilisateur.Role == Role.SECRETAIRE)
                {
                    AccueilSecretaire accueil = new AccueilSecretaire();
                    accueil.Show();
                    this.Hide();
                }
                else if (utilisateur.Role == Role.ADMIN) // "Role" semble être une valeur générique, à remplacer par un vrai rôle
                {
                    Accueil accueil = new Accueil();
                    accueil.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Oups !!! Vous n avez pas le droit d accé sur cette aplication.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void voir_mdp_pic_Click(object sender, EventArgs e)
        {
            password_txt.UseSystemPasswordChar = !password_txt.UseSystemPasswordChar;
        }
    }
}
