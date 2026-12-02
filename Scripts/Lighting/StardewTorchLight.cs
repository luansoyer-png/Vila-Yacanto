using System;
using System.Drawing;

namespace VilaYacanto.Lighting
{
    public enum StardewLightType
    {
        Torch = 0,
        Campfire = 1,
        StreetLamp = 2,
        Lantern = 3,
        Window = 4,
        Entrance = 5,
        PlayerAura = 6
    }

    /// <summary>
    /// Reusable dynamic light source component adapted to Vila Yacanto's C# 2D architecture.
    /// Supports configurable radius, warm amber color, smooth radial softness, independent Perlin-style organic flicker,
    /// on/off state, and automatic night-only activation (for street lamps & house windows).
    /// </summary>
    public class StardewTorchLight
    {
        public string Id { get; set; }
        public string Biome { get; set; }
        public StardewLightType LightType { get; set; }
        public float WorldX { get; set; }
        public float WorldY { get; set; }

        // Configurable Light Parameters
        public float RadiusTiles { get; set; }
        public Color Color { get; set; }
        public float Intensity { get; set; }
        public float GradientSoftness { get; set; }

        // Organic Flame Flicker (Perlin-style smooth 1D gradient noise)
        public bool EnableFlicker { get; set; }
        public float FlickerSpeed { get; set; }
        public float FlickerAmplitude { get; set; }
        public float Seed { get; set; }

        // Activation State & Schedule
        public bool IsOn { get; set; }
        public bool NightOnly { get; set; }
        public float ActivationHour { get; set; } // e.g. 17.5f for dusk lamps

        public StardewTorchLight()
        {
            Id = "";
            Biome = "Fazenda";
            LightType = StardewLightType.Torch;
            RadiusTiles = 2.8f;
            Color = Color.FromArgb(255, 235, 199); // Warm amber reference RGB(255, 235, 199)
            Intensity = 1.0f;
            GradientSoftness = 1.35f;
            EnableFlicker = true;
            FlickerSpeed = 2.4f;
            FlickerAmplitude = 0.08f;
            Seed = 0f;
            IsOn = true;
            NightOnly = false;
            ActivationHour = 17.5f;
        }

        /// <summary>
        /// Evaluates smooth, organic 1D Perlin-style gradient noise so each flame breathes independently without harsh strobe blinking.
        /// </summary>
        private static float SmoothNoise1D(float x)
        {
            int xi = (int)Math.Floor(x);
            float xf = x - xi;
            // Quintic fade curve (Perlin improved smoothstep: 6t^5 - 15t^4 + 10t^3)
            float u = xf * xf * xf * (xf * (xf * 6f - 15f) + 10f);
            float g0 = HashGrad(xi) * xf;
            float g1 = HashGrad(xi + 1) * (xf - 1f);
            return g0 + (g1 - g0) * u;
        }

        private static float HashGrad(int n)
        {
            unchecked
            {
                int h = n * 374761393 + 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return ((h & 0xFFFF) / 32767.5f) - 1.0f;
            }
        }

        public void EvaluateDynamicState(float elapsedSeconds, out float effectiveIntensity, out float effectiveRadius)
        {
            effectiveIntensity = Intensity;
            effectiveRadius = RadiusTiles;
            if (!EnableFlicker || FlickerAmplitude <= 0.001f)
                return;

            float t = elapsedSeconds * FlickerSpeed + Seed * 17.31f;
            // 2-octave smooth Perlin noise -> calm, organic flame breathing
            float n = SmoothNoise1D(t) * 0.72f + SmoothNoise1D(t * 2.15f + 5.7f) * 0.28f;
            effectiveIntensity = Math.Max(0.15f, Intensity * (1.0f + n * FlickerAmplitude));
            effectiveRadius = Math.Max(0.5f, RadiusTiles * (1.0f + n * FlickerAmplitude * 0.65f));
        }
    }
}
