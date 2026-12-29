using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace AutumnYun
{
    public class GameState
    {
        public float X { get; set; } = 640;
        public float Y { get; set; } = 380;
        public float Z { get; set; } = 0;
        public float VZ { get; set; } = 0;
        public int Money { get; set; } = 500;
        public int Trust { get; set; } = 10;
        public int Day { get; set; } = 1;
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
        public float X, Y, Z;
        public string[] Low, Mid, High;
    }

    public class Game : Form
    {
        private GameState state = new GameState();
        private Timer timer = new Timer();
        private System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
        private double lastTime = 0;

        private List<NpcDef> npcs = new List<NpcDef>();
        private List<(string name, float x, float y)> houses = new List<(string, float, float)>();

        private bool showInventory = false;
        private string dialogText = "";
        private string dialogName = "";
        private float dialogTimer = 0;
        private string toast = "";
        private float toastTimer = 0;

        private const string DbFile = "save.db";

        public Game()
        {
            Text = "AutumnYun — Осень 2001";
            ClientSize = new Size(1280, 720);
            DoubleBuffered = true;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            InitWorld();
            LoadDialogues();
            LoadFromDb();
            InitPlots();

            timer.Interval = 16;
            timer.Tick += (s, e) => Tick();
            timer.Start();
        }

        private void InitWorld()
        {
            houses = new List<(string, float, float)>
            {
                ("Семья Лилии", 120, 120), ("Маяк", 330, 90), ("Мельница", 540, 100),
                ("Бин-Бин", 750, 95), ("Пекарня", 970, 115), ("Кузница", 110, 310),
                ("Почта/Радио", 330, 300), ("Школа", 550, 320), ("Рыбаки", 780, 305),
                ("Больница", 990, 320), ("Газета", 140, 500), ("Ферма", 350, 510),
                ("Мастера", 570, 530), ("Старожилы", 800, 505), ("Травники", 1010, 520)
            };

            var jsonPath = Path.Combine(AppContext.BaseDirectory, "dialogues.json");
            if (!File.Exists(jsonPath)) jsonPath = "dialogues.json";
            if (File.Exists(jsonPath))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(jsonPath));
                int idx = 0;
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    var v = prop.Value;
                    var def = new NpcDef
                    {
                        Id = prop.Name,
                        Name = v.GetProperty("name").GetString(),
                        Family = v.GetProperty("family").GetString(),
                        Low = v.GetProperty("low").EnumerateArray().Select(x => x.GetString()).ToArray(),
                        Mid = v.GetProperty("mid").EnumerateArray().Select(x => x.GetString()).ToArray(),
                        High = v.GetProperty("high").EnumerateArray().Select(x => x.GetString()).ToArray()
                    };
                    def.X = 140 + (idx % 15) * 75;
                    def.Y = 200 + (idx / 15) * 145 + (idx % 3) * 16;
                    def.Z = 0;
                    npcs.Add(def);
                    idx++;
                }
            }

            if (npcs.Count == 0)
            {
                for (int i = 0; i < 45; i++)
                {
                    npcs.Add(new NpcDef
                    {
                        Id = "npc_" + (i + 1), Name = "Житель " + (i + 1), Family = "Семья " + (i % 15 + 1),
                        X = 140 + (i % 15) * 75, Y = 200 + (i / 15) * 145, Z = 0,
                        Low = new[] { "Привет." }, Mid = new[] { "Уютно у тебя." }, High = new[] { "Ты лучшая!" }
                    });
                }
            }
        }

        private void LoadDialogues() { }

        private void InitPlots()
        {
            if (state.Plots != null && state.Plots.Count > 0) return;
            state.Plots = new List<CropPlot>();
            for (int i = 0; i < 6; i++)
            {
                state.Plots.Add(new CropPlot { X = 620 + i * 55, Y = 420, Crop = "", Watered = false, GrowTime = 0 });
            }
        }

        private void Tick()
        {
            double now = sw.Elapsed.TotalSeconds;
            float dt = (float)(now - lastTime);
            lastTime = now;
            if (dt > 0.1f) dt = 0.1f;

            // Ходьба WASD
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
                state.X = Math.Clamp(state.X, 40, 1240);
                state.Y = Math.Clamp(state.Y, 180, 680);
            }

            // Гравитация по Z
            state.VZ -= 900f * dt;
            state.Z += state.VZ * dt;
            if (state.Z < 0)
            {
                state.Z = 0;
                state.VZ = 0;
            }

            // Рост грядок (4 минуты = 240 сек, только если полито)
            foreach (var p in state.Plots)
            {
                if (!string.IsNullOrEmpty(p.Crop) && p.Watered && !p.Ready)
                {
                    p.GrowTime += dt;
                }
            }

            if (dialogTimer > 0) dialogTimer -= dt;
            if (toastTimer > 0) toastTimer -= dt;

            Invalidate();
        }

        private HashSet<Keys> heldKeys = new HashSet<Keys>();
        private bool InputHeld(Keys k) => heldKeys.Contains(k);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            heldKeys.Add(e.KeyCode);

            if (e.KeyCode == Keys.E) TryTalk();
            if (e.KeyCode == Keys.I) showInventory = !showInventory;
            if (e.KeyCode == Keys.Space && state.Z <= 0.01f) state.VZ = 380f;
            if (e.KeyCode == Keys.F5) { SaveToDb(); ShowToast("Сохранено в SQLite"); }
            if (e.KeyCode == Keys.B) BrewAndSell();
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            heldKeys.Remove(e.KeyCode);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            // Перевод координат экрана в мировые (без учёта камеры, экран = мир)
            float wx = e.X;
            float wy = e.Y;

            if (e.Button == MouseButtons.Right)
            {
                // ПКМ — собрать созревший урожай
                var plot = state.Plots.FirstOrDefault(p => Dist(p.X, p.Y, wx, wy) < 40);
                if (plot != null && plot.Ready)
                {
                    string item = plot.Crop;
                    state.Inv[item] = state.Inv.GetValueOrDefault(item) + 1;
                    plot.Crop = "";
                    plot.Watered = false;
                    plot.GrowTime = 0;
                    ShowToast("Собрано: " + item);
                }
                else
                {
                    ShowToast("Рядом нет созревшего урожая");
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                // ЛКМ — посадить или полить грядку
                var plot = state.Plots.FirstOrDefault(p => Dist(p.X, p.Y, wx, wy) < 40);
                if (plot != null)
                {
                    if (string.IsNullOrEmpty(plot.Crop))
                    {
                        plot.Crop = (state.Inv.GetValueOrDefault("Семена") > 0 || true) ? "Можжевельник" : "Матча";
                        plot.Watered = false;
                        plot.GrowTime = 0;
                        ShowToast("Посажено: " + plot.Crop);
                    }
                    else if (!plot.Watered)
                    {
                        plot.Watered = true;
                        ShowToast("Полито! Растет 4 минуты");
                    }
                    else
                    {
                        ShowToast("Уже полито (" + (int)plot.GrowTime + "/240 сек)");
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
            var npc = npcs.OrderBy(n => Dist(n.X, n.Y, state.X, state.Y)).FirstOrDefault();
            if (npc == null || Dist(npc.X, npc.Y, state.X, state.Y) > 85) return;

            int t = state.NpcTrust.GetValueOrDefault(npc.Id, 10);
            string text;
            if (t < 30) text = npc.Low[new Random().Next(npc.Low.Length)];
            else if (t < 70) text = npc.Mid[new Random().Next(npc.Mid.Length)];
            else text = npc.High[new Random().Next(npc.High.Length)];

            state.NpcTrust[npc.Id] = Math.Min(100, t + 5);
            state.Trust = Math.Min(100, state.Trust + 1);
            dialogName = npc.Name + " (" + npc.Family + ") | Доверие: " + state.NpcTrust[npc.Id];
            dialogText = text;
            dialogTimer = 5f;
        }

        private void BrewAndSell()
        {
            // Простая продажа/варка у стартовой кофейни (если игрок рядом с 640, 420 или в любом месте для теста)
            if (state.Inv.GetValueOrDefault("Можжевельник") > 0)
            {
                state.Inv["Можжевельник"]--;
                state.Money += 45;
                state.Trust = Math.Min(100, state.Trust + 2);
                ShowToast("Продан Можжевеловый чай (+45 юн)");
            }
            else
            {
                ShowToast("Нет собранного можжевельника");
            }
        }

        private void ShowToast(string msg)
        {
            toast = msg;
            toastTimer = 2.5f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.Clear(Color.FromArgb(92, 115, 68));

            // Тайлы травы / осенней земли
            using (var grass = new SolidBrush(Color.FromArgb(86, 112, 62)))
            using (var dirt = new SolidBrush(Color.FromArgb(130, 102, 72)))
            {
                for (int x = 0; x < 1280; x += 64)
                    for (int y = 0; y < 720; y += 64)
                        g.FillRectangle(((x / 64 + y / 64) % 2 == 0) ? grass : new SolidBrush(Color.FromArgb(82, 108, 58)), x, y, 64, 64);

                // Дорога
                g.FillRectangle(dirt, 0, 250, 1280, 70);
                g.FillRectangle(dirt, 610, 180, 60, 540);
            }

            // Сортировка по Y (2.5D)
            var drawables = new List<Action<float>>();

            // 15 домов
            foreach (var h in houses)
            {
                float hx = h.x, hy = h.y;
                drawables.Add(sortY =>
                {
                    using var wall = new SolidBrush(Color.FromArgb(166, 118, 82));
                    using var roof = new SolidBrush(Color.FromArgb(120, 56, 44));
                    using var win = new SolidBrush(Color.FromArgb(245, 215, 130));
                    g.FillRectangle(wall, hx, hy, 74, 56);
                    g.FillPolygon(roof, new PointF[] { new PointF(hx - 4, hy), new PointF(hx + 37, hy - 28), new PointF(hx + 78, hy) });
                    g.FillRectangle(win, hx + 10, hy + 16, 16, 16);
                    g.FillRectangle(win, hx + 48, hy + 16, 16, 16);
                    g.FillRectangle(new SolidBrush(Color.FromArgb(75, 45, 30)), hx + 28, hy + 28, 18, 28);
                });
            }

            // Грядки
            foreach (var p in state.Plots)
            {
                var plot = p;
                drawables.Add(sortY =>
                {
                    using var soil = new SolidBrush(plot.Watered ? Color.FromArgb(82, 54, 34) : Color.FromArgb(122, 88, 56));
                    g.FillRectangle(soil, plot.X - 18, plot.Y - 10, 36, 24);
                    if (!string.IsNullOrEmpty(plot.Crop))
                    {
                        Color c = plot.Ready ? Color.FromArgb(230, 190, 60) : (plot.Watered ? Color.FromArgb(90, 180, 80) : Color.FromArgb(140, 150, 80));
                        using var br = new SolidBrush(c);
                        g.FillRectangle(br, plot.X - 6, plot.Y - 22, 12, 18);
                    }
                });
            }

            // NPC (с учётом Z и тени)
            foreach (var n in npcs)
            {
                var npc = n;
                drawables.Add(sortY =>
                {
                    using var shadow = new SolidBrush(Color.FromArgb(80, 20, 30, 15));
                    g.FillEllipse(shadow, npc.X - 10, npc.Y - 4, 20, 8);
                    using var body = new SolidBrush(Color.FromArgb(215, 170, 120));
                    g.FillRectangle(body, npc.X - 8, npc.Y - 22 - npc.Z, 16, 22);
                });
            }

            // Игрок Лилия (с гравитацией Z)
            drawables.Add(sortY =>
            {
                using var shadow = new SolidBrush(Color.FromArgb(95, 20, 25, 15));
                g.FillEllipse(shadow, state.X - 12, state.Y - 4, 24, 10);
                using var body = new SolidBrush(Color.FromArgb(185, 75, 135));
                g.FillRectangle(body, state.X - 10, state.Y - 28 - state.Z, 20, 28);
                using var head = new SolidBrush(Color.FromArgb(245, 210, 180));
                g.FillRectangle(head, state.X - 8, state.Y - 42 - state.Z, 16, 14);
            });

            foreach (var act in drawables) act(0);

            // HUD верхний правый угол (в стиле Stardew)
            DrawHud(g);

            // Диалоговое окно
            if (dialogTimer > 0 && !string.IsNullOrEmpty(dialogText))
                DrawDialog(g);

            // Инвентарь
            if (showInventory)
                DrawInventory(g);

            // Тост
            if (toastTimer > 0)
            {
                using var bg = new SolidBrush(Color.FromArgb(210, 45, 30, 20));
                g.FillRectangle(bg, 420, 650, 440, 34);
                using var f = new Font("Segoe UI", 11, FontStyle.Bold);
                g.DrawString(toast, f, Brushes.Wheat, 435, 656);
            }
        }

        private void DrawHud(Graphics g)
        {
            using var panel = new SolidBrush(Color.FromArgb(225, 225, 185, 130));
            using var border = new Pen(Color.FromArgb(80, 45, 25), 3);
            g.FillRectangle(panel, 930, 15, 330, 86);
            g.DrawRectangle(border, 930, 15, 330, 86);

            using var f = new Font("Segoe UI", 11, FontStyle.Bold);
            using var b = new SolidBrush(Color.FromArgb(55, 35, 20));
            g.DrawString($"Осень 2001 | День {state.Day}", f, b, 945, 22);
            g.DrawString($"{state.Money} юн", f, b, 945, 45);
            g.DrawString($"Доверие города: {state.Trust}/100", f, b, 945, 68);

            // Подсказка снизу
            using var hintBg = new SolidBrush(Color.FromArgb(180, 40, 28, 18));
            g.FillRectangle(hintBg, 20, 675, 820, 30);
            using var hf = new Font("Segoe UI", 10, FontStyle.Regular);
            g.DrawString("WASD — ходьба | Space — прыжок (Z) | E — диалог | ЛКМ — посадить/полить | ПКМ — собрать (4 мин) | I — инвентарь | B — продать | F5 — сохранить",
                hf, Brushes.Wheat, 28, 681);
        }

        private void DrawDialog(Graphics g)
        {
            using var panel = new SolidBrush(Color.FromArgb(240, 236, 205, 150));
            using var border = new Pen(Color.FromArgb(90, 50, 25), 4);
            g.FillRectangle(panel, 180, 500, 920, 150);
            g.DrawRectangle(border, 180, 500, 920, 150);

            // Портрет-заглушка 128x128 в рамке
            using var frame = new SolidBrush(Color.FromArgb(200, 170, 110));
            g.FillRectangle(frame, 200, 515, 110, 110);
            using var face = new SolidBrush(Color.FromArgb(245, 210, 180));
            g.FillEllipse(face, 222, 532, 66, 66);
            using var hair = new SolidBrush(Color.FromArgb(110, 55, 130));
            g.FillPie(hair, 218, 524, 74, 60, 180, 180);

            using var nameFont = new Font("Segoe UI", 12, FontStyle.Bold);
            using var textFont = new Font("Segoe UI", 12, FontStyle.Regular);
            using var b = new SolidBrush(Color.FromArgb(60, 35, 20));
            g.DrawString(dialogName, nameFont, b, 330, 520);
            g.DrawString(dialogText, textFont, b, 330, 555);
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
            if (state.Inv.Count == 0)
                g.DrawString("Пусто. Собери урожай (ПКМ) и продай (B).", f, b, 360, y);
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
