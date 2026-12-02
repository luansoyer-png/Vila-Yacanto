using System;
using System.Collections.Generic;
using System.Drawing;
using VilaYacanto.SaveSystem;

namespace VilaYacanto.UI
{
    public enum TextSizePreset
    {
        Pequeno = 0,     // 0.85x
        Normal = 1,      // 1.00x (padrão)
        Grande = 2,      // 1.20x
        MuitoGrande = 3  // 1.40x
    }

    /// <summary>
    /// Gerenciador central de escala de fontes de acessibilidade do Vila Yacanto (PC e Android).
    /// - Mantém o registro dos tamanhos base originais por componente para NUNCA aplicar multiplicadores repetidamente.
    /// - Aplica exatamente 0.85x (Pequeno), 1.00x (Normal), 1.20x (Grande) e 1.40x (Muito grande).
    /// - No Android, garante ótima legibilidade já no nível Normal em telas pequenas sem afetar sprites ou textos de debug.
    /// </summary>
    public static class TextScaleManager
    {
        public const string PreviewSampleText = "Olá, viajante! Seja bem-vindo à Vila Yacanto.";

        private static readonly Dictionary<string, float> RegisteredBaseSizes =
            new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

        private static TextSizePreset _currentPreset = TextSizePreset.Normal;
        private static bool _mobileOverrideSet = false;
        private static bool _mobileOverrideValue = false;

        public static event Action<TextSizePreset, float> OnTextScaleChanged;

        public static TextSizePreset CurrentPreset
        {
            get { return _currentPreset; }
        }

        public static bool IsMobilePlatform
        {
            get
            {
                if (_mobileOverrideSet) return _mobileOverrideValue;
#if ANDROID
                return true;
#else
                return false;
#endif
            }
        }

        /// <summary>
        /// Usado apenas em testes automatizados para validar ambos os perfis (PC e Android).
        /// </summary>
        internal static void SetPlatformOverrideForTests(bool? isMobile)
        {
            if (isMobile.HasValue)
            {
                _mobileOverrideSet = true;
                _mobileOverrideValue = isMobile.Value;
            }
            else
            {
                _mobileOverrideSet = false;
            }
        }

        public static float GetMultiplier(TextSizePreset preset)
        {
            switch (preset)
            {
                case TextSizePreset.Pequeno:     return 0.85f;
                case TextSizePreset.Grande:      return 1.20f;
                case TextSizePreset.MuitoGrande: return 1.40f;
                case TextSizePreset.Normal:
                default:                         return 1.00f;
            }
        }

        public static float CurrentMultiplier
        {
            get { return GetMultiplier(_currentPreset); }
        }

        /// <summary>
        /// Fator efetivo aplicado sobre o tamanho base de cada fonte de UI.
        /// No PC: igual ao multiplicador exato (0.85x, 1.00x, 1.20x, 1.40x).
        /// No Android: inclui +12% de conforto visual base para telas menores, mantendo as 4 proporções intactas.
        /// </summary>
        public static float EffectiveMultiplier
        {
            get
            {
                float mult = CurrentMultiplier;
                return IsMobilePlatform ? (mult * 1.12f) : mult;
            }
        }

        public static string GetPresetLabel(TextSizePreset preset)
        {
            switch (preset)
            {
                case TextSizePreset.Pequeno:     return "Pequeno";
                case TextSizePreset.Grande:      return "Grande";
                case TextSizePreset.MuitoGrande: return "Muito grande";
                case TextSizePreset.Normal:
                default:                         return "Normal";
            }
        }

        public static string GetPresetMultiplierText(TextSizePreset preset)
        {
            return string.Format("{0:0.00}x", GetMultiplier(preset)).Replace('.', ',');
        }

        public static void SetPreset(TextSizePreset preset)
        {
            if ((int)preset < 0 || (int)preset > 3) preset = TextSizePreset.Normal;
            if (_currentPreset == preset) return;
            _currentPreset = preset;
            if (OnTextScaleChanged != null)
                OnTextScaleChanged(_currentPreset, CurrentMultiplier);
        }

        public static void ApplyFromSettings(GameSettings settings)
        {
            if (settings == null)
            {
                SetPreset(TextSizePreset.Normal);
                return;
            }
            int lvl = settings.TextSizeLevel;
            if (lvl < 0 || lvl > 3) lvl = (int)TextSizePreset.Normal;
            SetPreset((TextSizePreset)lvl);
        }

        public static void ApplyToSettings(GameSettings settings, TextSizePreset preset)
        {
            if (settings != null)
                settings.TextSizeLevel = (int)preset;
            SetPreset(preset);
        }

        /// <summary>
        /// Registra o tamanho original de um componente apenas na primeira vez, impedindo
        /// que escalas sejam reaplicadas cumulativamente sobre tamanhos já escalados.
        /// </summary>
        public static float RegisterBaseSize(string componentKey, float originalSize)
        {
            if (string.IsNullOrEmpty(componentKey)) return Math.Max(6f, originalSize);
            float existing;
            if (RegisteredBaseSizes.TryGetValue(componentKey, out existing))
                return existing;
            float clamped = Math.Max(6f, originalSize);
            RegisteredBaseSizes[componentKey] = clamped;
            return clamped;
        }

        public static float ScaleFontSize(float baseSize, string componentKey = null)
        {
            float orig = string.IsNullOrEmpty(componentKey) ? Math.Max(6f, baseSize) : RegisterBaseSize(componentKey, baseSize);
            float scaled = orig * EffectiveMultiplier;
            return Math.Max(6.5f, scaled);
        }

        public static Font CreateScaledFont(string family, float baseSize, FontStyle style = FontStyle.Regular, string componentKey = null)
        {
            float sz = ScaleFontSize(baseSize, componentKey);
            return new Font(string.IsNullOrEmpty(family) ? "Segoe UI" : family, sz, style);
        }

        /// <summary>
        /// Fator de expansão vertical sugerido para caixas de diálogo e listas quando a fonte cresce,
        /// garantindo que textos ocupem mais linhas e nunca fiquem cortados ou sobrepostos.
        /// </summary>
        public static float GetBoxHeightScaleFactor()
        {
            return Math.Max(1.0f, EffectiveMultiplier);
        }
    }
}
