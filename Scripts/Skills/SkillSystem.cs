using System;
using System.Collections.Generic;

namespace VilaYacanto.Skills
{
    public enum SkillType
    {
        Agricultura = 0,
        Carpintaria = 1,
        Pesca = 2,
        Pecuaria = 3,
        Artesanato = 4,
        Forja = 5,
        Coleta = 6,
        Mineracao = 7,
        Caca = 8
    }

    [Serializable]
    public class SkillRecord
    {
        public SkillType Skill { get; set; }
        public int Level { get; set; }
        public int TotalXP { get; set; }
        public List<string> RecentHistory { get; set; }

        public SkillRecord()
        {
            Level = 1;
            TotalXP = 0;
            RecentHistory = new List<string>();
        }
    }

    public class SkillSystem
    {
        public const int MaxLevel = 10;
        public const string SecretUnlockCode = "19048819";

        // Exact cumulative XP table for Levels 1..10 from specification
        public static readonly int[] LevelThresholds =
        {
            0,      // Level 1
            100,    // Level 2
            250,    // Level 3
            450,    // Level 4
            700,    // Level 5
            1000,   // Level 6
            1400,   // Level 7
            1900,   // Level 8
            2500,   // Level 9
            3200    // Level 10 (MAX)
        };

        public List<SkillRecord> Skills { get; set; }
        public bool MasterUnlockActivated { get; set; }
        private readonly Dictionary<string, DateTime> _actionCooldowns = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        public event Action<SkillType, int, string> OnSkillLevelUp;

        public SkillSystem()
        {
            Skills = new List<SkillRecord>();
            InitAllNineSkills();
        }

        public void InitAllNineSkills()
        {
            Skills.Clear();
            foreach (SkillType st in Enum.GetValues(typeof(SkillType)))
            {
                Skills.Add(new SkillRecord { Skill = st, Level = 1, TotalXP = 0 });
            }
        }

        public SkillRecord GetRecord(SkillType skill)
        {
            for (int i = 0; i < Skills.Count; i++)
                if (Skills[i].Skill == skill) return Skills[i];
            SkillRecord rec = new SkillRecord { Skill = skill, Level = 1, TotalXP = 0 };
            Skills.Add(rec);
            return rec;
        }

        public int GetLevel(SkillType skill)
        {
            if (MasterUnlockActivated) return MaxLevel;
            return GetRecord(skill).Level;
        }

        public int GetLevelByName(string skillName)
        {
            if (MasterUnlockActivated || string.IsNullOrEmpty(skillName)) return MaxLevel;
            SkillType st;
            if (TryParseSkill(skillName, out st))
                return GetLevel(st);
            return MaxLevel;
        }

        public static bool TryParseSkill(string name, out SkillType skill)
        {
            skill = SkillType.Carpintaria;
            if (string.IsNullOrEmpty(name)) return false;
            string n = name.Trim().ToLowerInvariant();
            if (n.StartsWith("agr")) { skill = SkillType.Agricultura; return true; }
            if (n.StartsWith("carp")) { skill = SkillType.Carpintaria; return true; }
            if (n.StartsWith("pes")) { skill = SkillType.Pesca; return true; }
            if (n.StartsWith("pec")) { skill = SkillType.Pecuaria; return true; }
            if (n.StartsWith("art")) { skill = SkillType.Artesanato; return true; }
            if (n.StartsWith("for")) { skill = SkillType.Forja; return true; }
            if (n.StartsWith("col")) { skill = SkillType.Coleta; return true; }
            if (n.StartsWith("min")) { skill = SkillType.Mineracao; return true; }
            if (n.StartsWith("cac") || n.StartsWith("caç")) { skill = SkillType.Caca; return true; }
            return Enum.TryParse(name, true, out skill);
        }

        public static int CalculateLevelForXP(int xp)
        {
            int lvl = 1;
            for (int i = 0; i < LevelThresholds.Length; i++)
            {
                if (xp >= LevelThresholds[i])
                    lvl = i + 1;
            }
            return Math.Min(MaxLevel, lvl);
        }

        public static int GetNextLevelThreshold(int currentLevel)
        {
            if (currentLevel >= MaxLevel) return LevelThresholds[MaxLevel - 1];
            return LevelThresholds[Math.Max(0, Math.Min(MaxLevel - 1, currentLevel))];
        }

        public static float GetLevelProgress01(SkillRecord rec)
        {
            if (rec == null || rec.Level >= MaxLevel) return 1.0f;
            int curBase = LevelThresholds[Math.Max(0, rec.Level - 1)];
            int nextReq = LevelThresholds[Math.Min(MaxLevel - 1, rec.Level)];
            int span = Math.Max(1, nextReq - curBase);
            return Math.Max(0f, Math.Min(1f, (rec.TotalXP - curBase) / (float)span));
        }

        /// <summary>
        /// Awards XP to an independent profession with anti-spam cooldown protection.
        /// Returns true if the profession leveled up!
        /// </summary>
        public bool GainXP(SkillType skill, int amount, string actionDescription, out int newLevel, int cooldownMs = 150)
        {
            SkillRecord rec = GetRecord(skill);
            newLevel = rec.Level;
            if (amount <= 0 || rec.Level >= MaxLevel) return false;

            string key = skill + ":" + (actionDescription ?? "");
            DateTime now = DateTime.Now;
            DateTime last;
            if (cooldownMs > 0 && _actionCooldowns.TryGetValue(key, out last) && (now - last).TotalMilliseconds < cooldownMs)
                return false;
            _actionCooldowns[key] = now;

            int oldLevel = rec.Level;
            rec.TotalXP = Math.Min(LevelThresholds[MaxLevel - 1], rec.TotalXP + amount);
            rec.Level = CalculateLevelForXP(rec.TotalXP);
            newLevel = rec.Level;

            if (rec.RecentHistory == null) rec.RecentHistory = new List<string>();
            rec.RecentHistory.Add(string.Format("+{0} XP ({1})", amount, actionDescription));
            if (rec.RecentHistory.Count > 8) rec.RecentHistory.RemoveAt(0);

            if (newLevel > oldLevel)
            {
                if (OnSkillLevelUp != null)
                    OnSkillLevelUp(skill, newLevel, string.Format("{0} — NÍVEL {1}!", GetDisplayName(skill).ToUpperInvariant(), newLevel));
                return true;
            }
            return false;
        }

        /// <summary>
        /// Validates and activates the special code 19048819: sets all 9 professions to Level 10 and unlocks 100% of recipes & wood sets!
        /// </summary>
        public bool TryApplySecretCode(string inputCode)
        {
            // Desbloqueio por código secreto desativado permanentemente.
            return false;
        }

        public static string GetDisplayName(SkillType skill)
        {
            switch (skill)
            {
                case SkillType.Agricultura: return "Agricultura";
                case SkillType.Carpintaria: return "Carpintaria";
                case SkillType.Pesca: return "Pesca";
                case SkillType.Pecuaria: return "Pecuária";
                case SkillType.Artesanato: return "Artesanato";
                case SkillType.Forja: return "Forja";
                case SkillType.Coleta: return "Coleta";
                case SkillType.Mineracao: return "Mineração";
                case SkillType.Caca: return "Caça";
                default: return skill.ToString();
            }
        }

        public static string GetIconKey(SkillType skill)
        {
            switch (skill)
            {
                case SkillType.Agricultura: return "UI_HUD/Skills/skill_agricultura.png";
                case SkillType.Carpintaria: return "UI_HUD/Skills/skill_carpintaria.png";
                case SkillType.Pesca: return "UI_HUD/Skills/skill_pesca.png";
                case SkillType.Pecuaria: return "UI_HUD/Skills/skill_pecuaria.png";
                case SkillType.Artesanato: return "UI_HUD/Skills/skill_artesanato.png";
                case SkillType.Forja: return "UI_HUD/Skills/skill_forja.png";
                case SkillType.Coleta: return "UI_HUD/Skills/skill_coleta.png";
                case SkillType.Mineracao: return "UI_HUD/Skills/skill_mineracao.png";
                default: return "UI_HUD/Skills/skill_caca.png";
            }
        }

        public static string GetLevelBenefitDescription(SkillType skill, int level)
        {
            int l = Math.Max(1, Math.Min(10, level));
            switch (skill)
            {
                case SkillType.Agricultura:
                    string[] ag = { "Sementes e ferramentas básicas", "Sementes de Tomate", "Composteira e adubos", "Cultivo de Milho", "Caixa de Plantio Elevada", "Cultivo de Abóbora Imperial", "+15% eficiência ao regar", "Secador Agrícola", "Receitas agrícolas especiais", "Mestre da Agricultura Amazônica" };
                    return ag[l - 1];
                case SkillType.Carpintaria:
                    string[] ca = { "Caixas, cercas e blocos básicos", "Barris, baús e conjunto Ipê-Amarelo", "Mesas, cadeiras e conjunto Mangueira", "Camas, pisos/paredes e conjunto Coqueiro", "Portas reforçadas e janelas com veneziana", "Vigas estruturais e conjunto Jabuticabeira", "Telhados elaborados de madeira", "Conjunto nobre de Ipê-Roxo", "Madeira reaproveitada de Pau-Brasil", "Mestre Carpinteiro da Amazônia" };
                    return ca[l - 1];
                case SkillType.Pesca:
                    string[] pe = { "Vara básica e Cesto de Pescador", "Equipamentos ribeirinhos", "Preparo de iscas naturais", "Varal de redes e maior eficiência", "Técnica de fisgada firme", "Iscas para peixes de fundo", "Equipamentos avançados de rio", "Atração de espécies raras", "Equipamentos especiais de pesca", "Mestre Pescador dos Rios Amazônicos" };
                    return pe[l - 1];
                case SkillType.Pecuaria:
                    string[] pc = { "Forragem e cuidado básico", "Reconhecimento de bem-estar animal", "Abrigo Amazônico para Animais", "Maior afinidade com aves e mamíferos", "Galinheiro Amazônico completo", "Ninhos reforçados", "Coleta aprimorada de ovos", "Instalações rurais avançadas", "Manejo sustentável da fauna", "Mestre da Pecuária Rural" };
                    return pc[l - 1];
                case SkillType.Artesanato:
                    string[] ar = { "Bancada de Crafting e Barro", "Área de Barro e paredes de taipa", "Molde de Tijolos ao sol", "Luminárias artesanais", "Alvenaria de tijolos e cobertura de palha", "Telhados cerâmicos de barro", "Acabamentos decorativos", "Peças artesanais avançadas", "Obras-primas regionais", "Mestre Artesão de Vila Yacanto" };
                    return ar[l - 1];
                case SkillType.Forja:
                    string[] fo = { "Fundição básica", "Forno de Queima & Fundição", "Queima rápida de tijolos", "Postes de ferro e madeira", "Calcinação de Cal Artesanal", "Fornos de alta temperatura", "Ligas metálicas resistentes", "Ferragens reforçadas", "Equipamentos especiais de forja", "Mestre Ferreiro de Yacanto" };
                    return fo[l - 1];
                case SkillType.Coleta:
                    string[] co = { "Tochas e coleta de fibras", "Cordas de Cipó Amazônico", "Identificação de cogumelos", "Coleta eficiente de frutos tropicais", "Aproveitamento de palha de palmeira", "Rastreio de ervas da mata", "Bônus de fibras e cipós", "Descoberta de recursos raros", "Técnicas avançadas de extrativismo", "Mestre Coletor da Floresta" };
                    return co[l - 1];
                case SkillType.Mineracao:
                    string[] mi = { "Quebra de rochas e brita de areia", "Pisos de pedra talhada", "Fundações de pedra sólida", "Colunas de pedra estruturais", "Extração eficiente de cobre", "Purificação de veios de ferro", "Prospecção de cristais", "Extração de ouro profundo", "Técnicas avançadas de escavação", "Mestre Minerador das Serras" };
                    return mi[l - 1];
                default:
                    string[] hu = { "Rastreamento básico e Placas de Trilha", "Reconhecimento de pegadas na mata", "Equipamentos simples de campo", "Depósito de Suprimentos e Caça", "Observação silenciosa de fauna", "Técnicas avançadas de rastreamento", "Localização de pacas e espécies raras", "Equipamentos especiais de expedição", "Técnicas especializadas da floresta", "Mestre Rastreador da Amazônia" };
                    return hu[l - 1];
            }
        }
    }
}
