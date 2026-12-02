using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Effects
{
    public class AmbientCritter
    {
        public float X;
        public float Y;
        public float Vx;
        public float Vy;
        public float Phase;
        public int Kind; // 0=Butterfly, 1=Bee, 2=Dragonfly, 3=Bird/Seagull
        public Color Tint;
    }

    public class SmokePuff
    {
        public float X;
        public float Y;
        public float Life;
        public float MaxLife;
        public float Size;
    }

    public class GroundTrace
    {
        public float X;
        public float Y;
        public float Life;
        public int Kind; // 0=SandFootprint, 1=DirtDust, 2=WaterSplash
    }

    public class AmbientEffectsManager
    {
        private readonly List<AmbientCritter> _critters = new List<AmbientCritter>(32);
        private readonly List<SmokePuff> _smoke = new List<SmokePuff>(48);
        private readonly List<GroundTrace> _traces = new List<GroundTrace>(48);
        private readonly Random _rng = new Random(20261128);

        // Smooth scene fade transition (0 = transparent, 1 = opaque black)
        public float FadeAlpha { get; private set; }
        private float _fadeSpeed = 0f;

        // Thunderstorm lightning flash (0..1)
        public float LightningAlpha { get; private set; }
        private float _lightningTimer = 7.0f;
        private float _smokeSpawnTimer = 0f;

        public AmbientEffectsManager()
        {
            FadeAlpha = 0f;
            LightningAlpha = 0f;
            SeedCritters();
        }

        private void SeedCritters()
        {
            _critters.Clear();
            Color[] bCols = { Color.Gold, Color.HotPink, Color.DeepSkyBlue, Color.Orange, Color.Violet };
            for (int i = 0; i < 12; i++)
            {
                _critters.Add(new AmbientCritter
                {
                    X = (float)_rng.Next(40, 1080),
                    Y = (float)_rng.Next(70, 590),
                    Vx = (float)(_rng.NextDouble() * 30 - 15),
                    Vy = (float)(_rng.NextDouble() * 20 - 10),
                    Phase = (float)(_rng.NextDouble() * 6.28),
                    Kind = i < 6 ? 0 : (i < 9 ? 1 : 2),
                    Tint = bCols[i % bCols.Length]
                });
            }
            for (int i = 0; i < 4; i++)
            {
                _critters.Add(new AmbientCritter
                {
                    X = (float)_rng.Next(0, 1120),
                    Y = (float)_rng.Next(45, 190),
                    Vx = 42f + i * 11f,
                    Vy = (float)(_rng.NextDouble() * 8 - 4),
                    Phase = i * 1.4f,
                    Kind = 3,
                    Tint = Color.White
                });
            }
        }

        public void TriggerSceneFadeIn()
        {
            FadeAlpha = 0.92f;
            _fadeSpeed = 2.6f;
        }

        public void AddGroundTrace(float worldX, float worldY, int kind)
        {
            if (_traces.Count >= 44) _traces.RemoveAt(0);
            _traces.Add(new GroundTrace
            {
                X = worldX,
                Y = worldY,
                Life = (kind == 0) ? 3.5f : 0.55f,
                Kind = kind
            });
        }

        public void Update(float dt, string biome, TimeSystem time, WorldManager world)
        {
            if (FadeAlpha > 0f)
                FadeAlpha = Math.Max(0f, FadeAlpha - _fadeSpeed * dt);

            // Thunderstorm lightning during rain
            if (LightningAlpha > 0f)
                LightningAlpha = Math.Max(0f, LightningAlpha - dt * 2.8f);
            if (time.Weather == WeatherType.Chuvoso && !world.IsInteriorBiome(biome) && biome != "Mina")
            {
                _lightningTimer -= dt;
                if (_lightningTimer <= 0f)
                {
                    LightningAlpha = 0.55f;
                    _lightningTimer = 8.0f + (float)_rng.NextDouble() * 12.0f;
                }
            }

            // Update screen-space ambient critters
            for (int i = 0; i < _critters.Count; i++)
            {
                AmbientCritter c = _critters[i];
                c.Phase += dt * (c.Kind == 3 ? 6.5f : 9.0f);
                if (c.Kind == 3)
                {
                    c.X += c.Vx * dt;
                    c.Y += (float)Math.Sin(c.Phase * 0.4f) * 8f * dt;
                    if (c.X > 1180f) { c.X = -60f; c.Y = 45f + (float)_rng.Next(0, 150); }
                }
                else
                {
                    c.X += (c.Vx + (float)Math.Sin(c.Phase * 0.6f) * 22f) * dt;
                    c.Y += (c.Vy + (float)Math.Cos(c.Phase * 0.8f) * 18f) * dt;
                    if (c.X < 20) c.Vx = Math.Abs(c.Vx) + 8f;
                    if (c.X > 1100) c.Vx = -Math.Abs(c.Vx) - 8f;
                    if (c.Y < 60) c.Vy = Math.Abs(c.Vy) + 6f;
                    if (c.Y > 600) c.Vy = -Math.Abs(c.Vy) - 6f;
                }
            }

            // Chimney smoke puffs from houses in Fazenda & Vila
            _smokeSpawnTimer -= dt;
            if (_smokeSpawnTimer <= 0f && (biome == "Fazenda" || biome == "Vila"))
            {
                _smokeSpawnTimer = 0.42f;
                List<BuildingObject> bList;
                if (world.Buildings.TryGetValue(biome, out bList))
                {
                    int ts = WorldManager.TileSize;
                    for (int i = 0; i < bList.Count && _smoke.Count < 44; i++)
                    {
                        BuildingObject b = bList[i];
                        if (b.InteractionType == "DoorCasa" || b.InteractionType == "Forge" || b.InteractionType == "House" || b.InteractionType == "CrashWreckage")
                        {
                            bool isCrash = (b.InteractionType == "CrashWreckage");
                            if (_rng.NextDouble() < (isCrash ? 0.85 : 0.35))
                            {
                                _smoke.Add(new SmokePuff
                                {
                                    X = (b.TileX + b.WidthTiles * (isCrash ? 0.36f : 0.72f)) * ts,
                                    Y = (b.TileY + (isCrash ? 3.2f : 0.35f)) * ts,
                                    Life = isCrash ? 3.2f : 2.6f,
                                    MaxLife = isCrash ? 3.2f : 2.6f,
                                    Size = isCrash ? 11f : 7f
                                });
                            }
                            // Occasional subtle electrical sparks from the crashed P-32
                            if (isCrash && _rng.NextDouble() < 0.25)
                            {
                                AddGroundTrace(b.TileX + 2.2f + (float)(_rng.NextDouble() * 1.4), b.TileY + 3.4f, 3);
                            }
                        }
                    }
                }
            }

            for (int i = _smoke.Count - 1; i >= 0; i--)
            {
                _smoke[i].Y -= 16f * dt;
                _smoke[i].X += 6f * dt;
                _smoke[i].Size += 4.5f * dt;
                _smoke[i].Life -= dt;
                if (_smoke[i].Life <= 0f) _smoke.RemoveAt(i);
            }

            for (int i = _traces.Count - 1; i >= 0; i--)
            {
                _traces[i].Life -= dt;
                if (_traces[i].Life <= 0f) _traces.RemoveAt(i);
            }
        }

        public void DrawWorldTracesAndSmoke(Graphics g, int tileSize)
        {
            // Sand footprints, path dust puffs & shallow water splashes
            for (int i = 0; i < _traces.Count; i++)
            {
                GroundTrace tr = _traces[i];
                float px = tr.X * tileSize + tileSize * 0.5f;
                float py = tr.Y * tileSize + tileSize - 6;
                if (tr.Kind == 0)
                {
                    int a = Math.Min(110, (int)(tr.Life * 35f));
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 148, 122, 82)))
                        g.FillEllipse(b, px - 4, py - 2, 7, 4);
                }
                else if (tr.Kind == 1)
                {
                    int a = Math.Min(120, (int)(tr.Life * 200f));
                    using (Brush b = new SolidBrush(Color.FromArgb(a, 198, 178, 142)))
                        g.FillEllipse(b, px - 5, py - 4, 9, 6);
                }
                else if (tr.Kind == 2)
                {
                    int a = Math.Min(160, (int)(tr.Life * 260f));
                    using (Pen p = new Pen(Color.FromArgb(a, 210, 245, 255), 1.5f))
                        g.DrawEllipse(p, px - 9, py - 5, 18, 9);
                }
                else if (tr.Kind == 3)
                {
                    // Occasional amber electrical spark on P-32 wreckage
                    int a = Math.Min(230, (int)(tr.Life * 400f));
                    using (Brush sp = new SolidBrush(Color.FromArgb(a, 255, 215, 85)))
                        g.FillRectangle(sp, px - 2, py - 8, 4, 4);
                }
            }

            // Chimney smoke puffs
            for (int i = 0; i < _smoke.Count; i++)
            {
                SmokePuff s = _smoke[i];
                int a = Math.Max(0, Math.Min(135, (int)((s.Life / s.MaxLife) * 135f)));
                using (Brush b = new SolidBrush(Color.FromArgb(a, 235, 235, 242)))
                    g.FillEllipse(b, s.X - s.Size * 0.5f, s.Y - s.Size * 0.5f, s.Size, s.Size * 0.85f);
            }
        }

        public void DrawSkyCloudsCrittersAndAtmosphere(Graphics g, int viewW, int viewH, string biome, TimeSystem time, float elapsed)
        {
            if (biome == "Mina")
            {
                // Underground dust & glowing crystal motes
                for (int i = 0; i < 24; i++)
                {
                    float mx = ((i * 173 + elapsed * 12f + (float)Math.Sin(elapsed + i) * 20f) % viewW);
                    float my = ((i * 89 + elapsed * 7f) % viewH);
                    int a = (int)((0.45 + 0.55 * Math.Sin(elapsed * 2.5f + i)) * 165);
                    Color c = (i % 3 == 0) ? Color.FromArgb(a, 120, 235, 255) : Color.FromArgb(a, 240, 215, 130);
                    using (Brush mb = new SolidBrush(c))
                        g.FillEllipse(mb, mx, my, 4, 4);
                }
                DrawFadeOverlay(g, viewW, viewH);
                return;
            }

            float nightF = time.GetNightFactor();
            bool isRain = (time.Weather == WeatherType.Chuvoso);

            // 1. Drifting Soft Clouds along upper sky depth layer
            Color cloudCol = isRain
                ? Color.FromArgb(92, 68, 78, 96)
                : (time.GetCurrentPeriod() == DayPeriod.PorDoSol
                    ? Color.FromArgb(78, 255, 168, 118)
                    : Color.FromArgb(nightF > 0.5f ? 32 : 68, 245, 248, 255));

            using (Brush cb = new SolidBrush(cloudCol))
            {
                for (int i = 0; i < 6; i++)
                {
                    float cx = ((i * 230 + elapsed * (10f + i * 2.2f)) % (viewW + 240)) - 120;
                    float cy = 22 + (i % 3) * 26;
                    g.FillEllipse(cb, cx, cy, 92, 28);
                    g.FillEllipse(cb, cx + 26, cy - 10, 74, 30);
                    g.FillEllipse(cb, cx + 58, cy + 2, 68, 24);
                }
            }

            // Mountain distant mist
            if (biome == "Montanha")
            {
                using (Brush mist = new SolidBrush(Color.FromArgb(34, 215, 230, 245)))
                    g.FillRectangle(mist, 0, 0, viewW, 95);
            }

            // 2. Ambient Critters (Butterflies, Bees, Dragonflies in daytime; Birds/Seagulls gliding)
            bool dayOutdoors = (nightF < 0.45f && !isRain);
            for (int i = 0; i < _critters.Count; i++)
            {
                AmbientCritter c = _critters[i];
                if (c.Kind == 3)
                {
                    if (nightF > 0.65f) continue;
                    // Gliding Bird / Beach Seagull
                    float wing = (float)Math.Sin(c.Phase) * 5f;
                    Color birdCol = (biome == "Praia") ? Color.FromArgb(225, 250, 252, 255) : Color.FromArgb(190, 58, 52, 48);
                    using (Pen bp = new Pen(birdCol, 2f))
                    {
                        g.DrawLine(bp, c.X - 7, c.Y - wing, c.X, c.Y);
                        g.DrawLine(bp, c.X, c.Y, c.X + 7, c.Y - wing);
                    }
                }
                else if (dayOutdoors)
                {
                    if (c.Kind == 0) // Butterfly
                    {
                        float flap = (float)Math.Abs(Math.Sin(c.Phase)) * 4f + 2f;
                        using (Brush wb = new SolidBrush(Color.FromArgb(215, c.Tint)))
                        {
                            g.FillEllipse(wb, c.X - flap, c.Y - 2, flap, 5);
                            g.FillEllipse(wb, c.X, c.Y - 2, flap, 5);
                        }
                    }
                    else if (c.Kind == 1) // Bee
                    {
                        g.FillEllipse(Brushes.Gold, c.X, c.Y, 5, 4);
                        g.FillRectangle(Brushes.Black, c.X + 2, c.Y, 1, 4);
                    }
                    else if (c.Kind == 2) // Dragonfly
                    {
                        g.FillRectangle(Brushes.Turquoise, c.X, c.Y, 7, 2);
                        g.FillRectangle(Brushes.LightCyan, c.X + 2, c.Y - 3, 2, 8);
                    }
                }
            }

            // 3. Thunderstorm Lightning Flash
            if (LightningAlpha > 0.02f)
            {
                using (Brush lb = new SolidBrush(Color.FromArgb((int)(LightningAlpha * 255), 235, 245, 255)))
                    g.FillRectangle(lb, 0, 0, viewW, viewH);
            }

            DrawFadeOverlay(g, viewW, viewH);
        }

        public void DrawFadeOverlay(Graphics g, int viewW, int viewH)
        {
            if (FadeAlpha > 0.01f)
            {
                using (Brush fb = new SolidBrush(Color.FromArgb(Math.Min(255, (int)(FadeAlpha * 255)), 8, 10, 16)))
                    g.FillRectangle(fb, 0, 0, viewW, viewH);
            }
        }
    }
}
