using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using Timer = System.Windows.Forms.Timer;
namespace AutumnYun
{
    public enum GameScreen { MainMenu, Settings, CreateWorld, Playing }

    public class GameState
    {
        public int Seed { get; set; } = 2001;
        public float X { get; set; } = 4800;
        public float Y { get; set; } = 4800;
        public float Z { get; set; } = 0;
        public float VZ { get; set; } = 0;
        public int Money { get; set; } = 500;
        public int Trust { get; set; } = 10;
        public int Day { get; set; } = 1;
        public float Hour { get; set; } = 8f;
        public int RenderDistance { get; set; } = 15;
        public bool VSync { get; set; } = true;
        public Dictionary<string, int> Inv { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> NpcTrust { get; set; } = new Dictionary<string, int>();
        public List<CropPlot> Plots { get; set; } = new List<CropPlot>();
    }

    public class CropPlot
    {
        public float X { get; set; }
        public float Y { get; set; }
        public string Crop { get; set; } = "";
        public bool Watered { get; set; }
        public float GrowTime { get; set; }
        public bool Ready => GrowTime >= 240f && Crop != "";
    }

    public class NpcDef
    {
        public string Id;
        public string Name;
        public string Family;
        public float HomeX, HomeY;
        public float X, Y, Z;
        public float TargetX, TargetY;
        public string State = "walk"; // walk, eat, sleep
        public float StateTimer = 0;
        public string[] Low, Mid, High;
    }

    public class Game : Form
    {
        private const int ChunkSize = 32;
        private const int WorldChunks = 300; // 300x300 = 90 000 чанков
        private const float GameMinutesPerSecond = 6f; // 1 сек реального времени = 6 игровых минут

        private GameScreen screen = GameScreen.MainMenu;
        private GameState state = new GameState();
        private Timer timer = new Timer();
        private System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        private double lastTime = 0;

        private List<NpcDef> npcs = new List<NpcDef>();
        private List<(string name, float x, float y)> houses = new List<(string, float, float)>();
        private List<RectangleF> menuButtons = new List<RectangleF>();
        private string[] menuLabels = { "Новая игра", "Создать мир (90 000 чанков)", "Настройки", "Выход" };
        private int hoveredMenu = -1;

        private bool showInventory = false;
        private string dialogText = "";
        private string dialogName = "";
        private float dialogTimer = 0;
        private string toast = "";
        private float toastTimer = 0;

        // Камера
        private float camX = 0, camY = 0;
        private const string DbFile = "save.db";

        public Game()
        {
            Text = "AutumnYun — Осень 2001";
            ClientSize = new Size(1280, 720);
            DoubleBuffered = true;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            InitTownLayout();
            LoadDialoguesAndSpawnNpcs();
            LoadFromDb();

            timer.Interval = 16;
            timer.Tick += (s, e) => Tick();
            timer.Start();
        }

        private void InitTownLayout()
        {
            float baseX = 4500, baseY = 4500;
            houses = new List<(string, float, float)>
            {
                ("Семья Лилии", baseX + 120, baseY + 120), ("Маяк", baseX + 330, baseY + 90),
                ("Мельница", baseX + 540, baseY + 100), ("Бин-Бин", baseX + 750, baseY + 95),
                ("Пекарня", baseX + 970, baseY + 115), ("Кузница", baseX + 110, baseY + 310),
                ("Почта/Радио", baseX + 330, baseY + 300), ("Школа", baseX + 550, baseY + 320),
                ("Рыбаки", baseX + 780, baseY + 305), ("Больница", baseX + 990, baseY + 320),
                ("Газета", baseX + 140, baseY + 500), ("Ферма", baseX + 350, baseY + 510),
                ("Мастера", baseX + 570, baseY + 530), ("Старожилы", baseX + 800, baseY + 505),
                ("Травники", baseX + 1010, baseY + 520)
            };

            if (state.Plots == null || state.Plots.Count == 0)
            {
                state.Plots = new List<CropPlot>();
                for (int i = 0; i < 6; i++)
                {
                    state.Plots.Add(new CropPlot { X = baseX + 620 + i * 55, Y = baseY + 420 });
                }
            }
        }

        private void LoadDialoguesAndSpawnNpcs()
        {
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "dialogues.json");
            if (!File.Exists(jsonPath)) jsonPath = "dialogues.json";

            if (File.Exists(jsonPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
                int idx = 0;
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    var v = prop.Value;
                    var home = houses[idx % houses.Count];
                    var def = new NpcDef
                    {
                        Id = prop.Name,
                        Name = v.GetProperty("name").GetString(),
                        Family = v.GetProperty("family").GetString(),
                        Low = v.GetProperty("low").EnumerateArray().Select(x => x.GetString()).ToArray(),
                        Mid = v.GetProperty("mid").EnumerateArray().Select(x => x.GetString()).ToArray(),
                        High = v.GetProperty("high").EnumerateArray().Select(x => x.GetString()).ToArray(),
                        HomeX = home.x + 20,
                        HomeY = home.y + 70,
                        X = home.x + 20,
                        Y = home.y + 70,
                        TargetX = home.x + 20,
                        TargetY = home.y + 70
                    };
                    npcs.Add(def);
                    idx++;
                }
            }
        }

        private void Tick()
        {
            double now = sw.Elapsed.TotalSeconds;
            float dt = (float)(now - lastTime);
            lastTime = now;
            if (dt > 0.1f) dt = 0.1f;

            if (screen == GameScreen.Playing)
            {
                UpdatePlayer(dt);
                UpdateTimeAndNpcs(dt);
                UpdatePlots(dt);

                // Камера следует за игроком
                camX = state.X - ClientSize.Width / 2f;
                camY = state.Y - ClientSize.Height / 2f;
            }

            if (dialogTimer > 0) dialogTimer -= dt;
            if (toastTimer > 0) toastTimer -= dt;

            Invalidate();
        }

        private void UpdatePlayer(float dt)
        {
            float speed = 190f;
            float dx = 0, dy = 0;
            if (InputHeld(Keys.W) || InputHeld(Keys.Up)) dy -= 1;
            if (InputHeld(Keys.S) || InputHeld(Keys.Down)) dy += 1;
            if (InputHeld(Keys.A) || InputHeld(Keys.Left)) dx -= 1;
            if (InputHeld(Keys.D) || InputHeld(Keys.Right)) dx += 1;

            if (dx != 0 || dy != 0)
            {
                var len = (float)Math.Sqrt(dx * dx + dy * dy);
                state.X += dx / len * speed * dt;
                state.Y += dy / len * speed * dt;

                float worldPx = WorldChunks * ChunkSize;
                state.X = Math.Clamp(state.X, 16, worldPx - 16);
                state.Y = Math.Clamp(state.Y, 16, worldPx - 16);
            }

            state.VZ -= 900f * dt;
            state.Z += state.VZ * dt;
            if (state.Z < 0) { state.Z = 0; state.VZ = 0; }
        }

        private void UpdateTimeAndNpcs(float dt)
        {
            state.Hour += (GameMinutesPerSecond / 60f) * dt;
            if (state.Hour >= 24f)
            {
                state.Hour -= 24f;
                state.Day++;
                foreach (var p in state.Plots)
                {
                    if (!string.IsNullOrEmpty(p.Crop)) p.Watered = false; // новый день — снова полить
                }
                SaveToDb();
            }

            foreach (var n in npcs)
            {
                // Расписание: сон 22:00-07:00, еда 08:00-09:30, 13:00-14:30, 19:00-20:30, иначе прогулка
                float h = state.Hour;
                bool sleep = h >= 22f || h < 7f;
                bool eat = (h >= 8f && h <= 9.5f) || (h >= 13f && h <= 14.5f) || (h >= 19f && h <= 20.5f);

                if (sleep)
                {
                    n.State = "sleep";
                    n.TargetX = n.HomeX;
                    n.TargetY = n.HomeY;
                }
                else if (eat)
                {
                    n.State = "eat";
                    // Идут к кофейне/пекарне в центр
                    n.TargetX = 5200 + (n.Name.GetHashCode() % 200);
                    n.TargetY = 4920 + (n.Name.GetHashCode() % 100);
                }
                else
                {
                    n.State = "walk";
                    if (Dist(n.X, n.Y, n.TargetX, n.TargetY) < 20 || n.StateTimer <= 0)
                    {
                        var rnd = new Random(n.Name.GetHashCode() + state.Day * 31 + (int)state.Hour);
                        n.TargetX = 4700 + rnd.Next(900);
                        n.TargetY = 4650 + rnd.Next(600);
                        n.StateTimer = 4f + rnd.Next(4);
                    }
                    n.StateTimer -= dt;
                }

                // Движение к цели (кроме сна — заходят в дом)
                float spd = n.State == "sleep" ? 140f : 70f;
                float ddx = n.TargetX - n.X;
                float ddy = n.TargetY - n.Y;
                float dist = (float)Math.Sqrt(ddx * ddx + ddy * ddy);
                if (dist > 4f)
                {
                    n.X += ddx / dist * spd * dt;
                    n.Y += ddy / dist * spd * dt;
                }
                else if (n.State == "sleep")
                {
                    n.X = n.HomeX;
                    n.Y = n.HomeY;
                }
            }
        }

        private void UpdatePlots(float dt)
        {
            foreach (var p in state.Plots)
            {
                if (!string.IsNullOrEmpty(p.Crop) && p.Watered && !p.Ready)
                    p.GrowTime += dt;
            }
        }

        private HashSet<Keys> heldKeys = new HashSet<Keys>();
        private bool InputHeld(Keys k) => heldKeys.Contains(k);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            heldKeys.Add(e.KeyCode);

            if (screen == GameScreen.Playing)
            {
                if (e.KeyCode == Keys.E) TryTalk();
                if (e.KeyCode == Keys.I) showInventory = !showInventory;
                if (e.KeyCode == Keys.Space && state.Z <= 0.01f) state.VZ = 380f;
                if (e.KeyCode == Keys.F5) { SaveToDb(); ShowToast("Сохранено в SQLite"); }
                if (e.KeyCode == Keys.B) BrewAndSell();
                if (e.KeyCode == Keys.Escape) screen = GameScreen.MainMenu;
            }
            else if (screen == GameScreen.Settings)
            {
                if (e.KeyCode == Keys.Escape) { screen = GameScreen.MainMenu; SaveToDb(); }
            }
            else if (screen == GameScreen.CreateWorld)
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                {
                    state.Seed = new Random().Next(1000, 99999);
                    state.X = 4800; state.Y = 4800; state.Day = 1; state.Hour = 8;
                    screen = GameScreen.Playing;
                    SaveToDb();
                }
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            heldKeys.Remove(e.KeyCode);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (screen == GameScreen.MainMenu)
            {
                hoveredMenu = -1;
                for (int i = 0; i < menuButtons.Count; i++)
                    if (menuButtons[i].Contains(e.Location)) hoveredMenu = i;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (screen == GameScreen.MainMenu)
            {
                for (int i = 0; i < menuButtons.Count; i++)
                {
                    if (!menuButtons[i].Contains(e.Location)) continue;
                    if (i == 0) { state = new GameState(); InitTownLayout(); LoadFromDb(); screen = GameScreen.Playing; }
                    else if (i == 1) { screen = GameScreen.CreateWorld; }
                    else if (i == 2) { screen = GameScreen.Settings; }
                    else if (i == 3) { Close(); }
                }
                return;
            }

            if (screen == GameScreen.Settings)
            {
                // Клик по кнопкам настроек
                if (new RectangleF(490, 280, 300, 46).Contains(e.Location))
                {
                    state.RenderDistance = state.RenderDistance >= 20 ? 10 : state.RenderDistance + 5;
                }
                if (new RectangleF(490, 350, 300, 46).Contains(e.Location))
                {
                    state.VSync = !state.VSync;
                }
                if (new RectangleF(490, 500, 300, 50).Contains(e.Location))
                {
                    screen = GameScreen.MainMenu;
                    SaveToDb();
                }
                return;
            }

            if (screen == GameScreen.CreateWorld)
            {
                if (new RectangleF(490, 460, 300, 50).Contains(e.Location))
                {
                    state.Seed = new Random().Next(1000, 99999);
                    state.X = 4800; state.Y = 4800;
                    screen = GameScreen.Playing;
                }
                return;
            }

            if (screen == GameScreen.Playing)
            {
                float wx = e.X + camX;
                float wy = e.Y + camY;

                if (e.Button == MouseButtons.Right)
                {
                    var plot = state.Plots.FirstOrDefault(p => Dist(p.X, p.Y, wx, wy) < 40);
                    if (plot != null && plot.Ready)
                    {
                        string item = plot.Crop;
                        state.Inv[item] = state.Inv.GetValueOrDefault(item) + 1;
                        plot.Crop = ""; plot.Watered = false; plot.GrowTime = 0;
                        ShowToast("Собрано: " + item);
                    }
                }
                else if (e.Button == MouseButtons.Left)
                {
                    var plot = state.Plots.FirstOrDefault(p => Dist(p.X, p.Y, wx, wy) < 40);
                    if (plot != null)
                    {
                        if (string.IsNullOrEmpty(plot.Crop))
                        {
                            plot.Crop = "Можжевельник"; plot.Watered = false; plot.GrowTime = 0;
                            ShowToast("Посажено: " + plot.Crop);
                        }
                        else if (!plot.Watered)
                        {
                            plot.Watered = true;
                            ShowToast("Полито! Растёт 4 минуты");
                        }
                    }
                }
            }
        }

        private float Dist(float x1, float y1, float x2, float y2)
        {
            float dx = x1 - x2, dy = y1 - y2;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private void TryTalk()
        {
            var npc = npcs.Where(n => n.State != "sleep")
                .OrderBy(n => Dist(n.X, n.Y, state.X, state.Y)).FirstOrDefault();
            if (npc == null || Dist(npc.X, npc.Y, state.X, state.Y) > 85) return;

            int t = state.NpcTrust.GetValueOrDefault(npc.Id, 10);
            string text;
            if (t < 30) text = npc.Low[new Random().Next(npc.Low.Length)];
            else if (t < 70) text = npc.Mid[new Random().Next(npc.Mid.Length)];
            else text = npc.High[new Random().Next(npc.High.Length)];

            state.NpcTrust[npc.Id] = Math.Min(100, t + 5);
            state.Trust = Math.Min(100, state.Trust + 1);
            string stateRus = npc.State == "eat" ? " (обедает)" : (npc.State == "sleep" ? " (спит)" : " (гуляет)");
            dialogName = npc.Name + stateRus + " | " + npc.Family + " | Доверие: " + state.NpcTrust[npc.Id];
            dialogText = text;
            dialogTimer = 5f;
        }

        private void BrewAndSell()
        {
            if (state.Inv.GetValueOrDefault("Можжевельник") > 0)
            {
                state.Inv["Можжевельник"]--;
                state.Money += 45;
                state.Trust = Math.Min(100, state.Trust + 2);
                ShowToast("Продан Можжевеловый чай (+45 юн)");
            }
            else ShowToast("Нет собранного можжевельника");
        }

        private void ShowToast(string msg) { toast = msg; toastTimer = 2.5f; }

        // --- Отрисовка ---
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;

            if (screen == GameScreen.MainMenu) { DrawMainMenu(g); return; }
            if (screen == GameScreen.Settings) { DrawSettings(g); return; }
            if (screen == GameScreen.CreateWorld) { DrawCreateWorld(g); return; }

            DrawWorld(g);
            DrawHud(g);
            if (dialogTimer > 0 && !string.IsNullOrEmpty(dialogText)) DrawDialog(g);
            if (showInventory) DrawInventory(g);
            if (toastTimer > 0)
            {
                using var bg = new SolidBrush(Color.FromArgb(210, 45, 30, 20));
                g.FillRectangle(bg, 420, 650, 440, 34);
                using var f = new Font("Segoe UI", 11, FontStyle.Bold);
                g.DrawString(toast, f, Brushes.Wheat, 435, 656);
            }
        }

        private void DrawMainMenu(Graphics g)
        {
            g.Clear(Color.FromArgb(110, 75, 50));
            using var sky = new LinearGradientBrush(new Rectangle(0, 0, 1280, 720), Color.FromArgb(235, 175, 105), Color.FromArgb(95, 65, 45), 90f);
            g.FillRectangle(sky, 0, 0, 1280, 720);

            // Пиксельный осенний силуэт городка
            using var tree = new SolidBrush(Color.FromArgb(150, 70, 35));
            using var roof = new SolidBrush(Color.FromArgb(95, 45, 35));
            g.FillRectangle(roof, 140, 420, 220, 160);
            g.FillPolygon(roof, new Point[] { new Point(120, 420), new Point(250, 320), new Point(380, 420) });
            g.FillRectangle(tree, 900, 380, 40, 200);
            g.FillEllipse(new SolidBrush(Color.FromArgb(190, 95, 40)), 830, 280, 180, 150);

            using var titleFont = new Font("Segoe UI", 42, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 14, FontStyle.Italic);
            g.DrawString("AUTUMN YUN", titleFont, Brushes.Wheat, 430, 90);
            g.DrawString("Кофейня Лилии • Осень 2001", subFont, Brushes.LightGoldenrodYellow, 480, 155);

            menuButtons.Clear();
            for (int i = 0; i < menuLabels.Length; i++)
            {
                var rect = new RectangleF(490, 230 + i * 72, 300, 54);
                menuButtons.Add(rect);

                using var btnBg = new SolidBrush(hoveredMenu == i ? Color.FromArgb(165, 110, 60) : Color.FromArgb(120, 80, 45));
                using var border = new Pen(Color.FromArgb(50, 30, 15), 3);
                g.FillRectangle(btnBg, rect);
                g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);

                using var bf = new Font("Segoe UI", 13, FontStyle.Bold);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(menuLabels[i], bf, Brushes.Wheat, rect, sf);
            }
        }

        private void DrawSettings(Graphics g)
        {
            g.Clear(Color.FromArgb(70, 50, 35));
            using var f = new Font("Segoe UI", 20, FontStyle.Bold);
            g.DrawString("Настройки", f, Brushes.Wheat, 520, 120);

            DrawOptionButton(g, 490, 280, 300, 46, $"Дальность прорисовки: {state.RenderDistance} чанков");
            DrawOptionButton(g, 490, 350, 300, 46, $"V-Sync: {(state.VSync ? "Вкл" : "Выкл")}");
            DrawOptionButton(g, 490, 500, 300, 50, "Назад");
        }

        private void DrawCreateWorld(Graphics g)
        {
            g.Clear(Color.FromArgb(50, 75, 50));
            using var f = new Font("Segoe UI", 22, FontStyle.Bold);
            using var sf = new Font("Segoe UI", 13, FontStyle.Regular);
            g.DrawString("Создание мира", f, Brushes.Wheat, 480, 120);
            g.DrawString("Мир из 90 000 чанков (300×300 по 32 пикселя)", sf, Brushes.LightGreen, 370, 190);
            g.DrawString($"Сид: {state.Seed}", sf, Brushes.Wheat, 560, 240);
            g.DrawString("NPC: 45 (15 семей) • Расписание: ходят, едят, спят", sf, Brushes.Wheat, 360, 290);
            DrawOptionButton(g, 490, 460, 300, 50, "Создать и играть (Enter)");
        }

        private void DrawOptionButton(Graphics g, float x, float y, float w, float h, string text)
        {
            using var bg = new SolidBrush(Color.FromArgb(130, 85, 45));
            using var pen = new Pen(Color.FromArgb(50, 30, 15), 3);
            g.FillRectangle(bg, x, y, w, h);
            g.DrawRectangle(pen, x, y, w, h);
            using var bf = new Font("Segoe UI", 12, FontStyle.Bold);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, bf, Brushes.Wheat, new RectangleF(x, y, w, h), sf);
        }

        private void DrawWorld(Graphics g)
        {
            // Фон вне чанков
            g.Clear(Color.FromArgb(35, 45, 30));

            // Определяем центральный чанк игрока
            int pcx = (int)(state.X / ChunkSize);
            int pcy = (int)(state.Y / ChunkSize);
            int rd = state.RenderDistance;

            // Отрисовка чанков в радиусе прорисовки (до 15 чанков)
            for (int cy = pcy - rd; cy <= pcy + rd; cy++)
            {
                if (cy < 0 || cy >= WorldChunks) continue;
                for (int cx = pcx - rd; cx <= pcx + rd; cx++)
                {
                    if (cx < 0 || cx >= WorldChunks) continue;

                    float sx = cx * ChunkSize - camX;
                    float sy = cy * ChunkSize - camY;
                    if (sx + ChunkSize < 0 || sx > ClientSize.Width || sy + ChunkSize < 0 || sy > ClientSize.Height) continue;

                    // Детерминированный цвет чанка от сида
                    int hash = (cx * 73856093) ^ (cy * 19349663) ^ (state.Seed * 83492791);
                    int col = Math.Abs(hash) % 3;
                    Color c = col == 0 ? Color.FromArgb(86, 112, 62) : (col == 1 ? Color.FromArgb(82, 108, 58) : Color.FromArgb(130, 102, 72));
                    using var br = new SolidBrush(c);
                    g.FillRectangle(br, sx, sy, ChunkSize, ChunkSize);
                }
            }

            // Дороги и дома в центральном городке (с камерой)
            using (var dirt = new SolidBrush(Color.FromArgb(130, 102, 72)))
            {
                g.FillRectangle(dirt, 4500 - camX, 4720 - camY, 1280, 60);
            }

            var drawables = new List<Action>();

            foreach (var h in houses)
            {
                float hx = h.x - camX, hy = h.y - camY;
                drawables.Add(() =>
                {
                    using var wall = new SolidBrush(Color.FromArgb(166, 118, 82));
                    using var roof = new SolidBrush(Color.FromArgb(120, 56, 44));
                    using var win = new SolidBrush(Color.FromArgb(245, 215, 130));
                    g.FillRectangle(wall, hx, hy, 74, 56);
                    g.FillPolygon(roof, new PointF[] { new PointF(hx - 4, hy), new PointF(hx + 37, hy - 28), new PointF(hx + 78, hy) });
                    g.FillRectangle(win, hx + 10, hy + 16, 16, 16);
                    g.FillRectangle(win, hx + 48, hy + 16, 16, 16);
                });
            }

            foreach (var p in state.Plots)
            {
                var plot = p;
                float px = plot.X - camX, py = plot.Y - camY;
                drawables.Add(() =>
                {
                    using var soil = new SolidBrush(plot.Watered ? Color.FromArgb(82, 54, 34) : Color.FromArgb(122, 88, 56));
                    g.FillRectangle(soil, px - 18, py - 10, 36, 24);
                    if (!string.IsNullOrEmpty(plot.Crop))
                    {
                        Color c = plot.Ready ? Color.FromArgb(230, 190, 60) : (plot.Watered ? Color.FromArgb(90, 180, 80) : Color.FromArgb(140, 150, 80));
                        using var br = new SolidBrush(c);
                        g.FillRectangle(br, px - 6, py - 22, 12, 18);
                    }
                });
            }

            foreach (var n in npcs)
            {
                var npc = n;
                float nx = npc.X - camX, ny = npc.Y - camY;
                if (nx < -50 || nx > ClientSize.Width + 50 || ny < -50 || ny > ClientSize.Height + 50) continue;

                drawables.Add(() =>
                {
                    if (npc.State == "sleep")
                    {
                        using var zf = new Font("Segoe UI", 10, FontStyle.Bold);
                        g.DrawString("Zzz", zf, Brushes.White, nx - 10, ny - 36);
                        return;
                    }
                    using var shadow = new SolidBrush(Color.FromArgb(80, 20, 30, 15));
                    g.FillEllipse(shadow, nx - 10, ny - 4, 20, 8);
                    using var body = new SolidBrush(Color.FromArgb(215, 170, 120));
                    g.FillRectangle(body, nx - 8, ny - 22, 16, 22);
                    if (npc.State == "eat")
                    {
                        using var ef = new Font("Segoe UI", 9, FontStyle.Bold);
                        g.DrawString("Еда", ef, Brushes.Gold, nx - 14, ny - 38);
                    }
                });
            }

            // Игрок
            float plx = state.X - camX, ply = state.Y - camY;
            drawables.Add(() =>
            {
                using var shadow = new SolidBrush(Color.FromArgb(95, 20, 25, 15));
                g.FillEllipse(shadow, plx - 12, ply - 4, 24, 10);
                using var body = new SolidBrush(Color.FromArgb(185, 75, 135));
                g.FillRectangle(body, plx - 10, ply - 28 - state.Z, 20, 28);
                using var head = new SolidBrush(Color.FromArgb(245, 210, 180));
                g.FillRectangle(head, plx - 8, ply - 42 - state.Z, 16, 14);
            });

            foreach (var act in drawables) act();
        }

        private void DrawHud(Graphics g)
        {
            using var panel = new SolidBrush(Color.FromArgb(225, 225, 185, 130));
            using var border = new Pen(Color.FromArgb(80, 45, 25), 3);
            g.FillRectangle(panel, 930, 15, 330, 110);
            g.DrawRectangle(border, 930, 15, 330, 110);

            using var f = new Font("Segoe UI", 11, FontStyle.Bold);
            using var b = new SolidBrush(Color.FromArgb(55, 35, 20));
            int hh = (int)state.Hour;
            int mm = (int)((state.Hour - hh) * 60);
            g.DrawString($"Осень 2001 | День {state.Day}", f, b, 945, 20);
            g.DrawString($"Время: {hh:00}:{mm:00}", f, b, 945, 42);
            g.DrawString($"{state.Money} юн | Доверие: {state.Trust}/100", f, b, 945, 64);
            g.DrawString($"Чанков: 90000 | Прорисовка: {state.RenderDistance}", f, b, 945, 86);

            using var hintBg = new SolidBrush(Color.FromArgb(180, 40, 28, 18));
            g.FillRectangle(hintBg, 20, 675, 860, 30);
            using var hf = new Font("Segoe UI", 10, FontStyle.Regular);
            g.DrawString("WASD — ходьба | Space — Z-прыжок | E — диалог | ЛКМ — посадить/полить | ПКМ — собрать | I — инвентарь | B — продать | Esc — меню",
                hf, Brushes.Wheat, 28, 681);
        }

        private void DrawDialog(Graphics g)
        {
            using var panel = new SolidBrush(Color.FromArgb(240, 236, 205, 150));
            using var border = new Pen(Color.FromArgb(90, 50, 25), 4);
            g.FillRectangle(panel, 180, 500, 920, 150);
            g.DrawRectangle(border, 180, 500, 920, 150);

            using var frame = new SolidBrush(Color.FromArgb(200, 170, 110));
            g.FillRectangle(frame, 200, 515, 110, 110);
            using var face = new SolidBrush(Color.FromArgb(245, 210, 180));
            g.FillEllipse(face, 222, 532, 66, 66);

            using var nameFont = new Font("Segoe UI", 11, FontStyle.Bold);
            using var textFont = new Font("Segoe UI", 12, FontStyle.Regular);
            using var b = new SolidBrush(Color.FromArgb(60, 35, 20));
            g.DrawString(dialogName, nameFont, b, 330, 520);
            g.DrawString(dialogText, textFont, b, 330, 552);
        }

        private void DrawInventory(Graphics g)
        {
            using var panel = new SolidBrush(Color.FromArgb(245, 232, 195, 140));
            using var border = new Pen(Color.FromArgb(85, 50, 25), 4);
            g.FillRectangle(panel, 340, 160, 600, 360);
            g.DrawRectangle(border, 340, 160, 600, 360);

            using var title = new Font("Segoe UI", 14, FontStyle.Bold);
            using var f = new Font("Segoe UI", 11, FontStyle.Regular);
            using var b = new SolidBrush(Color.FromArgb(55, 35, 20));
            g.DrawString("Инвентарь Лилии (I — закрыть)", title, b, 360, 172);

            int y = 215;
            if (state.Inv.Count == 0) g.DrawString("Пусто. Собери урожай (ПКМ) и продай (B).", f, b, 360, y);
            else
            {
                foreach (var kv in state.Inv)
                {
                    g.DrawString($"{kv.Key}: {kv.Value}", f, b, 360, y);
                    y += 26;
                    if (y > 480) break;
                }
            }
        }

        private void SaveToDb()
        {
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "CREATE TABLE IF NOT EXISTS saves (id INTEGER PRIMARY KEY CHECK(id=1), data TEXT);";
            cmd.ExecuteNonQuery();

            string json = JsonSerializer.Serialize(state);
            var save = conn.CreateCommand();
            save.CommandText = "INSERT INTO saves(id,data) VALUES(1,$d) ON CONFLICT(id) DO UPDATE SET data=excluded.data;";
            save.Parameters.AddWithValue("$d", json);
            save.ExecuteNonQuery();
        }

        private void LoadFromDb()
        {
            try
            {
                using var conn = new SqliteConnection($"Data Source={DbFile}");
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS saves (id INTEGER PRIMARY KEY CHECK(id=1), data TEXT);";
                cmd.ExecuteNonQuery();

                var sel = conn.CreateCommand();
                sel.CommandText = "SELECT data FROM saves WHERE id=1;";
                var res = sel.ExecuteScalar() as string;
                if (!string.IsNullOrWhiteSpace(res))
                {
                    var loaded = JsonSerializer.Deserialize<GameState>(res);
                    if (loaded != null) state = loaded;
                }
            }
            catch { }
        }
    }
}
