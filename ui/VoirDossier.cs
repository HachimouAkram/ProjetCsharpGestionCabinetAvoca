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
using CabineAvocat.utils;

namespace CabineAvocat.ui
{
    public partial class VoirDossier : Form
    {
        public VoirDossier()
        {
            this.WindowState = FormWindowState.Maximized;
            InitializeComponent();
            int id = Session.UtilisateurConnecteId;
            string nomComplet = UtilisateurDAO.GetNomCompletUtilisateur(id);
            utilisateur_connecter_txt.Text = nomComplet;

            tableau.DataSource = DossierDAO.GetTousLesDossiersAvecClient();
            tableau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            tableau.Columns["IdDossier"].HeaderText = "N° Dossier";
            tableau.Columns["Titre"].HeaderText = "Titre du dossier";
            tableau.Columns["TypeAffaire"].HeaderText = "Type d'affaire";
            tableau.Columns["Statut"].HeaderText = "Statut";
            tableau.Columns["NomClient"].HeaderText = "Nom";
            tableau.Columns["PrenomClient"].HeaderText = "Prénom";
            tableau.Columns["DateCreation"].Visible = false;

            tableau.CellFormatting += tableau_CellFormatting; // 👈 Important
        }

        private void tableau_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (tableau.Columns[e.ColumnIndex].Name == "Statut")
            {
                string statut = e.Value?.ToString();

                if (statut != null)
                {
                    DataGridViewRow row = tableau.Rows[e.RowIndex];
                    Color backColor = Color.White;
                    string icone = "";

                    switch (statut)
                    {
                        case "En cours":
                            backColor = Color.LightBlue;
                            icone = "📁";
                            break;
                        case "Clôturé":
                            backColor = Color.LightGreen;
                            icone = "✅";
                            break;
                        case "Suspendu":
                            backColor = Color.LightGray;
                            icone = "⏸️";
                            break;
                        case "Annulé":
                            backColor = Color.IndianRed;
                            icone = "❌";
                            break;
                        case "Transmis":
                            backColor = Color.Khaki;
                            icone = "📤";
                            break;
                        case "En attente":
                            backColor = Color.LightGoldenrodYellow;
                            icone = "⏳";
                            break;
                        case "Résolu":
                            backColor = Color.MediumSeaGreen;
                            icone = "✔️";
                            break;
                        case "En préparation":
                            backColor = Color.LightSteelBlue;
                            icone = "📝";
                            break;
                        case "En appel":
                            backColor = Color.Plum;
                            icone = "📨";
                            break;
                    }

                    // Appliquer la couleur de fond à toute la ligne
                    row.DefaultCellStyle.BackColor = backColor;

                    // Ajouter l'icône dans la cellule
                    e.Value = icone + " " + statut;
                }
            }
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


        private void tableau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void accueil_btn_Click(object sender, EventArgs e)
        {
            OuvrirEtFermer(new Accueil());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
