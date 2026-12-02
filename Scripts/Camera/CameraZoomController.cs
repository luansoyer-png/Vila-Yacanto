using System;
using System.Drawing;
using VilaYacanto.SaveSystem;

namespace VilaYacanto.Camera
{
    public class CameraZoomController
    {
        public float CurrentZoom { get; private set; }
        public float TargetZoom { get; private set; }
        public float IndicatorTimer { get; private set; }

        public CameraZoomController()
        {
            CurrentZoom = 1.0f;
            TargetZoom = 1.0f;
            IndicatorTimer = 0f;
        }

        public void SnapToDefault()
        {
            CurrentZoom = 1.0f;
            TargetZoom = 1.0f;
            IndicatorTimer = 0f;
        }

        public void ResetToDefault()
        {
            TargetZoom = 1.0f;
            IndicatorTimer = 2.2f;
        }

        public void ZoomIn(GameSettings settings)
        {
            float step = (settings != null && settings.ZoomSensitivity > 0.01f) ? settings.ZoomSensitivity : 0.15f;
            float maxZ = (settings != null && settings.MaxZoom >= 1.2f) ? settings.MaxZoom : 2.5f;
            TargetZoom = Math.Min(maxZ, (float)Math.Round((TargetZoom + step) * 100f) / 100f);
            IndicatorTimer = 2.4f;
        }

        public void ZoomOut(GameSettings settings)
        {
            float step = (settings != null && settings.ZoomSensitivity > 0.01f) ? settings.ZoomSensitivity : 0.15f;
            float minZ = (settings != null && settings.MinZoom >= 0.4f) ? settings.MinZoom : 0.5f;
            TargetZoom = Math.Max(minZ, (float)Math.Round((TargetZoom - step) * 100f) / 100f);
            IndicatorTimer = 2.4f;
        }

        /// <summary>
        /// Smooth two-finger pinch-to-zoom multiplier (mobile touch gesture).
        /// Moving fingers apart (> 1.0) zooms in; moving fingers together (< 1.0) zooms out.
        /// Clamped safely within [MinZoom, MaxZoom] without jumps.
        /// </summary>
        public void ApplyPinchFactor(float scaleFactor, GameSettings settings)
        {
            if (float.IsNaN(scaleFactor) || float.IsInfinity(scaleFactor) || scaleFactor <= 0.05f) return;
            float clampedDelta = Math.Max(0.80f, Math.Min(1.25f, scaleFactor));
            float minZ = (settings != null && settings.MinZoom >= 0.4f) ? settings.MinZoom : 0.5f;
            float maxZ = (settings != null && settings.MaxZoom >= 1.2f) ? settings.MaxZoom : 2.5f;
            float next = TargetZoom * clampedDelta;
            TargetZoom = Math.Max(minZ, Math.Min(maxZ, next));
            IndicatorTimer = 1.8f;
        }

        public void OnMouseWheel(int wheelDelta, GameSettings settings)
        {
            // Zoom by mouse scroll is permanently disabled: zoom is now controlled exclusively by the HUD + and - buttons!
        }

        public float GetEffectiveMinZoom(float mapPixelW, float mapPixelH, int viewW, int viewH, bool isInterior, string biome, GameSettings settings)
        {
            float cfgMin = (settings != null && settings.MinZoom >= 0.4f) ? settings.MinZoom : 0.5f;
            float fitX = viewW / Math.Max(1f, mapPixelW);
            float fitY = viewH / Math.Max(1f, mapPixelH);
            float fitMin = Math.Max(fitX, fitY);

            if (isInterior)
                return Math.Max(cfgMin, 1.0f);

            // Guarantee that the map always fills 100% of the viewport width and height (zero black bars on right or bottom!)
            return Math.Max(cfgMin, fitMin);
        }

        public void Update(float dt, GameSettings settings, float mapPixelW, float mapPixelH, int viewW, int viewH, bool isInterior, string biome)
        {
            float effMin = GetEffectiveMinZoom(mapPixelW, mapPixelH, viewW, viewH, isInterior, biome, settings);
            float maxZ = (settings != null && settings.MaxZoom >= 1.2f) ? settings.MaxZoom : 2.5f;
            float effTarget = Math.Max(effMin, Math.Min(maxZ, TargetZoom));
            if (TargetZoom < effMin) TargetZoom = effMin;
            if (TargetZoom > maxZ) TargetZoom = maxZ;

            float smoothSpeed = (settings != null && settings.ZoomSmoothSpeed > 1f) ? settings.ZoomSmoothSpeed : 10.0f;
            float blend = 1.0f - (float)Math.Exp(-smoothSpeed * dt);
            CurrentZoom += (effTarget - CurrentZoom) * blend;

            if (Math.Abs(effTarget - CurrentZoom) < 0.002f)
                CurrentZoom = effTarget;

            if (IndicatorTimer > 0f)
                IndicatorTimer = Math.Max(0f, IndicatorTimer - dt);
        }

        public void ApplyWorldTransform(Graphics g, float camX, float camY)
        {
            // Round screen-space pixel offset to prevent fractional pixel-art shimmer/jitter!
            float tx = (float)Math.Round(-camX * CurrentZoom);
            float ty = (float)Math.Round(-camY * CurrentZoom);
            g.TranslateTransform(tx, ty);
            g.ScaleTransform(CurrentZoom, CurrentZoom);
        }
    }
}
