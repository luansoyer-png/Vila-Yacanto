using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VilaYacanto.Animals;
using VilaYacanto.Camera;
using VilaYacanto.Crafting;
using VilaYacanto.Farming;
using VilaYacanto.Festivals;
using VilaYacanto.Fishing;
using VilaYacanto.Hunting;
using VilaYacanto.Inventory;
using VilaYacanto.Magic;
using VilaYacanto.Mining;
using VilaYacanto.NPCs;
using VilaYacanto.Player;
using VilaYacanto.Quests;
using VilaYacanto.Resources;
using VilaYacanto.SaveSystem;
using VilaYacanto.Skills;
using VilaYacanto.Story;
using VilaYacanto.Time;
using VilaYacanto.World;

namespace VilaYacanto.UI.MainPanel
{
    public enum MainPanelTab
    {
        Inventario = 0,
        Crafting = 1,
        Habilidades = 2,
        Relacionamentos = 3,
        Mapa = 4,
        Missoes = 5,
        Colecoes = 6,
        Construcao = 7,
        Animais = 8,
        Calendario = 9,
        Configuracoes = 10,
        Magia = 11
    }

    public class MainPanelContext
    {
        public string BaseDir;
        public PlayerController Player;
        public InventorySystem Inventory;
        public CraftingSystem Crafting;
        public SkillSystem Skills;
        public ForestMagicSystem Magic;
        public BrazilianFestivalsSystem Festivals;
        public NPCSystem Npcs;
        public WorldManager World;
        public StoryManager Story;
        public QuestManager Quests;
        public FishCatalog FishCatalog;
        public FishInventory FishInventory;
        public ModularBuildingSystem Modular;
        public HouseConstructionSystem House;
        public MasonryAndPlacementSystem Placed;
        public AnimalManager Animals;
        public TimeSystem Time;
        public FarmingSystem Farming;
        public MiningSystem Mining;
        public ResourceSystem Resources;
        public CameraZoomController Zoom;
        public GameSettings Settings;
        public CraftingAndConstructionUI CraftUi;
        public Func<string, Image> GetSprite;
        public Action<string> PlaySound;
        public Action ApplySettingsCallback;
        public Action<SkillType, int, string> AwardXpCallback;
        public Action<string, int> OnItemCraftedCallback;
        public Action EvaluateQuestsCallback;
    }

    public partial class MainPanelController
    {
        public const int PanelWidth = 1040;
        public const int PanelHeight = 584;

        public bool IsOpen { get; set; }
        public MainPanelTab ActiveTab { get; set; }

        // Tab-specific selection and scroll states
        public int SelectedInventorySlot { get; set; }
        public int SelectedProfessionIndex { get; set; }
        public int SelectedNpcIndex { get; set; }
        public int NpcScrollOffset { get; set; }
        public string SelectedMapBiome { get; set; }
        public int SelectedQuestIndex { get; set; }
        public int QuestScrollOffset { get; set; }
        public int SelectedQuestFilter { get; set; } // 0=Todas, 1=Ativas, 2=Concluídas, 3=Profissões
        public int SelectedCollectionCategory { get; set; }
        public int CollectionScrollOffset { get; set; }
        public int SelectedConstructionCategory { get; set; }
        public int SelectedConstructionItemIndex { get; set; }
        public int ConstructionScrollOffset { get; set; }
        public int SelectedAnimalIndex { get; set; }
        public int AnimalScrollOffset { get; set; }
        public bool IsRenamingAnimalInTab { get; set; }
        public string AnimalRenameBuffer { get; set; }

        private static readonly string[] TabTitles =
        {
            "INVENTÁRIO",
            "CRAFTING",
            "PROFISSÕES",
            "RELAÇÕES",
            "MAPA",
            "MISSÕES",
            "COLEÇÕES",
            "CONSTRUÇÃO",
            "ANIMAIS",
            "CALENDÁRIO",
            "AJUSTES",
            "MAGIA"
        };

        private static readonly string[] TabIconKeys =
        {
            "UI_HUD/icone_machado.png",
            "Interior/workbench.png",
            "UI_HUD/icone_picareta.png",
            "NPC_11_Antonio/antonio_portrait.png",
            "Props/street_sign.png",
            "CrashSite/mala_queimada.png",
            "UI_HUD/icone_vara_pesca.png",
            "Modular/mod_parede_ipe_amarelo.png",
            "Animals/Galinhas/galinha_branca.png",
            "Plantacoes/abobora_item.png",
            "Props/barrel.png",
            "Magic/icone_vendaval.png"
        };

        public MainPanelController()
        {
            IsOpen = false;
            ActiveTab = MainPanelTab.Inventario;
            SelectedMapBiome = "Fazenda";
            AnimalRenameBuffer = "";
        }

        public void Open(MainPanelTab tab, MainPanelContext ctx)
        {
            ActiveTab = tab;
            IsOpen = true;
            IsRenamingAnimalInTab = false;
            if (ctx != null)
            {
                if (ctx.Inventory != null)
                    SelectedInventorySlot = ctx.Inventory.SelectedHotbarIndex;
                if (ctx.World != null && !string.IsNullOrEmpty(ctx.World.CurrentBiome))
                    SelectedMapBiome = ctx.World.CurrentBiome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase) ? "Vila"
                        : (ctx.World.CurrentBiome == "Casa" ? "Fazenda" : ctx.World.CurrentBiome);
                if (ctx.Story != null)
                {
                    ctx.Story.NotifyOpenedInventory();
                    ctx.Story.SyncDiscoveriesFromInventory(ctx.Inventory);
                    if (ctx.World != null) ctx.Story.RecordBiomeVisited(ctx.World.CurrentBiome);
                }
            }
        }

        public void Toggle(MainPanelContext ctx)
        {
            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open(ActiveTab, ctx);
            }
        }

        public void Close()
        {
            IsOpen = false;
            IsRenamingAnimalInTab = false;
        }

        internal static float F(float pcSize)
        {
#if ANDROID
            return pcSize * 1.24f; // Combined with uniform full-screen panel scale (~1.22x) -> ~1.51x crisp mobile readability!
#else
            return pcSize;
#endif
        }

        public static void ComputePanelTransform(int screenW, int screenH, out float scale, out float offX, out float offY, out int logicalW, out int logicalH)
        {
#if ANDROID
            float safeW = Math.Max(640f, screenW - 16f);
            float safeH = Math.Max(460f, screenH - 10f);
            scale = Math.Min(safeW / PanelWidth, safeH / PanelHeight);
            if (scale < 0.75f) scale = 0.75f;
            logicalH = PanelHeight;
            logicalW = Math.Max(PanelWidth, (int)Math.Floor(safeW / scale));
            offX = (screenW - logicalW * scale) * 0.5f;
            offY = (screenH - logicalH * scale) * 0.5f;
#else
            scale = 1.0f;
            logicalW = PanelWidth;
            logicalH = PanelHeight;
            offX = (screenW - PanelWidth) * 0.5f;
            offY = Math.Max(14f, (screenH - PanelHeight) * 0.5f);
#endif
        }

        public static Point ScreenToPanelPoint(Point screenPt, int screenW, int screenH)
        {
#if ANDROID
            float scale, offX, offY; int lw, lh;
            ComputePanelTransform(screenW, screenH, out scale, out offX, out offY, out lw, out lh);
            return new Point((int)Math.Round((screenPt.X - offX) / scale), (int)Math.Round((screenPt.Y - offY) / scale));
#else
            return screenPt;
#endif
        }

        public static Rectangle GetPanelBounds(int screenW, int screenH)
        {
#if ANDROID
            float scale, offX, offY; int lw, lh;
            ComputePanelTransform(screenW, screenH, out scale, out offX, out offY, out lw, out lh);
            return new Rectangle(0, 0, lw, lh);
#else
            int px = (screenW - PanelWidth) / 2;
            int py = Math.Max(14, (screenH - PanelHeight) / 2);
            return new Rectangle(px, py, PanelWidth, PanelHeight);
#endif
        }

        public static Rectangle GetTopTabRect(Rectangle panel, int tabIndex)
        {
#if ANDROID
            int usableW = Math.Max(550, panel.Width - 32);
            int tabW = Math.Max(68, (usableW - 12) / TabTitles.Length);
            int startX = panel.X + 16;
            return new Rectangle(startX + tabIndex * (tabW + 1), panel.Y + 44, tabW, 38);
#else
            int tabW = 83;
            int startX = panel.X + 16;
            return new Rectangle(startX + tabIndex * (tabW + 1), panel.Y + 44, tabW, 34);
#endif
        }

        public static Rectangle GetContentBounds(Rectangle panel)
        {
#if ANDROID
            return new Rectangle(panel.X + 14, panel.Y + 86, panel.Width - 28, panel.Height - 98);
#else
            return new Rectangle(panel.X + 16, panel.Y + 82, panel.Width - 32, panel.Height - 96);
#endif
        }

        public Rectangle GetInventorySlotRect(Rectangle content, int slotIndex)
        {
            int col = slotIndex % 5;
            int row = slotIndex / 5;
            return new Rectangle(content.X + 24 + col * 104, content.Y + 58 + row * 78, 92, 72);
        }

        public int GetInventorySlotAtPoint(Point pt, int screenW, int screenH)
        {
            if (!IsOpen || ActiveTab != MainPanelTab.Inventario)
                return -1;
            Point localPt = ScreenToPanelPoint(pt, screenW, screenH);
            Rectangle panel = GetPanelBounds(screenW, screenH);
            Rectangle content = GetContentBounds(panel);
            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                if (GetInventorySlotRect(content, i).Contains(localPt))
                    return i;
            }
            return -1;
        }

        public void HandleMouseWheel(int wheelDelta, MainPanelContext ctx)
        {
            if (!IsOpen) return;
            int step = wheelDelta > 0 ? -1 : 1;

            switch (ActiveTab)
            {
                case MainPanelTab.Crafting:
                    if (ctx != null && ctx.CraftUi != null && ctx.Crafting != null)
                    {
                        string cat = CraftingSystem.Categories[Math.Max(0, Math.Min(CraftingSystem.Categories.Length - 1, ctx.CraftUi.SelectedCategoryIndex))];
                        List<CraftingRecipe> list = ctx.Crafting.GetByCategory(cat);
                        int maxOff = Math.Max(0, list.Count - 7);
                        ctx.CraftUi.RecipeScrollOffset = Math.Max(0, Math.Min(maxOff, ctx.CraftUi.RecipeScrollOffset + step));
                    }
                    break;
                case MainPanelTab.Relacionamentos:
                    if (ctx != null && ctx.Npcs != null)
                    {
                        int maxOff = Math.Max(0, ctx.Npcs.Villagers.Count - 6);
                        NpcScrollOffset = Math.Max(0, Math.Min(maxOff, NpcScrollOffset + step));
                    }
                    break;
                case MainPanelTab.Missoes:
                    QuestScrollOffset = Math.Max(0, Math.Min(25, QuestScrollOffset + step));
                    break;
                case MainPanelTab.Colecoes:
                    CollectionScrollOffset = Math.Max(0, Math.Min(6, CollectionScrollOffset + step));
                    break;
                case MainPanelTab.Construcao:
                    ConstructionScrollOffset = Math.Max(0, Math.Min(12, ConstructionScrollOffset + step));
                    break;
                case MainPanelTab.Animais:
                    if (ctx != null && ctx.Animals != null)
                    {
                        int maxOff = Math.Max(0, ctx.Animals.Animals.Count - 5);
                        AnimalScrollOffset = Math.Max(0, Math.Min(maxOff, AnimalScrollOffset + step));
                    }
                    break;
            }
        }

        public void Draw(Graphics g, int screenW, int screenH, MainPanelContext ctx)
        {
            if (!IsOpen || ctx == null) return;

            // Dim background behind the journal panel
            using (Brush dim = new SolidBrush(Color.FromArgb(145, 8, 10, 14)))
                g.FillRectangle(dim, 0, 0, screenW, screenH);

#if ANDROID
            float scale, offX, offY; int lw, lh;
            ComputePanelTransform(screenW, screenH, out scale, out offX, out offY, out lw, out lh);
            var savedState = g.Save();
            g.TranslateTransform(offX, offY);
            g.ScaleTransform(scale, scale);
#endif
            Rectangle panel = GetPanelBounds(screenW, screenH);
            DrawAmazonianJournalFrame(g, panel, ctx);

            Rectangle content = GetContentBounds(panel);
            switch (ActiveTab)
            {
                case MainPanelTab.Inventario:      DrawInventoryTab(g, content, ctx); break;
                case MainPanelTab.Crafting:        DrawCraftingTab(g, content, ctx); break;
                case MainPanelTab.Habilidades:     DrawSkillsTab(g, content, ctx); break;
                case MainPanelTab.Relacionamentos: DrawRelationshipsTab(g, content, ctx); break;
                case MainPanelTab.Mapa:            DrawMapTab(g, content, ctx); break;
                case MainPanelTab.Missoes:         DrawQuestsTab(g, content, ctx); break;
                case MainPanelTab.Colecoes:        DrawCollectionsTab(g, content, ctx); break;
                case MainPanelTab.Construcao:      DrawConstructionTab(g, content, ctx); break;
                case MainPanelTab.Animais:         DrawAnimalsTab(g, content, ctx); break;
                case MainPanelTab.Calendario:      DrawCalendarTab(g, content, ctx); break;
                case MainPanelTab.Configuracoes:   DrawSettingsTab(g, content, ctx); break;
                case MainPanelTab.Magia:           DrawMagicTab(g, content, ctx); break;
            }
#if ANDROID
            g.Restore(savedState);
#endif
        }

        private void DrawAmazonianJournalFrame(Graphics g, Rectangle panel, MainPanelContext ctx)
        {
            PixelArtTheme.DrawWoodPanel(g, panel);

            // Ornamental indigenous marajoara header strip
            using (Brush hdrB = new SolidBrush(Color.FromArgb(62, 38, 22)))
            using (Pen goldP = new Pen(Color.FromArgb(214, 168, 74), 2f))
            using (Font titleF = new Font("Segoe UI", F(12.5f), FontStyle.Bold))
            using (Font tabF = new Font("Segoe UI", F(7.8f), FontStyle.Bold))
            {
                Rectangle hdr = new Rectangle(panel.X + 10, panel.Y + 8, panel.Width - 20, 32);
                g.FillRectangle(hdrB, hdr);
                g.DrawRectangle(goldP, hdr);

                string headerText = string.Format("CADERNO DE VIDA & GESTÃO AMAZÔNICA — {0}  •  {1} Ouro  •  {2} ({3})",
                    ctx.Player != null ? ctx.Player.Name : "Viajante",
                    ctx.Player != null ? ctx.Player.Gold : 0,
                    ctx.Time != null ? ctx.Time.GetFormattedDate() : "Dia 1",
                    ctx.Time != null ? ctx.Time.GetFormattedTime() : "06:00");
                g.DrawString(headerText, titleF, Brushes.Gold, hdr.X + 14, hdr.Y + 4);

                // Close Button [X]
                Rectangle closeBtn = new Rectangle(panel.Right - 46, panel.Y + 10, 32, 28);
                PixelArtTheme.DrawWoodButton(g, closeBtn, "X", Color.Crimson, tabF);

                // 12 Unified Top Tabs (Wood, Leather & Aged Parchment look)
                for (int i = 0; i < TabTitles.Length; i++)
                {
                    Rectangle tr = GetTopTabRect(panel, i);
                    bool active = ((int)ActiveTab == i);
                    Color tabCol = active ? Color.FromArgb(196, 146, 58) : Color.FromArgb(74, 48, 30);
                    using (Brush tb = new SolidBrush(tabCol))
                    using (Pen tp = new Pen(active ? Color.Gold : Color.FromArgb(124, 86, 52), active ? 2f : 1f))
                    {
                        g.FillRectangle(tb, tr);
                        g.DrawRectangle(tp, tr);
                    }
                    Image ic = ctx.GetSprite != null ? ctx.GetSprite(TabIconKeys[i]) : null;
                    if (ic != null)
                        g.DrawImage(ic, new Rectangle(tr.X + 3, tr.Y + 7, 18, 18));
                    g.DrawString(TabTitles[i], tabF, active ? Brushes.Black : Brushes.Wheat, tr.X + 22, tr.Y + 10);
                }

                // Aged Parchment / Leather inner content board
                Rectangle content = GetContentBounds(panel);
                using (Brush parchB = new SolidBrush(Color.FromArgb(242, 42, 30, 22)))
                using (Pen borderP = new Pen(Color.FromArgb(184, 136, 62), 2f))
                {
                    g.FillRectangle(parchB, content);
                    g.DrawRectangle(borderP, content);
                }
            }
        }

        public bool HandleMouseDown(Point pt, MouseButtons button, int screenW, int screenH, MainPanelContext ctx,
            out int startDragInventorySlot, out string statusBanner)
        {
            startDragInventorySlot = -1;
            statusBanner = "";
            if (!IsOpen || ctx == null) return false;

            pt = ScreenToPanelPoint(pt, screenW, screenH);
            Rectangle panel = GetPanelBounds(screenW, screenH);
            if (!panel.Contains(pt))
            {
                // Click outside panel closes or consumes click so it never triggers an accidental world action!
                return true;
            }

            // Close Button [X]
            if (new Rectangle(panel.Right - 46, panel.Y + 10, 32, 28).Contains(pt))
            {
                Close();
                if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                return true;
            }

            // 12 Top Tabs
            for (int i = 0; i < TabTitles.Length; i++)
            {
                if (GetTopTabRect(panel, i).Contains(pt))
                {
                    ActiveTab = (MainPanelTab)i;
                    IsRenamingAnimalInTab = false;
                    if (ctx.PlaySound != null) ctx.PlaySound("menu_click.wav");
                    return true;
                }
            }

            Rectangle content = GetContentBounds(panel);
            switch (ActiveTab)
            {
                case MainPanelTab.Inventario:
                    return HandleInventoryTabClick(pt, button, content, ctx, out startDragInventorySlot, out statusBanner);
                case MainPanelTab.Crafting:
                    return HandleCraftingTabClick(pt, content, screenW, screenH, ctx, out statusBanner);
                case MainPanelTab.Habilidades:
                    return HandleSkillsTabClick(pt, content, screenW, screenH, ctx, out statusBanner);
                case MainPanelTab.Relacionamentos:
                    return HandleRelationshipsTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Mapa:
                    return HandleMapTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Missoes:
                    return HandleQuestsTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Colecoes:
                    return HandleCollectionsTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Construcao:
                    return HandleConstructionTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Animais:
                    return HandleAnimalsTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Calendario:
                    return HandleCalendarTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Configuracoes:
                    return HandleSettingsTabClick(pt, content, ctx, out statusBanner);
                case MainPanelTab.Magia:
                    return HandleMagicTabClick(pt, content, ctx, out statusBanner);
            }
            return true;
        }
    }
}
