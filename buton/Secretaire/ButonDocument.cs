using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CabineAvocat.ui;

namespace CabineAvocat.buton.Secretaire
{
    public partial class ButonDocument : Form
    {
        public ButonDocument()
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
            Button btnVoir = CreateStyledButton("🗂️ Voir ", Color.FromArgb(0, 120, 215));
            btnVoir.Location = new Point(40, 30);
            btnVoir.Click += (s, e) =>
            {
                new VoirDocument().Show();
                this.Close();
            };

            // ➕ Ajouter
            Button btnAjouter = CreateStyledButton("➕ Créer", Color.FromArgb(60, 180, 75));
            btnAjouter.Location = new Point(40, 85);
            btnAjouter.Click += (s, e) =>
            {
                new GestionDocument().Show();
                this.Close();
            };

            

            Controls.Add(btnVoir);
            Controls.Add(btnAjouter);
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
