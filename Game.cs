using System;
using System.Drawing;
using System.Windows.Forms;
using AutumnYun.Data;
using AutumnYun.Systems;

namespace AutumnYun
{
    public class Game : Form
    {
        private GameState state = new GameState();
        private Timer timer = new Timer();
        private System.Collections.Generic.Dictionary<string, string> dialogues;

        public Game()
        {
            Text = "AutumnYun";
            ClientSize = new Size(Data.Data.ScreenW, Data.Data.ScreenH);
            DoubleBuffered = true;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            state = SaveDB.Load();
            LoadDialogues();

            timer.Interval = 16;
            timer.Tick += (s, e) => Invalidate();
            timer.Start();

            KeyDown += OnKey;
        }

        private void LoadDialogues()
        {
            dialogues = new System.Collections.Generic.Dictionary<string, string>();
        }

        private void OnKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) state.PlayerY -= 8;
            if (e.KeyCode == Keys.S) state.PlayerY += 8;
            if (e.KeyCode == Keys.A) state.PlayerX -= 8;
            if (e.KeyCode == Keys.D) state.PlayerX += 8;
            if (e.KeyCode == Keys.E) Interact();
            if (e.KeyCode == Keys.F5) SaveDB.Save(state);
        }

        private void Interact()
        {
            foreach (var npc in NpcDatabase.All)
            {
                float dx = npc.X - state.PlayerX;
                float dy = npc.Y - state.PlayerY;
                if (dx * dx + dy * dy < 60 * 60)
                {
                    int trust = state.GetTrust(npc.Id);
                    state.AddTrust(npc.Id, 1);
                    MessageBox.Show($"{npc.Name} (доверие {trust}): Привет, Лилия!", "Диалог");
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.FromArgb(70, 90, 55));

            // Дорога
            using (var road = new SolidBrush(Color.FromArgb(120, 95, 70)))
                g.FillRectangle(road, 0, 320, Data.Data.ScreenW, 70);

            // Дома семей
            using (var house = new SolidBrush(Color.FromArgb(150, 90, 60)))
            using (var roof = new SolidBrush(Color.FromArgb(110, 50, 40)))
            {
                foreach (var f in Families.All)
                {
                    g.FillRectangle(house, f.HouseX, f.HouseY, 80, 60);
                    g.FillPolygon(roof, new Point[] {
                        new Point(f.HouseX, f.HouseY),
                        new Point(f.HouseX + 40, f.HouseY - 30),
                        new Point(f.HouseX + 80, f.HouseY)
                    });
                }
            }

            // NPC
            using (var npcBrush = new SolidBrush(Color.FromArgb(230, 180, 120)))
            {
                foreach (var n in NpcDatabase.All)
                    g.FillRectangle(npcBrush, n.X, n.Y, 16, 24);
            }

            // Игрок
            using (var p = new SolidBrush(Color.FromArgb(220, 100, 150)))
                g.FillRectangle(p, state.PlayerX, state.PlayerY, 24, 36);

            // HUD
            using (var f = new Font("Segoe UI", 14, FontStyle.Bold))
            using (var b = new SolidBrush(Color.Wheat))
            {
                g.DrawString($"Осень 2001 | День {state.Day} | {state.Money} юн | Доверие {state.CityTrust}", f, b, 20, 20);
                g.DrawString("[WASD] ходить | [E] говорить | [F5] сохранить", f, b, 20, 50);
            }
        }
    }
}
