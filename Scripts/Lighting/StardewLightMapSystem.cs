using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using VilaYacanto.Crafting;
using VilaYacanto.Player;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.Lighting
{
    /// <summary>
    /// Stardew Valley-inspired Multiplicative Cobalt-Blue LightMap System native to Vila Yacanto's C# WinForms / GDI+ 2D pipeline.
    /// Composes a reusable low-res LightMap filled with the time-of-day ambient color (deep cobalt blue at night),
    /// stamps smooth radial light gradients for every active light source (torches, campfires, street lamps, windows, lanterns),
    /// and applies exact multiplicative blending (DstColor * LightColor) onto the world scene buffer before HUD rendering.
    /// </summary>
    public class StardewLightMapSystem : IDisposable
    {
        // Configurable Reference Ambient Palette (inspired by Stardew Valley)
        public Color DayColor { get; set; }
        public Color DawnColor { get; set; }
        public Color RainColor { get; set; }
        public Color SunsetColor { get; set; }
        public Color DeepNightColor { get; set; }
        public Color MineColor { get; set; }
        public Color InteriorNightColor { get; set; }

        // Downscale factor for LightMap buffer (4 = 1/4 width & height -> ultra-smooth gradients & 60 FPS!)
        public int LightMapDownscale { get; set; }

        // Central Light Registry (keyed by unique ID -> zero duplicates!)
        private readonly Dictionary<string, StardewTorchLight> _lights = new Dictionary<string, StardewTorchLight>(StringComparer.OrdinalIgnoreCase);
        private readonly List<StardewTorchLight> _activeListCache = new List<StardewTorchLight>(64);

        // Pre-generated 128x128 smooth radial falloff lookup table (created once, never per frame!)
        private const int RadialLutSize = 128;
        private readonly float[] _radialLut = new float[RadialLutSize * RadialLutSize];

        // Reusable offscreen scene & LightMap buffers (zero per-frame heap allocations!)
        private Bitmap _sceneBuffer;
        private byte[] _scenePixels;
        private int _sceneW;
        private int _sceneH;

        private float[] _lmR;
        private float[] _lmG;
        private float[] _lmB;
        private int _lmW;
        private int _lmH;
#if ANDROID
        private global::Android.Graphics.Bitmap _androidLmBmp;
        private int[] _androidLmPixels;
        private global::Android.Graphics.Paint _androidMultiplyPaint;
#endif

        public Color LastComputedAmbientColor { get; private set; }
        public int ActiveLightCount { get; private set; }

        public StardewLightMapSystem()
        {
            DayColor = Color.FromArgb(255, 255, 255);
            DawnColor = Color.FromArgb(228, 198, 172);
            RainColor = Color.FromArgb(173, 184, 217);
            SunsetColor = Color.FromArgb(242, 158, 115);
            DeepNightColor = Color.FromArgb(52, 68, 138);      // Noite legível sem luz própria do personagem
            MineColor = Color.FromArgb(44, 56, 118);           // Subterrâneo legível
            InteriorNightColor = Color.FromArgb(148, 138, 132);// Interior escuro à noite até as tochas serem acesas!
            LightMapDownscale = 4;
            LastComputedAmbientColor = DayColor;

            BuildRadialGradientLUT();
        }

        private void BuildRadialGradientLUT()
        {
            float half = (RadialLutSize - 1) * 0.5f;
            for (int y = 0; y < RadialLutSize; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < RadialLutSize; x++)
                {
                    float dx = (x - half) / half;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist >= 1.0f)
                    {
                        _radialLut[y * RadialLutSize + x] = 0f;
                    }
                    else
                    {
                        // Smooth cubic-quadratic falloff: bright natural center, soft zero-edge fade (no visible circle boundary!)
                        float inv = 1.0f - dist;
                        float smooth = inv * inv * (3f - 2f * inv);
                        _radialLut[y * RadialLutSize + x] = smooth * inv * 0.45f + smooth * 0.55f;
                    }
                }
            }
        }

        public float SampleRadialFalloff(float normX, float normY, float softness)
        {
            int ix = (int)((normX * 0.5f + 0.5f) * (RadialLutSize - 1));
            int iy = (int)((normY * 0.5f + 0.5f) * (RadialLutSize - 1));
            if (ix < 0 || ix >= RadialLutSize || iy < 0 || iy >= RadialLutSize) return 0f;
            float v = _radialLut[iy * RadialLutSize + ix];
            if (softness != 1.0f && v > 0f)
                v = (float)Math.Pow(v, Math.Max(0.4f, Math.Min(2.5f, softness)));
            return v;
        }

        public void RegisterLight(StardewTorchLight light)
        {
            if (light == null || string.IsNullOrEmpty(light.Id)) return;
            _lights[light.Id] = light;
        }

        public void UnregisterLight(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            _lights.Remove(id);
        }

        public void ClearLights()
        {
            _lights.Clear();
            ActiveLightCount = 0;
        }

        public ICollection<StardewTorchLight> GetAllRegisteredLights()
        {
            return _lights.Values;
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            if (t <= 0f) return a;
            if (t >= 1f) return b;
            return Color.FromArgb(
                255,
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        /// <summary>
        /// Consults the existing TimeSystem clock and weather directly (no duplicate clock!).
        /// Periods:
        ///   06:00 - 08:30 : Amanhecer (DeepNight -> Dawn -> Day)
        ///   08:30 - 17:00 : Dia (White 255,255,255, or Rain tint 173,184,217)
        ///   17:00 - 19:30 : Entardecer (Day -> Sunset 242,158,115)
        ///   19:30 - 21:30 : Transição para noite (Sunset -> DeepNight 28,41,122)
        ///   21:30 - 06:00 : Noite profunda (Cobalt Blue 28,41,122)
        /// </summary>
        public Color GetAmbientLightColor(TimeSystem time, string biome, bool isInterior)
        {
            if (string.Equals(biome, "Mina", StringComparison.OrdinalIgnoreCase))
            {
                LastComputedAmbientColor = MineColor;
                return MineColor;
            }

            float h = time != null ? time.GetNormalizedHour24() : 12.0f;
            bool isRain = time != null && time.Weather == WeatherType.Chuvoso;

            if (isInterior)
            {
                // Cozy interiors: bright during day, warm dimly lit in late evening/night
                float nightBlend = (h >= 20.0f || h < 6.0f) ? 1.0f : (h >= 18.0f ? (h - 18.0f) / 2.0f : 0.0f);
                Color intCol = LerpColor(DayColor, InteriorNightColor, nightBlend);
                LastComputedAmbientColor = intCol;
                return intCol;
            }

            Color baseDay = isRain ? RainColor : DayColor;
            Color result;

            if (h >= 8.5f && h < 17.0f)
            {
                result = baseDay;
            }
            else if (h >= 6.0f && h < 8.5f)
            {
                // 06:00 - 08:30 Amanhecer (smooth 2-stage transition: DeepNight -> Dawn -> Day)
                float t = (h - 6.0f) / 2.5f;
                result = (t < 0.45f)
                    ? LerpColor(DeepNightColor, DawnColor, t / 0.45f)
                    : LerpColor(DawnColor, baseDay, (t - 0.45f) / 0.55f);
            }
            else if (h >= 17.0f && h < 19.5f)
            {
                // 17:00 - 19:30 Entardecer (Day -> warm amber Sunset)
                float t = (h - 17.0f) / 2.5f;
                Color targetSunset = isRain ? LerpColor(SunsetColor, RainColor, 0.35f) : SunsetColor;
                result = LerpColor(baseDay, targetSunset, t);
            }
            else if (h >= 19.5f && h < 21.5f)
            {
                // 19:30 - 21:30 Transição para noite profunda azul-cobalto
                float t = (h - 19.5f) / 2.0f;
                Color startSunset = isRain ? LerpColor(SunsetColor, RainColor, 0.35f) : SunsetColor;
                result = LerpColor(startSunset, DeepNightColor, t);
            }
            else
            {
                // 21:30 - 06:00 Noite profunda azul-cobalto saturado!
                result = DeepNightColor;
            }

            // Dense forest canopy adds a subtle cool shade during daytime without crushing colors
            if (string.Equals(biome, "Floresta", StringComparison.OrdinalIgnoreCase) && h >= 8.5f && h < 17.0f)
                result = LerpColor(result, Color.FromArgb(208, 224, 212), 0.38f);

            LastComputedAmbientColor = result;
            return result;
        }

        /// <summary>
        /// Synchronizes all real light sources in the current biome (torches, campfires, street lamps, windows, mine lanterns, player aura).
        /// Prevents duplicate registrations and stale references on map change or Save/Load!
        /// </summary>
        public void SyncWorldLights(string currentBiome, WorldManager world, MasonryAndPlacementSystem placed, PlayerController player, TimeSystem time)
        {
            _lights.Clear();
            if (world == null) return;

            bool isMine = string.Equals(currentBiome, "Mina", StringComparison.OrdinalIgnoreCase);
            bool isInterior = world.IsInteriorBiome(currentBiome);
            float h = time != null ? time.GetNormalizedHour24() : 12.0f;
            bool duskOrNight = isMine || (h >= 17.5f || h < 6.8f);

            // 1. Building Windows (illuminated at dusk/night, stable warm amber)
            List<BuildingObject> bList;
            if (!isInterior && world.Buildings.TryGetValue(currentBiome, out bList))
            {
                for (int bi = 0; bi < bList.Count; bi++)
                {
                    BuildingObject b = bList[bi];
                    if (b.WindowRelPositions == null) continue;
                    for (int wi = 0; wi < b.WindowRelPositions.Length; wi++)
                    {
                        PointF wp = b.WindowRelPositions[wi];
                        RegisterLight(new StardewTorchLight
                        {
                            Id = string.Format("win_{0}_{1}_{2}", currentBiome, bi, wi),
                            Biome = currentBiome,
                            LightType = StardewLightType.Window,
                            WorldX = b.TileX + b.WidthTiles * wp.X,
                            WorldY = b.TileY + b.HeightTiles * wp.Y,
                            RadiusTiles = 2.3f,
                            Color = Color.FromArgb(255, 228, 178),
                            Intensity = 0.92f,
                            GradientSoftness = 1.25f,
                            EnableFlicker = false,
                            IsOn = duskOrNight,
                            NightOnly = true
                        });
                    }
                }
            }

            // 2. World Street Lamps (auto ON at dusk/night, OFF during day, stable warm light)
            List<StreetLamp> lamps;
            if (world.Lamps.TryGetValue(currentBiome, out lamps))
            {
                for (int li = 0; li < lamps.Count; li++)
                {
                    StreetLamp lamp = lamps[li];
                    RegisterLight(new StardewTorchLight
                    {
                        Id = string.Format("lamp_{0}_{1}_{2}", currentBiome, lamp.TileX, lamp.TileY),
                        Biome = currentBiome,
                        LightType = StardewLightType.StreetLamp,
                        WorldX = lamp.TileX + 0.5f,
                        WorldY = lamp.TileY + 0.1f,
                        RadiusTiles = 3.8f,
                        Color = Color.FromArgb(255, 235, 199),
                        Intensity = 1.0f,
                        GradientSoftness = 1.15f,
                        EnableFlicker = true,
                        FlickerSpeed = 1.1f,
                        FlickerAmplitude = 0.025f, // Very subtle steady glow
                        Seed = li * 1.37f,
                        IsOn = duskOrNight,
                        NightOnly = true
                    });
                }
            }

            // 3. Mine Props (MineLanterns & Mine Entrance Ladder glow)
            if (isMine)
            {
                RegisterLight(new StardewTorchLight
                {
                    Id = "mine_entrance_glow",
                    Biome = "Mina",
                    LightType = StardewLightType.Entrance,
                    WorldX = 10.5f,
                    WorldY = 1.5f,
                    RadiusTiles = 3.6f,
                    Color = Color.FromArgb(255, 232, 190),
                    Intensity = 0.95f,
                    GradientSoftness = 1.2f,
                    EnableFlicker = false,
                    IsOn = true,
                    NightOnly = false
                });
            }

            // 4. Placed Dynamic Light Sources (Torches, Campfires, Placed Street Lamps & Corner Lamps)
            if (placed != null)
            {
                for (int pi = 0; pi < placed.PlacedObjects.Count; pi++)
                {
                    PlacedObject po = placed.PlacedObjects[pi];
                    if (!string.Equals(po.Biome, currentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                    if (po.StationType == ProductionStationType.Campfire)
                    {
                        RegisterLight(new StardewTorchLight
                        {
                            Id = "fire_" + po.Id,
                            Biome = currentBiome,
                            LightType = StardewLightType.Campfire,
                            WorldX = po.TileX + 0.5f,
                            WorldY = po.TileY + 0.45f,
                            RadiusTiles = 4.6f, // Larger radius than a torch!
                            Color = Color.FromArgb(255, 224, 174),
                            Intensity = 1.08f,
                            GradientSoftness = 1.15f,
                            EnableFlicker = true,
                            FlickerSpeed = 2.8f,
                            FlickerAmplitude = 0.09f,
                            Seed = po.TileX * 0.73f + po.TileY * 1.19f,
                            IsOn = po.IsLit, // Strictly respects lit/extinguished state!
                            NightOnly = false
                        });
                    }
                    else if (po.ItemId == "item_tocha")
                    {
                        RegisterLight(new StardewTorchLight
                        {
                            Id = "torch_" + po.Id,
                            Biome = currentBiome,
                            LightType = StardewLightType.Torch,
                            WorldX = po.TileX + 0.5f,
                            WorldY = po.TileY + 0.35f,
                            RadiusTiles = 3.4f,
                            Color = Color.FromArgb(255, 232, 188),
                            Intensity = 1.05f,
                            GradientSoftness = 1.20f,
                            EnableFlicker = true,
                            FlickerSpeed = 3.1f,
                            FlickerAmplitude = 0.085f,
                            Seed = po.TileX * 1.41f + po.TileY * 0.67f,
                            IsOn = po.IsLit, // Respeita acesa/apagada!
                            NightOnly = false
                        });
                    }
                    else if (po.ItemId == "item_poste_tocha")
                    {
                        RegisterLight(new StardewTorchLight
                        {
                            Id = "torchpost_" + po.Id,
                            Biome = currentBiome,
                            LightType = StardewLightType.StreetLamp,
                            WorldX = po.TileX + 0.5f,
                            WorldY = po.TileY + 0.15f,
                            RadiusTiles = 4.6f,
                            Color = Color.FromArgb(255, 228, 178),
                            Intensity = 1.08f,
                            GradientSoftness = 1.15f,
                            EnableFlicker = true,
                            FlickerSpeed = 2.6f,
                            FlickerAmplitude = 0.075f,
                            Seed = po.TileX * 0.91f + po.TileY * 1.37f,
                            IsOn = po.IsLit, // Acendido pelo NPC acendedor de postes à noite!
                            NightOnly = false
                        });
                    }
                    else if (po.ItemId == "item_poste")
                    {
                        RegisterLight(new StardewTorchLight
                        {
                            Id = "post_" + po.Id,
                            Biome = currentBiome,
                            LightType = StardewLightType.StreetLamp,
                            WorldX = po.TileX + 0.5f,
                            WorldY = po.TileY + 0.1f,
                            RadiusTiles = 4.2f,
                            Color = Color.FromArgb(255, 235, 199),
                            Intensity = 1.05f,
                            GradientSoftness = 1.15f,
                            EnableFlicker = true,
                            FlickerSpeed = 1.0f,
                            FlickerAmplitude = 0.02f,
                            Seed = po.TileX * 0.5f,
                            IsOn = duskOrNight,
                            NightOnly = true
                        });
                    }
                    else if (po.ItemId == "item_luminaria")
                    {
                        RegisterLight(new StardewTorchLight
                        {
                            Id = "lantern_" + po.Id,
                            Biome = currentBiome,
                            LightType = StardewLightType.Lantern,
                            WorldX = po.TileX + 0.5f,
                            WorldY = po.TileY + 0.3f,
                            RadiusTiles = 2.8f,
                            Color = Color.FromArgb(255, 236, 202),
                            Intensity = 0.96f,
                            GradientSoftness = 1.2f,
                            EnableFlicker = false,
                            IsOn = duskOrNight || isInterior,
                            NightOnly = !isInterior
                        });
                    }
                }
            }

            // 5. Tochas internas das casas da vila (acesas pelos moradores ao anoitecer!)
            if (isInterior)
            {
                HouseInteriorDef interior;
                if (world.Interiors.TryGetValue(currentBiome, out interior) && interior.Furniture != null)
                {
                    for (int fi = 0; fi < interior.Furniture.Count; fi++)
                    {
                        InteriorFurniture f = interior.Furniture[fi];
                        if (f.Kind != "Lamp" || !f.IsLit) continue;
                        RegisterLight(new StardewTorchLight
                        {
                            Id = string.Format("int_torch_{0}_{1}", currentBiome, fi),
                            Biome = currentBiome,
                            LightType = StardewLightType.Torch,
                            WorldX = f.TileX + 0.5f,
                            WorldY = f.TileY + 0.35f,
                            RadiusTiles = 4.8f,
                            Color = Color.FromArgb(255, 232, 186),
                            Intensity = 1.05f,
                            GradientSoftness = 1.15f,
                            EnableFlicker = true,
                            FlickerSpeed = 2.9f,
                            FlickerAmplitude = 0.06f,
                            Seed = fi * 1.7f,
                            IsOn = true,
                            NightOnly = false
                        });
                    }
                }
            }

            // Personagem NÃO emite iluminação própria: toda luz vem exclusivamente de tochas, fogueiras e postes!
        }

        public Bitmap EnsureSceneBuffer(int width, int height)
        {
            if (width <= 0) width = 1;
            if (height <= 0) height = 1;

            if (_sceneBuffer == null || _sceneW != width || _sceneH != height)
            {
                if (_sceneBuffer != null) _sceneBuffer.Dispose();
                _sceneBuffer = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
                _sceneW = width;
                _sceneH = height;
                _scenePixels = new byte[width * height * 4];

                int ds = Math.Max(2, LightMapDownscale);
                _lmW = Math.Max(1, (width + ds - 1) / ds);
                _lmH = Math.Max(1, (height + ds - 1) / ds);
                _lmR = new float[_lmW * _lmH];
                _lmG = new float[_lmW * _lmH];
                _lmB = new float[_lmW * _lmH];
            }
            return _sceneBuffer;
        }

        /// <summary>
        /// Renders the LightMap (ambient color + radial gradients of active lights) and applies exact multiplicative blending
        /// (DstColor * LightColor) directly onto the scene buffer, revealing warm original colors around lights against the cobalt-blue night!
        /// </summary>
        public void ApplyMultiplicativeLightMap(
            Bitmap sceneBitmap,
            Color ambientColor,
            string currentBiome,
            float camX,
            float camY,
            float zoom,
            int tileSize,
            float elapsedSeconds)
        {
            if (sceneBitmap == null) return;
            int w = sceneBitmap.Width;
            int h = sceneBitmap.Height;
            if (w <= 0 || h <= 0) return;

            // Collect active lights in current biome
            _activeListCache.Clear();
            foreach (StardewTorchLight l in _lights.Values)
            {
                if (l.IsOn && string.Equals(l.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                    _activeListCache.Add(l);
            }
            ActiveLightCount = _activeListCache.Count;

            // Fast-path: Sunny daytime RGB(255,255,255) -> multiplier is 1.0 everywhere (zero CPU cost!)
            if (ambientColor.R >= 254 && ambientColor.G >= 254 && ambientColor.B >= 254)
                return;

            // Ensure LightMap arrays match scene dimensions
            int ds = Math.Max(2, LightMapDownscale);
            int lmW = Math.Max(1, (w + ds - 1) / ds);
            int lmH = Math.Max(1, (h + ds - 1) / ds);
            if (_lmR == null || _lmW != lmW || _lmH != lmH)
            {
                _lmW = lmW;
                _lmH = lmH;
                _lmR = new float[lmW * lmH];
                _lmG = new float[lmW * lmH];
                _lmB = new float[lmW * lmH];
            }

            // 1. Fill LightMap with ambient color multiplier (e.g. Cobalt Blue 28/255, 41/255, 122/255)
            float ambR = ambientColor.R / 255f;
            float ambG = ambientColor.G / 255f;
            float ambB = ambientColor.B / 255f;
            int lmCount = lmW * lmH;
            for (int i = 0; i < lmCount; i++)
            {
                _lmR[i] = ambR;
                _lmG[i] = ambG;
                _lmB[i] = ambB;
            }

            // 2. Stamp smooth radial light gradients into LightMap (neutralizing cobalt-blue toward warm amber!)
            float invDs = 1.0f / ds;
            float safeZoom = Math.Max(0.35f, zoom);

            for (int li = 0; li < _activeListCache.Count; li++)
            {
                StardewTorchLight light = _activeListCache[li];
                float effInt, effRadTiles;
                light.EvaluateDynamicState(elapsedSeconds, out effInt, out effRadTiles);

                float screenX = (light.WorldX * tileSize - camX) * safeZoom;
                float screenY = (light.WorldY * tileSize - camY) * safeZoom;
                float screenRad = effRadTiles * tileSize * safeZoom;

                // Cull off-screen lights cleanly
                if (screenX + screenRad < 0f || screenX - screenRad > w || screenY + screenRad < 0f || screenY - screenRad > h)
                    continue;

                float lmx = screenX * invDs;
                float lmy = screenY * invDs;
                float lmRad = Math.Max(1.5f, screenRad * invDs);
                float invRad = 1.0f / lmRad;

                int x0 = Math.Max(0, (int)Math.Floor(lmx - lmRad));
                int x1 = Math.Min(lmW - 1, (int)Math.Ceiling(lmx + lmRad));
                int y0 = Math.Max(0, (int)Math.Floor(lmy - lmRad));
                int y1 = Math.Min(lmH - 1, (int)Math.Ceiling(lmy + lmRad));

                float targetR = (light.Color.R / 255f) * 1.04f; // Subtle warm amber reveal without blowing out!
                float targetG = (light.Color.G / 255f) * 1.01f;
                float targetB = (light.Color.B / 255f) * 0.96f;
                float softness = light.GradientSoftness;

                for (int y = y0; y <= y1; y++)
                {
                    float ny = (y - lmy) * invRad;
                    int rowOff = y * lmW;
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - lmx) * invRad;
                        if (nx * nx + ny * ny >= 1.0f) continue;

                        float falloff = SampleRadialFalloff(nx, ny, softness) * effInt;
                        if (falloff <= 0.002f) continue;
                        if (falloff > 1.0f) falloff = 1.0f;

                        int idx = rowOff + x;
                        // Smoothly lift LightMap toward warm light color (neutralizes cobalt-blue night cleanly!)
                        float nr = _lmR[idx] + (targetR - _lmR[idx]) * falloff;
                        float ng = _lmG[idx] + (targetG - _lmG[idx]) * falloff;
                        float nb = _lmB[idx] + (targetB - _lmB[idx]) * falloff;

                        // Clamp to prevent harsh over-saturation while allowing subtle warm candlelight highlight
                        _lmR[idx] = nr > 1.06f ? 1.06f : nr;
                        _lmG[idx] = ng > 1.02f ? 1.02f : ng;
                        _lmB[idx] = nb > 1.00f ? 1.00f : nb;
                    }
                }
            }

            // 3. Exact Multiplicative Composition (DstColor * LightMapColor) onto _sceneBuffer via LockBits
            int byteCount = w * h * 4;
            if (_scenePixels == null || _scenePixels.Length != byteCount)
                _scenePixels = new byte[byteCount];

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData bd = sceneBitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
            try
            {
                int stride = bd.Stride;
                if (stride == w * 4)
                {
                    Marshal.Copy(bd.Scan0, _scenePixels, 0, byteCount);
                    MultiplyPixelsBilinear(_scenePixels, w, h, ds);
                    Marshal.Copy(_scenePixels, 0, bd.Scan0, byteCount);
                }
            }
            finally
            {
                sceneBitmap.UnlockBits(bd);
            }
        }

#if ANDROID
        /// <summary>
        /// Hardware-accelerated GPU Multiplicative LightMap for Android!
        /// Computes ONLY the downscaled LightMap (1/8 resolution = ~200x90 = 18k pixels vs 1.15M pixels on CPU!)
        /// and blends it directly onto the GPU Canvas via PorterDuff.Mode.Multiply (zero 4.6MB software scene buffer!).
        /// </summary>
        public void ApplyAndroidGpuLightMap(Graphics targetGraphics, int w, int h, float camX, float camY, float zoom, int tileSize, string currentBiome, bool isInterior, TimeSystem time, float elapsedSeconds)
        {
            if (targetGraphics == null || w <= 0 || h <= 0) return;

            Color amb = GetAmbientLightColor(time, currentBiome, isInterior);
            LastComputedAmbientColor = amb;
            if (amb.R >= 253 && amb.G >= 253 && amb.B >= 253)
                return;

            // Collect active lights in current biome
            _activeListCache.Clear();
            foreach (StardewTorchLight l in _lights.Values)
            {
                if (l != null && string.Equals(l.Biome, currentBiome, StringComparison.OrdinalIgnoreCase))
                    _activeListCache.Add(l);
            }
            ActiveLightCount = _activeListCache.Count;

            int ds = 8; // 1/8 downscale + GPU bilinear filtering -> ultra-smooth cobalt-blue gradients at 60 FPS!
            int lmW = Math.Max(2, (w + ds - 1) / ds + 1);
            int lmH = Math.Max(2, (h + ds - 1) / ds + 1);
            int lmCount = lmW * lmH;

            if (_lmR == null || _lmR.Length != lmCount)
            {
                _lmR = new float[lmCount];
                _lmG = new float[lmCount];
                _lmB = new float[lmCount];
            }
            _lmW = lmW;
            _lmH = lmH;

            float ambR = amb.R / 255f;
            float ambG = amb.G / 255f;
            float ambB = amb.B / 255f;
            for (int i = 0; i < lmCount; i++) { _lmR[i] = ambR; _lmG[i] = ambG; _lmB[i] = ambB; }

            float invDs = 1.0f / ds;
            float safeZoom = Math.Max(0.35f, zoom);
            for (int i = 0; i < _activeListCache.Count; i++)
            {
                StardewTorchLight light = _activeListCache[i];
                float effInt, effRadTiles;
                light.EvaluateDynamicState(elapsedSeconds, out effInt, out effRadTiles);
                if (effInt <= 0.01f || effRadTiles <= 0.05f) continue;

                float screenX = (light.WorldX * tileSize - camX) * safeZoom;
                float screenY = (light.WorldY * tileSize - camY) * safeZoom;
                float screenRad = effRadTiles * tileSize * safeZoom;
                if (screenX + screenRad < 0f || screenX - screenRad > w || screenY + screenRad < 0f || screenY - screenRad > h)
                    continue;

                float lmx = screenX * invDs;
                float lmy = screenY * invDs;
                float lmRad = Math.Max(1.5f, screenRad * invDs);
                float invRad = 1.0f / lmRad;

                int x0 = Math.Max(0, (int)Math.Floor(lmx - lmRad));
                int x1 = Math.Min(lmW - 1, (int)Math.Ceiling(lmx + lmRad));
                int y0 = Math.Max(0, (int)Math.Floor(lmy - lmRad));
                int y1 = Math.Min(lmH - 1, (int)Math.Ceiling(lmy + lmRad));

                float targetR = (light.Color.R / 255f) * 1.04f;
                float targetG = (light.Color.G / 255f) * 1.01f;
                float targetB = (light.Color.B / 255f) * 0.96f;
                float softness = light.GradientSoftness;

                for (int y = y0; y <= y1; y++)
                {
                    float ny = (y - lmy) * invRad;
                    int rowOff = y * lmW;
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - lmx) * invRad;
                        if (nx * nx + ny * ny >= 1.0f) continue;
                        float falloff = SampleRadialFalloff(nx, ny, softness) * effInt;
                        if (falloff <= 0.002f) continue;
                        if (falloff > 1.0f) falloff = 1.0f;

                        int idx = rowOff + x;
                        float nr = _lmR[idx] + (targetR - _lmR[idx]) * falloff;
                        float ng = _lmG[idx] + (targetG - _lmG[idx]) * falloff;
                        float nb = _lmB[idx] + (targetB - _lmB[idx]) * falloff;
                        _lmR[idx] = nr > 1.06f ? 1.06f : nr;
                        _lmG[idx] = ng > 1.02f ? 1.02f : ng;
                        _lmB[idx] = nb > 1.00f ? 1.00f : nb;
                    }
                }
            }

            if (_androidLmBmp == null || _androidLmBmp.Width != lmW || _androidLmBmp.Height != lmH)
            {
                if (_androidLmBmp != null) { _androidLmBmp.Recycle(); _androidLmBmp.Dispose(); }
                _androidLmBmp = global::Android.Graphics.Bitmap.CreateBitmap(lmW, lmH, global::Android.Graphics.Bitmap.Config.Argb8888);
                _androidLmPixels = new int[lmCount];
            }
            if (_androidMultiplyPaint == null)
            {
                _androidMultiplyPaint = new global::Android.Graphics.Paint { AntiAlias = false, FilterBitmap = true };
                _androidMultiplyPaint.SetXfermode(new global::Android.Graphics.PorterDuffXfermode(global::Android.Graphics.PorterDuff.Mode.Multiply));
            }

            for (int i = 0; i < lmCount; i++)
            {
                int r = (int)(_lmR[i] * 255f); if (r > 255) r = 255; else if (r < 0) r = 0;
                int gVal = (int)(_lmG[i] * 255f); if (gVal > 255) gVal = 255; else if (gVal < 0) gVal = 0;
                int b = (int)(_lmB[i] * 255f); if (b > 255) b = 255; else if (b < 0) b = 0;
                _androidLmPixels[i] = unchecked((int)0xFF000000) | (r << 16) | (gVal << 8) | b;
            }
            _androidLmBmp.SetPixels(_androidLmPixels, 0, lmW, 0, 0, lmW, lmH);
            targetGraphics.DrawNativeBitmapWithPaint(_androidLmBmp, 0f, 0f, w, h, _androidMultiplyPaint);
        }
#endif

        private void MultiplyPixelsBilinear(byte[] pixels, int w, int h, int ds)
        {
            float invDs = 1.0f / ds;
            int maxLx = _lmW - 1;
            int maxLy = _lmH - 1;

            for (int y = 0; y < h; y++)
            {
                float fy = y * invDs;
                int ly0 = (int)fy;
                if (ly0 > maxLy) ly0 = maxLy;
                int ly1 = ly0 < maxLy ? ly0 + 1 : maxLy;
                float ty = fy - ly0;
                float ity = 1.0f - ty;

                int row0 = ly0 * _lmW;
                int row1 = ly1 * _lmW;
                int pRow = y * w * 4;

                for (int x = 0; x < w; x++)
                {
                    float fx = x * invDs;
                    int lx0 = (int)fx;
                    if (lx0 > maxLx) lx0 = maxLx;
                    int lx1 = lx0 < maxLx ? lx0 + 1 : maxLx;
                    float tx = fx - lx0;
                    float itx = 1.0f - tx;

                    float w00 = itx * ity;
                    float w10 = tx * ity;
                    float w01 = itx * ty;
                    float w11 = tx * ty;

                    int i00 = row0 + lx0;
                    int i10 = row0 + lx1;
                    int i01 = row1 + lx0;
                    int i11 = row1 + lx1;

                    float mr = _lmR[i00] * w00 + _lmR[i10] * w10 + _lmR[i01] * w01 + _lmR[i11] * w11;
                    float mg = _lmG[i00] * w00 + _lmG[i10] * w10 + _lmG[i01] * w01 + _lmG[i11] * w11;
                    float mb = _lmB[i00] * w00 + _lmB[i10] * w10 + _lmB[i01] * w01 + _lmB[i11] * w11;

                    int pi = pRow + (x << 2);
                    int bVal = (int)(pixels[pi] * mb);
                    int gVal = (int)(pixels[pi + 1] * mg);
                    int rVal = (int)(pixels[pi + 2] * mr);

                    pixels[pi]     = bVal > 255 ? (byte)255 : (byte)bVal;
                    pixels[pi + 1] = gVal > 255 ? (byte)255 : (byte)gVal;
                    pixels[pi + 2] = rVal > 255 ? (byte)255 : (byte)rVal;
                    // Alpha (pixels[pi + 3]) preserved untouched!
                }
            }
        }

        public void Dispose()
        {
            if (_sceneBuffer != null)
            {
                _sceneBuffer.Dispose();
                _sceneBuffer = null;
            }
            _lights.Clear();
        }
    }
}
