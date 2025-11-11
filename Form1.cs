using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace Bomb_Rain
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random r = new Random();
        int speed_1 = 0, speed_2 = 0, score = 0;

        const int PlayerSpeed = 20;

        private void Form1_Load(object sender, EventArgs e)
        {
            bomb1.Location = new Point(r.Next(0, ClientSize.Width - bomb1.Width), r.Next(0, 100));
            bomb2.Location = new Point(r.Next(0, ClientSize.Width - bomb2.Width), r.Next(0, 100));

            if (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
            {
                Form1_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Hazır olun, oyun başlayır.\n" +
                    "İdarəetmə üçün <- və -> düymələrindən istifadə edin.", "Məlumat", MessageBoxButtons.OK);

                man.Location = new Point((ClientSize.Width - man.Width) / 2, 383);
                left.Location = new Point(man.Location.X, man.Location.Y + 14);
                right.Location = new Point(man.Location.X, man.Location.Y + 14);

                man.Visible = true;
                left.Visible = false;
                right.Visible = false;

                speed_1 = 0;
                speed_2 = 0;
                score = 0;
                timer1.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (left.Bounds.IntersectsWith(bomb1.Bounds) || left.Bounds.IntersectsWith(bomb2.Bounds) ||
               right.Bounds.IntersectsWith(bomb1.Bounds) || right.Bounds.IntersectsWith(bomb2.Bounds) ||
               man.Bounds.IntersectsWith(bomb1.Bounds) || man.Bounds.IntersectsWith(bomb2.Bounds))
            {
                timer1.Stop();

                try
                {
                    string soundPath = Path.Combine(Application.StartupPath, "explosion.wav");
                    SoundPlayer sound = new SoundPlayer(soundPath);
                    sound.Play();
                }
                catch (Exception)
                {
                }

                DialogResult d = MessageBox.Show($"Siz partladınız! Yığdığınız xal: {score}.\n" +
                    $"Yeni oyuna başlamaq istəyirsiniz?", "Xəbərdarlıq", MessageBoxButtons.YesNo);

                if (d == DialogResult.Yes)
                {
                    Form1_Load(sender, e);
                }
                else
                {
                    this.Close();
                }
            }

            if (bomb1.Location.Y >= ClientSize.Height)
            {
                bomb1.Location = new Point(r.Next(0, ClientSize.Width - bomb1.Width), r.Next(0, 100));

                if (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
                {
                    while (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
                        bomb1.Location = new Point(r.Next(0, ClientSize.Width - bomb1.Width), r.Next(0, 100));
                }
                speed_1 = 0;
                score += 5;
            }

            if (bomb2.Location.Y >= ClientSize.Height)
            {
                bomb2.Location = new Point(r.Next(0, ClientSize.Width - bomb2.Width), r.Next(0, 100));

                if (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
                {
                    while (bomb1.Bounds.IntersectsWith(bomb2.Bounds))
                        bomb2.Location = new Point(r.Next(0, ClientSize.Width - bomb2.Width), r.Next(0, 100));
                }
                speed_2 = 0;
                score += 5;
            }

            speed_1++;
            speed_2++;
            bomb1.Top += speed_1;
            bomb2.Top += speed_2;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                man.Visible = false;
                right.Visible = false;
                left.Visible = true;

                if (left.Left - PlayerSpeed > 0)
                {
                    left.Left -= PlayerSpeed;
                }
                else
                {
                    left.Left = 0;
                }
                right.Location = left.Location;
            }

            if (e.KeyCode == Keys.Right)
            {
                man.Visible = false;
                left.Visible = false;
                right.Visible = true;

                int rightBoundary = ClientSize.Width - right.Width;

                if (right.Left + PlayerSpeed < rightBoundary)
                {
                    right.Left += PlayerSpeed;
                }
                else
                {
                    right.Left = rightBoundary;
                }
                left.Location = right.Location;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            man.Location = new Point(left.Location.X, left.Location.Y - 14);

            int rightBoundary = ClientSize.Width - man.Width;

            if (man.Left > rightBoundary)
            {
                man.Left = rightBoundary;
            }

            man.Visible = true;
            if (left.Visible)
            {
                left.Visible = false;
            }
            if (right.Visible)
            {
                right.Visible = false;
            }
        }
    }
}