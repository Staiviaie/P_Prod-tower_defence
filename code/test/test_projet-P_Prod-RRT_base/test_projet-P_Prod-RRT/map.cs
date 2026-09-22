using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test_projet_P_Prod_RRT
{
    public partial class map : Form
    {
        // Variables pour suivre l'état de la souris
        private bool isPanning = false;
        private Point mouseStartPos;

        // Variables représentant la position actuelle de la "caméra" ou carte
        private int mapOffsetX = 0;
        private int mapOffsetY = 0;
        bool orderfromtower = false;

        int currentlocation_X = 0;
        int currentlocation_Y = 0;

        Button buttontest = new Button();

        Label label1 = new Label();

        Panel shadow_button = new Panel();

        const int LOCABUTTON1_X = 300;
        const int LOCABUTTON1_Y = 700;
        public map()
        {
            InitializeComponent();

            // Active le DoubleBuffered pour éviter que la carte ne clignote (flicker)
            this.DoubleBuffered = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            shadow_button.Size = new Size(100, 100);
            label1.BackColor = Color.LightBlue;
            this.Controls.Add(label1);
            this.Controls.Add(buttontest);

            buttontest.Tag = buttontest.Location;
            buttontest.MouseDown += Button_pressed;
            buttontest.MouseUp += Button_on_relese;
            buttontest.Location = new Point(LOCABUTTON1_X, LOCABUTTON1_Y);
        }

        // 1. L'utilisateur clique : on démarre le déplacement
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) // Clic gauche
            {
                if (!orderfromtower)
                {
                    isPanning = true;
                    
                }
                mouseStartPos = e.Location; // Enregistre le point de départ du clic
            }
        }
        
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isPanning || orderfromtower)
            {
                // Calcule la distance parcourue par la souris
                int deltaX = e.X - mouseStartPos.X;
                int deltaY = e.Y - mouseStartPos.Y;

                // Met à jour la position de la carte
                mapOffsetX += deltaX;
                mapOffsetY += deltaY;

                // Le point de départ devient la position actuelle pour le prochain mouvement
                mouseStartPos = e.Location;

                // Redessine le formulaire (appelle OnPaint)
                this.Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                isPanning = false;
            }
        }

        // 4. Dessin de la carte en fonction du décalage (Offset)
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (orderfromtower)
            {
                shadow_button.Location = new Point(mouseStartPos.X - (shadow_button.Width / 2), mouseStartPos.Y - (shadow_button.Height / 2));
                g.FillRectangle(Brushes.DarkGreen,currentlocation_X,currentlocation_Y, 800, 600);
            }
            else
            {
                // Exemple : Dessiner un rectangle ou une image de fond qui bouge avec la souris
                // Remplacez par votre propre logique ou e.Graphics.DrawImage(...)
                g.FillRectangle(Brushes.DarkGreen, mapOffsetX + 50, mapOffsetY + 50, 800, 600);
                currentlocation_X = mapOffsetX + 50;
                currentlocation_Y = mapOffsetY + 50;
                //buttontest.Location = new Point(mapOffsetX + 60, mapOffsetY + 500);
                label1.Text = Convert.ToString("X : " + mapOffsetX + "  Y : " + mapOffsetY);
                label1.Location = new Point(10, 10);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Exemple : Détecte si la touche Échap (Escape) est pressée
            if (e.KeyCode == Keys.Escape)
            {
                MessageBox.Show("La touche Échap a été pressée !");
            }
        }

        private void Button_pressed(object sender, EventArgs e)
        {
            Button button_presser = (Button)sender;
            shadow_button.Location = button_presser.Location;
            shadow_button.BackColor = Color.White;
            this.Controls.Add(shadow_button);

            orderfromtower = true;
            MouseEventArgs d = new MouseEventArgs(MouseButtons.Left, 1, 300, 500, 0);
            OnMouseMove(d);
        }

        private void Button_on_relese(object sender, EventArgs e)
        {
            /*Button buttontours = new Button();
            buttontours.Location = new Point(50, 50);
            this.Controls.Add(buttontours);*/
            this.Controls.Remove(shadow_button);

            orderfromtower = false;
            /*MouseEventArgs d = new MouseEventArgs(MouseButtons.Left, 0, 300, 500, 0);
            OnMouseUp(d);*/
        }
    }
}
