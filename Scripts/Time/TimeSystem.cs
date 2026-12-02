using System;
using System.Drawing;

namespace VilaYacanto.Time
{
    public enum Season
    {
        Primavera = 0,
        Verao = 1,
        Outono = 2,
        Inverno = 3
    }

    public enum WeatherType
    {
        Ensolarado = 0,
        Chuvoso = 1
    }

    public enum DayPeriod
    {
        Madrugada,
        Manha,
        MeioDia,
        Tarde,
        PorDoSol,
        Noite
    }

    [Serializable]
    public class TimeSystem
    {
        public int Day { get; set; }
        public Season CurrentSeason { get; set; }
        public int Year { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }
        public WeatherType Weather { get; set; }

        // Continuous floating-point minutes since 00:00 (e.g. 6:00 = 360.0, 26:00 = 1560.0)
        // Enables ultra-smooth, gradual frame-by-frame Day/Night lighting transitions.
        public float ContinuousMinutes { get; set; }
        private const float GameMinutesPerRealSecond = 2.0f; // 10 game mins every 5 real seconds

        public event Action OnNewDayStarted;
        public event Action OnPassOutAtTwoAM;

        public TimeSystem()
        {
            Day = 1;
            CurrentSeason = Season.Primavera;
            Year = 1;
            Hour = 12;
            Minute = 0;
            ContinuousMinutes = 720.0f;
            Weather = WeatherType.Ensolarado;
        }

        public void SyncFromHourMinute()
        {
            ContinuousMinutes = Hour * 60.0f + Minute;
        }

        public void Update(float deltaTime, bool isPaused)
        {
            if (isPaused) return;
            ContinuousMinutes += deltaTime * GameMinutesPerRealSecond;

            int totalIntMins = (int)ContinuousMinutes;
            Hour = totalIntMins / 60;
            Minute = (totalIntMins % 60 / 10) * 10;

            if (Hour >= 26)
            {
                if (OnPassOutAtTwoAM != null)
                    OnPassOutAtTwoAM();
                else
                    StartNextDay();
            }
        }

        public void AdvanceHours(int hours)
        {
            ContinuousMinutes += hours * 60.0f;
            int totalIntMins = (int)ContinuousMinutes;
            Hour = totalIntMins / 60;
            Minute = (totalIntMins % 60 / 10) * 10;
            if (Hour >= 26)
                StartNextDay();
        }

        public void CycleSeasonForPreview()
        {
            CurrentSeason = (Season)(((int)CurrentSeason + 1) % 4);
            Weather = (CurrentSeason == Season.Inverno) ? WeatherType.Ensolarado : Weather;
        }

        public void StartNextDay()
        {
            Hour = 6;
            Minute = 0;
            ContinuousMinutes = 360.0f;
            Day++;
            if (Day > 28)
            {
                Day = 1;
                int nextS = ((int)CurrentSeason + 1) % 4;
                CurrentSeason = (Season)nextS;
                if (CurrentSeason == Season.Primavera)
                    Year++;
            }

            Random rng = new Random(Year * 1000 + (int)CurrentSeason * 100 + Day);
            if (CurrentSeason == Season.Inverno)
                Weather = WeatherType.Ensolarado;
            else
                Weather = (rng.NextDouble() < 0.25) ? WeatherType.Chuvoso : WeatherType.Ensolarado;

            if (OnNewDayStarted != null)
                OnNewDayStarted();
        }

        public float GetNormalizedHour24()
        {
            return (ContinuousMinutes / 60.0f) % 24.0f;
        }

        public DayPeriod GetCurrentPeriod()
        {
            float h = GetNormalizedHour24();
            if (h < 5.5f) return DayPeriod.Madrugada;
            if (h < 11.0f) return DayPeriod.Manha;
            if (h < 14.5f) return DayPeriod.MeioDia;
            if (h < 17.5f) return DayPeriod.Tarde;
            if (h < 19.5f) return DayPeriod.PorDoSol;
            return DayPeriod.Noite;
        }

        public string GetPeriodName()
        {
            switch (GetCurrentPeriod())
            {
                case DayPeriod.Madrugada: return "Madrugada";
                case DayPeriod.Manha: return "Manhã";
                case DayPeriod.MeioDia: return "Meio-dia";
                case DayPeriod.Tarde: return "Tarde";
                case DayPeriod.PorDoSol: return "Pôr do Sol";
                case DayPeriod.Noite: return "Noite";
                default: return "Dia";
            }
        }

        public bool IsNightLightingActive()
        {
            float h = GetNormalizedHour24();
            return h >= 18.5f || h < 6.0f;
        }

        public float GetNightFactor()
        {
            float h = GetNormalizedHour24();
            if (h >= 21.0f || h < 4.5f) return 1.0f;
            if (h >= 18.0f && h < 21.0f) return (h - 18.0f) / 3.0f;
            if (h >= 4.5f && h < 6.5f) return 1.0f - ((h - 4.5f) / 2.0f);
            return 0.0f;
        }

        public float GetShadowLengthFactor()
        {
            float h = GetNormalizedHour24();
            if (h >= 11.0f && h <= 14.0f) return 0.35f; // Meio-dia: sombras curtas
            if (h > 14.0f && h <= 18.5f) return 0.35f + ((h - 14.0f) / 4.5f) * 1.15f; // Tarde: sombras longas
            if (h >= 6.0f && h < 11.0f) return 0.9f - ((h - 6.0f) / 5.0f) * 0.55f; // Manhã: sombras discretas
            return 0.5f;
        }

        public string GetDayOfWeek()
        {
            string[] days = { "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb", "Dom" };
            return days[(Day - 1) % 7];
        }

        public string GetFormattedTime()
        {
            int displayHour = Hour % 24;
            return string.Format("{0:00}:{1:00}", displayHour, Minute);
        }

        public string GetSeasonName()
        {
            switch (CurrentSeason)
            {
                case Season.Primavera: return "Primavera";
                case Season.Verao: return "Verão";
                case Season.Outono: return "Outono";
                case Season.Inverno: return "Inverno";
                default: return "Primavera";
            }
        }

        public string GetFormattedDate()
        {
            return string.Format("{0}, Dia {1:00} de {2} - Ano {3}", GetDayOfWeek(), Day, GetSeasonName(), Year);
        }

        public string GetWeatherName()
        {
            if (CurrentSeason == Season.Inverno) return "Frio / Neve";
            return Weather == WeatherType.Chuvoso ? "Chuvoso" : "Ensolarado";
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        public Color GetAmbientOverlayColor()
        {
            float h = GetNormalizedHour24();

            // Keyframe colors (A, R, G, B) for smooth Day -> Dusk -> Night -> Dawn transition
            // Balanced so night is richly atmospheric without becoming pitch-black or too bright
            Color cNight    = Color.FromArgb(152, 12, 18, 48);    // Noite profunda equilibrada
            Color cDawn     = Color.FromArgb(66, 118, 160, 226);  // Amanhecer suave azulado
            Color cNoon     = Color.FromArgb(0, 255, 255, 245);   // Meio-dia luminoso natural
            Color cAfternoon= Color.FromArgb(44, 245, 172, 78);   // Tarde quente dourada
            Color cSunset   = Color.FromArgb(112, 226, 92, 46);   // Entardecer alaranjado
            Color cDusk     = Color.FromArgb(136, 30, 24, 74);    // Crepúsculo suave

            Color result;
            if (h < 5.0f)
                result = cNight;
            else if (h < 7.5f)
                result = LerpColor(cNight, cDawn, (h - 5.0f) / 2.5f);
            else if (h < 11.0f)
                result = LerpColor(cDawn, cNoon, (h - 7.5f) / 3.5f);
            else if (h < 14.5f)
                result = cNoon;
            else if (h < 17.5f)
                result = LerpColor(cNoon, cAfternoon, (h - 14.5f) / 3.0f);
            else if (h < 19.0f)
                result = LerpColor(cAfternoon, cSunset, (h - 17.5f) / 1.5f);
            else if (h < 20.5f)
                result = LerpColor(cSunset, cDusk, (h - 19.0f) / 1.5f);
            else if (h < 22.0f)
                result = LerpColor(cDusk, cNight, (h - 20.5f) / 1.5f);
            else
                result = cNight;

            if (Weather == WeatherType.Chuvoso && h >= 7.0f && h < 19.0f)
            {
                result = LerpColor(result, Color.FromArgb(85, 32, 52, 92), 0.55f);
            }
            return result;
        }

        public Color GetSeasonTerrainTint()
        {
            switch (CurrentSeason)
            {
                case Season.Primavera: return Color.FromArgb(0, 0, 0, 0);
                case Season.Verao:     return Color.FromArgb(18, 255, 225, 90);
                case Season.Outono:    return Color.FromArgb(46, 210, 118, 32);
                case Season.Inverno:   return Color.FromArgb(68, 185, 220, 255);
                default:               return Color.FromArgb(0, 0, 0, 0);
            }
        }
    }
}
