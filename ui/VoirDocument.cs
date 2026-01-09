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
    public partial class VoirDocument : Form
    {
        public VoirDocument()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;
            tableau.DataSource = DocumentDAO.GetTousLesDocuments();
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tableau.Columns["IdDocument"].Visible = false;
            tableau.Columns["NomFichier"].HeaderText = "Nom Fichier";
            tableau.Columns["TypeDocument"].HeaderText = "Type";
            tableau.Columns["DateAjout"].HeaderText = "Ajouté le";
            tableau.Columns["CheminFichier"].HeaderText = "Chemin du fichier";
            tableau.Columns["NomClient"].HeaderText = "Nom du client";
            tableau.Columns["PrenomClient"].HeaderText = "Prénom";
            tableau.Columns["TitreDossier"].HeaderText = "Dossier";
        }

        private void voir_fichier_btn_Click(object sender, EventArgs e)
        {
            if (tableau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un document à afficher.", "Alerte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var document = tableau.SelectedRows[0].DataBoundItem as DocumentAvecClient;
            if (document == null || string.IsNullOrWhiteSpace(document.CheminFichier))
            {
                MessageBox.Show("Ce document n’a pas de chemin de fichier défini.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(document.CheminFichier);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l’ouverture du fichier : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void VoirDocument_Load(object sender, EventArgs e)
        {

        }
    }
}
