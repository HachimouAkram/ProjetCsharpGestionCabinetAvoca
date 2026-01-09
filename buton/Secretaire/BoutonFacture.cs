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
using CabineAvocat.ui;

namespace CabineAvocat.buton.Secretaire
{
    public partial class BoutonFacture : Form
    {
        public BoutonFacture()
        {
            InitializeComponent();
            InitializeDesign();
        }
        private void InitializeDesign()
        {
            this.Text = "🔧 Actions sur les dossiers";
            this.Size = new Size(360, 230);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 🗂️ Voir
            Button btnVoir = CreateStyledButton("🗂️ Voir Les Facture", Color.FromArgb(0, 120, 215));
            btnVoir.Location = new Point(40, 30);
            btnVoir.Click += (s, e) =>
            {
                new VoirFacture().Show();
                this.Close();
            };

            // ➕ Ajouter
            Button btnAjouter = CreateStyledButton("➕ Cree une facture", Color.FromArgb(60, 180, 75));
            btnAjouter.Location = new Point(40, 85);
            btnAjouter.Click += (s, e) =>
            {
                new Facturer().Show();
                this.Close();
            };

            // ✏️ Modifier
            Button btnModifier = CreateStyledButton("✏️ Modifier un dossier", Color.FromArgb(255, 140, 0));
            btnModifier.Location = new Point(40, 140);
            btnModifier.Click += (s, e) =>
            {
                new ModifierDossier().Show();
                this.Close();
            };

            Controls.Add(btnVoir);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
        }

        private Button CreateStyledButton(string text, Color baseColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(260, 40),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = baseColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) => btn.BackColor = ControlPaint.Light(baseColor);
            btn.MouseLeave += (s, e) => btn.BackColor = baseColor;

            return btn;
        }
    }
}
