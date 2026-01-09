using System;
using System.Drawing;
using System.Windows.Forms;
using CabineAvocat.ui;

namespace CabineAvocat
{
    public partial class ModernSidebarControl : UserControl
    {
        private Panel panelSidebar;
        private Button btnGestionClient;
        private Button btnGestionDossier;
        private Button btnGestionDocument;

        public ModernSidebarControl()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // 🧱 Panneau latéral
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(35, 35, 45)
            };

            // 🎨 Boutons avec style
            btnGestionClient = CreateSidebarButton("Gestion des Clients");
            btnGestionClient.Click += BtnGestionClient_Click;

            btnGestionDossier = CreateSidebarButton("Gestion des Dossiers");
            btnGestionDossier.Click += BtnGestionDossier_Click;

            btnGestionDocument = CreateSidebarButton("Gestion des Documents");
            btnGestionDocument.Click += BtnGestionDocument_Click;

            // 📎 Ajout dans l'ordre souhaité
            panelSidebar.Controls.Add(btnGestionClient);
            panelSidebar.Controls.Add(btnGestionDossier);
            panelSidebar.Controls.Add(btnGestionDocument);

            // 🧩 Ajout du panneau au contrôle
            Controls.Add(panelSidebar);
        }

        private Button CreateSidebarButton(string text)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 55,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                BackColor = Color.FromArgb(45, 45, 55),
                FlatAppearance = { BorderSize = 0 }
            };
        }

        // 🖱️ Clic sur "Gestion des Clients"
        private void BtnGestionClient_Click(object sender, EventArgs e)
        {
            var form = new GestionClients
            {
                StartPosition = FormStartPosition.CenterScreen
            };
            form.Show();
            this.FindForm()?.Close();
        }

        // 🖱️ Clic sur "Gestion des Dossiers"
        private void BtnGestionDossier_Click(object sender, EventArgs e)
        {
            var form = new GestionDossier
            {
                StartPosition = FormStartPosition.CenterScreen
            };
            form.Show();
            this.FindForm()?.Close();
        }

        // 🖱️ Clic sur "Gestion des Documents"
        private void BtnGestionDocument_Click(object sender, EventArgs e)
        {
            var form = new GestionDocument
            {
                StartPosition = FormStartPosition.CenterScreen
            };
            form.Show();
            this.FindForm()?.Close();
        }
    }
}
