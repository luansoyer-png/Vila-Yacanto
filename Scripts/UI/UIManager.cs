using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Media;
using System.Windows.Forms;
using VilaYacanto.Admin;
using VilaYacanto.Animals;
using VilaYacanto.Audio;
using VilaYacanto.Camera;
using VilaYacanto.Cheats;
using VilaYacanto.Combat;
using VilaYacanto.Crafting;
using VilaYacanto.Economy;
using VilaYacanto.Effects;
using VilaYacanto.Farming;
using VilaYacanto.Festivals;
using VilaYacanto.Fishing;
using VilaYacanto.Hunting;
using VilaYacanto.Inventory;
using VilaYacanto.Lighting;
using VilaYacanto.Magic;
using VilaYacanto.Mining;
using VilaYacanto.NPCs;
using VilaYacanto.Player;
using VilaYacanto.Quests;
using VilaYacanto.Resources;
using VilaYacanto.SaveSystem;
using VilaYacanto.Skills;
using VilaYacanto.Social;
using VilaYacanto.Story;
using VilaYacanto.Temple;
using VilaYacanto.Time;
using VilaYacanto.UI.MainPanel;
using VilaYacanto.World;

namespace VilaYacanto.UI
{
    public class FloatingText
    {
        public string Text;
        public float X;
        public float Y;
        public float Life;
        public Color TextColor;
    }

    public class VilaYacantoWindow : Form
    {
        public int ViewWidth { get { return Math.Max(640, ClientSize.Width); } }
        public int ViewHeight { get { return Math.Max(480, ClientSize.Height); } }

        private readonly string _baseDir;
        private readonly Timer _gameLoopTimer;
        private DateTime _lastFrameTime;
        private float _elapsedSeconds = 0f;

        // Smooth 2D Camera
        private float _camX = 0f;
        private float _camY = 0f;

        // Core Systems
        private readonly TimeSystem _time;
        private readonly InventorySystem _inventory;
        private readonly FarmingSystem _farming;
        private readonly ResourceSystem _resources;
        private readonly MiningSystem _mining;
        private readonly NPCSystem _npcs;
        private readonly WorldManager _world;
        private readonly PlayerController _player;
        private readonly MovementController _movement;
        private readonly AnimationController _anim;
        private readonly AnimalManager _animals;
        private readonly FishCatalog _fishCatalog;
        private readonly FishInventory _fishInventory;
        private readonly FishingController _fishing;
        private readonly MainMenuController _mainMenu;
        private readonly CharacterSelectionController _charSelect;
        private readonly CharacterCreationController _charCreation;
        private readonly CharacterSpriteCache _playerSpriteCache;
        private readonly PauseMenuController _pauseMenu;
        private readonly AmbientEffectsManager _ambient;
        private readonly AudioManager _audio;
        private readonly CameraZoomController _zoom;
        private readonly StoryManager _story;
        private readonly IntroSequenceController _intro;
        private readonly IntroVideoPlayer _introVideo = new IntroVideoPlayer();
        private readonly CheatManager _cheats = new CheatManager();
        private readonly AquaticSpriteSet _aquaticSprites = new AquaticSpriteSet();
        private bool _aquaticSpritesLoaded = false;
        private float _postVideoFadeAlpha = 0f;
        private readonly CraftingSystem _crafting;
        private readonly MasonryAndPlacementSystem _placed;
        private readonly HouseConstructionSystem _house;
        private readonly ModularBuildingSystem _modular;
        private readonly SkillSystem _skills;
        private readonly BowAndArrowSystem _bow;
        private readonly ShippingBinSystem _shipping;
        private readonly WorldGroundItemSystem _groundItems;
        private readonly StardewLightMapSystem _lightMap;
        private readonly AdminModeSystem _admin;
        private readonly QuestManager _quests = new QuestManager();
        private readonly AmazonianWildlifeSystem _wildlife = new AmazonianWildlifeSystem();
        private readonly NocturnalCreatureSystem _creatures = new NocturnalCreatureSystem();
        private readonly ForestMagicSystem _magic = new ForestMagicSystem();
        private readonly IaraSpiritSystem _iara = new IaraSpiritSystem();
        private readonly TenAltarsSystem _altars = new TenAltarsSystem();
        private readonly IaraTempleEncounterSystem _iaraTemple = new IaraTempleEncounterSystem();
        private readonly BrazilianFestivalsSystem _festivals = new BrazilianFestivalsSystem();
        private readonly NPCDialogueManager _socialDialogue = new NPCDialogueManager();
        private readonly NPCGiftSystem _giftSystem = new NPCGiftSystem();
        private SocialConversationNode _activeSocialNode = null;
        private bool _waitingForSocialOption = false;
        private bool _showGiftModal = false;
        private int _selectedGiftSlotIndex = 0;
        private List<InventorySlot> _cachedGiftableSlots = new List<InventorySlot>();
        private readonly CaiporaAndCinematicsSystem _caipora = new CaiporaAndCinematicsSystem();
        private readonly BoatNavigationSystem _boat = new BoatNavigationSystem();
        private AltarDefinition _activeAltarModal = null;
        private readonly DeathAndRespawnController _deathRespawn = new DeathAndRespawnController();
        private readonly Random _trapRng = new Random();
        private PlacedObject _activeBarrelModal = null;
        private readonly List<string> _recentDeliveredItems = new List<string>();
        private string _recentDeliveredNpcName = "";
        private readonly TouchNavigationSystem _touchNav = new TouchNavigationSystem();
        private int _safeLeft = 0, _safeTop = 0, _safeRight = 0, _safeBottom = 0;
        private float _bowTapShootCooldown = 0f;
        private readonly CraftingAndConstructionUI _craftUi;
        private readonly MainPanelController _mainPanel;
        private GameSettings _settings;
        private float _playTimeSeconds = 0f;
        private float _traceTimer = 0f;
        private float _mouseWorldX = 14f;
        private float _mouseWorldY = 12f;
        private string _activeSaveSlot = "savegame";

        // Input & UI State
        private readonly HashSet<Keys> _pressedKeys = new HashSet<Keys>();
        private readonly Dictionary<string, Image> _sprites = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly List<FloatingText> _floatingTexts = new List<FloatingText>();

        private bool _showInventoryModal = false;
        private bool _inventoryFishFilter = false;
        private bool _showFishCatalogModal = false;
        private bool _showShopModal = false;
        private bool _showFishingShopModal = false;
        private bool _showForgeModal = false;
        private bool _showHelpModal = false;
        private bool _showCraftingModal = false;
        private bool _showConstructionModal = false;
        private bool _showSkillsModal = false;
        private PlacedObject _activeContainerModal = null;
        private PlacedObject _activeCampfireModal = null;
        private bool _showShippingBinModal = false;
        private float _campfireCrackleTimer = 0f;
        private float _fullBagToastCooldown = 0f;
        public const float TorchLightRadius = 74f;
        public const float CampfireLightRadius = 118f;
        public const float LampLightRadius = 92f;
        private int _placeRotation = 0;
        private int _draggingSlotIndex = -1;
        public bool IsDraggingInventoryItem { get { return _draggingSlotIndex >= 0; } }
        private int _dragSourceKind = 0; // 0=None, 1=Inventory, 2=Container, 3=ShippingBin
        private Point _dragMousePos = Point.Empty;
        private float _starterToolsPopupTimer = 0f;
        private AnimalData _selectedAnimalModal = null;
        private bool _isRenamingAnimal = false;
        private string _renameBuffer = "";
        private NPCData _activeDialogueNpc = null;
        private string _activeDialogueText = "";
        private string _statusBannerText = "";
        private string _lastObservedBannerText = "";
        private float _statusToastTimer = 0f;
        private InstructionManualController _manual;
        private int _shopPage = 0;
        private int _hotbarScrollOffset = 0;

        private static readonly string[] HudWeekDays =
        {
            "Segunda-feira", "Terça-feira", "Quarta-feira", "Quinta-feira", "Sexta-feira", "Sábado", "Domingo"
        };

        public VilaYacantoWindow(string overrideBaseDir = null)
        {
            _baseDir = !string.IsNullOrEmpty(overrideBaseDir) ? overrideBaseDir : AppDomain.CurrentDomain.BaseDirectory;
            if (!Directory.Exists(Path.Combine(_baseDir, "Assets")))
            {
                string parent = Path.GetFullPath(Path.Combine(_baseDir, ".."));
                if (Directory.Exists(Path.Combine(parent, "Assets")))
                    _baseDir = parent;
            }

            Text = "Vila Yacanto — Simulador de Fazenda e Vida no Vale (C# 2D Top-Down)";
            ClientSize = new Size(1120, 740);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.FromArgb(18, 22, 28);

            _time = new TimeSystem();
            _inventory = new InventorySystem();
            _farming = new FarmingSystem();
            _resources = new ResourceSystem();
            _mining = new MiningSystem();
            _npcs = new NPCSystem();
            _world = new WorldManager();
            _player = new PlayerController();
            _movement = new MovementController();
            _anim = new AnimationController();
            _animals = new AnimalManager();
            _fishCatalog = new FishCatalog();
            _fishInventory = new FishInventory();
            _fishing = new FishingController();
            _mainMenu = new MainMenuController();
            _charSelect = new CharacterSelectionController();
            _charCreation = new CharacterCreationController();
            _playerSpriteCache = new CharacterSpriteCache(Path.Combine(_baseDir, "Assets", "Sprites"));
            _pauseMenu = new PauseMenuController();
            _manual = new InstructionManualController();
            _ambient = new AmbientEffectsManager();
            _audio = new AudioManager(_baseDir);
            _zoom = new CameraZoomController();
            _story = new StoryManager();
            _intro = new IntroSequenceController();
            _crafting = new CraftingSystem();
            _crafting.LoadRecipes(_baseDir);
            _placed = new MasonryAndPlacementSystem();
            _house = new HouseConstructionSystem();
            _modular = new ModularBuildingSystem();
            _skills = new SkillSystem();
            _skills.OnSkillLevelUp += HandleSkillLevelUp;
            _bow = new BowAndArrowSystem();
            _shipping = new ShippingBinSystem();
            _groundItems = new WorldGroundItemSystem();
            _lightMap = new StardewLightMapSystem();
            _admin = new AdminModeSystem();
            _craftUi = new CraftingAndConstructionUI();
            _mainPanel = new MainPanelController();
            _settings = SaveManager.LoadSettings(_baseDir);

            _resources.InitializeWorldResources(_world);
            _animals.InitializeFarmAnimals(_world, _resources);
            _modular.InitializeVillageModularHouses(_inventory, _world, _placed);
            _npcs.SyncAllToCurrentClock(_time);
            _mainMenu.RefreshSlots(_baseDir);

            _time.OnNewDayStarted += HandleNewDay;
            _time.OnPassOutAtTwoAM += HandlePassOut;

            LoadAllSprites();
            ApplySettings();
            if (_audio != null) _audio.RequestMusicTrack(AudioManager.DayMusicTrack, 0.8f);
            UpdateCamera(0f, true);

            _lastFrameTime = DateTime.Now;
            _gameLoopTimer = new Timer { Interval = 16 }; // ~60 FPS
            _gameLoopTimer.Tick += OnGameTick;
            _gameLoopTimer.Start();

#if !ANDROID
            StartDiscreetPcUpdateCheck();
#endif
        }

#if !ANDROID
        private VilaYacanto.Updating.PcUpdateChecker _pcUpdater;
        private bool _pcUpdateDialogShown = false;

        private void StartDiscreetPcUpdateCheck()
        {
            _pcUpdater = new VilaYacanto.Updating.PcUpdateChecker(_baseDir);
            _pcUpdater.OnUpdateAvailable += res =>
            {
                if (res == null || !res.UpdateAvailable || res.Status != VilaYacanto.Updating.UpdateCheckStatus.ATUALIZACAO_DISPONIVEL)
                    return;
                try
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    BeginInvoke((Action)(() =>
                    {
                        if (_pcUpdateDialogShown || _pcUpdater.DismissedForCurrentSession || IsDisposed) return;
                        _pcUpdateDialogShown = true;
                        using (var dlg = new VilaYacanto.Updating.PcUpdateDialog(
                            res,
                            _baseDir,
                            () => _pcUpdater.DismissForCurrentSession(),
                            applyScriptPath =>
                            {
                                VilaYacanto.Updating.PcUpdateDownloaderAndInstaller.LaunchApplyScriptAndRestart(applyScriptPath);
                                try { Application.Exit(); } catch { }
                            }))
                        {
                            dlg.ShowDialog(this);
                        }
                    }));
                }
                catch { }
            };
            _pcUpdater.CheckForUpdateAsync();
        }
#endif

        public void StepAndroidFrame()
        {
            OnGameTick(this, EventArgs.Empty);
        }

        public void OnAndroidPause()
        {
            if (_audio != null) _audio.StopMusic();
        }

        public void OnAndroidResume()
        {
            _lastFrameTime = DateTime.Now;
        }

        public void SetMobileSafeInsets(int left, int top, int right, int bottom)
        {
            _safeLeft = Math.Max(0, left);
            _safeTop = Math.Max(0, top);
            _safeRight = Math.Max(0, right);
            _safeBottom = Math.Max(0, bottom);
        }

        public void ApplyPinchZoom(float scaleFactor)
        {
            if (_mainMenu.IsOpen || _charSelect.IsOpen || _charCreation.IsOpen || _pauseMenu.IsOpen || _intro.IsActive)
                return;
            if (_mainPanel.IsOpen || _showCraftingModal || _showSkillsModal || _showConstructionModal || _showInventoryModal)
                return;
            _zoom.ApplyPinchFactor(scaleFactor, _settings);
            UpdateCamera(0f, false);
        }

        public void CancelActiveTouchGesture()
        {
            _touchNav.Cancel();
            _draggingSlotIndex = -1;
            _dragSourceKind = 0;
        }

        private bool IsTileBlockedForTouchNav(int tx, int ty)
        {
            string b = _world.CurrentBiome;
            if (_world.IsTileBlocked(b, tx, ty)) return true;
            if (_resources.GetNodeAt(b, tx, ty) != null) return true;
            if (_modular.IsTileBlocked(b, tx, ty)) return true;
            PlacedObject po = _placed.GetAt(b, tx, ty);
            if (po != null && po.BlocksMovement) return true;
            return false;
        }

        private bool CanPlayerStandAtFloat(float fx, float fy)
        {
            int tx = (int)Math.Round(fx);
            int ty = (int)Math.Round(fy);
            return !IsTileBlockedForTouchNav(tx, ty);
        }

        private void ExecuteTouchArrivalAction(TouchTargetKind actionKind)
        {
            _player.MouseTargetTileX = _touchNav.TargetTileX;
            _player.MouseTargetTileY = _touchNav.TargetTileY;
            _player.UseMouseTargeting = true;
            _player.FaceTowardTile(_touchNav.TargetTileX, _touchNav.TargetTileY);

            switch (actionKind)
            {
                case TouchTargetKind.Tree:
                case TouchTargetKind.RockOrOre:
                case TouchTargetKind.RipeCrop:
                case TouchTargetKind.GroundItem:
                    UseSelectedToolOrItem();
                    break;
                case TouchTargetKind.Animal:
                case TouchTargetKind.Npc:
                case TouchTargetKind.PlacedObject:
                case TouchTargetKind.Building:
                case TouchTargetKind.DoorOrPortal:
                    InteractWithWorld();
                    break;
            }
        }

        private void LoadAllSprites()
        {
#if ANDROID
            // On Android, load sprites lazily on-demand in GetSprite() to cut cold boot time & RAM by ~70%!
            return;
#else
            string spritesRoot = Path.Combine(_baseDir, "Assets", "Sprites");
            if (!Directory.Exists(spritesRoot)) return;

            foreach (string file in Directory.GetFiles(spritesRoot, "*.png", SearchOption.AllDirectories))
            {
                try
                {
                    string rel = file.Substring(spritesRoot.Length).TrimStart('\\', '/').Replace('\\', '/');
                    _sprites[rel] = Image.FromFile(file);
                }
                catch { }
            }
#endif
        }

        private Image GetSprite(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            Image img;
            if (_sprites.TryGetValue(key, out img)) return img;
#if ANDROID
            string norm = key.Replace('\\', '/').TrimStart('/');
            string full = Path.Combine(_baseDir, "Assets", "Sprites", norm.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full))
            {
                try { img = Image.FromFile(full); }
                catch { img = null; }
            }
            _sprites[key] = img; // Cache both hits and misses so disk is NEVER probed twice!
            return img;
#else
            return null;
#endif
        }

        private void PlaySound(string wavName)
        {
            if (_audio != null) _audio.PlaySfx(wavName, _settings);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_audio != null) _audio.Dispose();
            if (_lightMap != null) _lightMap.Dispose();
            if (_introVideo != null) _introVideo.Dispose();
        }

        private void ApplySettings()
        {
            if (_settings == null) return;
            TextScaleManager.ApplyFromSettings(_settings);
            SaveManager.SaveSettings(_baseDir, _settings);
            if (_audio != null) _audio.SyncVolumes(_settings);
            if (_settings.Fullscreen)
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                if (_settings.ResolutionIndex == 1)
                    ClientSize = new Size(1280, 760);
                else if (_settings.ResolutionIndex == 2)
                    ClientSize = new Size(1366, 768);
                else
                    ClientSize = new Size(1120, 740);
            }
            if (_world != null && _zoom != null)
            {
                UpdateCamera(0f, true);
                Invalidate();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_world != null && _zoom != null)
            {
                UpdateCamera(0f, true);
                Invalidate();
            }
        }

        private void StartNewGame(bool skipIntroVideo = false)
        {
            _playTimeSeconds = 0f;
            if (_charCreation != null && _charCreation.Draft != null)
            {
                _player.SelectedCharacterId = string.IsNullOrEmpty(_charCreation.SelectedPresetCharacterId)
                    ? "char_lanita" : _charCreation.SelectedPresetCharacterId;
                _player.Name = string.IsNullOrWhiteSpace(_charCreation.PlayerName) ? "Lanita" : _charCreation.PlayerName.Trim();
                _player.Appearance = _charCreation.Draft.Clone();
                _player.Appearance.UseCustomAppearance = true;
                _player.Appearance.BuildSpriteSetId();
            }
            else
            {
                PlayableCharacterDef chosen = _charSelect.SelectedCharacter;
                _player.SelectedCharacterId = chosen.Id;
                _player.Name = chosen.Name;
            }

            // Novo início narrativo: sobrevivente caído próximo aos destroços do avião P-32 na Fazenda!
            _world.CurrentBiome = "Fazenda";
            _player.X = 10.2f;
            _player.Y = 10.6f;
            _player.Facing = FacingDirection.Down;
            _player.Gold = 500;
            _player.PlayerLevel = 1;
            _player.PlayerXP = 0;
            _player.ResetSurvivalStats();
            _movement.ResetVelocity();
            _time.Day = 1;
            _time.CurrentSeason = Season.Primavera;
            _time.Year = 1;
            _time.Hour = 12;
            _time.Minute = 0;
            _time.SyncFromHourMinute();
            _time.Weather = WeatherType.Ensolarado;
            _inventory.ClearAllSlots();
            _farming.ResetCleanFarm();
            _crafting.UnlockedRecipeIds.Clear();
            _resources.InitializeWorldResources(_world);
            _animals.InitializeFarmAnimals(_world, _resources);
            _npcs.SyncUnselectedPlayableCharactersAsVillagers(_player.SelectedCharacterId);
            _npcs.SyncAllToCurrentClock(_time);
            _fishCatalog.ImportEntries(null, 1, 0);
            _fishing.Cancel();
            _story.ResetForNewGame();
            _quests.ResetForNewGame();
            _wildlife.ResetForNewGame();
            _creatures.ResetForNewGame();
            _activeBarrelModal = null;
            string startEquipMsg = "Converse com Antônio e os moradores de Vila Yacanto para receber suas ferramentas!";
            if (skipIntroVideo)
            {
                // Admin Save gets starter tools immediately for free testing/building
                _story.DeliverStarterTools(_inventory, out startEquipMsg);
            }
            _recentDeliveredItems.Clear();
            _recentDeliveredNpcName = "";
            _placed.PlacedObjects.Clear();
            _house.Data = new HouseConstructionData();
            _house.IsInPlacementMode = false;
            _modular.Pieces.Clear();
            _modular.InitializeVillageModularHouses(_inventory, _world, _placed);
            _resources.RelocateTreesOverlappingModularHouses(_world, _modular);
            _modular.IsBuildModeActive = false;
            _skills.InitAllNineSkills();
            _skills.MasterUnlockActivated = false;
            _bow.CancelBowDraw();
            _bow.ActiveProjectiles.Clear();
            _bow.GroundedArrows.Clear();
            _bow.DroppedLoot.Clear();
            _shipping.ClearAll();
            _groundItems.Items.Clear();
            _admin.ResetForNormalSave();
            _crafting.LoadRecipes(_baseDir);
            _showShippingBinModal = false;
            _mainPanel.Close();
            _draggingSlotIndex = -1;
            _dragSourceKind = 0;
            _starterToolsPopupTimer = 0f;

            _mainMenu.IsOpen = false;
            _charSelect.IsOpen = false;
            _charCreation.IsOpen = false;
            _pauseMenu.Close();
            _zoom.SnapToDefault();
            UpdateCamera(0f, true);

            if (!skipIntroVideo && !string.IsNullOrEmpty(IntroVideoPlayer.ResolveVideoPath(_baseDir)))
            {
                // Pause game BGM so ONLY the intro video's original audio plays cleanly!
                if (_audio != null) _audio.StopMusic();
                _postVideoFadeAlpha = 1.0f;
                _introVideo.Play(_baseDir, this, OnIntroVideoFinished);
            }
            else
            {
                if (!skipIntroVideo)
                {
                    // Sem arquivo de vídeo: inicia diretamente o MOMENTO 1 (pensamento nos destroços do P-32)
                    _intro.StartCrashWreckageThoughts(_player, _story, _audio, _settings);
                }
                else
                {
                    if (_story.Progress != null)
                    {
                        _story.Progress.IntroCompleted = true;
                        _story.Progress.introducao_destrocos_concluida = true;
                    }
                    _statusBannerText = !string.IsNullOrEmpty(startEquipMsg) ? startEquipMsg : "Vila Yacanto — Um Estranho Começo...";
                }
            }
        }

        private void OnIntroVideoFinished()
        {
            if (_settings != null)
            {
                _settings.HasWatchedIntroOnce = true;
                SaveManager.SaveSettings(_baseDir, _settings);
            }
            _postVideoFadeAlpha = 1.0f; // Smooth fade-in from video into the first playable scene!
            _lastFrameTime = DateTime.Now;
            if (_audio != null) _audio.RequestMusicTrack(AudioManager.DayMusicTrack, 0.55f);

            // MOMENTO 1 — O Despertar nos Destroços do Avião (não revela o nome ainda!)
            if (_story.Progress != null && !_story.Progress.introducao_destrocos_concluida)
            {
                _intro.StartCrashWreckageThoughts(_player, _story, _audio, _settings);
            }
            else
            {
                if (_story.Progress != null) _story.Progress.IntroCompleted = true;
                _statusBannerText = "Explore a região e siga a trilha para encontrar a vila.";
            }
            SaveCurrentGame();
            Invalidate();
        }

        private MainPanelContext BuildMainPanelContext()
        {
            return new MainPanelContext
            {
                BaseDir = _baseDir,
                Player = _player,
                Inventory = _inventory,
                Crafting = _crafting,
                Skills = _skills,
                Magic = _magic,
                Festivals = _festivals,
                Npcs = _npcs,
                World = _world,
                Story = _story,
                Quests = _quests,
                FishCatalog = _fishCatalog,
                FishInventory = _fishInventory,
                Modular = _modular,
                House = _house,
                Placed = _placed,
                Animals = _animals,
                Time = _time,
                Farming = _farming,
                Mining = _mining,
                Resources = _resources,
                Zoom = _zoom,
                Settings = _settings,
                CraftUi = _craftUi,
                GetSprite = GetSprite,
                PlaySound = PlaySound,
                ApplySettingsCallback = ApplySettings,
                AwardXpCallback = AwardXP,
                OnItemCraftedCallback = (itemId, qty) => { _quests.RecordItemCrafted(itemId, qty); EvaluateQuestsAndSave(); },
                EvaluateQuestsCallback = EvaluateQuestsAndSave
            };
        }

        public Rectangle GetBottomToolbarDockRect()
        {
#if ANDROID
            int barH = Math.Max(78, Math.Min(96, (int)(ViewHeight * 0.145f)));
            int y = Math.Max(0, ViewHeight - _safeBottom - barH);
            return new Rectangle(0, y, ViewWidth, barH + _safeBottom);
#else
            return new Rectangle(0, ViewHeight - 66, ViewWidth, 66);
#endif
        }

        public int GetWorldViewportHeight()
        {
#if ANDROID
            // O cenário do jogo termina EXATAMENTE na borda superior da barra inferior de ferramentas!
            return Math.Max(160, GetBottomToolbarDockRect().Top);
#else
            return ViewHeight;
#endif
        }

        public Rectangle GetHudToggleButtonRect()
        {
            Rectangle side = GetRightSideHudPanelRect();
#if ANDROID
            return new Rectangle(side.Right - 42, _safeTop + 10, 42, 34);
#else
            return new Rectangle(side.Right - 36, _safeTop + 10, 36, 26);
#endif
        }

        public Rectangle GetMagicHudButtonRect()
        {
#if ANDROID
            Rectangle dock = GetBottomToolbarDockRect();
            int btnW = 104, btnH = 54;
            return new Rectangle(Math.Max(14, _safeLeft + 14), Math.Max(_safeTop + 60, dock.Top - btnH - 14), btnW, btnH);
#else
            return new Rectangle(16, ViewHeight - 118, 152, 42);
#endif
        }

        public Rectangle GetRightSideHudPanelRect()
        {
            int w = 236;
            int h = 306;
            return new Rectangle(Math.Max(_safeLeft + 8, ViewWidth - _safeRight - w - 12), _safeTop + 10, w, h);
        }

        public Rectangle GetTopInfoPanelRect()
        {
            return GetRightSideHudPanelRect();
        }

        private Rectangle GetZoomOutButtonRect()
        {
            Rectangle side = GetRightSideHudPanelRect();
#if ANDROID
            return new Rectangle(side.X, side.Bottom + 8, 44, 34);
#else
            return new Rectangle(side.X, side.Bottom + 6, 36, 26);
#endif
        }

        private Rectangle GetZoomResetButtonRect()
        {
            Rectangle side = GetRightSideHudPanelRect();
#if ANDROID
            return new Rectangle(side.X + 48, side.Bottom + 8, 66, 34);
#else
            return new Rectangle(side.X + 40, side.Bottom + 6, 70, 26);
#endif
        }

        private Rectangle GetZoomInButtonRect()
        {
            Rectangle side = GetRightSideHudPanelRect();
#if ANDROID
            return new Rectangle(side.X + 118, side.Bottom + 8, 44, 34);
#else
            return new Rectangle(side.X + 114, side.Bottom + 6, 36, 26);
#endif
        }

        private Rectangle GetMainPanelHudButtonRect()
        {
            Rectangle side = GetRightSideHudPanelRect();
#if ANDROID
            return new Rectangle(side.X + 166, side.Bottom + 8, side.Width - 166, 34);
#else
            return new Rectangle(side.X + 154, side.Bottom + 6, side.Width - 154, 26);
#endif
        }

        private void CloseActiveDialogue()
        {
            if (_activeDialogueNpc != null)
            {
                _activeDialogueNpc.IsInDialogueWithPlayer = false;
                _activeDialogueNpc.Facing = 0; // Ao encerrar conversa, retorna à orientação frontal!
                _activeDialogueNpc = null;
            }
            _activeSocialNode = null;
            _waitingForSocialOption = false;
            _showGiftModal = false;
        }

        private void StartAdminSaveGame()
        {
            const string adminSlot = "save_admin";
            if (SaveManager.HasSaveFile(_baseDir, adminSlot))
            {
                LoadSavedGame(adminSlot);
                _admin.IsActive = true;
                return;
            }
            // Dedicated Admin Save creation skips intro video immediately
            StartNewGame(true);
            _intro.SkipIfAllowed();
            _activeSaveSlot = adminSlot;
            _admin.ResetForNormalSave();
            _admin.IsActive = true;
            _player.Gold = 999999;
            _skills.MasterUnlockActivated = true;
            for (int i = 0; i < _skills.Skills.Count; i++)
            {
                _skills.Skills[i].Level = SkillSystem.MaxLevel;
                _skills.Skills[i].TotalXP = 99999;
            }
            for (int i = 0; i < _crafting.Recipes.Count; i++)
                _crafting.UnlockedRecipeIds.Add(_crafting.Recipes[i].Id);
            SaveCurrentGame();
            _statusBannerText = "[SAVE DE ADMINISTRAÇÃO] Todas as profissões Nv.10, Crafting Infinito [C], Árvores [T] e Painel Admin [F9]!";
        }

        private int GetCurrentTotalDay()
        {
            return ((Math.Max(1, _time.Year) - 1) * 4 + (int)_time.CurrentSeason) * 28 + Math.Max(1, _time.Day);
        }

        private string GetCurrentDayKey()
        {
            return string.Format("Y{0}_S{1}_D{2}", _time.Year, (int)_time.CurrentSeason, _time.Day);
        }

        private void SaveCurrentGame()
        {
            _magic.SaveToStory(_story);
            _boat.SaveToStory(_story);
            SaveManager.SaveGame(_baseDir, _player, _world.CurrentBiome, _time, _inventory, _farming, _mining,
                _resources, _npcs, _animals, _fishCatalog, _settings, _playTimeSeconds, _activeSaveSlot, _story,
                _crafting, _placed, _house, _modular, _skills, _bow, _shipping, _groundItems, _admin, _quests, _wildlife);
            _mainMenu.RefreshSlots(_baseDir);
        }

        private void SyncRestoredWorldVisuals()
        {
            if (_story == null || _story.Progress == null) return;
            _creatures.FarmProtectedByCaipora = _story.Progress.FarmProtectedByCaipora;
            if (_story.Progress.FarmProtectedByCaipora) _creatures.PurgeHostilesInFarm();
            if (_story.Progress.MineEntranceUnblocked || _story.Progress.Altar4DeepMineUnlocked)
                _world.IsMineEntranceUnblocked = true;
            if (_story.Progress.PlaneP32Restored)
            {
                List<BuildingObject> farmB;
                if (_world.Buildings.TryGetValue("Fazenda", out farmB))
                {
                    for (int i = 0; i < farmB.Count; i++)
                    {
                        if (farmB[i].InteractionType == "CrashWreckage")
                        {
                            farmB[i].Name = "Avião P-32 Restaurado (Pronto para Voar)";
                            farmB[i].SpriteKey = "Temple/aviao_p32_restaurado.png";
                        }
                    }
                }
            }
        }

        private void EvaluateQuestsAndSave()
        {
            QuestEvalContext qCtx = new QuestEvalContext
            {
                Quests = _quests,
                Player = _player,
                Inventory = _inventory,
                Skills = _skills,
                Story = _story,
                FishCatalog = _fishCatalog,
                Mining = _mining,
                Modular = _modular,
                Placed = _placed
            };
            string dateLbl = string.Format("Dia {0} de {1} (Ano {2})", _time.Day, _time.CurrentSeason, _time.Year);
            List<string> notes = _quests.EvaluateAll(qCtx, dateLbl);
            if (notes.Count > 0)
            {
                PlaySound("coin_chime.wav");
                AddFloatingText("MISSÃO CONCLUÍDA!", _player.X, _player.Y - 0.9f, Color.Gold);
                _statusBannerText = notes[notes.Count - 1];
                SaveCurrentGame();
            }
        }

        private void HandleSkillLevelUp(SkillType skill, int newLvl, string bannerTitle)
        {
            PlaySound("coin_chime.wav");
            AddFloatingText(bannerTitle, _player.X, _player.Y - 0.8f, Color.Gold);
            _statusBannerText = bannerTitle + " Benefício desbloqueado: " + SkillSystem.GetLevelBenefitDescription(skill, newLvl);
            EvaluateQuestsAndSave();
        }

        private void AwardXP(SkillType skill, int amount, string reason)
        {
            int nl;
            _skills.GainXP(skill, amount, reason, out nl, 100);
            int pLvl; string pBanner;
            if (_player.GainPlayerXP(Math.Max(5, (int)(amount * 0.45f)), out pLvl, out pBanner))
            {
                PlaySound("coin_chime.wav");
                AddFloatingText("NÍVEL " + pLvl + "!", _player.X, _player.Y - 1.1f, Color.Cyan);
                _statusBannerText = pBanner;
            }
        }

        private void AddFloatingText(string text, float tileX, float tileY, Color col)
        {
            _floatingTexts.Add(new FloatingText
            {
                Text = text,
                X = tileX * WorldManager.TileSize + 4,
                Y = tileY * WorldManager.TileSize,
                Life = 1.3f,
                TextColor = col
            });
        }

        private void UpdateCamera(float dt, bool snap)
        {
            int ts = WorldManager.TileSize;
            int mapCols = _world.GetBiomeWidth(_world.CurrentBiome);
            int mapRows = _world.GetBiomeHeight(_world.CurrentBiome);
            int worldW = mapCols * ts;
            int worldH = mapRows * ts;

            int vpH = GetWorldViewportHeight();
            if (!snap && dt > 0f)
            {
                _zoom.Update(dt, _settings, worldW, worldH, ViewWidth, vpH,
                    _world.IsInteriorBiome(_world.CurrentBiome), _world.CurrentBiome);
            }
            else
            {
                _zoom.Update(1.0f, _settings, worldW, worldH, ViewWidth, vpH,
                    _world.IsInteriorBiome(_world.CurrentBiome), _world.CurrentBiome);
            }

            float z = Math.Max(0.4f, _zoom.CurrentZoom);
            float visW = ViewWidth / z;
            float visH = vpH / z;

            float targetX = _player.X * ts + ts * 0.5f - visW * 0.5f;
            float targetY = _player.Y * ts + ts * 0.5f - visH * 0.5f;

            if (worldW <= visW)
                targetX = -(visW - worldW) * 0.5f;
            else
                targetX = Math.Max(0f, Math.Min(worldW - visW, targetX));

            if (worldH <= visH)
                targetY = -(visH - worldH) * 0.5f;
            else
                targetY = Math.Max(0f, Math.Min(worldH - visH, targetY));

            if (snap)
            {
                _camX = targetX;
                _camY = targetY;
            }
            else
            {
                // Smooth, relaxed camera follow synchronized with natural walking speed
                float lerp = Math.Min(1f, dt * 7.2f);
                _camX += (targetX - _camX) * lerp;
                _camY += (targetY - _camY) * lerp;
            }
        }

        private void BeginEndOfDayClosingSequence()
        {
            if (_shipping.ClosingPhase != EndOfDayPhase.None) return;
            _showInventoryModal = false;
            _showFishCatalogModal = false;
            _showShopModal = false;
            _showFishingShopModal = false;
            _showForgeModal = false;
            _showHelpModal = false;
            _showCraftingModal = false;
            _showConstructionModal = false;
            _showSkillsModal = false;
            _showShippingBinModal = false;
            _activeContainerModal = null;
            _activeCampfireModal = null;
            _activeDialogueNpc = null;
            _mainPanel.Close();
            _draggingSlotIndex = -1;
            _dragSourceKind = 0;
            _shipping.ClosingPhase = EndOfDayPhase.FadingOut;
            _shipping.FadeAlpha = 0f;
            PlaySound("sleep_jingle.wav");
        }

        private void ConfirmContinueAfterAccounting()
        {
            if (_shipping.ClosingPhase != EndOfDayPhase.ShowingAccounting) return;
            _shipping.ActiveReport = null;
            _shipping.ClosingPhase = EndOfDayPhase.FadingIn;
            _shipping.FadeAlpha = 1.0f;
            _time.StartNextDay();
            _npcs.SyncAllToCurrentClock(_time);
            PlaySound("menu_click.wav");
        }

        private void HandleNewDay()
        {
            List<string> birthNotes;
            string dateLbl = string.Format("Dia {0} de {1} (Ano {2})", _time.Day, _time.CurrentSeason, _time.Year);
            _animals.AdvanceDailyAnimalLifecycle(dateLbl, out birthNotes);
            if (birthNotes != null && birthNotes.Count > 0)
            {
                AwardXP(SkillType.Pecuaria, 55, "Nascimento / Crescimento na Fazenda");
                _statusBannerText = birthNotes[birthNotes.Count - 1];
            }
            int shippingEarned = _farming.PendingShippingBinGold;
            if (shippingEarned > 0)
            {
                _player.Gold += shippingEarned;
                _farming.PendingShippingBinGold = 0;
                _farming.ItemsShippedToday = 0;
            }

            _farming.ProcessOvernightGrowth(_time.Weather == WeatherType.Chuvoso, _world, _resources, IsWallOrBuildingObstacle);
            _resources.SpawnDailySurfaceNodes(false);
            _animals.ProcessNewDay();
            _placed.AdvanceOvernightProduction();
            _story.ResetDailyPauBrasilLimit();
            _player.RestoreFullEnergy();

            SaveCurrentGame();
            PlaySound("sleep_jingle.wav");

            _statusBannerText = string.Format("Bom dia! {0} — Clima: {1}. Energia restaurada e jogo salvo!", _time.GetFormattedDate(), _time.GetWeatherName());
        }

        private void HandlePassOut()
        {
            _world.CurrentBiome = "Fazenda";
            _player.X = 18f;
            _player.Y = 9.5f;
            UpdateCamera(0f, true);
            _time.StartNextDay();
            _player.Energy = (int)(_player.MaxEnergy * 0.7f);
            _statusBannerText = "Você desmaiou de exaustão às 02:00 e acordou no seu abrigo na Fazenda com 70% de energia!";
        }

        private void OnGameTick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            float dt = (float)(now - _lastFrameTime).TotalSeconds;
            if (dt > 0.1f) dt = 0.1f;
            _lastFrameTime = now;
            _elapsedSeconds += dt;

            // Pause all game music & gameplay simulation while the cinematic intro video is playing!
            if (_introVideo.IsPlaying)
            {
                return;
            }
            if (_postVideoFadeAlpha > 0f)
                _postVideoFadeAlpha = Math.Max(0f, _postVideoFadeAlpha - dt * 1.8f);

            // Central Day/Night Music Channel: musicadia.mp3 (day) <-> musicanoite.mp3 (night) with smooth fade, never restarts on map/house/menu changes!
            if (_audio != null)
            {
                bool inTitleFlow = _mainMenu.IsOpen || _charSelect.IsOpen || _charCreation.IsOpen;
                bool isNightMusic = !inTitleFlow && _time != null && (_time.Hour >= 18 || _time.Hour < 6);
                _audio.SyncDayNightMusic(isNightMusic, dt, 1.8f);
            }

            if (_mainMenu.IsOpen || _charSelect.IsOpen || _charCreation.IsOpen)
            {
                // Keep animated farm landscape alive behind the Title Screen & Character Creation
                _animals.UpdateAll(dt, -99f, -99f, 0f, "Fazenda", _time, _world, _resources);
                _ambient.Update(dt, "Fazenda", _time, _world);
                if (_charSelect.IsOpen) _charSelect.Update(dt);
                if (_charCreation.IsOpen) _charCreation.Update(dt);
                Invalidate();
                return;
            }

            if (_deathRespawn.IsActive)
            {
                _deathRespawn.Update(dt, _player, _world, _npcs, () => UpdateCamera(0f, true));
                Invalidate();
                return;
            }

            _cheats.ApplyContinuousEffects(_player, _magic, _story);

            if (_intro.IsActive)
            {
                bool wasActive = _intro.IsActive;
                _intro.Update(dt);
                _ambient.Update(dt, "Fazenda", _time, _world);
                _animals.UpdateAll(dt, -99f, -99f, 0f, "Fazenda", _time, _world, _resources);
                NPCData ant = _npcs.Villagers.Find(v => v.Id == "NPC_11_Antonio");
                if (ant != null)
                {
                    float prevAntX = ant.X;
                    ant.Biome = "Fazenda";
                    ant.X = _intro.AntonioWalkX;
                    ant.Y = 10.8f;
                    bool walkingNow = Math.Abs(ant.X - prevAntX) > 0.002f;
                    ant.IsMoving = walkingNow;
                    ant.Facing = 2; // Virado para o jogador à esquerda
                    if (walkingNow) ant.WalkAnimPhase += dt * 6.5f;
                }
                UpdateCamera(dt, false);
                if (wasActive && !_intro.IsActive)
                {
                    if (!string.IsNullOrEmpty(_intro.LastToolDeliveryBanner))
                    {
                        _starterToolsPopupTimer = 5.5f;
                        _statusBannerText = _intro.LastToolDeliveryBanner;
                    }
                    else
                    {
                        _statusBannerText = _story.GetCurrentObjectiveText(_inventory);
                    }
                    SaveCurrentGame();
                }
                Invalidate();
                return;
            }

            // End-of-Day Transition & Daily Accounting State Machine
            if (_shipping.ClosingPhase == EndOfDayPhase.FadingOut)
            {
                _shipping.FadeAlpha += dt * 1.45f;
                if (_shipping.FadeAlpha >= 1.0f)
                {
                    _shipping.FadeAlpha = 1.0f;
                    int goldRef = _player.Gold;
                    _shipping.ProcessEndOfDaySales(_time, _inventory, ref goldRef);
                    _player.Gold = goldRef;
                    _shipping.ClosingPhase = EndOfDayPhase.ShowingAccounting;
                    SaveCurrentGame();
                }
                Invalidate();
                return;
            }
            if (_shipping.ClosingPhase == EndOfDayPhase.ShowingAccounting)
            {
                Invalidate();
                return;
            }
            if (_shipping.ClosingPhase == EndOfDayPhase.FadingIn)
            {
                _shipping.FadeAlpha -= dt * 1.65f;
                if (_shipping.FadeAlpha <= 0f)
                {
                    _shipping.FadeAlpha = 0f;
                    _shipping.ClosingPhase = EndOfDayPhase.None;
                }
            }

            bool isModalOpen = _pauseMenu.IsOpen || _mainPanel.IsOpen || _showInventoryModal || _showFishCatalogModal
                || _showShopModal || _showFishingShopModal || _showForgeModal || _showHelpModal
                || _showCraftingModal || _showConstructionModal || _showSkillsModal || _showShippingBinModal
                || (_activeContainerModal != null)
                || (_activeCampfireModal != null)
                || (_selectedAnimalModal != null) || (_activeDialogueNpc != null);
            if (isModalOpen && _bow.IsDrawingBow)
                _bow.CancelBowDraw();

            // Update interactive campfires (meat cooking + subtle crackling fire audio when nearby)
            _placed.UpdateCampfires(dt, dt * 2.0f / 60.0f);

            // Proximity Auto-Pickup for ALL ground items (wood, stone, ores, food, dropped items) & hunting drops!
            if (_fullBagToastCooldown > 0f) _fullBagToastCooldown = Math.Max(0f, _fullBagToastCooldown - dt);
            if (!isModalOpen)
            {
                bool fullBlocked;
                List<WorldGroundItem> autoPicked = _groundItems.UpdateProximityAutoPickup(dt, _world.CurrentBiome, _player.X, _player.Y, _inventory, out fullBlocked);
                for (int ai = 0; ai < autoPicked.Count; ai++)
                {
                    WorldGroundItem gi = autoPicked[ai];
                    ItemDefinition gDef = _inventory.GetItemDef(gi.ItemId);
                    AddFloatingText("+" + gi.Quantity + " " + (gDef != null ? gDef.Name : gi.ItemId), _player.X, _player.Y - 0.4f, Color.LightGreen);
                    PlaySound("menu_click.wav");
                }
                if (fullBlocked && _fullBagToastCooldown <= 0f)
                {
                    _statusBannerText = "Mochila cheia (20/20)! Item permanece no chão.";
                    _fullBagToastCooldown = 2.5f;
                }
                // Auto-collect nearby hunting/animal drops on proximity as well
                for (int hi = _bow.DroppedLoot.Count - 1; hi >= 0; hi--)
                {
                    DroppedHuntingItem dl = _bow.DroppedLoot[hi];
                    if (!string.Equals(dl.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    float dx = _player.X - dl.X, dy = _player.Y - dl.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist <= 2.1f && _inventory.CanFitItem(dl.ItemId, dl.Quantity))
                    {
                        if (dist > 0.45f)
                        {
                            float pull = Math.Min(dist, 7.0f * dt);
                            dl.X += (dx / dist) * pull;
                            dl.Y += (dy / dist) * pull;
                            dist -= pull;
                        }
                        if (dist <= 1.2f && _inventory.AddItem(dl.ItemId, dl.Quantity))
                        {
                            _bow.DroppedLoot.RemoveAt(hi);
                            ItemDefinition hDef = _inventory.GetItemDef(dl.ItemId);
                            AddFloatingText("+" + dl.Quantity + " " + (hDef != null ? hDef.Name : dl.ItemId), _player.X, _player.Y - 0.4f, Color.Gold);
                            PlaySound("menu_click.wav");
                        }
                    }
                    else if (dist <= 1.15f && !_inventory.CanFitItem(dl.ItemId, dl.Quantity) && _fullBagToastCooldown <= 0f)
                    {
                        _statusBannerText = "Mochila cheia (20/20)! Item permanece no chão.";
                        _fullBagToastCooldown = 2.5f;
                    }
                }
            }
            _campfireCrackleTimer -= dt;
            if (_campfireCrackleTimer <= 0f)
            {
                _campfireCrackleTimer = 2.6f;
                for (int ci = 0; ci < _placed.PlacedObjects.Count; ci++)
                {
                    PlacedObject cf = _placed.PlacedObjects[ci];
                    if (cf.StationType == ProductionStationType.Campfire && cf.IsLit &&
                        string.Equals(cf.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                    {
                        float d = (float)Math.Sqrt((cf.TileX - _player.X) * (cf.TileX - _player.X) + (cf.TileY - _player.Y) * (cf.TileY - _player.Y));
                        if (d <= 8.5f)
                        {
                            _audio.Play("Environment/interior_creak.wav", AudioCategory.Ambience, 0.22f, 0.25f, 0f, 1200);
                            break;
                        }
                    }
                }
            }
            if (_intro.AntonioExitingFarm)
            {
                NPCData antExit = _npcs.Villagers.Find(v => v.Id == "NPC_11_Antonio");
                if (antExit != null && string.Equals(antExit.Biome, "Vila", StringComparison.OrdinalIgnoreCase))
                    _intro.AntonioExitingFarm = false;
            }

            float scaledDt = dt * (_settings != null ? _settings.GameSpeed : 1.0f);
            float prevHour = _time.GetNormalizedHour24();
            _time.Update(scaledDt, isModalOpen);
            float deltaHours = _time.GetNormalizedHour24() - prevHour;
            if (deltaHours > 0f && deltaHours < 6f)
            {
                _placed.UpdateProductionTimers(deltaHours, _time.Weather);
                _animals.AdvanceEggProductionHours(deltaHours, _world);
                _player.UpdateSurvivalNeeds(deltaHours, _movement.CurrentSpeed > 0.25f,
                    _time.CurrentSeason == Season.Verao && _time.Weather == WeatherType.Ensolarado);
            }

            if (!string.Equals(_statusBannerText, _lastObservedBannerText, StringComparison.Ordinal))
            {
                _lastObservedBannerText = _statusBannerText;
                if (!string.IsNullOrEmpty(_statusBannerText))
                    _statusToastTimer = 3.8f;
            }
            if (_statusToastTimer > 0f)
                _statusToastTimer = Math.Max(0f, _statusToastTimer - dt);
            if (_house.IsInPlacementMode)
            {
                int ptx, pty;
                _player.GetTargetTile(out ptx, out pty);
                _house.PreviewTileX = ptx - 2;
                _house.PreviewTileY = pty - 2;
                _house.PreviewIsValid = _house.ValidateSite(_world.CurrentBiome, _house.PreviewTileX, _house.PreviewTileY, _world, _resources, _placed);
            }
            float prevLightning = _ambient.LightningAlpha;
            _ambient.Update(dt, _world.CurrentBiome, _time, _world);
            if (_ambient.LightningAlpha > 0.5f && prevLightning <= 0.1f)
                _audio.Play("Weather/thunder_crack.wav", AudioCategory.Nature, 0.92f, 0.09f, 0f, 1500);

            if (!isModalOpen)
            {
                _playTimeSeconds += dt;
                if (_fishing.IsActive)
                {
                    _movement.ResetVelocity();
                    FishingPhase prevFishPhase = _fishing.Phase;
                    _fishing.Update(dt);
                    if (prevFishPhase == FishingPhase.Casting && _fishing.Phase == FishingPhase.WaitingForBite)
                        _audio.Play("Tools/fish_bobber_plop.wav", AudioCategory.Sfx, 0.78f, 0.08f, 0f, 120);
                    else if (prevFishPhase == FishingPhase.WaitingForBite && _fishing.Phase == FishingPhase.Biting)
                        _audio.Play("Tools/fish_bite.wav", AudioCategory.Sfx, 0.90f, 0.06f, 0f, 120);
                    _anim.Update(dt, 0f, _player.MoveSpeed, _player.Facing);
                }
                else
                {
                    if (_pressedKeys.Contains(Keys.W) || _pressedKeys.Contains(Keys.A) || _pressedKeys.Contains(Keys.S) || _pressedKeys.Contains(Keys.D)
                        || _pressedKeys.Contains(Keys.Up) || _pressedKeys.Contains(Keys.Down) || _pressedKeys.Contains(Keys.Left) || _pressedKeys.Contains(Keys.Right))
                    {
                        _touchNav.Cancel();
                        UpdatePlayerMovement(dt);
                    }
                    else if (_touchNav.HasActivePath || _touchNav.HasPendingAction)
                    {
                        TouchTargetKind arrivedAction;
                        if (_touchNav.UpdateMovement(dt, _player, CanPlayerStandAtFloat, out arrivedAction))
                        {
                            ExecuteTouchArrivalAction(arrivedAction);
                        }
                        float navSpeed = _touchNav.IsWalking ? _player.MoveSpeed : 0f;
                        _anim.Update(dt, navSpeed, _player.MoveSpeed, _player.Facing);
                        PortalInfo pHit = _world.GetPortalAt(_world.CurrentBiome, _player.GetTileX(), _player.GetTileY());
                        if (pHit != null)
                        {
                            _touchNav.Cancel();
                            _world.CurrentBiome = pHit.TargetBiome;
                            _player.X = pHit.TargetX;
                            _player.Y = pHit.TargetY;
                            UpdateCamera(0f, true);
                        }
                    }
                    else
                    {
                        UpdatePlayerMovement(dt);
                    }
                }
                bool isMoving = _movement.CurrentSpeed > 0.25f || _touchNav.IsWalking;
                if (isMoving) _story.NotifyMoved();
                _audio.SyncPlayerFootstep(_anim.CurrentState == AnimationState.Walk, _anim.WalkPhase, _world.CurrentBiome, _player.X, _player.Y, _world);
                _audio.UpdateWorldSoundscape(dt, _world.CurrentBiome, _player.X, _player.Y, _time, _world, _animals, _npcs, _settings);

                // Temporary footprints on Beach sand & subtle dust puffs on dirt paths
                if (isMoving)
                {
                    _traceTimer -= dt;
                    if (_traceTimer <= 0f)
                    {
                        _traceTimer = 0.28f;
                        if (_world.CurrentBiome == "Praia")
                            _ambient.AddGroundTrace(_player.X, _player.Y, 0);
                        else if (_movement.IsRunning && (_world.CurrentBiome == "Fazenda" || _world.CurrentBiome == "Vila" || _world.CurrentBiome == "Montanha"))
                            _ambient.AddGroundTrace(_player.X, _player.Y, 1);
                    }
                }

                _player.UpdateCombatReactionTimers(scaledDt);
                if (_player.KnockbackTimer > 0f)
                {
                    float kx = _player.X + _player.KnockbackVx * scaledDt;
                    float ky = _player.Y + _player.KnockbackVy * scaledDt;
                    if (!IsTileBlockedForTouchNav((int)Math.Round(kx), (int)Math.Round(ky)))
                    {
                        _player.X = kx;
                        _player.Y = ky;
                    }
                }

                _npcs.UpdateAllNPCs(scaledDt, _time, _world, _resources, _modular, _placed);
                // Sistema de 8 Festividades Brasileiras (reúne todos os NPCs, decora a Vila e gerencia atividades!)
                string festBanner;
                _festivals.Update(scaledDt, _time, _npcs, _story, out festBanner);
                if (!string.IsNullOrEmpty(festBanner))
                {
                    _statusBannerText = festBanner;
                    if (_festivals.ActiveFestival != null && !string.IsNullOrEmpty(_festivals.ActiveFestival.MusicCueKey))
                        PlaySound(_festivals.ActiveFestival.MusicCueKey);
                }
                // Evento ativo: após as primeiras falas nos destroços, Seu Antônio sai da barraca e vai ao encontro do protagonista!
                if (_activeDialogueNpc == null && !_intro.IsActive && !_deathRespawn.IsActive)
                {
                    NPCData antonioEncounter;
                    if (_npcs.UpdateAntonioActiveEncounter(scaledDt, _player.X, _player.Y, _world.CurrentBiome, _story, out antonioEncounter)
                        && antonioEncounter != null)
                    {
                        NPCInteractionOutcome encOutcome = NPCPersonalityAndFunctions.BuildContextualInteraction(
                            antonioEncounter, _time, _world.CurrentBiome, _story, _inventory, _crafting);
                        _story.NotifyTalkedToAntonio();
                        _quests.RecordNpcTalked(antonioEncounter.Id);
                        antonioEncounter.IsInDialogueWithPlayer = true;
                        antonioEncounter.IsMoving = false;
                        antonioEncounter.FaceToward(_player.X, _player.Y);
                        _activeDialogueNpc = antonioEncounter;
                        _activeDialogueText = (encOutcome != null && !string.IsNullOrEmpty(encOutcome.DialogueText))
                            ? encOutcome.DialogueText
                            : NPCPersonalityAndFunctions.GetAntonioEncounterFullDialogue();
                        if (encOutcome != null && !string.IsNullOrEmpty(encOutcome.BannerNotification))
                            _statusBannerText = encOutcome.BannerNotification;
                        _audio.Play("NPCs/npc_talk.wav", AudioCategory.Sfx, 0.78f, 0.08f, 0f, 100);
                        EvaluateQuestsAndSave();
                    }
                }
                int jacareDmg; bool jacareSnap;
                _animals.UpdateAll(scaledDt, _player.X, _player.Y, _movement.CurrentSpeed, _world.CurrentBiome, _time, _world, _resources, out jacareDmg, out jacareSnap);
                if (jacareDmg > 0)
                    ApplyDamageToPlayer(jacareDmg, _player.X + 0.5f, _player.Y, "Jacaré Amazônico!");
                if (jacareSnap) _audio.Play("Animals/jacare_snap.wav", AudioCategory.Animal, 0.85f, 0.08f, 0f, 120);

                bool playTucano;
                _wildlife.UpdateToucans(scaledDt, _world.CurrentBiome, _resources, out playTucano);
                if (playTucano) _audio.Play("Animals/tucano_call.wav", AudioCategory.Animal, 0.55f, 0.12f, 0f, 300);

                int jagDmg; bool playRoar; string jagMsg;
                _wildlife.UpdateJaguar(scaledDt, _world.CurrentBiome, _player.X, _player.Y, _world, out jagDmg, out playRoar, out jagMsg);
                if (jagDmg > 0)
                    ApplyDamageToPlayer(jagDmg, _wildlife.Jaguar.X, _wildlife.Jaguar.Y, "Onça-Pintada!");
                if (playRoar) _audio.Play("Animals/onca_roar.wav", AudioCategory.Animal, 0.88f, 0.06f, 0f, 250);
                if (!string.IsNullOrEmpty(jagMsg)) _statusBannerText = jagMsg;

                // Criaturas Noturnas (Saci-Pererê, Slimes, Anacondas, Fantasmas) + Proteção por Iluminação na Fazenda!
                InventorySlot heldSlot = _inventory.GetSelectedSlot();
                bool holdingTorch = heldSlot != null && !heldSlot.IsEmpty() && heldSlot.ItemId == "item_tocha";
                List<LightProtectionZone> lightZones = NocturnalCreatureSystem.CollectActiveLightZones(
                    _world.CurrentBiome, _placed, _player.X, _player.Y, holdingTorch);
                _creatures.Update(scaledDt, _world.CurrentBiome, _player.X, _player.Y, _time, _world, _resources, lightZones,
                    (dmg, sx, sy, srcLabel) => ApplyDamageToPlayer(dmg, sx, sy, srcLabel));

                // Evento noturno aleatório de Iara + Sistema de Magia da Floresta (Vendaval) + Cenas da Caipora
                if (_caipora.IsCinematicActive)
                {
                    _caipora.Update(scaledDt);
                    if (_caipora.CurrentStep != null && !string.IsNullOrEmpty(_caipora.CurrentStep.TargetBiome)
                        && !string.Equals(_world.CurrentBiome, _caipora.CurrentStep.TargetBiome, StringComparison.OrdinalIgnoreCase))
                    {
                        _world.CurrentBiome = _caipora.CurrentStep.TargetBiome;
                        _player.X = _caipora.CurrentStep.CaiporaX;
                        _player.Y = _caipora.CurrentStep.CaiporaY + 1.5f;
                        UpdateCamera(0f, true);
                    }
                }
                _iaraTemple.Update(scaledDt);
                if (!_caipora.IsCinematicActive && !_intro.IsActive && !_deathRespawn.IsActive && _activeDialogueNpc == null)
                {
                    if (_iaraTemple.CheckAndTriggerFirstArrival(_world.CurrentBiome, _player.X, _player.Y, _story))
                    {
                        PlaySound("iara_chime.wav");
                    }
                }
                _iara.Update(scaledDt, _time, _world.CurrentBiome, _world, _resources, _npcs, _story);
                _magic.Update(scaledDt, _world.CurrentBiome, _world, _resources, _creatures, (nc, dmg, killed) =>
                {
                    if (_story != null && _story.Progress != null) _story.Progress.VendavalCreaturesHit++;
                    AddFloatingText(string.Format("-{0} ✦", dmg), nc.X, nc.Y - 0.5f, Color.Aquamarine);
                    PlaySound("wood_chop.wav");
                    if (killed)
                    {
                        AwardXP(SkillType.Caca, 28, "Repelir criatura com Vendaval");
                        AddFloatingText("Vendaval!", nc.X, nc.Y - 0.9f, Color.MediumSpringGreen);
                    }
                    EvaluateQuestsAndSave();
                });

                // Ataque Automático opcional (SOMENTE para armas corpo a corpo — nunca para o arco!)
                UpdateMeleeAutoAttack(scaledDt, heldSlot);

                // Verifica colisão de flechas do jogador contra criaturas noturnas!
                for (int pi = _bow.ActiveProjectiles.Count - 1; pi >= 0; pi--)
                {
                    ArrowProjectile ap = _bow.ActiveProjectiles[pi];
                    if (!string.Equals(ap.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    for (int ci = 0; ci < _creatures.Creatures.Count; ci++)
                    {
                        NocturnalCreature nc = _creatures.Creatures[ci];
                        if (nc.IsDead || !string.Equals(nc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                        float cdx = ap.X - nc.X, cdy = ap.Y - nc.Y;
                        if (cdx * cdx + cdy * cdy <= (nc.HitboxRadius + 0.35f) * (nc.HitboxRadius + 0.35f))
                        {
                            bool killed;
                            if (_creatures.DamageCreature(nc, Math.Max(12, ap.Damage), ap.X, ap.Y, out killed))
                            {
                                _audio.Play("Tools/arrow_hit.wav", AudioCategory.Sfx, 0.85f, 0.08f, 0f, 60);
                                AddFloatingText(killed ? "Criatura derrotada!" : ("-" + Math.Max(12, ap.Damage) + " HP"), nc.X, nc.Y - 0.6f, killed ? Color.Gold : Color.OrangeRed);
                                AwardXP(SkillType.Caca, killed ? 60 : 18, "Combate Noturno");
                                if (killed) _player.Gold += 15;
                            }
                            _bow.ActiveProjectiles.RemoveAt(pi);
                            break;
                        }
                    }
                }

                string trapNotif;
                if (SnareTrapSystem.UpdateTraps(scaledDt, _world.CurrentBiome, _placed.PlacedObjects, _animals, _trapRng, out trapNotif))
                {
                    PlaySound("coin_chime.wav");
                    AddFloatingText("CAPTURA NA ARMADILHA!", _player.X, _player.Y - 0.9f, Color.Gold);
                    _statusBannerText = trapNotif;
                }
                _resources.UpdateAnimations(dt, HandleFallingTreeImpactGround);
                _bow.UpdateBowCharge(dt);
                if (_bowTapShootCooldown > 0f) _bowTapShootCooldown = Math.Max(0f, _bowTapShootCooldown - dt);
                List<BowHitResult> bowHits = _bow.UpdateProjectilesAndLoot(dt, _world.CurrentBiome, _world, _resources, _animals, IsWallOrBuildingObstacle, _creatures);
                for (int bh = 0; bh < bowHits.Count; bh++)
                {
                    BowHitResult hRes = bowHits[bh];
                    _audio.Play("Tools/arrow_hit.wav", AudioCategory.Sfx, 0.88f, 0.08f, 0f, 60);
                    if (hRes.HitCreature != null)
                    {
                        _story.RecordCreatureDiscovered(hRes.HitCreature.Type.ToString());
                        string cName = hRes.HitCreature.Type.ToString();
                        AwardXP(SkillType.Caca, hRes.KilledCreature ? 65 : 24, "Combater " + cName);
                        string cTxt = hRes.KilledCreature
                            ? string.Format("{0} Derrotado! (-{1} HP)", cName, hRes.DamageApplied)
                            : string.Format("-{0} HP ({1}/{2})", hRes.DamageApplied, hRes.HitCreature.HP, hRes.HitCreature.MaxHP);
                        AddFloatingText(cTxt, hRes.ImpactX, hRes.ImpactY - 0.5f, hRes.KilledCreature ? Color.Gold : Color.OrangeRed);
                    }
                    else if (hRes.HitAnimal != null)
                    {
                        AwardXP(SkillType.Caca, hRes.KilledAnimal ? 55 : 22, "Caçar " + hRes.HitAnimal.GetDisplayName());
                        if (hRes.KilledAnimal)
                        {
                            _quests.RecordAnimalHunted(hRes.HitAnimal.Species.ToString(), true);
                            EvaluateQuestsAndSave();
                        }
                        string hTxt = hRes.KilledAnimal
                            ? string.Format("{0} Abatido! (-{1} HP)", hRes.HitAnimal.GetDisplayName(), hRes.DamageApplied)
                            : string.Format("-{0} HP ({1}/{2})", hRes.DamageApplied, hRes.HitAnimal.HP, hRes.HitAnimal.MaxHP);
                        AddFloatingText(hTxt, hRes.ImpactX, hRes.ImpactY - 0.5f, hRes.KilledAnimal ? Color.Gold : Color.OrangeRed);
                    }
                    else if (hRes.HitObstacle)
                    {
                        AddFloatingText("Flecha cravada! [E] Recuperar", hRes.ImpactX, hRes.ImpactY - 0.3f, Color.Khaki);
                    }
                }
                if (_player.UseMouseTargeting)
                    _player.EvaluateTargetValidity(_player.MouseTargetTileX, _player.MouseTargetTileY, IsWallOrBuildingObstacle);

                bool doorSnd, doorOpen;
                _modular.UpdateDoorsAndRoofCutaway(dt, _world.CurrentBiome, _player.X, _player.Y, _npcs, out doorSnd, out doorOpen);
                if (doorSnd)
                    _audio.Play(doorOpen ? "NPCs/door_open.wav" : "NPCs/door_close.wav", AudioCategory.Sfx, 0.72f, 0.05f, 0f, 150);

                if (_modular.IsBuildModeActive)
                {
                    string valMsg;
                    _modular.CursorIsValid = _modular.ValidatePlacement(_modular.SelectedPieceItemId, _world.CurrentBiome,
                        _modular.CursorTileX, _modular.CursorTileY, _world, _resources, out valMsg);
                    _modular.CursorValidationMessage = valMsg;
                }
            }

            UpdateCamera(dt, false);

            if (_player.ToolSwingTimer > 0)
                _player.ToolSwingTimer = Math.Max(0, _player.ToolSwingTimer - dt);
            if (_starterToolsPopupTimer > 0f)
                _starterToolsPopupTimer = Math.Max(0f, _starterToolsPopupTimer - dt);

            for (int i = _floatingTexts.Count - 1; i >= 0; i--)
            {
                _floatingTexts[i].Y -= 24f * dt;
                _floatingTexts[i].Life -= dt;
                if (_floatingTexts[i].Life <= 0)
                    _floatingTexts.RemoveAt(i);
            }

            Invalidate();
        }

        private void UpdatePlayerMovement(float dt)
        {
            if (_caipora.IsCinematicActive || _iaraTemple.IsIntroActive || _activeAltarModal != null) return;

            float dx = 0f, dy = 0f;
            if (_pressedKeys.Contains(Keys.W) || _pressedKeys.Contains(Keys.Up)) dy -= 1f;
            if (_pressedKeys.Contains(Keys.S) || _pressedKeys.Contains(Keys.Down)) dy += 1f;
            if (_pressedKeys.Contains(Keys.A) || _pressedKeys.Contains(Keys.Left)) dx -= 1f;
            if (_pressedKeys.Contains(Keys.D) || _pressedKeys.Contains(Keys.Right)) dx += 1f;

            // Sistema de Navegação por Barco (PC teclado & Android touch-target!)
            if (_boat.IsPlayerInBoat)
            {
#if ANDROID
                if (dx == 0f && dy == 0f && _touchNav != null && _touchNav.HasActivePath)
                {
                    dx = _touchNav.TargetTileX - _player.X;
                    dy = _touchNav.TargetTileY - _player.Y;
                    if (dx * dx + dy * dy < 0.25f) { dx = 0f; dy = 0f; }
                }
#endif
                float px = _player.X, py = _player.Y;
                string transBiome, transMsg;
                if (_boat.UpdateNavigation(dt, dx, dy, _world, _story, ref px, ref py, out transBiome, out transMsg))
                {
                    _player.X = px;
                    _player.Y = py;
                    if (!string.IsNullOrEmpty(transBiome))
                    {
                        _world.CurrentBiome = transBiome;
                        _story.RecordBiomeVisited(transBiome);
                        _ambient.TriggerSceneFadeIn();
                        UpdateCamera(0f, true);
                        EvaluateQuestsAndSave();
                    }
                    if (!string.IsNullOrEmpty(transMsg)) _statusBannerText = transMsg;
                }
                return;
            }

            bool sprint = _pressedKeys.Contains(Keys.ShiftKey);
            _movement.UpdateMovement(_player, dx, dy, sprint, dt, IsPositionBlocked);
            _anim.Update(dt, _movement.CurrentSpeed, _player.MoveSpeed, _player.Facing);

            if (_movement.CurrentSpeed > 0.1f)
                CheckPortalTransition();
        }

        private bool IsWallOrBuildingObstacle(int tx, int ty)
        {
            if (_modular.IsTileBlocked(_world.CurrentBiome, tx, ty)) return true;
            if (_house.BlocksTile(_world.CurrentBiome, tx, ty)) return true;
            List<BuildingObject> bList;
            if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
            {
                for (int i = 0; i < bList.Count; i++)
                {
                    BuildingObject b = bList[i];
                    if (tx >= b.TileX && tx < b.TileX + b.WidthTiles && ty >= b.TileY + 1 && ty < b.TileY + b.HeightTiles)
                        return true;
                }
            }
            return false;
        }

        private void HandleFallingTreeImpactGround(FallingTreeAnimation ft)
        {
            _audio.Play("Tools/tree_fall.wav", AudioCategory.Sfx, 0.94f, 0.05f, 0f, 80);
            if (!string.IsNullOrEmpty(ft.DropItemId) && ft.DropCount > 0)
                _groundItems.SpawnResourceDrop(_world.CurrentBiome, ft.TileX, ft.TileY, ft.DropItemId, ft.DropCount, _world, _resources, _modular, _placed, -0.35f, 0.15f);
            _groundItems.SpawnResourceDrop(_world.CurrentBiome, ft.TileX, ft.TileY, "cipo", 1, _world, _resources, _modular, _placed, 0.35f, -0.2f);

            string spWood = "madeira_ipe_amarelo";
            switch (ft.Species)
            {
                case TreeSpecies.IpeAmarelo: spWood = "madeira_ipe_amarelo"; break;
                case TreeSpecies.IpeRoxo: spWood = "madeira_ipe_roxo"; break;
                case TreeSpecies.Mangueira: spWood = "madeira_mangueira"; break;
                case TreeSpecies.Jabuticabeira: spWood = "madeira_jabuticabeira"; break;
                case TreeSpecies.Coqueiro:
                    spWood = "madeira_coqueiro";
                    _groundItems.SpawnResourceDrop(_world.CurrentBiome, ft.TileX, ft.TileY, "palha", 2, _world, _resources, _modular, _placed, 0.45f, 0.35f);
                    break;
            }
            _groundItems.SpawnResourceDrop(_world.CurrentBiome, ft.TileX, ft.TileY, spWood, 3, _world, _resources, _modular, _placed, 0.25f, 0.3f);
            if (!string.IsNullOrEmpty(ft.BonusDropItemId) && ft.BonusDropCount > 0)
                _groundItems.SpawnResourceDrop(_world.CurrentBiome, ft.TileX, ft.TileY, ft.BonusDropItemId, ft.BonusDropCount, _world, _resources, _modular, _placed, -0.3f, -0.3f);

            _story.NotifyCollectedResource();
            AwardXP(SkillType.Carpintaria, 32, "Derrubar árvore de " + ResourceSystem.GetSpeciesDisplayName(ft.Species));
            AddFloatingText("Madeira derrubada!", ft.TileX, ft.TileY, Color.BurlyWood);
        }

        private bool IsPositionBlocked(float px, float py)
        {
            int tx = (int)Math.Round(px);
            int ty = (int)Math.Round(py);

            if (_world.IsTileBlocked(_world.CurrentBiome, tx, ty))
                return true;
            if (_placed.IsTileBlockedByPlaced(_world.CurrentBiome, tx, ty))
                return true;
            if (_house.BlocksTile(_world.CurrentBiome, tx, ty))
                return true;
            if (_modular.IsTileBlocked(_world.CurrentBiome, tx, ty))
                return true;

            if (_world.CurrentBiome == "Mina")
            {
                if (_mining.GetMineNodeAt(tx, ty) != null)
                    return true;
            }
            else
            {
                ResourceNode rn = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
                if (rn != null && rn.NodeType != ResourceNodeType.SeaShell)
                    return true;
            }
            return false;
        }

        private void CheckPortalTransition()
        {
            int tx = _player.GetTileX();
            int ty = _player.GetTileY();
            PortalInfo portal = _world.GetPortalAt(_world.CurrentBiome, tx, ty);
            if (portal != null)
            {
                // Entrada da Montanha bloqueada por uma grande rocha até futura liberação!
                if (portal.TargetBiome == "Montanha" && (_story.Progress == null || !_story.Progress.MountainEntranceUnblocked))
                {
                    _statusBannerText = "Uma grande rocha bloqueia completamente a passagem para a Montanha.";
                    AddFloatingText("Passagem Bloqueada!", _player.X, _player.Y - 0.8f, Color.OrangeRed);
                    return;
                }
                // Entrada da Mina bloqueada por pedra gigante até futura missão de remoção!
                if (portal.TargetBiome == "Mina" && (_story.Progress == null || !_story.Progress.MineEntranceUnblocked))
                {
                    _statusBannerText = "Uma pedra gigante bloqueia completamente a entrada da mina! (Futura missão de remoção.)";
                    AddFloatingText("Entrada Bloqueada!", _player.X, _player.Y - 0.8f, Color.OrangeRed);
                    return;
                }
                string prevBiome = _world.CurrentBiome;
                _world.CurrentBiome = portal.TargetBiome;
                _story.RecordBiomeVisited(_world.CurrentBiome);
                string regTitle, regDesc;
                bool newReg = _quests.RecordRegionVisited(_world.CurrentBiome, out regTitle, out regDesc);
                _player.X = portal.TargetX;
                _player.Y = portal.TargetY;
                if (_world.CurrentBiome == "Mina")
                {
                    _mining.GenerateFloor(1);
                    _quests.RecordMineFloor(1);
                }
                string jagWarn;
                if (_wildlife.TryTriggerRareJaguarEvent(_world.CurrentBiome, GetCurrentTotalDay(), _player.X, _player.Y, out jagWarn))
                {
                    _audio.Play("Animals/onca_roar.wav", AudioCategory.Animal, 0.90f, 0.05f, 0f, 200);
                    AddFloatingText("⚠ ONÇA-PINTADA NA MATA!", _player.X, _player.Y - 1.0f, Color.OrangeRed);
                    _statusBannerText = jagWarn;
                }
                if (_world.IsInteriorBiome(prevBiome) || _world.IsInteriorBiome(portal.TargetBiome))
                    _audio.Play(_world.IsInteriorBiome(portal.TargetBiome) ? "NPCs/door_open.wav" : "NPCs/door_close.wav", AudioCategory.Sfx, 0.78f, 0.05f, 0f, 150);
                UpdateCamera(0f, true);
                _ambient.TriggerSceneFadeIn();

                // MOMENTO 2 — Recuperação do nome na primeira entrada em Vila Yacanto!
                if (_world.CurrentBiome == "Vila" && _story.Progress != null && !_story.Progress.nome_recuperado_na_vila)
                {
                    _touchNav.Cancel();
                    _intro.StartVillageNameRecoveryThoughts(_player, _story, _audio, _settings);
                    return;
                }

                if (newReg)
                {
                    PlaySound("coin_chime.wav");
                    AddFloatingText("REGIÃO DESCOBERTA: " + regTitle, _player.X, _player.Y - 0.8f, Color.Gold);
                    _statusBannerText = string.Format("Nova região descoberta — {0}: {1}", regTitle, regDesc);
                    EvaluateQuestsAndSave();
                }
                else
                {
                    _statusBannerText = "Você entrou em: " + _world.GetBiomeDisplayName();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Tab)
            {
                OnKeyDown(new KeyEventArgs(Keys.Tab));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private CheatExecutionContext BuildCheatContext()
        {
            return new CheatExecutionContext
            {
                Player = _player,
                Inventory = _inventory,
                Crafting = _crafting,
                Skills = _skills,
                FishCatalog = _fishCatalog,
                Magic = _magic,
                Story = _story,
                EndDayAndSaveCallback = () =>
                {
                    _cheats.CloseConsole();
                    BeginEndOfDayClosingSequence();
                }
            };
        }

        private bool IsTypingInAnyOtherTextField()
        {
            return _charCreation.IsOpen
                || _isRenamingAnimal
                || (_mainPanel.IsOpen && _mainPanel.IsRenamingAnimalInTab)
                || _craftUi.IsTypingSecretCode
                || (_manual != null && _manual.IsOpen)
                || _cheats.IsConsoleOpen
                || _cheats.IsGodInventoryOpen;
        }

        private void ExecuteCheatCommandAndNotify(string rawCmd)
        {
            CheatCommandResult res = _cheats.ExecuteCommand(rawCmd, BuildCheatContext());
            if (res.Success)
            {
                PlaySound("coin_chime.wav");
                _statusBannerText = res.Message;
                AddFloatingText(res.Message, _player.X, _player.Y - 0.8f, Color.Gold);
                if (!res.ExecutedEndOfDay)
                    SaveCurrentGame();
                if (res.ToggledGodInventory && _cheats.IsGodInventoryOpen)
                    _cheats.CloseConsole();
            }
            else
            {
                PlaySound("menu_click.wav");
                _statusBannerText = res.Message;
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (_cheats.IsConsoleOpen)
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    ExecuteCheatCommandAndNotify(_cheats.ConsoleInput);
                    _cheats.ConsoleInput = "";
                }
                else if (e.KeyChar != (char)Keys.Escape)
                {
                    _cheats.AppendConsoleChar(e.KeyChar);
                }
                e.Handled = true;
                Invalidate();
                return;
            }
            if (_cheats.IsGodInventoryOpen)
            {
                if (e.KeyChar != (char)Keys.Escape && e.KeyChar != (char)Keys.Enter)
                    _cheats.AppendGodSearchChar(e.KeyChar);
                e.Handled = true;
                Invalidate();
                return;
            }
            if (_manual != null && _manual.IsOpen)
            {
                _manual.HandleKeyPress(e.KeyChar);
                Invalidate();
                return;
            }
            if (_charCreation.IsOpen)
            {
                _charCreation.HandleKeyPress(e.KeyChar);
                e.Handled = true;
                Invalidate();
                return;
            }
            if (_mainPanel.IsOpen && _mainPanel.IsRenamingAnimalInTab)
            {
                if (e.KeyChar == (char)Keys.Back)
                {
                    if (_mainPanel.AnimalRenameBuffer.Length > 0)
                        _mainPanel.AnimalRenameBuffer = _mainPanel.AnimalRenameBuffer.Substring(0, _mainPanel.AnimalRenameBuffer.Length - 1);
                }
                else if (e.KeyChar == (char)Keys.Enter)
                {
                    if (_mainPanel.SelectedAnimalIndex >= 0 && _mainPanel.SelectedAnimalIndex < _animals.Animals.Count)
                    {
                        AnimalData targetA = _animals.Animals[_mainPanel.SelectedAnimalIndex];
                        _animals.RenameAnimal(targetA, _mainPanel.AnimalRenameBuffer);
                        _statusBannerText = "Animal renomeado para: " + targetA.GetDisplayName();
                    }
                    _mainPanel.IsRenamingAnimalInTab = false;
                }
                else if (!char.IsControl(e.KeyChar) && _mainPanel.AnimalRenameBuffer.Length < 18)
                {
                    _mainPanel.AnimalRenameBuffer += e.KeyChar;
                }
                e.Handled = true;
                return;
            }
            if (_craftUi.IsTypingSecretCode)
            {
                if (e.KeyChar == (char)Keys.Back)
                {
                    if (_craftUi.SecretCodeBuffer.Length > 0)
                        _craftUi.SecretCodeBuffer = _craftUi.SecretCodeBuffer.Substring(0, _craftUi.SecretCodeBuffer.Length - 1);
                }
                else if (e.KeyChar == (char)Keys.Enter)
                {
                    string cMsg;
                    if (_craftUi.ConfirmSecretCode(_skills, _inventory, out cMsg))
                    {
                        PlaySound("coin_chime.wav");
                        AddFloatingText("LIBERAÇÃO TOTAL (19048819)!", _player.X, _player.Y - 0.8f, Color.Gold);
                    }
                    _statusBannerText = cMsg;
                }
                else if (!char.IsControl(e.KeyChar) && _craftUi.SecretCodeBuffer.Length < 16)
                {
                    _craftUi.SecretCodeBuffer += e.KeyChar;
                }
                e.Handled = true;
                return;
            }
            if (_isRenamingAnimal && _selectedAnimalModal != null)
            {
                if (e.KeyChar == (char)Keys.Back)
                {
                    if (_renameBuffer.Length > 0) _renameBuffer = _renameBuffer.Substring(0, _renameBuffer.Length - 1);
                }
                else if (e.KeyChar == (char)Keys.Enter)
                {
                    _animals.RenameAnimal(_selectedAnimalModal, _renameBuffer);
                    _isRenamingAnimal = false;
                    _statusBannerText = "Animal renomeado para: " + _selectedAnimalModal.GetDisplayName();
                }
                else if (!char.IsControl(e.KeyChar) && _renameBuffer.Length < 18)
                {
                    _renameBuffer += e.KeyChar;
                }
                e.Handled = true;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_cheats.IsConsoleOpen)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    _cheats.CloseConsole();
                    Invalidate();
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    ExecuteCheatCommandAndNotify(_cheats.ConsoleInput);
                    _cheats.ConsoleInput = "";
                    Invalidate();
                }
                e.Handled = true;
                e.SuppressKeyPress = (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter);
                return;
            }
            if (_cheats.IsGodInventoryOpen)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    _cheats.IsGodInventoryOpen = false;
                    Invalidate();
                }
                e.Handled = true;
                return;
            }
            if (_isRenamingAnimal)
            {
                if (e.KeyCode == Keys.Escape) _isRenamingAnimal = false;
                return;
            }
            if (_mainPanel.IsOpen && _mainPanel.IsRenamingAnimalInTab)
            {
                if (e.KeyCode == Keys.Escape) _mainPanel.IsRenamingAnimalInTab = false;
                return;
            }
            if (_craftUi.IsTypingSecretCode)
            {
                if (e.KeyCode == Keys.Escape) _craftUi.IsTypingSecretCode = false;
                return;
            }
            _pressedKeys.Add(e.KeyCode);

            if (_introVideo.IsPlaying)
            {
                if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                    _introVideo.Skip();
                return;
            }
            if (_deathRespawn.IsActive)
            {
                if (_deathRespawn.Phase == DeathRespawnPhase.RescueDialogue && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.E))
                {
                    if (_deathRespawn.AdvanceDialogue(_npcs))
                        SaveCurrentGame();
                }
                return;
            }

            if (_intro.IsActive)
            {
                if (_intro.Phase == IntroPhase.NameChoice)
                {
                    if (e.KeyCode == Keys.D1) _intro.ChooseNameResponse(true);
                    else if (e.KeyCode == Keys.D2) _intro.ChooseNameResponse(false);
                }
                else if (e.KeyCode == Keys.S && _intro.CanSkip)
                {
                    _intro.SkipIfAllowed();
                    SaveCurrentGame();
                }
                else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.E || e.KeyCode == Keys.Enter)
                {
                    bool wasAct = _intro.IsActive;
                    _intro.AdvanceInput();
                    if (wasAct && !_intro.IsActive) SaveCurrentGame();
                }
                return;
            }

            if (_charCreation.IsOpen)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (_charCreation.TryConfirm() == CharCreationAction.Confirmed)
                        StartNewGame();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _charCreation.IsOpen = false;
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                return;
            }

            if (_charSelect.IsOpen)
            {
                if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D6)
                {
                    _charSelect.SelectedIndex = (int)(e.KeyCode - Keys.D1);
                    PlaySound("menu_click.wav");
                }
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) { _charSelect.SelectedIndex = (_charSelect.SelectedIndex + 1) % 6; PlaySound("menu_click.wav"); }
                else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) { _charSelect.SelectedIndex = (_charSelect.SelectedIndex + 5) % 6; PlaySound("menu_click.wav"); }
                else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S || e.KeyCode == Keys.Up || e.KeyCode == Keys.W) { _charSelect.SelectedIndex = (_charSelect.SelectedIndex + 3) % 6; PlaySound("menu_click.wav"); }
                else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                {
                    _charSelect.IsOpen = false;
                    StartNewGame();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _charSelect.IsOpen = false;
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                return;
            }

            if (_mainMenu.IsOpen)
            {
                if (e.KeyCode == Keys.Enter && _mainMenu.CurrentScreen == MainMenuScreen.Home)
                {
                    _mainMenu.IsOpen = false;
                    _charCreation.Open("Lanita");
                    PlaySound("menu_click.wav");
                }
                else if (e.KeyCode == Keys.Escape && _mainMenu.CurrentScreen != MainMenuScreen.Home)
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                if (_mainPanel.IsOpen) { _mainPanel.Close(); PlaySound("menu_click.wav"); return; }
                if (_modular.IsBuildModeActive) { _modular.IsBuildModeActive = false; _statusBannerText = "Modo Construção Modular encerrado."; return; }
                if (_house.IsInPlacementMode) { _house.IsInPlacementMode = false; _statusBannerText = "Construção cancelada."; return; }
                if (_fishing.IsActive) { _fishing.Cancel(); return; }
                if (_showInventoryModal || _showFishCatalogModal || _showShopModal || _showForgeModal || _showHelpModal
                    || _showCraftingModal || _showConstructionModal || _showSkillsModal || _activeContainerModal != null
                    || _selectedAnimalModal != null || _activeDialogueNpc != null)
                {
                    _showInventoryModal = false;
                    _showFishCatalogModal = false;
                    _showShopModal = false;
                    _showForgeModal = false;
                    _showHelpModal = false;
                    _showCraftingModal = false;
                    _showConstructionModal = false;
                    _showSkillsModal = false;
                    _activeContainerModal = null;
                    _selectedAnimalModal = null;
                    CloseActiveDialogue();
                    return;
                }
                if (_pauseMenu.IsOpen) _pauseMenu.Close();
                else _pauseMenu.Open();
                PlaySound("menu_click.wav");
                return;
            }

            if (_pauseMenu.IsOpen) return;

            if (e.KeyCode == Keys.Tab)
            {
                _mainPanel.Toggle(BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }

            // Hotbar selection 1..9
            if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D9)
            {
                _inventory.SelectedHotbarIndex = (int)(e.KeyCode - Keys.D1);
                InventorySlot sl = _inventory.GetSelectedSlot();
                ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                _statusBannerText = def != null
                    ? string.Format("Equipado [{0}]: {1} — {2}", _inventory.SelectedHotbarIndex + 1, def.Name, def.Description)
                    : string.Format("Slot [{0}] vazio.", _inventory.SelectedHotbarIndex + 1);
                return;
            }

            if (e.KeyCode == Keys.Z || e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0)
            {
                _zoom.ResetToDefault();
                _statusBannerText = "Zoom da câmera restaurado para o padrão (1,0x).";
                return;
            }

            if (e.KeyCode == Keys.T && !IsTypingInAnyOtherTextField())
            {
                _pressedKeys.Clear();
                _cheats.OpenConsole();
                PlaySound("menu_click.wav");
                e.Handled = true;
                e.SuppressKeyPress = true;
                Invalidate();
                return;
            }
            if (e.KeyCode == Keys.K)
            {
                _time.CycleSeasonForPreview();
                _statusBannerText = string.Format("Estação alterada para: {0} ({1})", _time.GetSeasonName(), _time.GetWeatherName());
                return;
            }
            if (e.KeyCode == Keys.P)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Colecoes) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Colecoes, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.I)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Inventario) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Inventario, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.M)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Mapa) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Mapa, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.J)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Missoes) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Missoes, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.H || e.KeyCode == Keys.F1)
            {
                _showHelpModal = !_showHelpModal;
                return;
            }
            if (e.KeyCode == Keys.L)
            {
                _showShopModal = !_showShopModal;
                _showForgeModal = false;
                return;
            }
            if (e.KeyCode == Keys.F)
            {
                _showForgeModal = !_showForgeModal;
                _showShopModal = false;
                return;
            }
            if (e.KeyCode == Keys.C)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Crafting) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Crafting, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.N)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Habilidades) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Habilidades, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.F8 || e.KeyCode == Keys.F7)
                return;
            if (e.KeyCode == Keys.G)
            {
                InventorySlot held = _inventory.GetSelectedSlot();
                int calledCnt; string callMsg;
                if (_animals.CallDomesticatedAnimals(_world.CurrentBiome, _player.X, _player.Y, held != null ? held.ItemId : "", out calledCnt, out callMsg))
                {
                    _audio.Play("Animals/animal_call.wav", AudioCategory.Animal, 0.80f, 0.08f, 0f, 150);
                    AddFloatingText("Chamando animais!", _player.X, _player.Y - 0.7f, Color.LightGreen);
                }
                _statusBannerText = callMsg;
                return;
            }
            if (e.KeyCode == Keys.B)
            {
                _modular.IsBuildModeActive = !_modular.IsBuildModeActive;
                if (_modular.IsBuildModeActive)
                {
                    int tx, ty;
                    _player.GetTargetTile(out tx, out ty);
                    _modular.CursorTileX = tx;
                    _modular.CursorTileY = ty;
                    InventorySlot sel = _inventory.GetSelectedSlot();
                    if (!sel.IsEmpty() && ModularBuildingSystem.IsModularPieceItem(sel.ItemId))
                        _modular.SelectedPieceItemId = sel.ItemId;
                }
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.Q)
            {
                int curIdx = Array.IndexOf(ModularBuildingSystem.AllModularItemIds, _modular.SelectedPieceItemId);
                int nextIdx = (curIdx + 1) % ModularBuildingSystem.AllModularItemIds.Length;
                _modular.SelectedPieceItemId = ModularBuildingSystem.AllModularItemIds[nextIdx];
                ItemDefinition pDef = _inventory.GetItemDef(_modular.SelectedPieceItemId);
                _statusBannerText = "Peça modular selecionada: " + (pDef != null ? pDef.Name : _modular.SelectedPieceItemId);
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.V)
            {
                if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Construcao) _mainPanel.Close();
                else _mainPanel.Open(MainPanelTab.Construcao, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }
            if (e.KeyCode == Keys.R)
            {
                _placeRotation = (_placeRotation + 1) % 4;
                _house.PreviewRotation = _placeRotation;
                _statusBannerText = "Rotação da estrutura: " + (_placeRotation * 90) + "°";
                return;
            }
            if (e.KeyCode == Keys.X)
            {
                if (_modular.IsBuildModeActive)
                {
                    string rMsg;
                    if (_modular.RemoveTopPlayerPieceAt(_world.CurrentBiome, _modular.CursorTileX, _modular.CursorTileY, _inventory, out rMsg))
                    {
                        PlaySound("wood_chop.wav");
                        AddFloatingText("Peça Removida!", _modular.CursorTileX, _modular.CursorTileY, Color.Khaki);
                    }
                    _statusBannerText = rMsg;
                    return;
                }
                int utx, uty;
                _player.GetTargetTile(out utx, out uty);
                if (_world.CurrentBiome == "Fazenda" && _farming.UntillTile(utx, uty))
                {
                    AddFloatingText("Terra Desfeita", utx, uty, Color.LightGreen);
                    PlaySound("hoe_till.wav");
                }
                return;
            }
            if (e.KeyCode == Keys.F5)
            {
                SaveCurrentGame();
                AddFloatingText("Jogo Salvo!", _player.X, _player.Y - 0.5f, Color.LightGreen);
                PlaySound("coin_chime.wav");
                return;
            }
            if (e.KeyCode == Keys.F9)
            {
                LoadSavedGame(_activeSaveSlot);
                return;
            }

            if (_iaraTemple.IsIntroActive)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.E || e.KeyCode == Keys.Enter)
                {
                    bool finished = _iaraTemple.AdvanceIntroStep(_story);
                    PlaySound("iara_chime.wav");
                    if (finished)
                    {
                        _statusBannerText = "Missão desbloqueada: O Segredo dos Dez Altares! Examine os 10 altares do templo.";
                        EvaluateQuestsAndSave();
                        SaveCurrentGame();
                    }
                }
                return;
            }
            if (_caipora.IsCinematicActive)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.E || e.KeyCode == Keys.Enter)
                {
                    bool finished = _caipora.AdvanceStep();
                    PlaySound("caipora_magic.wav");
                    if (finished) { SyncRestoredWorldVisuals(); SaveCurrentGame(); }
                }
                return;
            }
            if (_activeAltarModal != null)
            {
                if (e.KeyCode == Keys.Escape) { _activeAltarModal = null; PlaySound("menu_click.wav"); }
                return;
            }
            if (_showGiftModal)
            {
                if (e.KeyCode == Keys.Escape) { _showGiftModal = false; PlaySound("menu_click.wav"); }
                return;
            }
            if (_activeDialogueNpc != null && _waitingForSocialOption && _activeSocialNode != null)
            {
                int optIdx = -1;
                if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) optIdx = 0;
                else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) optIdx = 1;
                else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3) optIdx = 2;
                if (optIdx >= 0)
                {
                    ApplySocialOptionChoice(optIdx);
                    return;
                }
                if (e.KeyCode == Keys.Escape) { CloseActiveDialogue(); PlaySound("menu_click.wav"); return; }
            }
            if (_activeDialogueNpc != null)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.E || e.KeyCode == Keys.Enter)
                {
                    if (!AmazonianDialogueBox.IsTextFullyRevealed(_activeDialogueText))
                    {
                        AmazonianDialogueBox.CompleteTextRevealImmediately(_activeDialogueText);
                        return;
                    }
                    NPCData npc = _activeDialogueNpc;
                    CloseActiveDialogue();
                    if (npc.OpensShop) _showShopModal = true;
                    else if (npc.OpensBlacksmith) _showForgeModal = true;
                }
                return;
            }

            if (_mainPanel.IsOpen) return;

            if (e.KeyCode == Keys.Space)
            {
                if (_fishing.IsActive)
                {
                    HandleFishingAction();
                    return;
                }
                UseSelectedToolOrItem();
            }
            else if (e.KeyCode == Keys.E)
            {
                InteractWithWorld();
            }
            else if (e.KeyCode == Keys.G)
            {
                TryCastActiveMagicPower();
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            _pressedKeys.Remove(e.KeyCode);
            if (e.KeyCode == Keys.Space && _bow.IsDrawingBow)
            {
                ReleaseBowAndFireArrow();
            }
        }

        private void ReleaseBowAndFireArrow()
        {
            string bMsg;
            ArrowProjectile proj = _bow.ReleaseBowAndShoot(_world.CurrentBiome, _player.X, _player.Y, _mouseWorldX, _mouseWorldY, _inventory, out bMsg);
            if (!string.IsNullOrEmpty(bMsg)) _statusBannerText = bMsg;
            if (proj != null)
            {
                _player.FaceTowardTile((int)Math.Round(_mouseWorldX), (int)Math.Round(_mouseWorldY));
                _player.ToolSwingTimer = 0.22f;
                _audio.Play("Tools/bow_shoot.wav", AudioCategory.Sfx, 0.90f, 0.06f, 0f, 60);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_mainMenu.IsOpen)
            {
                _mainMenu.UpdateMouseHover(e.Location, ClientSize.Width, ClientSize.Height);
                Invalidate();
                return;
            }
            if (_draggingSlotIndex >= 0)
            {
                _dragMousePos = e.Location;
                Invalidate();
                return;
            }
            if (e.Y < ViewHeight && !_mainMenu.IsOpen && !_charSelect.IsOpen && !_charCreation.IsOpen && !_pauseMenu.IsOpen && !_intro.IsActive)
            {
                float z = Math.Max(0.4f, _zoom.CurrentZoom);
                float wx = _camX + e.X / z;
                float wy = _camY + e.Y / z;
                _mouseWorldX = wx / WorldManager.TileSize;
                _mouseWorldY = wy / WorldManager.TileSize;
                _player.UpdateMouseTarget(wx, wy, WorldManager.TileSize, IsWallOrBuildingObstacle);
                if (_bow.IsDrawingBow)
                {
                    _bow.UpdateAimDirection(_player.X, _player.Y, _mouseWorldX, _mouseWorldY);
                    _player.FaceTowardTile((int)Math.Round(_mouseWorldX), (int)Math.Round(_mouseWorldY));
                }
                if (_admin.IsActive)
                {
                    _admin.CursorTileX = _player.MouseTargetTileX;
                    _admin.CursorTileY = _player.MouseTargetTileY;
                    if (_admin.IsRemovalToolActive || _admin.IsDemolishHouseToolActive)
                    {
                        string hLbl, hGrp;
                        bool hSpec;
                        _admin.InspectObjectAt(_world.CurrentBiome, _player.MouseTargetTileX, _player.MouseTargetTileY, _world, _resources, _modular, _placed, out hLbl, out hGrp, out hSpec);
                    }
                }

                if (_modular.IsBuildModeActive)
                {
                    _modular.CursorTileX = _player.MouseTargetTileX;
                    _modular.CursorTileY = _player.MouseTargetTileY;
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_bow.IsDrawingBow && e.Button == MouseButtons.Left)
            {
                ReleaseBowAndFireArrow();
            }
            if (_draggingSlotIndex >= 0 && _dragSourceKind > 0)
            {
                int targetInvSlot = GetSlotIndexAtScreenPoint(e.Location);
                int targetContSlot = (_activeContainerModal != null) ? _craftUi.GetContainerSlotAtPoint(e.Location, ClientSize.Width, ClientSize.Height) : -1;
                int targetBinSlot = _showShippingBinModal ? _craftUi.GetShippingBinSlotAtPoint(e.Location, ClientSize.Width, ClientSize.Height) : -1;
                string moveMsg = "";
                bool handled = false;

                if (_dragSourceKind == 1) // Dragging from Backpack / Hotbar
                {
                    if (targetBinSlot >= 0)
                    {
                        handled = _shipping.DepositFromInventorySlot(_inventory, _draggingSlotIndex, targetBinSlot, out moveMsg);
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                    else if (targetContSlot >= 0 && _activeContainerModal != null)
                    {
                        handled = _placed.TransferInventorySlotToContainerSlot(_activeContainerModal, _inventory, _draggingSlotIndex, targetContSlot, out moveMsg);
                        if (handled) { _quests.RecordContainerAction("deposited"); EvaluateQuestsAndSave(); }
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                    else if (targetInvSlot >= 0 && targetInvSlot != _draggingSlotIndex)
                    {
                        handled = _inventory.MoveOrSwapOrStackSlots(_draggingSlotIndex, targetInvSlot);
                        if (handled)
                        {
                            _mainPanel.SelectedInventorySlot = targetInvSlot;
                            if (targetInvSlot < InventorySystem.HotbarSize)
                                _inventory.SelectedHotbarIndex = targetInvSlot;
                            _statusBannerText = string.Format("Item movido para o espaço {0} da mochila.", targetInvSlot + 1);
                            SaveCurrentGame();
                        }
                    }
                    else if (targetInvSlot < 0 && !_showInventoryModal && !_mainPanel.IsOpen && _activeContainerModal == null && !_showShippingBinModal)
                    {
                        // Dropped directly onto the world ground!
                        float z = Math.Max(0.4f, _zoom.CurrentZoom);
                        float dropWX = (_camX + e.X / z) / WorldManager.TileSize;
                        float dropWY = (_camY + e.Y / z) / WorldManager.TileSize;
                        WorldGroundItem dropped = _groundItems.TryDropSlotToGround(_world.CurrentBiome, dropWX, dropWY, _inventory.Slots[_draggingSlotIndex], _world, _resources, _modular, _placed, out moveMsg);
                        handled = (dropped != null);
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                }
                else if (_dragSourceKind == 2 && _activeContainerModal != null) // Dragging from Container
                {
                    if (targetInvSlot >= 0)
                    {
                        handled = _placed.TransferContainerSlotToInventorySlot(_activeContainerModal, _inventory, _draggingSlotIndex, targetInvSlot, out moveMsg);
                        if (handled) { _quests.RecordContainerAction("withdrawn"); EvaluateQuestsAndSave(); }
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                    else if (targetContSlot >= 0 && targetContSlot != _draggingSlotIndex)
                    {
                        handled = _placed.MoveBetweenContainers(_activeContainerModal, _draggingSlotIndex, _activeContainerModal, targetContSlot, _inventory, out moveMsg);
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                    else if (targetContSlot < 0 && targetInvSlot < 0)
                    {
                        // Soltou fora de um slot válido -> retorna o item à posição original com segurança!
                        handled = false;
                    }
                }
                else if (_dragSourceKind == 3 && _showShippingBinModal) // Dragging from Shipping Bin
                {
                    if (targetInvSlot >= 0)
                    {
                        handled = _shipping.WithdrawToInventorySlot(_inventory, _draggingSlotIndex, targetInvSlot, out moveMsg);
                        if (!string.IsNullOrEmpty(moveMsg)) _statusBannerText = moveMsg;
                    }
                    else if (targetBinSlot >= 0 && targetBinSlot != _draggingSlotIndex)
                    {
                        handled = _shipping.MoveOrSwapOrStackBinSlots(_inventory, _draggingSlotIndex, targetBinSlot);
                        if (handled) _statusBannerText = "Item reorganizado na Caixa de Remessas.";
                    }
                }

                if (handled) PlaySound("menu_click.wav");
                _draggingSlotIndex = -1;
                _dragSourceKind = 0;
                Invalidate();
            }
        }

        private Rectangle GetBackpackModalSlotRect(int slotIndex)
        {
            int mx = (ClientSize.Width - 580) / 2;
            int my = (ClientSize.Height - 440) / 2;
            int col = slotIndex % 5;
            int row = slotIndex / 5;
            return new Rectangle(mx + 38 + col * 102, my + 62 + row * 78, 88, 70);
        }

        public Rectangle GetHotbarSlotRect(int slotIndex)
        {
#if ANDROID
            Rectangle dock = GetBottomToolbarDockRect();
            int usableH = dock.Height - _safeBottom;
            int padX = Math.Max(8, Math.Max(_safeLeft, _safeRight));
            int usableW = Math.Max(200, ViewWidth - padX * 2);
            int gap = 6;
            int count = InventorySystem.HotbarSize;
            // Distribuição uniforme ocupando toda a largura útil da faixa inferior sem cortar nenhum slot!
            int slotSize = Math.Min(usableH - 14, Math.Max(44, (usableW - gap * (count - 1)) / count));
            int stride = slotSize + gap;
            int totalBarWidth = count * stride - gap;
            int startX = padX + Math.Max(0, (usableW - totalBarWidth) / 2) - _hotbarScrollOffset;
            int hotbarY = dock.Top + Math.Max(6, (usableH - slotSize) / 2);
            return new Rectangle(startX + slotIndex * stride, hotbarY, slotSize, slotSize);
#else
            int hotbarY = ViewHeight - 58;
            int totalBarWidth = InventorySystem.HotbarSize * 50;
            int startX = (ViewWidth - totalBarWidth) / 2;
            return new Rectangle(startX + slotIndex * 50, hotbarY, 46, 46);
#endif
        }

        private ManualContext BuildManualContext()
        {
            bool isAndroid = false;
#if ANDROID
            isAndroid = true;
#endif
            return new ManualContext
            {
                Story = _story,
                Inventory = _inventory,
                Crafting = _crafting,
                GetSprite = GetSprite,
                IsAndroidPlatform = isAndroid
            };
        }

        private int GetSlotIndexAtScreenPoint(Point pt)
        {
            if (_mainPanel.IsOpen && _mainPanel.ActiveTab == MainPanelTab.Inventario)
            {
                int mpSlot = _mainPanel.GetInventorySlotAtPoint(pt, ClientSize.Width, ClientSize.Height);
                if (mpSlot >= 0) return mpSlot;
            }
            if (_showInventoryModal && !_inventoryFishFilter)
            {
                for (int i = 0; i < InventorySystem.TotalSlots; i++)
                    if (GetBackpackModalSlotRect(i).Contains(pt)) return i;
            }
            for (int i = 0; i < InventorySystem.HotbarSize; i++)
                if (GetHotbarSlotRect(i).Contains(pt)) return i;
            return -1;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_manual != null && _manual.IsOpen)
            {
                _manual.HandleScroll(e.Delta);
                Invalidate();
                return;
            }
            if (_mainMenu.IsOpen || _charSelect.IsOpen || _pauseMenu.IsOpen || _intro.IsActive)
                return;

            // When the Main Panel (or another modal) is open, mouse wheel scrolls inside the active tab without changing hotbar slots!
            if (_mainPanel.IsOpen)
            {
                _mainPanel.HandleMouseWheel(e.Delta, BuildMainPanelContext());
                Invalidate();
                return;
            }
            if (_showInventoryModal || _showFishCatalogModal || _showShopModal || _showForgeModal || _showHelpModal
                || _showCraftingModal || _showConstructionModal || _showSkillsModal || _activeContainerModal != null
                || _selectedAnimalModal != null || _activeDialogueNpc != null)
            {
                return;
            }

            // Mouse wheel NEVER alters zoom! During gameplay it cycles through the 10 hotbar slots continuously:
            // Scroll Up (e.Delta > 0) -> Next Slot; Scroll Down (e.Delta < 0) -> Previous Slot
            if (e.Delta != 0)
            {
                _inventory.CycleHotbarSlot(e.Delta > 0 ? 1 : -1);
                InventorySlot sl = _inventory.GetSelectedSlot();
                ItemDefinition def = !sl.IsEmpty() ? _inventory.GetItemDef(sl.ItemId) : null;
                _statusBannerText = def != null
                    ? string.Format("Equipado [{0}]: {1} — {2}", _inventory.SelectedHotbarIndex + 1, def.Name, def.Description)
                    : string.Format("Slot [{0}] vazio.", _inventory.SelectedHotbarIndex + 1);
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (_introVideo.IsPlaying) return;
            if (_deathRespawn.IsActive)
            {
                if (_deathRespawn.Phase == DeathRespawnPhase.RescueDialogue)
                {
                    if (_deathRespawn.AdvanceDialogue(_npcs))
                        SaveCurrentGame();
                }
                return;
            }

            if (_intro.IsActive)
            {
                bool wasAct = _intro.IsActive;
                _intro.HandleClick(e.Location, ClientSize.Width, ClientSize.Height);
                if (wasAct && !_intro.IsActive) SaveCurrentGame();
                return;
            }

            if (_charCreation.IsOpen)
            {
                CharCreationAction ccAct = _charCreation.HandleClick(e.Location, ClientSize.Width, ClientSize.Height);
                PlaySound("menu_click.wav");
                if (ccAct == CharCreationAction.BackToMainMenu)
                {
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                else if (ccAct == CharCreationAction.Confirmed)
                {
                    StartNewGame();
                }
                return;
            }

            if (_charSelect.IsOpen)
            {
                CharSelectAction cAct = _charSelect.HandleClick(e.Location, ClientSize.Width, ClientSize.Height);
                PlaySound("menu_click.wav");
                if (cAct == CharSelectAction.BackToMainMenu)
                {
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                else if (cAct == CharSelectAction.Confirmed)
                {
                    StartNewGame();
                }
                return;
            }

            if (_manual != null && _manual.IsOpen)
            {
                _manual.HandleClick(e.Location, ClientSize.Width, ClientSize.Height, BuildManualContext());
                PlaySound("menu_click.wav");
                Invalidate();
                return;
            }

            if (_cheats.IsConsoleOpen)
            {
                Rectangle cBox = CheatConsoleAndGodUI.GetConsoleBounds(ClientSize.Width, ClientSize.Height);
                if (CheatConsoleAndGodUI.GetConsoleRunButtonRect(cBox).Contains(e.Location))
                {
                    ExecuteCheatCommandAndNotify(_cheats.ConsoleInput);
                    _cheats.ConsoleInput = "";
                }
                else if (CheatConsoleAndGodUI.GetConsoleCloseButtonRect(cBox).Contains(e.Location) || !cBox.Contains(e.Location))
                {
                    _cheats.CloseConsole();
                    PlaySound("menu_click.wav");
                }
                Invalidate();
                return;
            }

            if (_cheats.IsGodInventoryOpen)
            {
                string prevMsg = _cheats.GodStatusMessage;
                if (CheatConsoleAndGodUI.HandleGodInventoryClick(e.Location, ClientSize.Width, ClientSize.Height, _cheats, _inventory, _story))
                {
                    bool gaveItem = !string.IsNullOrEmpty(_cheats.GodStatusMessage) && _cheats.GodStatusMessage != prevMsg && _cheats.GodStatusMessage.StartsWith("Adicionado");
                    PlaySound(gaveItem ? "coin_chime.wav" : "menu_click.wav");
                    if (gaveItem)
                    {
                        _statusBannerText = _cheats.GodStatusMessage;
                        SaveCurrentGame();
                    }
                }
                Invalidate();
                return;
            }
#if ANDROID
            if (!_mainMenu.IsOpen && !_pauseMenu.IsOpen)
            {
                Rectangle cmdBtn = CheatConsoleAndGodUI.GetAndroidConsoleHudButtonRect(10, 10);
                if (cmdBtn.Contains(e.Location))
                {
                    PlaySound("menu_click.wav");
                    if (CheatManager.AndroidCheatPromptLauncher != null)
                    {
                        CheatManager.AndroidCheatPromptLauncher(cmdText =>
                        {
                            if (!string.IsNullOrWhiteSpace(cmdText))
                                ExecuteCheatCommandAndNotify(cmdText);
                            Invalidate();
                        });
                    }
                    else
                    {
                        _cheats.OpenConsole();
                        Invalidate();
                    }
                    return;
                }
            }
#endif

            if (_mainMenu.IsOpen)
            {
                MainMenuAction act = _mainMenu.HandleClick(e.Location, ClientSize.Width, ClientSize.Height, _baseDir, _settings);
                PlaySound("menu_click.wav");
                if (act == MainMenuAction.NewGame)
                {
                    // Abre a Tela de Criação de Personagem (com os 6 modelos Lanita Run + personalização completa)!
                    _mainMenu.IsOpen = false;
                    _charCreation.Open("Lanita");
                }
                else if (act == MainMenuAction.OpenManual) _manual.Open();
                else if (act == MainMenuAction.LoadSlot) LoadSavedGame(_mainMenu.SelectedSlotId);
                else if (act == MainMenuAction.ApplySettings) ApplySettings();
                else if (act == MainMenuAction.ExitGame) Close();
                return;
            }

            if (_pauseMenu.IsOpen)
            {
                PauseMenuAction pact = _pauseMenu.HandleClick(e.Location, ClientSize.Width, ClientSize.Height, _settings, () => _zoom.ResetToDefault());
                PlaySound("menu_click.wav");
                if (pact == PauseMenuAction.SaveGame)
                {
                    SaveCurrentGame();
                    _statusBannerText = "Jogo salvo com sucesso!";
                }
                else if (pact == PauseMenuAction.OpenManual) _manual.Open();
                else if (pact == PauseMenuAction.ApplySettings) ApplySettings();
                else if (pact == PauseMenuAction.SaveAndReturnToMainMenu)
                {
                    SaveCurrentGame();
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                else if (pact == PauseMenuAction.ReturnToMainMenu)
                {
                    _mainMenu.RefreshSlots(_baseDir);
                    _mainMenu.IsOpen = true;
                    _mainMenu.CurrentScreen = MainMenuScreen.Home;
                }
                return;
            }

            // Unified 11-Tab Central Management Panel ([TAB])
            if (_mainPanel.IsOpen)
            {
                int dragSlot;
                string pBanner;
                _mainPanel.HandleMouseDown(e.Location, e.Button, ClientSize.Width, ClientSize.Height, BuildMainPanelContext(),
                    out dragSlot, out pBanner);
                if (dragSlot >= 0)
                {
                    _draggingSlotIndex = dragSlot;
                    _dragSourceKind = 1;
                    _dragMousePos = e.Location;
                }
                if (!string.IsNullOrEmpty(pBanner))
                    _statusBannerText = pBanner;
                Invalidate();
                return;
            }

            // Apresentação cinematográfica de Iara na entrada do Templo dos Dez Altares
            if (_iaraTemple.IsIntroActive)
            {
                bool finIntro = _iaraTemple.AdvanceIntroStep(_story);
                PlaySound("iara_chime.wav");
                if (finIntro)
                {
                    _statusBannerText = "Missão desbloqueada: O Segredo dos Dez Altares! Examine os 10 altares do templo.";
                    EvaluateQuestsAndSave();
                    SaveCurrentGame();
                }
                return;
            }

            // Cenas cinematográficas da Caipora (avança com toque/clique)
            if (_caipora.IsCinematicActive)
            {
                bool fin = _caipora.AdvanceStep();
                PlaySound("caipora_magic.wav");
                if (fin) { SyncRestoredWorldVisuals(); SaveCurrentGame(); }
                return;
            }

            // Janela Universal de Presentes & Conversação com 3 Opções (PC e Android)
            if (_showGiftModal && _activeDialogueNpc != null)
            {
                HandleGiftModalClick(e.Location);
                return;
            }
            if (_activeDialogueNpc != null && _activeSocialNode != null && !_activeDialogueNpc.Id.StartsWith("SPIRIT_"))
            {
                HandleSocialDialogueClick(e.Location);
                return;
            }

            // Modal dos 10 Altares do Templo Asteca
            if (_activeAltarModal != null)
            {
                HandleAltarModalClick(e.Location);
                return;
            }

            // Botão de Magia da Floresta (Android touch & PC click) — só aparece quando o jogador já descobriu magia!
            if (_magic.HasAnyUnlockedPower(_story) && GetMagicHudButtonRect().Contains(e.Location))
            {
                TryCastActiveMagicPower();
                return;
            }

            // Botão discreto para ocultar/mostrar o painel de Vida e Tempo (PC e Android, sem pausar o jogo!)
            if (GetHudToggleButtonRect().Contains(e.Location))
            {
                if (_settings == null) _settings = new GameSettings();
                _settings.HideHudPanel = !_settings.HideHudPanel;
                SaveManager.SaveSettings(_baseDir, _settings);
                PlaySound("menu_click.wav");
                _statusBannerText = _settings.HideHudPanel ? "Painel de Vida e Tempo ocultado." : "Painel de Vida e Tempo visível.";
                return;
            }

            // HUD Zoom Buttons (- / 1.0x / +) and Painel [TAB] Button
            if ((_settings == null || !_settings.HideHudPanel) && GetZoomOutButtonRect().Contains(e.Location))
            {
                _zoom.ZoomOut(_settings);
                PlaySound("menu_click.wav");
                _statusBannerText = string.Format("Zoom afastado: {0:0.00}x", _zoom.TargetZoom);
                return;
            }
            if (GetZoomResetButtonRect().Contains(e.Location))
            {
                _zoom.ResetToDefault();
                PlaySound("menu_click.wav");
                _statusBannerText = "Zoom restaurado para o padrão (1,00x).";
                return;
            }
            if (GetZoomInButtonRect().Contains(e.Location))
            {
                _zoom.ZoomIn(_settings);
                PlaySound("menu_click.wav");
                _statusBannerText = string.Format("Zoom aproximado: {0:0.00}x", _zoom.TargetZoom);
                return;
            }
            if (GetMainPanelHudButtonRect().Contains(e.Location))
            {
                _mainPanel.Toggle(BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return;
            }

            if (_selectedAnimalModal != null)
            {
                HandleAnimalModalClick(e.Location);
                return;
            }
            if (_showFishCatalogModal)
            {
                int mx = (ClientSize.Width - 760) / 2;
                int my = (ClientSize.Height - 500) / 2;
                if (new Rectangle(mx + 710, my + 12, 36, 30).Contains(e.Location))
                    _showFishCatalogModal = false;
                return;
            }
            if (_showInventoryModal)
            {
                int mx = (ClientSize.Width - 580) / 2;
                int my = (ClientSize.Height - 360) / 2;
                if (new Rectangle(mx + 530, my + 12, 34, 28).Contains(e.Location)) { _showInventoryModal = false; return; }
                if (new Rectangle(mx + 310, my + 14, 95, 28).Contains(e.Location)) { _inventoryFishFilter = false; PlaySound("menu_click.wav"); return; }
                if (new Rectangle(mx + 415, my + 14, 105, 28).Contains(e.Location)) { _inventoryFishFilter = true; PlaySound("menu_click.wav"); return; }
                if (!_inventoryFishFilter && e.Button == MouseButtons.Left)
                {
                    for (int i = 0; i < InventorySystem.TotalSlots; i++)
                    {
                        if (GetBackpackModalSlotRect(i).Contains(e.Location) && !_inventory.Slots[i].IsEmpty())
                        {
                            _draggingSlotIndex = i;
                            _dragMousePos = e.Location;
                            _inventory.SelectedHotbarIndex = i;
                            return;
                        }
                    }
                }
                return;
            }

            if (_showFishingShopModal)
            {
                HandleFishingShopClick(e.Location);
                return;
            }
            if (_showShopModal)
            {
                HandleShopClick(e.Location);
                return;
            }
            if (_showForgeModal)
            {
                HandleForgeClick(e.Location);
                return;
            }
            if (_showCraftingModal)
            {
                bool closeM, toSkills; string msg;
                CraftingRecipe cRec; int cQty;
                if (_craftUi.HandleCraftingClick(e.Location, ClientSize.Width, ClientSize.Height, _crafting, _inventory, _skills,
                    out closeM, out toSkills, out cRec, out cQty, out msg, _admin.IsActive || _cheats.IsCreativeActive(_story), _admin.StoreInAdminVault))
                {
                    PlaySound(string.IsNullOrEmpty(msg) ? "menu_click.wav" : "coin_chime.wav");
                    if (closeM) _showCraftingModal = false;
                    if (toSkills) { _showCraftingModal = false; _showSkillsModal = true; }
                    if (cRec != null && cQty > 0)
                    {
                        SkillType sk;
                        if (!SkillSystem.TryParseSkill(cRec.RequiredSkill, out sk)) sk = SkillType.Artesanato;
                        AwardXP(sk, 22 * cQty, "Fabricar " + cRec.Name);
                        _quests.RecordItemCrafted(cRec.OutputItemId, Math.Max(1, cRec.OutputQuantity * cQty));
                        EvaluateQuestsAndSave();
                    }
                    if (!string.IsNullOrEmpty(msg)) _statusBannerText = msg;
                }
                return;
            }
            if (_showSkillsModal)
            {
                bool closeM; string msg;
                if (_craftUi.HandleSkillsClick(e.Location, ClientSize.Width, ClientSize.Height, _skills, _inventory, out closeM, out msg))
                {
                    PlaySound("menu_click.wav");
                    if (closeM) _showSkillsModal = false;
                    if (!string.IsNullOrEmpty(msg)) _statusBannerText = msg;
                }
                return;
            }
            if (_showConstructionModal)
            {
                bool closeM; string msg;
                if (_craftUi.HandleConstructionClick(e.Location, ClientSize.Width, ClientSize.Height, _house, _inventory, _world.CurrentBiome, out closeM, out msg))
                {
                    PlaySound("wood_chop.wav");
                    if (closeM) _showConstructionModal = false;
                    if (!string.IsNullOrEmpty(msg)) _statusBannerText = msg;
                }
                return;
            }
            if (_shipping.ClosingPhase == EndOfDayPhase.ShowingAccounting)
            {
                if (_craftUi.GetAccountingContinueButtonRect(ClientSize.Width, ClientSize.Height).Contains(e.Location))
                    ConfirmContinueAfterAccounting();
                return;
            }
            if (_shipping.ClosingPhase != EndOfDayPhase.None)
                return;

            // Allow dragging or right-click splitting from Bottom 10-Slot Hotbar even when Container or Shipping Bin is open!
            if (_activeContainerModal != null || _showShippingBinModal)
            {
                for (int hi = 0; hi < InventorySystem.HotbarSize; hi++)
                {
                    if (GetHotbarSlotRect(hi).Contains(e.Location))
                    {
                        _inventory.SelectedHotbarIndex = hi;
                        InventorySlot hs = _inventory.Slots[hi];
                        if (!hs.IsEmpty())
                        {
                            if (e.Button == MouseButtons.Right)
                            {
                                int splitTarget;
                                if (_inventory.SplitStack(hi, out splitTarget))
                                {
                                    PlaySound("menu_click.wav");
                                    _statusBannerText = "Pilha dividida na mochila.";
                                }
                            }
                            else if (e.Button == MouseButtons.Left)
                            {
                                _dragSourceKind = 1;
                                _draggingSlotIndex = hi;
                                _dragMousePos = e.Location;
                            }
                        }
                        return;
                    }
                }
            }

            if (_showShippingBinModal)
            {
                if (_craftUi.GetShippingBinCloseRect(ClientSize.Width, ClientSize.Height).Contains(e.Location))
                {
                    _showShippingBinModal = false;
                    PlaySound("menu_click.wav");
                    return;
                }
                if (_craftUi.GetShippingBinDepositButtonRect(ClientSize.Width, ClientSize.Height).Contains(e.Location))
                {
                    string depMsg;
                    if (_shipping.DepositFromInventorySlot(_inventory, _inventory.SelectedHotbarIndex, -1, out depMsg))
                        PlaySound("coin_chime.wav");
                    else
                        PlaySound("menu_click.wav");
                    if (!string.IsNullOrEmpty(depMsg)) _statusBannerText = depMsg;
                    return;
                }
                int bSlot = _craftUi.GetShippingBinSlotAtPoint(e.Location, ClientSize.Width, ClientSize.Height);
                if (bSlot >= 0 && !_shipping.Slots[bSlot].IsEmpty())
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        string spMsg;
                        if (_shipping.SplitBinStack(_inventory, bSlot, out spMsg)) PlaySound("menu_click.wav");
                        if (!string.IsNullOrEmpty(spMsg)) _statusBannerText = spMsg;
                    }
                    else if (e.Button == MouseButtons.Left)
                    {
                        _dragSourceKind = 3;
                        _draggingSlotIndex = bSlot;
                        _dragMousePos = e.Location;
                    }
                }
                return;
            }
            if (_activeCampfireModal != null)
            {
                HandleCampfireModalClick(e.Location);
                return;
            }
            if (_activeBarrelModal != null)
            {
                HandleBarrelModalClick(e.Location);
                return;
            }
            if (_activeContainerModal != null)
            {
                int cSlot = _craftUi.GetContainerSlotAtPoint(e.Location, ClientSize.Width, ClientSize.Height);
                if (cSlot >= 0 && !_activeContainerModal.ContainerSlots[cSlot].IsEmpty())
                {
                    if (e.Button == MouseButtons.Right)
                    {
                        string spMsg;
                        if (_placed.SplitContainerStack(_activeContainerModal, cSlot, _inventory, out spMsg))
                            PlaySound("menu_click.wav");
                        if (!string.IsNullOrEmpty(spMsg)) _statusBannerText = spMsg;
                        return;
                    }
                    if (e.Button == MouseButtons.Left)
                    {
                        _dragSourceKind = 2;
                        _draggingSlotIndex = cSlot;
                        _dragMousePos = e.Location;
                        return;
                    }
                }
                bool closeM; string msg;
                if (_craftUi.HandleContainerClick(e.Location, ClientSize.Width, ClientSize.Height, _activeContainerModal, _placed, _inventory, out closeM, out msg))
                {
                    PlaySound("menu_click.wav");
                    if (closeM) _activeContainerModal = null;
                    if (!string.IsNullOrEmpty(msg))
                    {
                        _statusBannerText = msg;
                        if (msg.Contains("guardado")) { _quests.RecordContainerAction("deposited"); EvaluateQuestsAndSave(); }
                    }
                }
                return;
            }
            if (_activeDialogueNpc != null)
            {
                if (!AmazonianDialogueBox.IsTextFullyRevealed(_activeDialogueText))
                {
                    AmazonianDialogueBox.CompleteTextRevealImmediately(_activeDialogueText);
                    return;
                }
                if (AmazonianDialogueBox.AdvancePageIfAvailable())
                    return;
                NPCData npc = _activeDialogueNpc;
                CloseActiveDialogue();
                if (npc.OpensShop) _showShopModal = true;
                else if (npc.OpensBlacksmith) _showForgeModal = true;
                return;
            }

            // Check Bottom 10-Slot Hotbar Click & Drag Start (com área de toque confortável no Android!)
            for (int i = 0; i < InventorySystem.HotbarSize; i++)
            {
                Rectangle slotRect = GetHotbarSlotRect(i);
#if ANDROID
                Rectangle hitRect = Rectangle.Inflate(slotRect, 3, 8);
#else
                Rectangle hitRect = slotRect;
#endif
                if (hitRect.Contains(e.Location))
                {
                    _inventory.SelectedHotbarIndex = i;
                    PlaySound("menu_click.wav");
                    InventorySlot hs = _inventory.GetSelectedSlot();
                    if (!hs.IsEmpty())
                    {
                        ItemDefinition hDef = _inventory.GetItemDef(hs.ItemId);
                        if (hDef != null)
                            _statusBannerText = "Equipado: " + hDef.Name;
                        if (ModularBuildingSystem.IsModularPieceItem(hs.ItemId))
                            _modular.SelectedPieceItemId = hs.ItemId;
                        if (e.Button == MouseButtons.Right)
                        {
                            int splitTarget;
                            if (_inventory.SplitStack(i, out splitTarget))
                            {
                                PlaySound("menu_click.wav");
                                _statusBannerText = "Pilha dividida na mochila.";
                            }
                        }
                        else if (e.Button == MouseButtons.Left)
                        {
                            _dragSourceKind = 1;
                            _draggingSlotIndex = i;
                            _dragMousePos = e.Location;
                        }
                    }
                    Invalidate();
                    return;
                }
            }
#if ANDROID
            // Bloqueia toques no restante da faixa inferior da barra para nunca mover o personagem por baixo da UI!
            if (GetBottomToolbarDockRect().Contains(e.Location))
            {
                Invalidate();
                return;
            }
#endif

            if (_admin.IsActive && _admin.IsRemovalToolActive)
            {
                if (e.Button == MouseButtons.Right)
                {
                    _admin.IsRemovalToolActive = false;
                    _statusBannerText = "[ADMIN] Ferramenta de retirada desativada.";
                    return;
                }
                if (e.Button == MouseButtons.Left)
                {
                    string pMsg;
                    if (_admin.PickupObjectAt(_world.CurrentBiome, _player.MouseTargetTileX, _player.MouseTargetTileY, _world, _resources, _modular, _placed, _inventory, out pMsg))
                    {
                        PlaySound("harvest_pop.wav");
                        AddFloatingText("Recolhido!", _player.MouseTargetTileX, _player.MouseTargetTileY, Color.Gold);
                    }
                    _statusBannerText = pMsg;
                    return;
                }
            }

            if (_admin.IsActive && _admin.IsDemolishHouseToolActive)
            {
                if (e.Button == MouseButtons.Right)
                {
                    _admin.IsDemolishHouseToolActive = false;
                    _statusBannerText = "[ADMIN] Ferramenta de demolição desativada.";
                    return;
                }
                if (e.Button == MouseButtons.Left)
                {
                    bool reqConf;
                    string specName, dMsg;
                    bool ok = _admin.DestroyEntireBuildingAt(_world.CurrentBiome, _player.MouseTargetTileX, _player.MouseTargetTileY, false,
                        _world, _modular, _placed, _npcs, _inventory, out reqConf, out specName, out dMsg);
                    if (reqConf)
                    {
                        DialogResult dr = MessageBox.Show(
                            "Deseja realmente demolir o estabelecimento especial '" + specName + "'?\nTodas as peças e itens internos serão salvos no inventário/depósito Admin.",
                            "Confirmação Administrativa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (dr == DialogResult.Yes)
                        {
                            ok = _admin.DestroyEntireBuildingAt(_world.CurrentBiome, _player.MouseTargetTileX, _player.MouseTargetTileY, true,
                                _world, _modular, _placed, _npcs, _inventory, out reqConf, out specName, out dMsg);
                        }
                        else
                        {
                            dMsg = "[ADMIN] Demolição de '" + specName + "' cancelada.";
                        }
                    }
                    if (ok)
                    {
                        PlaySound("wood_chop.wav");
                        AddFloatingText("Construção Demolida!", _player.MouseTargetTileX, _player.MouseTargetTileY, Color.Orange);
                    }
                    _statusBannerText = dMsg;
                    return;
                }
            }

            if (_admin.IsActive && _admin.IsTreeToolActive)
            {
                int ttx = _player.MouseTargetTileX;
                int tty = _player.MouseTargetTileY;
                string tMsg;
                if (e.Button == MouseButtons.Right)
                {
                    if (_admin.RemoveTreeAt(_world.CurrentBiome, ttx, tty, _resources, out tMsg))
                        PlaySound("wood_chop.wav");
                    _statusBannerText = tMsg;
                    return;
                }
                if (e.Button == MouseButtons.Left)
                {
                    if (_admin.PlaceOrReplaceTree(_world.CurrentBiome, ttx, tty, _admin.GetSelectedTreeSpecies(), _world, _resources, _modular, _placed, _npcs, out tMsg))
                    {
                        PlaySound("wood_chop.wav");
                        AddFloatingText("Árvore Plantada!", ttx, tty, Color.LightGreen);
                    }
                    _statusBannerText = tMsg;
                    return;
                }
            }

            // Admin placing back any removed world object (tree, rock, lamp, prop) selected in the hotbar!
            if (_admin.IsActive && e.Button == MouseButtons.Left)
            {
                InventorySlot hotSel = _inventory.GetSelectedSlot();
                if (hotSel != null && !hotSel.IsEmpty() && AdminModeSystem.IsAdminWorldPlaceableItem(hotSel.ItemId))
                {
                    string placeMsg;
                    if (_admin.PlaceAdminItemAt(hotSel.ItemId, _world.CurrentBiome, _player.MouseTargetTileX, _player.MouseTargetTileY,
                        _world, _resources, _modular, _placed, _npcs, _inventory, out placeMsg))
                    {
                        PlaySound("wood_chop.wav");
                        AddFloatingText("Posicionado!", _player.MouseTargetTileX, _player.MouseTargetTileY, Color.LightGreen);
                    }
                    _statusBannerText = placeMsg;
                    return;
                }
            }

            if (_modular.IsBuildModeActive)
            {
                if (e.Button == MouseButtons.Right)
                {
                    _modular.IsBuildModeActive = false;
                    _statusBannerText = "Modo Construção Modular encerrado.";
                    return;
                }
                if (e.Button == MouseButtons.Middle)
                {
                    string rMsg;
                    if (_modular.RemoveTopPlayerPieceAt(_world.CurrentBiome, _modular.CursorTileX, _modular.CursorTileY, _inventory, out rMsg))
                        PlaySound("wood_chop.wav");
                    _statusBannerText = rMsg;
                    return;
                }
                if (e.Button == MouseButtons.Left)
                {
                    string pMsg;
                    if (_modular.PlacePiece(_modular.SelectedPieceItemId, _inventory, _world.CurrentBiome,
                        _modular.CursorTileX, _modular.CursorTileY, _placeRotation, _world, _resources, true, "player_house", out pMsg) != null)
                    {
                        PlaySound("wood_chop.wav");
                        AwardXP(SkillType.Carpintaria, 12, "Construir peça modular");
                        _quests.RecordModularPiecePlaced(_modular.SelectedPieceItemId);
                        EvaluateQuestsAndSave();
                        AddFloatingText("Construído!", _modular.CursorTileX, _modular.CursorTileY, Color.LightGreen);
                    }
                    _statusBannerText = pMsg;
                    return;
                }
            }

            if (e.Button == MouseButtons.Left)
            {
                if (HandleMobileTouchBarClick(e.Location))
                    return;

                if (_fishing.IsActive)
                {
                    HandleFishingAction();
                }
                else
                {
                    // Mobile/Touch Bow Hunting: tapping an animal with a bow selected aims & fires a real arrow projectile!
                    InventorySlot activeSlot = _inventory.GetSelectedSlot();
                    if (activeSlot != null && !activeSlot.IsEmpty() && BowAndArrowSystem.IsBowItem(activeSlot.ItemId))
                    {
                        float targetX = 0f, targetY = 0f;
                        bool hasBowTarget = false;

                        NocturnalCreature tappedCreature = FindTappedNocturnalCreature(_mouseWorldX, _mouseWorldY);
                        if (tappedCreature != null)
                        {
                            targetX = tappedCreature.X; targetY = tappedCreature.Y; hasBowTarget = true;
                        }
                        else
                        {
                            AnimalData tappedAnimal = FindTappedAliveAnimal(_mouseWorldX, _mouseWorldY);
                            if (tappedAnimal != null)
                            {
                                targetX = tappedAnimal.X; targetY = tappedAnimal.Y; hasBowTarget = true;
                            }
                        }

                        if (hasBowTarget)
                        {
                            float bdist = (float)Math.Sqrt((targetX - _player.X) * (targetX - _player.X) + (targetY - _player.Y) * (targetY - _player.Y));
                            if (bdist > 11.5f)
                            {
                                _statusBannerText = "Alvo fora do alcance do arco!";
                                return;
                            }
                            if (HasSolidObstacleOnLine(_player.X, _player.Y, targetX, targetY))
                            {
                                _statusBannerText = "Obstáculo sólido bloqueando o disparo!";
                                return;
                            }
                            if (_bowTapShootCooldown <= 0f)
                            {
                                _touchNav.Cancel();
                                _player.FaceTowardTile((int)Math.Round(targetX), (int)Math.Round(targetY));
                                string bowMsg;
                                ArrowProjectile shot = _bow.FireTapShotAtTarget(
                                    activeSlot.ItemId, _world.CurrentBiome,
                                    _player.X, _player.Y, targetX, targetY,
                                    _inventory, out bowMsg);
                                if (shot != null)
                                {
                                    _player.ToolSwingTimer = 0.24f;
                                    _bowTapShootCooldown = 0.36f;
                                    _audio.Play("Tools/bow_shoot.wav", AudioCategory.Sfx, 0.88f, 0.06f, 0f, 80);
                                }
                                if (!string.IsNullOrEmpty(bowMsg)) _statusBannerText = bowMsg;
                            }
                            return;
                        }
                    }

                    int ttx = _player.MouseTargetTileX;
                    int tty = _player.MouseTargetTileY;
                    bool useTouchNav =
#if ANDROID
                        true;
#else
                        false; // PC: movimentação exclusiva pelo teclado (sem Click Point!)
#endif
                    if (useTouchNav)
                    {
                        string navMsg;
                        if (!_touchNav.HandleWorldTap(_world.CurrentBiome, _player.X, _player.Y, ttx, tty,
                            _world, _resources, _farming, _animals, _npcs, _placed, _modular, IsTileBlockedForTouchNav, out navMsg)
                            && !string.IsNullOrEmpty(navMsg))
                        {
                            _statusBannerText = navMsg;
                        }
                    }
                    else
                    {
                        _touchNav.Cancel();
                        UseSelectedToolOrItem();
                    }
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                _touchNav.Cancel();
                InteractWithWorld();
            }
        }

        private bool HandleMobileTouchBarClick(Point pt)
        {
#if ANDROID
            int bx = _safeLeft + 14;
            int by = _safeTop + 14;
            int bw = 60;
            int bh = 54;

            // Single clean Menu Icon button -> opens Full-Screen Complete Panel (all 11 tabs!)
            if (new Rectangle(bx, by, bw, bh).Contains(pt))
            {
                _touchNav.Cancel();
                _mainPanel.Open(MainPanelTab.Inventario, BuildMainPanelContext());
                PlaySound("menu_click.wav");
                return true;
            }
            if (_modular.IsBuildModeActive)
            {
                if (new Rectangle(bx, by + bh + 10, bw, 44).Contains(pt))
                {
                    _placeRotation = (_placeRotation + 1) % 4;
                    _statusBannerText = "Rotação: " + (_placeRotation * 90) + "°";
                    PlaySound("menu_click.wav");
                    return true;
                }
                if (new Rectangle(bx, by + bh + 62, bw, 44).Contains(pt))
                {
                    _modular.IsBuildModeActive = false;
                    _statusBannerText = "Modo Construção encerrado.";
                    PlaySound("menu_click.wav");
                    return true;
                }
            }
            if (_admin.IsActive)
            {
                int ax = bx + bw + 10;
                if (new Rectangle(ax, by, 72, 44).Contains(pt)) { _admin.IsRemovalToolActive = !_admin.IsRemovalToolActive; _admin.IsDemolishHouseToolActive = false; PlaySound("menu_click.wav"); return true; }
                if (new Rectangle(ax, by + 52, 72, 44).Contains(pt)) { _admin.IsDemolishHouseToolActive = !_admin.IsDemolishHouseToolActive; _admin.IsRemovalToolActive = false; PlaySound("menu_click.wav"); return true; }
            }
#endif
            return false;
        }

        private void DrawMobileTouchBar(Graphics g)
        {
#if ANDROID
            if (_mainPanel.IsOpen) return;
            int bx = _safeLeft + 14;
            int by = _safeTop + 14;
            int bw = 60;
            int bh = 54;
            using (Font bf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (Brush shadowB = new SolidBrush(Color.FromArgb(135, 14, 10, 6)))
            using (Brush bg = new SolidBrush(Color.FromArgb(228, 72, 46, 26)))
            using (Brush bgAct = new SolidBrush(Color.FromArgb(232, 42, 134, 64)))
            using (Brush iconGold = new SolidBrush(Color.FromArgb(255, 242, 206, 118)))
            using (Pen borderOuter = new Pen(Color.FromArgb(245, 38, 22, 10), 2f))
            using (Pen borderInner = new Pen(Color.FromArgb(235, 224, 186, 118), 2f))
            {
                // Single crisp pixel-art Menu Icon button (3 golden bars + MENU label)
                Rectangle r = new Rectangle(bx, by, bw, bh);
                g.FillRectangle(shadowB, r.X + 2, r.Y + 3, r.Width, r.Height);
                g.FillRectangle(bg, r);
                g.DrawRectangle(borderInner, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                g.DrawRectangle(borderOuter, r);
                // Pixel-art 3-bar menu glyph
                int ix = r.X + 16;
                g.FillRectangle(iconGold, ix, r.Y + 12, 28, 4);
                g.FillRectangle(iconGold, ix, r.Y + 20, 28, 4);
                g.FillRectangle(iconGold, ix, r.Y + 28, 28, 4);
                g.DrawString("MENU", bf, Brushes.White, new RectangleF(r.X, r.Y + 34, r.Width, 16), sf);

                if (_modular.IsBuildModeActive)
                {
                    Rectangle rr = new Rectangle(bx, by + bh + 10, bw, 44);
                    g.FillRectangle(shadowB, rr.X + 2, rr.Y + 3, rr.Width, rr.Height);
                    g.FillRectangle(bg, rr);
                    g.DrawRectangle(borderInner, rr.X + 2, rr.Y + 2, rr.Width - 4, rr.Height - 4);
                    g.DrawRectangle(borderOuter, rr);
                    g.DrawString("GIRAR", bf, Brushes.Gold, rr, sf);

                    Rectangle rs = new Rectangle(bx, by + bh + 62, bw, 44);
                    g.FillRectangle(shadowB, rs.X + 2, rs.Y + 3, rs.Width, rs.Height);
                    g.FillRectangle(bgAct, rs);
                    g.DrawRectangle(borderInner, rs.X + 2, rs.Y + 2, rs.Width - 4, rs.Height - 4);
                    g.DrawRectangle(borderOuter, rs);
                    g.DrawString("SAIR", bf, Brushes.White, rs, sf);
                }
                if (_admin.IsActive)
                {
                    int ax = bx + bw + 10;
                    Rectangle r1 = new Rectangle(ax, by, 72, 44);
                    g.FillRectangle(shadowB, r1.X + 2, r1.Y + 3, r1.Width, r1.Height);
                    g.FillRectangle(_admin.IsRemovalToolActive ? bgAct : bg, r1);
                    g.DrawRectangle(borderInner, r1.X + 2, r1.Y + 2, r1.Width - 4, r1.Height - 4);
                    g.DrawRectangle(borderOuter, r1);
                    g.DrawString("RETIRAR", bf, Brushes.Gold, r1, sf);

                    Rectangle r2 = new Rectangle(ax, by + 52, 72, 44);
                    g.FillRectangle(shadowB, r2.X + 2, r2.Y + 3, r2.Width, r2.Height);
                    g.FillRectangle(_admin.IsDemolishHouseToolActive ? bgAct : bg, r2);
                    g.DrawRectangle(borderInner, r2.X + 2, r2.Y + 2, r2.Width - 4, r2.Height - 4);
                    g.DrawRectangle(borderOuter, r2);
                    g.DrawString("DEMOLIR", bf, Brushes.Orange, r2, sf);
                }
            }
#endif
        }

        private void HandleAnimalModalClick(Point pt)
        {
            int mx = (ClientSize.Width - 460) / 2;
            int my = (ClientSize.Height - 280) / 2;
            if (new Rectangle(mx + 412, my + 12, 34, 28).Contains(pt)) { _selectedAnimalModal = null; _isRenamingAnimal = false; return; }
            if ( new Rectangle(mx + 24, my + 216, 195, 40).Contains(pt))
            {
                string snd;
                _statusBannerText = _animals.InteractWithAnimal(_selectedAnimalModal, _inventory, out snd);
                AwardXP(SkillType.Pecuaria, 35, "Cuidar de " + _selectedAnimalModal.GetDisplayName());
                _quests.RecordAnimalCareAction("cared", _selectedAnimalModal.Species.ToString());
                if (_statusBannerText != null && _statusBannerText.IndexOf("Ovo", StringComparison.OrdinalIgnoreCase) >= 0)
                    _quests.RecordAnimalCareAction("egg", _selectedAnimalModal.Species.ToString());
                EvaluateQuestsAndSave();
                PlaySound(snd);
                return;
            }
            if (new Rectangle(mx + 236, my + 216, 195, 40).Contains(pt))
            {
                _isRenamingAnimal = true;
                _renameBuffer = _selectedAnimalModal.CustomName ?? "";
                return;
            }
        }

        private void HandleFishingAction()
        {
            bool caughtNow;
            string msg = _fishing.HandleActionInput(_inventory, _fishInventory, _fishCatalog, out caughtNow);
            if (!string.IsNullOrEmpty(msg))
            {
                _statusBannerText = msg;
                AddFloatingText(caughtNow ? "Pescou " + _fishing.HookedFish.Name + "!" : msg,
                    _player.X, _player.Y - 0.6f, caughtNow ? Color.Gold : Color.LightCyan);
            }
            if (caughtNow)
            {
                _audio.Play("Animals/fish_splash.wav", AudioCategory.Animal, 0.85f, 0.08f, 0f, 100);
                _audio.Play("Animals/fish_catch.wav", AudioCategory.Animal, 0.90f, 0.04f, 0f, 100);
                AwardXP(SkillType.Pesca, _fishing.LastWasNewDiscovery ? 70 : 45, "Pescar " + _fishing.HookedFish.Name);
                if (_fishing.HookedFish != null)
                {
                    _quests.RecordFishCaught(_fishing.HookedFish.Id, _world.CurrentBiome);
                    EvaluateQuestsAndSave();
                }
            }
            else if (_fishing.Phase == FishingPhase.Reeling)
            {
                _audio.Play("Tools/fish_reel.wav", AudioCategory.Sfx, 0.78f, 0.10f, 0f, 80);
                _audio.Play("Animals/fish_struggle.wav", AudioCategory.Animal, 0.65f, 0.10f, 0f, 120);
            }
        }

        private void LoadSavedGame(string slotId = "savegame")
        {
            string loadedBiome;
            float loadedTime;
            if (SaveManager.LoadGame(_baseDir, _player, out loadedBiome, out loadedTime, _time, _inventory, _farming, _mining,
                _resources, _npcs, _animals, _fishCatalog, slotId, _story, _crafting, _placed, _house, _modular, _skills, _bow, _shipping, _groundItems, _admin, _quests, _wildlife))
            {
                // Always refresh non-player village/beach modular houses & Fishing Shop while preserving 100% of player-built pieces!
                _modular.InitializeVillageModularHouses(_inventory, _world, _placed);
                _resources.RelocateTreesOverlappingModularHouses(_world, _modular);
                bool hasForestNodes = false;
                for (int ri = 0; ri < _resources.Nodes.Count; ri++)
                {
                    if (string.Equals(_resources.Nodes[ri].Biome, "Floresta", StringComparison.OrdinalIgnoreCase))
                    {
                        hasForestNodes = true;
                        break;
                    }
                }
                if (!hasForestNodes)
                {
                    _resources.GenerateDenseAmazonianForest(_world);
                    _resources.RebuildGridIndex();
                }
                // Garante que saves antigos também recebam a floresta densa e fauna da Floresta Antiga do Templo Asteca!
                _resources.EnsureTempleAncientForestPopulated(_world);
                _animals.EnsureTempleForestAnimals();
                _intro.AntonioExitingFarm = false;
                _activeCampfireModal = null;
                if (loadedBiome.StartsWith("Casa_", StringComparison.OrdinalIgnoreCase))
                    loadedBiome = "Vila";
                _activeSaveSlot = string.IsNullOrEmpty(slotId) ? "savegame" : slotId;
                _playTimeSeconds = loadedTime;
                _world.CurrentBiome = loadedBiome;
                _magic.SyncFromStory(_story);
                _boat.SyncFromStory(_story);
                SyncRestoredWorldVisuals();
                _mainMenu.IsOpen = false;
                _charSelect.IsOpen = false;
                _charCreation.IsOpen = false;
                _pauseMenu.Close();
                UpdateCamera(0f, true);
                _ambient.TriggerSceneFadeIn();
                AddFloatingText("Save Carregado!", _player.X, _player.Y - 0.5f, Color.Cyan);
                _statusBannerText = "Progresso carregado com sucesso!";
            }
        }

        /// <summary>
        /// Automatically selects Pickaxe when clicking a mineable rock/ore or Axe when clicking a choppable tree/stump/bush.
        /// Respects mouse direction, range & obstacles; returns true ONLY when the target requires a tool that is missing from the backpack.
        /// </summary>
        public bool TryAutoSelectToolForTarget(int tx, int ty)
        {
            if (_player.UseMouseTargeting)
            {
                if (!_player.EvaluateTargetValidity(tx, ty, IsWallOrBuildingObstacle))
                    return false; // Out of range or blocked -> do not switch tools
            }

            bool isMineableRock = false;
            bool isChoppableWood = false;

            if (_world.CurrentBiome == "Mina")
            {
                ResourceNode mr = _mining.GetMineNodeAt(tx, ty);
                if (mr != null && mr.HP > 0) isMineableRock = true;
            }
            else
            {
                ResourceNode node = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
                if (node != null && !node.IsBorderTree)
                {
                    if (node.NodeType == ResourceNodeType.Rock || node.NodeType == ResourceNodeType.CopperRock ||
                        node.NodeType == ResourceNodeType.IronRock || node.NodeType == ResourceNodeType.GoldRock)
                        isMineableRock = true;
                    else if (node.NodeType == ResourceNodeType.Tree || node.NodeType == ResourceNodeType.Stump || node.NodeType == ResourceNodeType.Bush)
                        isChoppableWood = true;
                }
            }

            string neededTool = isMineableRock ? "tool_picareta" : (isChoppableWood ? "tool_machado" : null);
            if (neededTool == null) return false;

            InventorySlot current = _inventory.GetSelectedSlot();
            if (!current.IsEmpty() && string.Equals(current.ItemId, neededTool, StringComparison.OrdinalIgnoreCase))
                return false; // Already selected!

            for (int i = 0; i < InventorySystem.TotalSlots; i++)
            {
                InventorySlot sl = _inventory.Slots[i];
                if (!sl.IsEmpty() && string.Equals(sl.ItemId, neededTool, StringComparison.OrdinalIgnoreCase))
                {
                    _inventory.SelectedHotbarIndex = i;
                    return false; // Switched automatically -> proceed to execute tool action!
                }
            }

            string missingMsg = isMineableRock
                ? "Você precisa de uma Picareta na mochila para minerar esta pedra!"
                : "Você precisa de um Machado na mochila para cortar esta árvore!";
            _statusBannerText = missingMsg;
            AddFloatingText(isMineableRock ? "Sem Picareta!" : "Sem Machado!", tx, ty, Color.OrangeRed);
            return true;
        }

        private void UseSelectedToolOrItem()
        {
            if (_modular.IsBuildModeActive)
            {
                string pMsg;
                if (_modular.PlacePiece(_modular.SelectedPieceItemId, _inventory, _world.CurrentBiome,
                    _modular.CursorTileX, _modular.CursorTileY, _placeRotation, _world, _resources, true, "player_house", out pMsg) != null)
                {
                    PlaySound("wood_chop.wav");
                    AddFloatingText("Construído!", _modular.CursorTileX, _modular.CursorTileY, Color.LightGreen);
                }
                _statusBannerText = pMsg;
                return;
            }
            if (_house.IsInPlacementMode)
            {
                if (_house.ConfirmSitePlacement(_world.CurrentBiome, _house.PreviewTileX, _house.PreviewTileY, _world, _resources, _placed))
                {
                    PlaySound("wood_chop.wav");
                    AddFloatingText("Obra da Casa Iniciada!", _house.Data.TileX + 2, _house.Data.TileY, Color.Gold);
                    _statusBannerText = "Terreno escolhido! Aperte [B] ou [E] na obra para construir as próximas etapas.";
                }
                else
                {
                    _statusBannerText = "Terreno inválido (água, árvore, pedra ou construção bloqueando)!";
                }
                return;
            }

            int preTx, preTy;
            _player.GetTargetTile(out preTx, out preTy);

            // Pick up dropped ground item if clicked directly near it
            WorldGroundItem clickedGround = _groundItems.FindNear(_world.CurrentBiome, preTx, preTy, 1.35f);
            if (clickedGround != null)
            {
                float pDist = (float)Math.Sqrt((clickedGround.X - _player.X) * (clickedGround.X - _player.X) + (clickedGround.Y - _player.Y) * (clickedGround.Y - _player.Y));
                if (pDist <= 2.6f)
                {
                    string pickMsg;
                    if (_groundItems.TryPickup(clickedGround, _inventory, out pickMsg))
                    {
                        PlaySound("menu_click.wav");
                        AddFloatingText("Recolhido!", clickedGround.X, clickedGround.Y, Color.LightGreen);
                    }
                    if (!string.IsNullOrEmpty(pickMsg)) _statusBannerText = pickMsg;
                    return;
                }
            }

            // Automatic Tool Selection (Pickaxe for rocks/ores, Axe for trees/stumps/bushes)
            // Respects range, obstacles & mouse direction; never alters tool durability or consumes tools!
            if (TryAutoSelectToolForTarget(preTx, preTy))
                return; // Missing required tool — player was already informed!

            InventorySlot slot = _inventory.GetSelectedSlot();
            if (slot.IsEmpty()) return;

            ItemDefinition def = _inventory.GetItemDef(slot.ItemId);
            if (def == null) return;

            // Bow & Arrow Hold-to-Draw and Release-to-Shoot!
            if (BowAndArrowSystem.IsBowItem(slot.ItemId))
            {
                if (!_bow.IsDrawingBow)
                {
                    string bowMsg;
                    if (_bow.StartDrawingBow(slot.ItemId, _inventory, _player.X, _player.Y, _mouseWorldX, _mouseWorldY, out bowMsg))
                    {
                        _player.FaceTowardTile((int)Math.Round(_mouseWorldX), (int)Math.Round(_mouseWorldY));
                        _audio.Play("Tools/bow_draw.wav", AudioCategory.Sfx, 0.85f, 0.06f, 0f, 120);
                    }
                    else
                    {
                        AddFloatingText("Sem Flechas!", _player.X, _player.Y - 0.5f, Color.OrangeRed);
                    }
                    if (!string.IsNullOrEmpty(bowMsg)) _statusBannerText = bowMsg;
                }
                return;
            }

            int tx, ty;
            _player.GetTargetTile(out tx, out ty);
            _player.FaceTowardTile(tx, ty);
            if (_player.UseMouseTargeting)
            {
                _player.EvaluateTargetValidity(tx, ty, IsWallOrBuildingObstacle);
                if (!_player.IsMouseTargetInRange)
                {
                    _statusBannerText = "Alvo fora do alcance da ferramenta! Aproxime-se mais.";
                    AddFloatingText("Fora de Alcance!", tx, ty, Color.OrangeRed);
                    return;
                }
                if (_player.IsMouseTargetBlockedByObstacle)
                {
                    _statusBannerText = "Obstáculo ou parede bloqueando a ação!";
                    AddFloatingText("Bloqueado!", tx, ty, Color.Crimson);
                    return;
                }
            }
            _player.ToolSwingTimer = 0.22f;

            // 0a. Placing a Tinkerlands Modular Building Piece directly from the hotbar!
            if (ModularBuildingSystem.IsModularPieceItem(slot.ItemId))
            {
                _modular.SelectedPieceItemId = slot.ItemId;
                string mMsg;
                if (_modular.PlacePiece(slot.ItemId, _inventory, _world.CurrentBiome, tx, ty, _placeRotation, _world, _resources, true, "player_house", out mMsg) != null)
                {
                    PlaySound("wood_chop.wav");
                    AddFloatingText("Construído: " + def.Name, tx, ty, Color.LightGreen);
                }
                _statusBannerText = mMsg;
                return;
            }

            // 0. Placing Crafted Objects / Furniture / Masonry Stations into the World!
            if (def.Category == ItemCategory.Placeable && MasonryAndPlacementSystem.IsPlaceableItem(slot.ItemId))
            {
                bool blocked = _world.IsTileBlocked(_world.CurrentBiome, tx, ty) || _world.IsWaterTile(_world.CurrentBiome, tx, ty)
                    || _resources.GetNodeAt(_world.CurrentBiome, tx, ty) != null || _placed.GetAt(_world.CurrentBiome, tx, ty) != null
                    || _house.BlocksTile(_world.CurrentBiome, tx, ty);
                if (!blocked)
                {
                    PlacedObject po = _placed.PlaceItem(slot.ItemId, _inventory, _world.CurrentBiome, tx, ty, _placeRotation);
                    if (po != null)
                    {
                        PlaySound("wood_chop.wav");
                        AddFloatingText("Colocado: " + po.Name, tx, ty, Color.LightGreen);
                        _statusBannerText = po.Name + " posicionado! Aperte [E] próximo para interagir.";
                        _quests.RecordObjectPlaced(po.ItemId);
                        EvaluateQuestsAndSave();
                    }
                }
                else
                {
                    _statusBannerText = "Local bloqueado! Escolha um espaço livre (sem água, árvores ou objetos).";
                }
                return;
            }

            // 1. Eating crop/fish/fruit/egg/meat to restore real Survival Needs (Fome, Sede, Vida & Energia)
            if (def.Category == ItemCategory.Crop || def.Category == ItemCategory.Fish)
            {
                bool needsRestore = _player.Energy < _player.MaxEnergy || _player.Hunger < _player.MaxHunger
                                 || _player.Thirst < _player.MaxThirst || _player.Health < _player.MaxHealth;
                if (def.EnergyRestore > 0 && needsRestore)
                {
                    if (!_cheats.IsInfiniteActive(_story))
                        _inventory.RemoveItem(def.Id, 1);
                    bool isJuicyFruit = (def.Id == "coco" || def.Id == "manga" || def.Id == "jabuticaba" || def.Id == "tomate");
                    bool isCookedMeal = (def.Id == "assado_amazonico" || def.Id == "omelete_caipira");
                    int hungerGain = isCookedMeal ? 55 : Math.Max(22, (int)(def.EnergyRestore * 0.75f));
                    int thirstGain = isJuicyFruit ? 36 : (def.Category == ItemCategory.Crop ? 14 : 10);
                    int healthGain = isCookedMeal ? 25 : Math.Max(8, def.EnergyRestore / 4);
                    _player.ConsumeFoodAndDrink(def.EnergyRestore, hungerGain, thirstGain, healthGain);
                    _quests.RecordFoodConsumed(def.Id);
                    EvaluateQuestsAndSave();
                    string eatTxt = string.Format("+{0} Fome  +{1} Sede  +{2} Vida", hungerGain, thirstGain, healthGain);
                    AddFloatingText(eatTxt, _player.X, _player.Y - 0.5f, Color.LimeGreen);
                    _statusBannerText = "Você consumiu " + def.Name + " (" + eatTxt + ")!";
                    PlaySound("harvest_pop.wav");
                    return;
                }
            }

            // 2. Planting Seeds on Fazenda (60 culturas com compatibilidade climática por estação)
            if (def.Category == ItemCategory.Seed)
            {
                string plantErr = "";
                if (_world.CurrentBiome == "Fazenda" && _farming.PlantSeed(tx, ty, def.Id, _time.CurrentSeason, out plantErr))
                {
                    if (!_cheats.IsInfiniteActive(_story))
                        _inventory.RemoveItem(def.Id, 1);
                    _story.NotifyPlantedOrWatered();
                    AwardXP(SkillType.Agricultura, 20, "Plantar " + def.Name);
                    _quests.RecordFarmingAction("planted", def.Id);
                    EvaluateQuestsAndSave();
                    AddFloatingText("Plantado: " + def.Name, tx, ty, Color.LightGreen);
                    PlaySound("harvest_pop.wav");
                }
                else
                {
                    _statusBannerText = !string.IsNullOrEmpty(plantErr)
                        ? plantErr
                        : "Are a terra na Fazenda com a Enxada [1] antes de plantar sementes!";
                }
                return;
            }

            // 3. Tools
            if (slot.ItemId == "tool_enxada")
            {
                _anim.TriggerAction(AnimationState.UseHoe, 0.25f);
                if (_world.CurrentBiome == "Fazenda")
                {
                    // Colheita subterrânea de Mandioca com a Enxada!
                    FarmTileData ripeCheck = _farming.GetTile(tx, ty);
                    if (ripeCheck != null && ripeCheck.IsReadyToHarvest())
                    {
                        string hCrop; int hQty; string hErr;
                        if (_farming.TryHarvestWithTool(tx, ty, "tool_enxada", out hCrop, out hQty, out hErr))
                        {
                            if (_inventory.CanFitItem(hCrop, hQty))
                            {
                                _inventory.AddItem(hCrop, hQty);
                                ItemDefinition cDef = _inventory.GetItemDef(hCrop);
                                AwardXP(SkillType.Agricultura, 28, "Colher " + (cDef != null ? cDef.Name : hCrop));
                                AddFloatingText("+" + hQty + " " + (cDef != null ? cDef.Name : hCrop), tx, ty, Color.Gold);
                                PlaySound("harvest_pop.wav");
                                EvaluateQuestsAndSave();
                            }
                            else _statusBannerText = "Mochila cheia! Libere espaço antes de colher.";
                            return;
                        }
                    }

                    ResourceNode existingNode = _resources.GetNodeAt("Fazenda", tx, ty);
                    if (existingNode != null && existingNode.NodeType == ResourceNodeType.Bush)
                    {
                        if (!_player.ConsumeEnergy(1)) { NotifyLowEnergy(); return; }
                        string dId, bId; int dQty, bQty;
                        if (_resources.HitNode(existingNode, slot.ToolLevel, out dId, out dQty, out bId, out bQty))
                        {
                            if (!string.IsNullOrEmpty(dId)) _inventory.AddItem(dId, dQty);
                            AwardXP(SkillType.Coleta, 24, "Coletar fibra vegetal");
                            AddFloatingText("+" + dQty + " Fibra Vegetal", tx, ty, Color.LightGreen);
                            _audio.Play("Tools/hoe_clear.wav", AudioCategory.Sfx, 0.80f, 0.08f, 0f, 80);
                        }
                        return;
                    }

                    // Se o terreno já estiver arado vazio, cavar VALA DE IRRIGAÇÃO!
                    FarmTileData existingFarm = _farming.GetTile(tx, ty);
                    if (existingFarm != null && existingFarm.State != SoilState.Untilled && !existingFarm.HasCrop())
                    {
                        if (!_player.ConsumeEnergy(2)) { NotifyLowEnergy(); return; }
                        if (_farming.Irrigation.DigDitch(tx, ty, _world, _resources, _farming, IsWallOrBuildingObstacle))
                        {
                            _farming.Irrigation.ApplyDailyAutomaticIrrigation(_farming, _world, _resources, IsWallOrBuildingObstacle);
                            bool wet = _farming.Irrigation.IsFilledDitch(tx, ty);
                            AwardXP(SkillType.Agricultura, 18, "Cavar vala de irrigação");
                            AddFloatingText(wet ? "Vala com Água!" : "Vala Escavada", tx, ty, wet ? Color.DeepSkyBlue : Color.Peru);
                            _statusBannerText = wet
                                ? "Vala conectada à água! Irrigará automaticamente 1 plantação adjacente por dia."
                                : "Vala seca escavada! Conecte o canal até o córrego para encher de água.";
                            EvaluateQuestsAndSave();
                            PlaySound(wet ? "water_splash.wav" : "hoe_till.wav");
                            return;
                        }
                    }

                    if (existingNode == null && !_world.IsTileBlocked("Fazenda", tx, ty) && !_world.IsOnBridge("Fazenda", tx, ty) && !_farming.Irrigation.HasDitch(tx, ty))
                    {
                        if (!_player.ConsumeEnergy(2)) { NotifyLowEnergy(); return; }
                        if (_farming.TillTile(tx, ty))
                        {
                            _story.NotifyUsedTool();
                            AwardXP(SkillType.Agricultura, 15, "Arar terra");
                            _quests.RecordFarmingAction("tilled");
                            if (_world.GetWaterSignedDistance("Fazenda", tx, ty) < 3.0f)
                            {
                                _inventory.AddItem("argila", 1);
                                _quests.RecordResourceCollected("argila", 1);
                                AddFloatingText("+1 Argila Amazônica!", tx, ty, Color.Peru);
                            }
                            else
                            {
                                AddFloatingText("Terra Arada (Use Enxada novamente p/ Vala)", tx, ty, Color.SandyBrown);
                            }
                            EvaluateQuestsAndSave();
                            PlaySound("hoe_till.wav");
                        }
                    }
                    else
                    {
                        _statusBannerText = "Não é possível arar sobre água, pontes, valas, construções, pedras, árvores ou arbustos!";
                    }
                }
            }
            else if (slot.ItemId == "item_cantil_couro")
            {
                string cMsg;
                bool nearWater = IsNearValidFreshWaterSource(tx, ty);
                if (nearWater)
                {
                    _anim.TriggerAction(AnimationState.UseWateringCan, 0.30f);
                    bool refilled = _player.TryRefillCanteen(out cMsg);
                    _statusBannerText = cMsg;
                    if (refilled)
                    {
                        AddFloatingText("Cantil Cheio (4/4)!", _player.X, _player.Y - 0.5f, Color.DeepSkyBlue);
                        PlaySound("water_splash.wav");
                        _quests.RecordCanteenAction("filled");
                        EvaluateQuestsAndSave();
                    }
                }
                else
                {
                    bool drank = _player.TryDrinkFromCanteen(out cMsg);
                    _statusBannerText = cMsg;
                    if (drank)
                    {
                        AddFloatingText(string.Format("+35 Sede ({0})", _player.GetCanteenStateLabel()), _player.X, _player.Y - 0.5f, Color.Cyan);
                        PlaySound("water_splash.wav");
                        _quests.RecordCanteenAction("drunk");
                        EvaluateQuestsAndSave();
                    }
                }
                return;
            }
            else if (slot.ItemId == "item_cesto")
            {
                _anim.TriggerAction(AnimationState.UseHoe, 0.24f);
                if (TryCollectWithBasket(tx, ty))
                    return;
                _statusBannerText = "Cesto de Fibras: aproxime-se de plantações maduras, frutas, conchas ou recursos no chão para coletar.";
                return;
            }
            else if (slot.ItemId == "tool_regador")
            {
                _anim.TriggerAction(AnimationState.UseWateringCan, 0.28f);
                if (_world.IsWaterTile(_world.CurrentBiome, tx, ty))
                {
                    _inventory.WateringCanWater = _inventory.MaxWateringCanWater;
                    AddFloatingText("Regador Cheio!", tx, ty, Color.DeepSkyBlue);
                    PlaySound("water_splash.wav");
                    return;
                }
                if (_world.CurrentBiome == "Fazenda")
                {
                    if (_inventory.WateringCanWater <= 0)
                    {
                        _statusBannerText = "Regador vazio! Encha no córrego da fazenda, no rio da vila ou no mar.";
                        return;
                    }
                    if (!_player.ConsumeEnergy(2)) { NotifyLowEnergy(); return; }
                    if (_farming.WaterTile(tx, ty))
                    {
                        _inventory.WateringCanWater--;
                        _story.NotifyPlantedOrWatered();
                        AwardXP(SkillType.Agricultura, 12, "Regar plantação");
                        _quests.RecordFarmingAction("watered");
                        EvaluateQuestsAndSave();
                        AddFloatingText("Regado!", tx, ty, Color.DeepSkyBlue);
                        FarmTileData ft;
                        bool hasCrop = _farming.Tiles.TryGetValue(tx + "," + ty, out ft) && ft.HasCrop();
                        _audio.Play(hasCrop ? "Tools/water_plant.wav" : "Tools/water_pour.wav", AudioCategory.Sfx, 0.82f, 0.08f, 0f, 100);
                    }
                }
            }
            else if (slot.ItemId == "tool_lanca_madeira" || slot.ItemId == "tool_lanca_reforcada" || slot.ItemId == "tool_lanca_avancada")
            {
                if (slot.IsBroken())
                {
                    _statusBannerText = "Sua Lança está quebrada (0 durabilidade)! Repare na Forja ou substitua.";
                    AddFloatingText("Arma Quebrada!", _player.X, _player.Y - 0.6f, Color.OrangeRed);
                    return;
                }
                _anim.TriggerAction(AnimationState.UseAxe, 0.24f);
                _audio.Play("Tools/machete_swing.wav", AudioCategory.Sfx, 0.78f, 0.12f, 0f, 80);
                int tierBonus = slot.ItemId == "tool_lanca_avancada" ? 14 : (slot.ItemId == "tool_lanca_reforcada" ? 7 : 0);

                // Lança: alcance maior (3.2 tiles) e recuo moderado (0.95 tiles)
                if (_wildlife.Jaguar.IsActive && string.Equals(_wildlife.Jaguar.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    float jdx = _wildlife.Jaguar.X - _player.X, jdy = _wildlife.Jaguar.Y - _player.Y;
                    if (jdx * jdx + jdy * jdy <= 3.2f * 3.2f)
                    {
                        bool fled; string jMsg;
                        if (_wildlife.DamageJaguar(18 + tierBonus + slot.ToolLevel * 4, out fled, out jMsg))
                        {
                            slot.ConsumeDurability(1);
                            AwardXP(SkillType.Caca, fled ? 75 : 25, "Golpear Onça com Lança");
                            AddFloatingText("Golpe de Lança!", _wildlife.Jaguar.X, _wildlife.Jaguar.Y - 0.5f, Color.Gold);
                            _statusBannerText = jMsg;
                            return;
                        }
                    }
                }
                for (int ci = 0; ci < _creatures.Creatures.Count; ci++)
                {
                    NocturnalCreature nc = _creatures.Creatures[ci];
                    if (nc.IsDead || !string.Equals(nc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    float ndx = nc.X - _player.X, ndy = nc.Y - _player.Y;
                    if (ndx * ndx + ndy * ndy <= 3.2f * 3.2f)
                    {
                        bool killed;
                        int sdmg = 18 + tierBonus + slot.ToolLevel * 4;
                        if (_creatures.DamageCreature(nc, sdmg, _player.X, _player.Y, out killed, 0.95f, _world, _resources))
                        {
                            slot.ConsumeDurability(1);
                            _story.RecordCreatureDiscovered(nc.Type.ToString());
                            AwardXP(SkillType.Caca, killed ? 60 : 20, "Combate com Lança");
                            AddFloatingText(killed ? "Derrotado!" : ("-" + sdmg + " HP"), nc.X, nc.Y - 0.5f, killed ? Color.Gold : Color.OrangeRed);
                            if (killed) _player.Gold += 15;
                            return;
                        }
                    }
                }
            }
            else if (slot.ItemId == "tool_facao" || slot.ItemId == "tool_facao_reforcado" || slot.ItemId == "tool_facao_avancado")
            {
                if (slot.IsBroken())
                {
                    _statusBannerText = "Seu Facão está quebrado (0 durabilidade)! Repare na Forja ou substitua.";
                    AddFloatingText("Arma Quebrada!", _player.X, _player.Y - 0.6f, Color.OrangeRed);
                    return;
                }
                _anim.TriggerAction(AnimationState.UseAxe, 0.22f);
                _audio.Play("Tools/machete_swing.wav", AudioCategory.Sfx, 0.80f, 0.08f, 0f, 80);
                int fTierBonus = slot.ItemId == "tool_facao_avancado" ? 15 : (slot.ItemId == "tool_facao_reforcado" ? 8 : 0);

                // 0. Colheita de Cana-de-açúcar com Facão!
                if (_world.CurrentBiome == "Fazenda")
                {
                    string hCrop; int hQty; string hErr;
                    if (_farming.TryHarvestWithTool(tx, ty, "tool_facao", out hCrop, out hQty, out hErr))
                    {
                        if (_inventory.CanFitItem(hCrop, hQty))
                        {
                            _inventory.AddItem(hCrop, hQty);
                            slot.ConsumeDurability(1);
                            ItemDefinition cDef = _inventory.GetItemDef(hCrop);
                            AddFloatingText("+" + hQty + " " + (cDef != null ? cDef.Name : hCrop), tx, ty, Color.Gold);
                            PlaySound("harvest_pop.wav");
                            EvaluateQuestsAndSave();
                        }
                        return;
                    }
                }

                // 1. Melee attack against active Onça-Pintada
                if (_wildlife.Jaguar.IsActive && string.Equals(_wildlife.Jaguar.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    float jdx = _wildlife.Jaguar.X - _player.X;
                    float jdy = _wildlife.Jaguar.Y - _player.Y;
                    if (jdx * jdx + jdy * jdy <= 2.4f * 2.4f)
                    {
                        bool fled; string jMsg;
                        if (_wildlife.DamageJaguar(14 + fTierBonus + slot.ToolLevel * 4, out fled, out jMsg))
                        {
                            slot.ConsumeDurability(1);
                            AwardXP(SkillType.Caca, fled ? 75 : 25, "Defender-se da Onça-Pintada");
                            AddFloatingText("Golpe na Onça!", _wildlife.Jaguar.X, _wildlife.Jaguar.Y - 0.5f, Color.Gold);
                            _statusBannerText = jMsg;
                            return;
                        }
                    }
                }

                // 1b. Melee attack against Nocturnal Creatures (Saci-Pererê, Slimes, Anacondas, Fantasmas)
                for (int ci = 0; ci < _creatures.Creatures.Count; ci++)
                {
                    NocturnalCreature nc = _creatures.Creatures[ci];
                    if (nc.IsDead || !string.Equals(nc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    float ndx = nc.X - _player.X, ndy = nc.Y - _player.Y;
                    if (ndx * ndx + ndy * ndy <= 2.5f * 2.5f)
                    {
                        bool killed;
                        int mdmg = 16 + fTierBonus + slot.ToolLevel * 4;
                        if (_creatures.DamageCreature(nc, mdmg, _player.X, _player.Y, out killed))
                        {
                            slot.ConsumeDurability(1);
                            _story.RecordCreatureDiscovered(nc.Type.ToString());
                            AwardXP(SkillType.Caca, killed ? 60 : 20, "Combate com Facão");
                            AddFloatingText(killed ? "Derrotado!" : ("-" + mdmg + " HP"), nc.X, nc.Y - 0.5f, killed ? Color.Gold : Color.OrangeRed);
                            if (killed) _player.Gold += 15;
                            return;
                        }
                    }
                }

                // 2. Melee attack against damageable animal (including Jacaré!)
                AnimalData hitA = _animals.GetAnimalNear(_world.CurrentBiome, tx, ty) ?? _animals.GetAnimalNear(_world.CurrentBiome, _player.X, _player.Y);
                if (hitA != null && !hitA.IsDeadAndRemoved && !hitA.IsDying)
                {
                    float adx = hitA.X - _player.X; float ady = hitA.Y - _player.Y;
                    if (adx * adx + ady * ady <= 2.35f * 2.35f)
                    {
                        int dmg = hitA.ApplyArrowDamage(12 + slot.ToolLevel * 4, _player.X, _player.Y);
                        AwardXP(SkillType.Caca, hitA.HP <= 0 ? 55 : 20, "Golpear " + hitA.GetDisplayName() + " com Facão");
                        AddFloatingText("-" + dmg + " HP", hitA.X, hitA.Y - 0.5f, Color.OrangeRed);
                        if (hitA.HP <= 0) { _quests.RecordAnimalHunted(hitA.Species.ToString(), true); EvaluateQuestsAndSave(); }
                        return;
                    }
                }

                // 3. Vegetation / Fruit Tree harvest (1x per day per fruit tree) — blocks big trees & rocks!
                ResourceNode node = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
                if (node != null)
                {
                    if (node.NodeType == ResourceNodeType.Bush)
                    {
                        string dId, bId; int dQty, bQty;
                        if (_resources.HitNode(node, slot.ToolLevel, out dId, out dQty, out bId, out bQty))
                        {
                            if (!string.IsNullOrEmpty(dId)) _inventory.AddItem(dId, dQty);
                            if (!string.IsNullOrEmpty(bId) && bQty > 0) _inventory.AddItem(bId, bQty);
                            AwardXP(SkillType.Coleta, 22, "Cortar arbusto com Facão");
                            _audio.Play("Tools/machete_bush.wav", AudioCategory.Sfx, 0.85f, 0.08f, 0f, 80);
                            AddFloatingText("Arbusto cortado!", tx, ty, Color.LightGreen);
                        }
                    }
                    else if (node.NodeType == ResourceNodeType.Tree)
                    {
                        string fId; int fQty; string fMsg;
                        if (_resources.TryHarvestFruitWithMachete(node, GetCurrentDayKey(), out fId, out fQty, out fMsg))
                        {
                            for (int fi = 0; fi < fQty; fi++)
                            {
                                _groundItems.Items.Add(new WorldGroundItem
                                {
                                    Id = "fruit_" + Guid.NewGuid().ToString("N").Substring(0, 6),
                                    Biome = _world.CurrentBiome,
                                    X = node.X + (fi - 0.5f) * 0.45f,
                                    Y = node.Y + 0.65f,
                                    ItemId = fId,
                                    Quantity = 1
                                });
                            }
                            AwardXP(SkillType.Coleta, 25, "Colher frutos com Facão");
                            _quests.RecordFarmingAction("fruit", fId);
                            _audio.Play("Tools/machete_bush.wav", AudioCategory.Sfx, 0.85f, 0.08f, 0f, 80);
                            AddFloatingText("+" + fQty + " Frutos no chão!", tx, ty - 0.4f, Color.Gold);
                            EvaluateQuestsAndSave();
                        }
                        _statusBannerText = fMsg;
                    }
                    else if (node.NodeType == ResourceNodeType.Rock || node.NodeType != ResourceNodeType.Stump && node.NodeType != ResourceNodeType.SeaShell)
                    {
                        _statusBannerText = "O Facão não corta pedras ou minérios! Use a Picareta.";
                    }
                }
            }
            else if (slot.ItemId == "tool_machado")
            {
                _anim.TriggerAction(AnimationState.UseAxe, 0.26f);
                ResourceNode node = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
                if (node != null && (node.NodeType == ResourceNodeType.Tree || node.NodeType == ResourceNodeType.Stump || node.NodeType == ResourceNodeType.Bush))
                {
                    if (node.IsBorderTree)
                    {
                        _statusBannerText = "Esta árvore faz parte da floresta natural de divisa da fazenda.";
                        return;
                    }
                    // Ethical conservation rule: Pau-Brasil is a protected Brazilian tree!
                    // Global daily limit of 2 units per in-game day across all Pau-Brasil trees in the entire world!
                    if (node.NodeType == ResourceNodeType.Tree && node.Species == TreeSpecies.PauBrasil)
                    {
                        int pbGot;
                        string pbMsg;
                        if (_story.TryCollectPauBrasilWood(_inventory, 1, out pbGot, out pbMsg))
                        {
                            AwardXP(SkillType.Carpintaria, 25, "Recolher madeira reaproveitada de Pau-Brasil");
                            AwardXP(SkillType.Coleta, 20, "Preservação de Pau-Brasil");
                            PlaySound("harvest_pop.wav");
                            AddFloatingText(string.Format("+{0} Madeira de Pau-Brasil ({1}/2 hoje)", pbGot, _story.Progress.PauBrasilCollectedToday), tx, ty, Color.Gold);
                        }
                        else
                        {
                            PlaySound("menu_click.wav");
                            AddFloatingText("Limite Diário (2/2)!", tx, ty, Color.OrangeRed);
                        }
                        _statusBannerText = pbMsg;
                        return;
                    }
                    if (!_player.ConsumeEnergy(node.NodeType == ResourceNodeType.Bush ? 1 : 3)) { NotifyLowEnergy(); return; }
                    bool wasTree = (node.NodeType == ResourceNodeType.Tree);
                    string dropId, bonusId; int dropQty, bonusQty;
                    bool destroyed = _resources.HitNode(node, slot.ToolLevel, out dropId, out dropQty, out bonusId, out bonusQty,
                        _player.X, IsWallOrBuildingObstacle, true);
                    _audio.Play(node.NodeType == ResourceNodeType.Bush ? "Tools/hoe_clear.wav" : "Tools/axe_chop.wav", AudioCategory.Sfx, 0.88f, 0.09f, 0f, 80);
                    if (destroyed && wasTree)
                    {
                        // Tree begins progressive falling animation! Creak plays now; impact sound & resources trigger when it hits the ground!
                        _audio.Play("Tools/tree_creak.wav", AudioCategory.Sfx, 0.85f, 0.05f, 0f, 80);
                        AddFloatingText("Madeira rachando...", tx, ty, Color.Gold);
                        return;
                    }
                    if (destroyed && !string.IsNullOrEmpty(dropId))
                    {
                        _inventory.AddItem(dropId, dropQty);
                        _story.NotifyCollectedResource();
                        if (!string.IsNullOrEmpty(dropId) && dropQty > 0)
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, dropId, dropQty, _world, _resources, _modular, _placed, -0.25f, 0.15f);
                        if (node.NodeType == ResourceNodeType.Bush)
                        {
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, "cipo", 1, _world, _resources, _modular, _placed, 0.25f, -0.15f);
                            AwardXP(SkillType.Coleta, 24, "Coletar arbusto e cipó");
                        }
                        else
                        {
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, "cipo", 1, _world, _resources, _modular, _placed, 0.3f, -0.2f);
                            string spWood = "madeira_ipe_amarelo";
                            switch (node.Species)
                            {
                                case TreeSpecies.IpeAmarelo: spWood = "madeira_ipe_amarelo"; break;
                                case TreeSpecies.IpeRoxo: spWood = "madeira_ipe_roxo"; break;
                                case TreeSpecies.Mangueira: spWood = "madeira_mangueira"; break;
                                case TreeSpecies.Jabuticabeira: spWood = "madeira_jabuticabeira"; break;
                                case TreeSpecies.Coqueiro:
                                    spWood = "madeira_coqueiro";
                                    _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, "palha", 2, _world, _resources, _modular, _placed, 0.4f, 0.3f);
                                    break;
                            }
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, spWood, 3, _world, _resources, _modular, _placed, 0.2f, 0.25f);
                            AwardXP(SkillType.Carpintaria, 32, "Cortar madeira de " + ResourceSystem.GetSpeciesDisplayName(node.Species));
                        }
                        if (!string.IsNullOrEmpty(bonusId) && bonusQty > 0)
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, bonusId, bonusQty, _world, _resources, _modular, _placed, -0.25f, -0.25f);
                        AddFloatingText(dropId == "fibra" ? "Fibra no chão!" : "Madeira no chão!", tx, ty, Color.BurlyWood);
                    }
                    else
                    {
                        AddFloatingText("Chop! (" + ResourceSystem.GetSpeciesDisplayName(node.Species) + ")", tx, ty, Color.Orange);
                    }
                }
            }
            else if (slot.ItemId == "tool_picareta")
            {
                _anim.TriggerAction(AnimationState.UsePickaxe, 0.26f);
                if (_world.CurrentBiome == "Mina")
                {
                    ResourceNode mNode = _mining.GetMineNodeAt(tx, ty);
                    if (mNode != null)
                    {
                        if (!_player.ConsumeEnergy(3)) { NotifyLowEnergy(); return; }
                        string dropId; int dropQty;
                        bool broken = _mining.HitMineNode(mNode, slot.ToolLevel, out dropId, out dropQty);
                        bool isOre = mNode.NodeType != ResourceNodeType.Rock;
                        _audio.Play(isOre ? "Tools/pickaxe_ore.wav" : "Tools/pickaxe_rock.wav", AudioCategory.Sfx, 0.86f, 0.08f, 0f, 80);
                        if (broken) _audio.Play("Tools/rock_break.wav", AudioCategory.Sfx, 0.88f, 0.07f, 0f, 80);
                        if (broken && !string.IsNullOrEmpty(dropId))
                        {
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, dropId, dropQty, _world, _resources, _modular, _placed, 0f, 0.1f);
                            AwardXP(SkillType.Mineracao, isOre ? 45 : 30, "Minerar " + dropId);
                        _quests.RecordResourceCollected(dropId, dropQty);
                        _quests.RecordMineFloor(_mining.DeepestFloorReached);
                        EvaluateQuestsAndSave();
                            ItemDefinition dDef = _inventory.GetItemDef(dropId);
                            AddFloatingText((dDef != null ? dDef.Name : dropId) + " x" + dropQty, tx, ty, Color.Gold);
                        }
                    }
                }
                else
                {
                    ResourceNode rNode = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
                    if (rNode != null && (rNode.NodeType == ResourceNodeType.Rock || rNode.NodeType == ResourceNodeType.CopperRock ||
                        rNode.NodeType == ResourceNodeType.IronRock || rNode.NodeType == ResourceNodeType.GoldRock || rNode.NodeType == ResourceNodeType.CoalRock))
                    {
                        if (!_player.ConsumeEnergy(3)) { NotifyLowEnergy(); return; }
                        bool wasCommonRock = (rNode.NodeType == ResourceNodeType.Rock);
                        string dropId, bonusId; int dropQty, bonusQty;
                        bool broken = _resources.HitNode(rNode, slot.ToolLevel, out dropId, out dropQty, out bonusId, out bonusQty);
                        _audio.Play(!wasCommonRock ? "Tools/pickaxe_ore.wav" : "Tools/pickaxe_rock.wav", AudioCategory.Sfx, 0.86f, 0.08f, 0f, 80);
                        if (broken) _audio.Play("Tools/rock_break.wav", AudioCategory.Sfx, 0.88f, 0.07f, 0f, 80);
                        if (broken && !string.IsNullOrEmpty(dropId))
                        {
                            _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, dropId, dropQty, _world, _resources, _modular, _placed, 0f, 0.1f);
                            ItemDefinition dDef = _inventory.GetItemDef(dropId);
                            AwardXP(SkillType.Mineracao, !wasCommonRock ? 42 : 28, "Quebrar rocha");
                            AddFloatingText((dDef != null ? dDef.Name : dropId) + " x" + dropQty, tx, ty, Color.Silver);

                            // Chances independentes ao quebrar pedras comuns: 15% Sílex + 5% Obsidiana!
                            if (wasCommonRock)
                            {
                                bool gotFlint, gotObsidian;
                                ResourceSystem.RollStoneBonusDrops(_trapRng, out gotFlint, out gotObsidian);
                                if (gotFlint)
                                {
                                    _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, "silex", 1, _world, _resources, _modular, _placed, 0.25f, 0.15f);
                                    AddFloatingText("+1 Sílex!", tx, ty - 0.5f, Color.LightSteelBlue);
                                }
                                if (gotObsidian)
                                {
                                    _groundItems.SpawnResourceDrop(_world.CurrentBiome, tx, ty, "obsidiana", 1, _world, _resources, _modular, _placed, -0.25f, 0.15f);
                                    AddFloatingText("+1 Obsidiana Rara!", tx, ty - 0.9f, Color.MediumOrchid);
                                }
                            }
                        }
                    }
                    else if (_world.CurrentBiome == "Fazenda" && _farming.UntillTile(tx, ty))
                    {
                        AddFloatingText("Terra Desfeita", tx, ty, Color.LightGreen);
                        PlaySound("hoe_till.wav");
                    }
                }
            }
            else if (slot.ItemId == "tool_vara_pesca")
            {
                if (_world.IsWaterTile(_world.CurrentBiome, tx, ty))
                {
                    if (!_player.ConsumeEnergy(4)) { NotifyLowEnergy(); return; }
                    _anim.TriggerAction(AnimationState.Fishing, 0.35f);
                    _fishing.StartCast(tx, ty, _world.CurrentBiome, _time, _fishCatalog);
                    PlaySound("fish_cast.wav");
                    _statusBannerText = "Linha lançada! Aguarde o indicador (!) na água e aperte [Espaço]!";
                }
                else
                {
                    _statusBannerText = "Aproxime-se da água (Córrego da Fazenda, Rio da Vila, Serra ou Praia) de frente para pescar!";
                }
            }
        }

        private void NotifyLowEnergy()
        {
            _statusBannerText = "Energia insuficiente! Coma algum alimento ou vá dormir na Cama da sua Casa.";
            AddFloatingText("Sem Energia!", _player.X, _player.Y - 0.5f, Color.Red);
        }

        private void InteractWithWorld()
        {
            int tx, ty;
            _player.GetTargetTile(out tx, out ty);
            _player.FaceTowardTile(tx, ty);
            if (_player.UseMouseTargeting)
            {
                _player.EvaluateTargetValidity(tx, ty, IsWallOrBuildingObstacle);
                if (_player.IsMouseTargetBlockedByObstacle)
                {
                    _statusBannerText = "Não é possível interagir através de paredes ou construções!";
                    return;
                }
            }
            int ptx = _player.GetTileX();
            int pty = _player.GetTileY();

            // 000. Collect Recoverable Grounded Arrows or Hunting Loot Drops ([E] or Right-Click, respecting 10-slot backpack!)
            string huntLootMsg;
            if (_bow.TryCollectNearbyArrowsAndLoot(_world.CurrentBiome, _player.X, _player.Y, _inventory, out huntLootMsg)
                || _bow.TryCollectNearbyArrowsAndLoot(_world.CurrentBiome, tx, ty, _inventory, out huntLootMsg))
            {
                PlaySound("harvest_pop.wav");
                _statusBannerText = huntLootMsg;
                AddFloatingText(huntLootMsg, _player.X, _player.Y - 0.6f, Color.Gold);
                return;
            }
            else if (!string.IsNullOrEmpty(huntLootMsg))
            {
                _statusBannerText = huntLootMsg;
                AddFloatingText("Mochila Cheia!", _player.X, _player.Y - 0.6f, Color.Red);
                return;
            }

            // 00. Toggle Modular Door Open/Closed with [E] (continuous entry without teleport!)
            bool doorNowOpen;
            if (_modular.ToggleDoorNear(_world.CurrentBiome, tx, ty, out doorNowOpen))
            {
                _audio.Play(doorNowOpen ? "NPCs/door_open.wav" : "NPCs/door_close.wav", AudioCategory.Sfx, 0.78f, 0.05f, 0f, 120);
                _statusBannerText = doorNowOpen ? "Porta aberta — caminhe para dentro da casa!" : "Porta fechada.";
                return;
            }

            // 00b. Drink Fresh Creek / River Water with [E] to restore Thirst (Sede)!
            if (_world.CurrentBiome != "Praia" && (_world.IsWaterTile(_world.CurrentBiome, tx, ty) || _world.GetWaterSignedDistance(_world.CurrentBiome, _player.X, _player.Y) < 0.85f)
                && _player.Thirst < _player.MaxThirst)
            {
                _player.DrinkFreshWater(45);
                PlaySound("water_splash.wav");
                AddFloatingText("+45 Sede (Água Fresca)!", _player.X, _player.Y - 0.5f, Color.DeepSkyBlue);
                _statusBannerText = "Você bebeu água fresca do córrego (+45 Sede)!";
                return;
            }

            // 0. Interact with Player's Constructed Amazonian House (enter door or open construction UI)
            if (_house.Data.HasSitePlaced && string.Equals(_world.CurrentBiome, _house.Data.Biome, StringComparison.OrdinalIgnoreCase))
            {
                if (_house.IsAtDoor(_world.CurrentBiome, ptx, pty) || _house.IsAtDoor(_world.CurrentBiome, tx, ty))
                {
                    // Update Casa exit portal to return right outside the player's constructed door!
                    List<PortalInfo> casaPortals;
                    if (_world.Portals.TryGetValue("Casa", out casaPortals))
                    {
                        foreach (PortalInfo cp in casaPortals)
                        {
                            cp.TargetX = _house.DoorTileX;
                            cp.TargetY = _house.DoorTileY + 1.2f;
                        }
                    }
                    _world.CurrentBiome = "Casa";
                    _player.X = 12.5f;
                    _player.Y = 17.5f;
                    _audio.Play("NPCs/door_open.wav", AudioCategory.Sfx, 0.80f, 0.05f, 0f, 150);
                    UpdateCamera(0f, true);
                    _statusBannerText = "Bem-vindo à sua " + _house.GetHouseLevelTitle() + "! Use móveis fabricados para decorar.";
                    return;
                }
                if (!_house.IsHouseFinished &&
                    tx >= _house.Data.TileX - 1 && tx <= _house.Data.TileX + _house.Data.WidthTiles &&
                    ty >= _house.Data.TileY - 1 && ty <= _house.Data.TileY + _house.Data.HeightTiles)
                {
                    _showConstructionModal = true;
                    PlaySound("menu_click.wav");
                    return;
                }
            }

            // 0b. Interact with Placed Objects (Containers & Masonry/Crafting Stations)
            PlacedObject nearObj = _placed.GetNear(_world.CurrentBiome, tx, ty) ?? _placed.GetNear(_world.CurrentBiome, ptx, pty);
            if (nearObj != null)
            {
                if (nearObj.StationType == ProductionStationType.FishingShopCounter)
                {
                    NPCData merch = _npcs.FindMerchantWorkingAtCounter(ProductionStationType.FishingShopCounter, _world.CurrentBiome, nearObj.TileX, nearObj.TileY, _time);
                    if (merch == null)
                    {
                        _statusBannerText = "Loja de Pesca fechada no momento! Velho Mateus atende no balcão das 08:00 às 18:00.";
                        AddFloatingText("Fechado (08:00–18:00)", nearObj.TileX, nearObj.TileY - 0.5f, Color.Wheat);
                        PlaySound("menu_click.wav");
                        return;
                    }
                    merch.FaceToward(_player.X, _player.Y);
                    merch.InteractionAnimTimer = 0.45f;
                    _showFishingShopModal = true;
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.StationType == ProductionStationType.GeneralShopCounter)
                {
                    NPCData merch = _npcs.FindMerchantWorkingAtCounter(ProductionStationType.GeneralShopCounter, _world.CurrentBiome, nearObj.TileX, nearObj.TileY, _time);
                    if (merch == null)
                    {
                        _statusBannerText = "Armazém fechado no momento! Helena atende atrás do balcão das 08:00 às 18:00.";
                        AddFloatingText("Fechado (08:00–18:00)", nearObj.TileX, nearObj.TileY - 0.5f, Color.Wheat);
                        PlaySound("menu_click.wav");
                        return;
                    }
                    merch.FaceToward(_player.X, _player.Y);
                    merch.InteractionAnimTimer = 0.45f;
                    _showShopModal = true;
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.StationType == ProductionStationType.ForgeCounter)
                {
                    NPCData merch = _npcs.FindMerchantWorkingAtCounter(ProductionStationType.ForgeCounter, _world.CurrentBiome, nearObj.TileX, nearObj.TileY, _time);
                    if (merch == null)
                    {
                        _statusBannerText = "Forja fechada no momento! Bastião atende atrás do balcão das 08:00 às 18:00.";
                        AddFloatingText("Fechado (08:00–18:00)", nearObj.TileX, nearObj.TileY - 0.5f, Color.Wheat);
                        PlaySound("menu_click.wav");
                        return;
                    }
                    merch.FaceToward(_player.X, _player.Y);
                    merch.InteractionAnimTimer = 0.45f;
                    _showForgeModal = true;
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.StationType == ProductionStationType.TownHallCounter)
                {
                    NPCData merch = _npcs.FindMerchantWorkingAtCounter(ProductionStationType.TownHallCounter, _world.CurrentBiome, nearObj.TileX, nearObj.TileY, _time);
                    if (merch != null) { merch.FaceToward(_player.X, _player.Y); merch.InteractionAnimTimer = 0.45f; }
                    _statusBannerText = merch != null
                        ? "Prefeitura de Vila Yacanto — Dom Ramiro está atendendo no balcão!"
                        : "Prefeitura de Vila Yacanto — Horário de atendimento: 08:00 às 18:00.";
                    AddFloatingText("Prefeitura", nearObj.TileX, nearObj.TileY, Color.Gold);
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.StationType == ProductionStationType.Campfire)
                {
                    _activeCampfireModal = nearObj;
                    _quests.RecordCampfireAction("lit");
                    EvaluateQuestsAndSave();
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.StationType != ProductionStationType.None)
                {
                    string stMsg; bool openCraft;
                    if (_placed.InteractWithStation(nearObj, _inventory, out stMsg, out openCraft))
                    {
                        _statusBannerText = stMsg;
                        AddFloatingText(nearObj.Name, nearObj.TileX, nearObj.TileY, Color.Gold);
                        PlaySound(openCraft ? "menu_click.wav" : "wood_chop.wav");
                        if (openCraft) _showCraftingModal = true;
                        return;
                    }
                }
                if (nearObj.ItemId == "item_tocha")
                {
                    string tMsg;
                    if (nearObj.IsLit)
                        _placed.ExtinguishManually(nearObj, out tMsg);
                    else
                        _placed.TryLightWithFlint(nearObj, _inventory, out tMsg);
                    nearObj.SpriteKey = nearObj.IsLit ? "Furniture/tocha_acesa.png" : "Furniture/tocha_apagada.png";
                    _statusBannerText = tMsg;
                    AddFloatingText(nearObj.IsLit ? "Tocha Acesa!" : "Tocha Apagada", nearObj.TileX, nearObj.TileY, nearObj.IsLit ? Color.Gold : Color.Silver);
                    PlaySound("menu_click.wav");
                    EvaluateQuestsAndSave();
                    return;
                }
                if (nearObj.ItemId == "item_barril")
                {
                    _activeBarrelModal = nearObj;
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.ItemId == "item_armadilha_laco")
                {
                    AnimalData retAnim; string trapMsg;
                    string dateLbl = string.Format("Dia {0} de {1} (Ano {2})", _time.Day, _time.CurrentSeason, _time.Year);
                    if (SnareTrapSystem.TryRetrieveCapturedAnimal(nearObj, _animals, dateLbl, out retAnim, out trapMsg))
                    {
                        AwardXP(SkillType.Pecuaria, 45, "Capturar " + retAnim.GetDisplayName());
                        PlaySound("coin_chime.wav");
                        SaveCurrentGame();
                    }
                    else PlaySound("menu_click.wav");
                    _statusBannerText = trapMsg;
                    return;
                }
                if (nearObj.IsContainer)
                {
                    _activeContainerModal = nearObj;
                    _quests.RecordContainerAction("opened");
                    EvaluateQuestsAndSave();
                    PlaySound("menu_click.wav");
                    return;
                }
                if (nearObj.ItemId == "item_cama" || nearObj.ItemId == "item_cama_rural")
                {
                    BeginEndOfDayClosingSequence();
                    return;
                }
            }

            // 0c. Pick up any dropped item on the ground nearby with [E]
            WorldGroundItem nearGround = _groundItems.FindNear(_world.CurrentBiome, _player.X, _player.Y, 1.85f);
            if (nearGround != null)
            {
                string gMsg;
                if (_groundItems.TryPickup(nearGround, _inventory, out gMsg))
                {
                    PlaySound("menu_click.wav");
                    AddFloatingText("Recolhido!", nearGround.X, nearGround.Y, Color.LightGreen);
                }
                if (!string.IsNullOrEmpty(gMsg)) _statusBannerText = gMsg;
                return;
            }

            // 1. Harvest ready crop on Fazenda (only if 10-slot backpack has space!)
            if (_world.CurrentBiome == "Fazenda")
            {
                FarmTileData readyTile = _farming.GetTile(tx, ty);
                if (readyTile == null || !readyTile.IsReadyToHarvest())
                    readyTile = _farming.GetTile(ptx, pty);

                if (readyTile != null && readyTile.IsReadyToHarvest() && !_inventory.CanFitItem(readyTile.CropId, 1))
                {
                    _statusBannerText = _inventory.LastFullBackpackMessage ?? "Mochila cheia (20/20 espaços)! Guarde itens antes de colher.";
                    AddFloatingText("Mochila Cheia!", readyTile.X, readyTile.Y, Color.Red);
                    return;
                }

                string harvested = _farming.TryHarvest(tx, ty);
                if (harvested == null)
                    harvested = _farming.TryHarvest(ptx, pty);

                if (!string.IsNullOrEmpty(harvested))
                {
                    _inventory.AddItem(harvested, 1);
                    AwardXP(SkillType.Agricultura, 35, "Colher " + harvested);
                    _quests.RecordFarmingAction("harvested", harvested);
                    EvaluateQuestsAndSave();
                    ItemDefinition cDef = _inventory.GetItemDef(harvested);
                    AddFloatingText("Colheu: " + (cDef != null ? cDef.Name : harvested) + "!", tx, ty, Color.Gold);
                    PlaySound("harvest_pop.wav");
                    return;
                }
            }

            // 2. Collect Beach SeaShell or Farm Bush Fiber (only if 10-slot backpack has space!)
            ResourceNode shellNode = _resources.GetNodeAt(_world.CurrentBiome, tx, ty)
                                     ?? _resources.GetNodeAt(_world.CurrentBiome, ptx, pty);
            if (shellNode != null && shellNode.NodeType == ResourceNodeType.SeaShell)
            {
                if (!_inventory.CanFitItem("concha", 1))
                {
                    _statusBannerText = "Mochila cheia (20/20 espaços)! Não foi possível coletar a Concha Marinha.";
                    AddFloatingText("Mochila Cheia!", shellNode.X, shellNode.Y, Color.Red);
                    return;
                }
                _inventory.AddItem("concha", 1);
                _resources.RemoveNode(shellNode);
                AddFloatingText("+1 Concha Marinha!", shellNode.X, shellNode.Y, Color.Pink);
                PlaySound("harvest_pop.wav");
                return;
            }
            if (shellNode != null && shellNode.NodeType == ResourceNodeType.Bush)
            {
                int fQty = shellNode.DropCount > 0 ? shellNode.DropCount : 2;
                if (!_inventory.CanFitItem("fibra", fQty))
                {
                    _statusBannerText = "Mochila cheia (20/20 espaços)! Não foi possível coletar Fibra Vegetal.";
                    AddFloatingText("Mochila Cheia!", shellNode.X, shellNode.Y, Color.Red);
                    return;
                }
                _inventory.AddItem("fibra", fQty);
                _resources.RemoveNode(shellNode);
                AddFloatingText("+2 Fibra Vegetal!", shellNode.X, shellNode.Y, Color.LightGreen);
                PlaySound("harvest_pop.wav");
                return;
            }

            // 3. Descend Ladder in Mina
            if (_world.CurrentBiome == "Mina" && _mining.LadderRevealed)
            {
                if ((Math.Abs(tx - _mining.LadderX) <= 1 && Math.Abs(ty - _mining.LadderY) <= 1) ||
                    (ptx == _mining.LadderX && pty == _mining.LadderY))
                {
                    _mining.GenerateFloor(_mining.CurrentFloor + 1);
                    _player.X = 10f;
                    _player.Y = 2.5f;
                    UpdateCamera(0f, true);
                    AddFloatingText("Desceu para o Andar " + _mining.CurrentFloor + "!", _player.X, _player.Y, Color.Cyan);
                    PlaySound("step.wav");
                    return;
                }
            }

            // 3b. Interact with Farm Animals (Coelhos, Galinhas, Patos, Pacas)
            AnimalData nearAnimal = _animals.GetAnimalNear(_world.CurrentBiome, tx, ty)
                                 ?? _animals.GetAnimalNear(_world.CurrentBiome, _player.X, _player.Y);
            if (nearAnimal != null)
            {
                _anim.TriggerAction(AnimationState.Interact, 0.24f);
                string snd;
                _statusBannerText = _animals.InteractWithAnimal(nearAnimal, _inventory, out snd);
                AwardXP(SkillType.Pecuaria, 30, "Interagir com " + nearAnimal.GetDisplayName());
                if (nearAnimal.Species == AnimalSpecies.Coelho || nearAnimal.Species == AnimalSpecies.Paca)
                    AwardXP(SkillType.Caca, 32, "Rastrear e observar fauna: " + nearAnimal.GetDisplayName());
                PlaySound(snd);
                _selectedAnimalModal = nearAnimal;
                _isRenamingAnimal = false;
                AddFloatingText(nearAnimal.GetDisplayName(), nearAnimal.X, nearAnimal.Y - 0.5f, Color.LightYellow);
                return;
            }

            // 3a-0. Atividades das Festividades Brasileiras na Praça Central da Vila (Caça aos Ovos & Palco de Atividades!)
            if (string.Equals(_world.CurrentBiome, "Vila", StringComparison.OrdinalIgnoreCase) && _festivals.ActiveFestival != null)
            {
                int foundEggs;
                if (_festivals.TryCollectEasterEggNear(_player.X, _player.Y, _story, out foundEggs))
                {
                    AddFloatingText(string.Format("Ovo {0}/6!", foundEggs), _player.X, _player.Y - 0.6f, Color.Gold);
                    _statusBannerText = string.Format("Você encontrou um Ovo de Páscoa decorado! ({0}/6 encontrados)", foundEggs);
                    PlaySound("coin_chime.wav");
                    SaveCurrentGame();
                    return;
                }
                float fdx = _player.X - 53f, fdy = _player.Y - 42f;
                if (fdx * fdx + fdy * fdy <= 6.5f)
                {
                    FestivalActivityResult actRes = _festivals.ParticipateInMainActivity(_festivals.ActiveFestival, _time.Year, _inventory, _story);
                    _statusBannerText = actRes.Message;
                    PlaySound(actRes.Success ? _festivals.ActiveFestival.MusicCueKey : "menu_click.wav");
                    if (actRes.Success)
                    {
                        AddFloatingText("FESTIVIDADE!", _player.X, _player.Y - 0.8f, Color.Gold);
                        SaveCurrentGame();
                    }
                    return;
                }
            }

            // 3a. Interação com Iara (visitas posteriores no templo) e com os 10 Altares no Templo Asteca!
            if (_iaraTemple.IsPlayerNearTempleIara(_world.CurrentBiome, _player.X, _player.Y, _story, 2.5f))
            {
                _activeDialogueNpc = _iaraTemple.CreateTempleIaraProxyNpc();
                _activeDialogueText = _iaraTemple.BuildProgressDialogue(_story, _altars);
                PlaySound("iara_chime.wav");
                return;
            }

            if (string.Equals(_world.CurrentBiome, "Templo_Asteca", StringComparison.OrdinalIgnoreCase))
            {
                AltarDefinition nearAltar = _altars.GetAltarNear(_world.CurrentBiome, _player.X, _player.Y, 2.5f);
                if (nearAltar != null)
                {
                    if (!_iaraTemple.CanInteractWithAltars(_story))
                    {
                        _iaraTemple.CheckAndTriggerFirstArrival(_world.CurrentBiome, _player.X, _player.Y, _story);
                        PlaySound("iara_chime.wav");
                        return;
                    }
                    TenAltarsSystem.GetOrCreateRecord(_story, nearAltar.Number).Discovered = true;
                    _activeAltarModal = nearAltar;
                    PlaySound("menu_click.wav");
                    EvaluateQuestsAndSave();
                    return;
                }
            }

            if (_boat.IsPlayerInBoat || _boat.IsNearBoat(_world.CurrentBiome, _player.X, _player.Y, 3.0f))
            {
                float px = _player.X, py = _player.Y;
                string bMsg;
                bool toggled = _boat.TryToggleBoardOrDisembark(_world.CurrentBiome, ref px, ref py, _world, _story, out bMsg);
                _player.X = px;
                _player.Y = py;
                if (!string.IsNullOrEmpty(bMsg)) _statusBannerText = bMsg;
                PlaySound(toggled ? "water_splash.wav" : "menu_click.wav");
                if (toggled) SaveCurrentGame();
                return;
            }

            // Coleta da Flor-da-Lua Noturna (exclusivamente durante a noite!)
            List<WorldProp> curProps;
            if (_world.Props.TryGetValue(_world.CurrentBiome, out curProps))
            {
                for (int pi = curProps.Count - 1; pi >= 0; pi--)
                {
                    WorldProp wp = curProps[pi];
                    if (wp.PropType != WorldPropType.NightMoonFlower) continue;
                    float fdx = wp.TileX - _player.X, fdy = wp.TileY - _player.Y;
                    if (fdx * fdx + fdy * fdy <= 4.5f)
                    {
                        if (_time.IsNightLightingActive())
                        {
                            if (_inventory.AddItem("flor_lua_noturna", 1))
                            {
                                curProps.RemoveAt(pi);
                                AddFloatingText("+1 Flor-da-Lua", wp.TileX, wp.TileY - 0.4f, Color.LightCyan);
                                PlaySound("iara_chime.wav");
                                _statusBannerText = "Você colheu uma rara Flor-da-Lua Noturna!";
                                SaveCurrentGame();
                            }
                        }
                        else
                        {
                            _statusBannerText = "A Flor-da-Lua só floresce e pode ser colhida durante a noite!";
                        }
                        return;
                    }
                }
            }

            // 3b. Encontro Espiritual Noturno com Iara (Espírito Guardião da Floresta)
            if (_iara.IsPlayerNearIara(_world.CurrentBiome, _player.X, _player.Y, 2.5f))
            {
                bool learnedNow;
                string iaraDialogue = _iara.InteractWithIara(_story, _magic, out learnedNow);
                _activeDialogueNpc = _iara.CreateDialogueProxyNpc();
                _activeDialogueText = iaraDialogue;
                PlaySound("iara_chime.wav");
                if (learnedNow)
                {
                    _statusBannerText = "Novo Poder Desbloqueado: Vendaval! (PC: [G] • Android: [MAGIA])";
                    AddFloatingText("MAGIA DESPERTADA!", _player.X, _player.Y - 0.8f, Color.Aquamarine);
                }
                EvaluateQuestsAndSave();
                SaveCurrentGame();
                return;
            }

            // 4. Talk / Gift to NPC
            NPCData npc = _npcs.GetNPCAtOrNear(_world.CurrentBiome, tx, ty);
            if (npc != null)
            {
                InventorySlot handSlot = _inventory.GetSelectedSlot();
                ItemDefinition handDef = !handSlot.IsEmpty() ? _inventory.GetItemDef(handSlot.ItemId) : null;

                if (handDef != null && (handDef.Category == ItemCategory.Crop || handDef.Category == ItemCategory.Fish))
                {
                    _inventory.RemoveItem(handDef.Id, 1);
                    npc.FriendshipPoints = Math.Min(1000, npc.FriendshipPoints + 120);
                    _activeDialogueNpc = npc;
                    _activeDialogueText = string.Format("Uau, muito obrigado por este(a) {0}! Você é um grande amigo de Vila Yacanto! (+1 Coração de Amizade)", handDef.Name);
                    PlaySound("coin_chime.wav");
                    return;
                }

                // Diálogo contextual exclusivo enquanto o NPC acendedor está acendendo os postes da vila!
                string lampDialogue = NPCSystem.GetLamplighterContextualDialogue(npc);
                if (!string.IsNullOrEmpty(lampDialogue))
                {
                    npc.IsInDialogueWithPlayer = true;
                    npc.FaceToward(_player.X, _player.Y);
                    _activeDialogueNpc = npc;
                    _activeDialogueText = lampDialogue;
                    PlaySound("menu_click.wav");
                    return;
                }

                if (npc.Id == "NPC_11_Antonio")
                    _story.NotifyTalkedToAntonio();

                string introLine;
                List<string> deliveredItems;
                List<string> pendingItems;
                bool firstOrGift = _story.TryProcessFirstMeetingAndEquipment(npc.Id, _inventory, out introLine, out deliveredItems, out pendingItems);
                _quests.RecordNpcTalked(npc.Id);

                if (deliveredItems.Count > 0)
                {
                    _recentDeliveredItems.Clear();
                    _recentDeliveredItems.AddRange(deliveredItems);
                    _recentDeliveredNpcName = npc.Name;
                    _starterToolsPopupTimer = 5.5f;
                    List<string> dNames = new List<string>();
                    for (int di = 0; di < deliveredItems.Count; di++)
                    {
                        ItemDefinition dDef = _inventory.GetItemDef(deliveredItems[di]);
                        dNames.Add(deliveredItems[di] == "item_flecha" ? "20x Flechas" : (dDef != null ? dDef.Name : deliveredItems[di]));
                    }
                    _statusBannerText = string.Format("{0} entregou: {1}!", npc.Name, string.Join(", ", dNames.ToArray()));
                    PlaySound("coin_chime.wav");
                }
                else if (pendingItems.Count > 0)
                {
                    _statusBannerText = string.Format("Mochila cheia! Os itens de {0} foram guardados em Recompensas Pendentes (aba Missões).", npc.Name);
                    PlaySound("coin_chime.wav");
                }

                // Regra obrigatória: ao iniciar diálogo, NPC para e olha diretamente para o jogador!
                npc.IsInDialogueWithPlayer = true;
                npc.IsMoving = false;
                npc.FaceToward(_player.X, _player.Y);
                _activeDialogueNpc = npc;

                if (firstOrGift && !string.IsNullOrEmpty(introLine))
                {
                    _activeDialogueText = introLine;
                }
                else if (NPCPersonalityAndFunctions.IsFeaturedCharacterNpc(npc.Id))
                {
                    NPCInteractionOutcome featOutcome = NPCPersonalityAndFunctions.BuildContextualInteraction(
                        npc, _time, _world.CurrentBiome, _story, _inventory, _crafting);
                    if (featOutcome != null)
                    {
                        _activeDialogueText = !string.IsNullOrEmpty(featOutcome.DialogueText)
                            ? featOutcome.DialogueText
                            : _npcs.GetContextualDialogue(npc, _time, _world.CurrentBiome);
                        if (featOutcome.BonusFriendship > 0)
                            npc.FriendshipPoints = Math.Min(1000, npc.FriendshipPoints + featOutcome.BonusFriendship);
                        if (featOutcome.BonusCombatXP > 0)
                            AwardXP(SkillType.Caca, featOutcome.BonusCombatXP, "Treino com Danilo");
                        if (!string.IsNullOrEmpty(featOutcome.BannerNotification))
                            _statusBannerText = featOutcome.BannerNotification;
                    }
                    else
                    {
                        _activeDialogueText = _npcs.GetContextualDialogue(npc, _time, _world.CurrentBiome);
                    }
                }
                else
                {
                    _activeDialogueText = _npcs.GetContextualDialogue(npc, _time, _world.CurrentBiome);
                }
                // Sistema Social Inteligente Universal (cronologia, festivais, fofocas, dicas, 3 opções + presentes + memória!)
                _activeSocialNode = _socialDialogue.StartConversation(npc, _time, _world.CurrentBiome, _story, _inventory, _festivals);
                _waitingForSocialOption = (_activeSocialNode != null);
                if (!firstOrGift && _festivals.ActiveFestival != null && string.Equals(_world.CurrentBiome, "Vila", StringComparison.OrdinalIgnoreCase))
                {
                    _activeDialogueText = _festivals.GetNpcFestivalDialogue(npc, _festivals.ActiveFestival, _festivals.IsReveillonStage);
                }
                else if (!firstOrGift && _activeSocialNode != null && !string.IsNullOrEmpty(_activeSocialNode.NpcLine))
                {
                    // Se o NPC principal já entregou receita/tatuagem/treino acima, preserva a fala especial e oferece as 3 opções abaixo!
                    if (!NPCPersonalityAndFunctions.IsFeaturedCharacterNpc(npc.Id) || string.IsNullOrEmpty(_activeDialogueText))
                        _activeDialogueText = _activeSocialNode.NpcLine;
                }
                _audio.Play("NPCs/npc_talk.wav", AudioCategory.Sfx, 0.72f, 0.10f, 0f, 100);
                EvaluateQuestsAndSave();
                return;
            }

            // 4b. Examine Decorated House Interior Furniture
            if (_world.IsInteriorBiome(_world.CurrentBiome))
            {
                InteriorFurniture furn = _world.GetInteriorFurnitureNear(_world.CurrentBiome, tx, ty)
                                      ?? _world.GetInteriorFurnitureNear(_world.CurrentBiome, ptx, pty);
                if (furn != null && !string.IsNullOrEmpty(furn.ExamineText))
                {
                    _statusBannerText = furn.Name + ": " + furn.ExamineText;
                    AddFloatingText(furn.Name, furn.TileX, furn.TileY, Color.Khaki);
                    return;
                }
            }

            // 5. Interact with Buildings (Bed, Shipping Bin, Shop, Forge, Door, MineEntrance)
            List<BuildingObject> bList;
            if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
            {
                foreach (BuildingObject b in bList)
                {
                    bool nearDoor = (Math.Abs(ptx - b.DoorTileX) <= 1 && Math.Abs(pty - b.DoorTileY) <= 1) ||
                                    (Math.Abs(tx - b.DoorTileX) <= 1 && Math.Abs(ty - b.DoorTileY) <= 1);
                    bool nearBox = tx >= b.TileX - 1 && tx <= b.TileX + b.WidthTiles &&
                                   ty >= b.TileY - 1 && ty <= b.TileY + b.HeightTiles;
                    if (!nearDoor && !nearBox) continue;

                    if (b.InteractionType == "CrashWreckage" || b.InteractionType == "CrashWing" || b.InteractionType == "CrashSuitcase")
                    {
                        string clueId = b.InteractionType == "CrashWreckage" ? "clue_registro_p32"
                            : (b.InteractionType == "CrashWing" ? "clue_documentos" : "clue_objeto_pessoal");
                        string cTitle, cDesc;
                        bool isNew = _story.DiscoverClue(clueId, out cTitle, out cDesc);
                        _statusBannerText = (isNew ? "[NOVA PISTA] " : "[PISTA] ") + cTitle + ": " + cDesc;
                        AddFloatingText(isNew ? "Nova Pista!" : cTitle, b.TileX + 1, b.TileY + 1, Color.Gold);
                        PlaySound("mystery_chord.wav");
                        return;
                    }
                    if (b.InteractionType == "CampBed")
                    {
                        if (!_story.Progress.ShelterBuilt && _story.TryBuildShelter(_inventory))
                        {
                            b.Name = "Abrigo de Madeira (Construído)";
                            _statusBannerText = "Parabéns! Você construiu seu primeiro Abrigo de Madeira com os recursos da fazenda!";
                            AddFloatingText("Abrigo Construído!", b.TileX + 1, b.TileY, Color.Gold);
                            PlaySound("coin_chime.wav");
                            SaveCurrentGame();
                            return;
                        }
                        BeginEndOfDayClosingSequence();
                        return;
                    }
                    if (b.InteractionType == "Bed")
                    {
                        BeginEndOfDayClosingSequence();
                        return;
                    }
                    if (b.InteractionType == "ShippingBin")
                    {
                        _showShippingBinModal = true;
                        PlaySound("menu_click.wav");
                        return;
                    }
                    if (b.InteractionType == "DoorCasa")
                    {
                        _world.CurrentBiome = "Casa";
                        _player.X = 12f;
                        _player.Y = 17f;
                        _audio.Play("NPCs/door_open.wav", AudioCategory.Sfx, 0.80f, 0.05f, 0f, 150);
                        UpdateCamera(0f, true);
                        return;
                    }
                    if (b.InteractionType == "House" && !string.IsNullOrEmpty(b.TargetInteriorBiome))
                    {
                        _world.CurrentBiome = b.TargetInteriorBiome;
                        _player.X = 12.5f;
                        _player.Y = 17.5f;
                        _audio.Play("NPCs/door_open.wav", AudioCategory.Sfx, 0.80f, 0.05f, 0f, 150);
                        UpdateCamera(0f, true);
                        _statusBannerText = "Você entrou em: " + _world.GetBiomeDisplayName();
                        return;
                    }
                    if (b.InteractionType == "Shop")
                    {
                        _showShopModal = true;
                        return;
                    }
                    if (b.InteractionType == "Forge")
                    {
                        _showForgeModal = true;
                        return;
                    }
                    if (b.InteractionType == "MountainBoulder")
                    {
                        _statusBannerText = "Uma grande rocha bloqueia completamente a entrada da Montanha. Talvez seja possível removê-la no futuro.";
                        AddFloatingText("Passagem Bloqueada", b.TileX + 1.5f, b.TileY + 1.5f, Color.OrangeRed);
                        return;
                    }
                    if (b.InteractionType == "MineBoulder")
                    {
                        _statusBannerText = "Uma pedra gigante bloqueia a entrada da Mina. Será necessária uma missão futura para removê-la.";
                        AddFloatingText("Mina Bloqueada", b.TileX + 1.0f, b.TileY + 1.0f, Color.OrangeRed);
                        return;
                    }
                    if (b.InteractionType == "MineEntrance")
                    {
                        _world.CurrentBiome = "Mina";
                        _mining.GenerateFloor(1);
                        _player.X = 10f;
                        _player.Y = 3.0f;
                        UpdateCamera(0f, true);
                        return;
                    }
                }
            }
        }

        private bool IsNearValidFreshWaterSource(int tx, int ty)
        {
            string b = _world.CurrentBiome;
            if (b == "Praia") return false; // Água do mar não é potável para o cantil
            if (_world.IsWaterTile(b, tx, ty)) return true;
            if (b == "Fazenda" && _farming.Irrigation != null && _farming.Irrigation.IsFilledDitch(tx, ty)) return true;
            if (_world.GetWaterSignedDistance(b, _player.X, _player.Y) < 2.25f) return true;
            int px = _player.GetTileX();
            int py = _player.GetTileY();
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (_world.IsWaterTile(b, px + dx, py + dy)) return true;
                    if (b == "Fazenda" && _farming.Irrigation != null && _farming.Irrigation.IsFilledDitch(px + dx, py + dy)) return true;
                }
            }
            return false;
        }

        private bool TryCollectWithBasket(int tx, int ty)
        {
            // Verifica se o jogador realmente possui o Cesto no inventário
            if (_inventory.GetItemCount("item_cesto") <= 0) return false;
            bool collectedAny = false;
            List<string> labels = new List<string>();

            // 1. Colhe plantações maduras em uma área 3x3 ao redor do alvo/jogador sem duplicação
            if (_world.CurrentBiome == "Fazenda")
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int cx = tx + dx, cy = ty + dy;
                        FarmTileData ft = _farming.GetTile(cx, cy);
                        if (ft == null || !ft.IsReadyToHarvest()) continue;
                        CropDefinition cDef = CropCatalog.GetByCropId(ft.CropId);
                        int estQty = cDef != null ? Math.Max(1, cDef.YieldMax) * FarmingSystem.GetHarvestYieldMultiplier(cx, cy) : 1;
                        if (!_inventory.CanFitItem(ft.CropId, estQty))
                        {
                            _statusBannerText = "Mochila cheia! Não foi possível coletar mais itens com o Cesto.";
                            break;
                        }
                        string hCrop; int hQty; string hErr;
                        if (_farming.TryHarvestWithTool(cx, cy, "item_cesto", out hCrop, out hQty, out hErr))
                        {
                            _inventory.AddItem(hCrop, hQty);
                            ItemDefinition iDef = _inventory.GetItemDef(hCrop);
                            labels.Add("+" + hQty + " " + (iDef != null ? iDef.Name : hCrop));
                            AwardXP(SkillType.Agricultura, 24, "Colher com Cesto");
                            collectedAny = true;
                        }
                    }
                }
            }

            // 2. Coleta conchas ou arbustos/frutos silvestres no alvo
            ResourceNode node = _resources.GetNodeAt(_world.CurrentBiome, tx, ty);
            if (node != null && (node.NodeType == ResourceNodeType.SeaShell || node.NodeType == ResourceNodeType.Bush))
            {
                if (_inventory.CanFitItem(node.DropItemId, node.DropCount))
                {
                    string dId, bId; int dQty, bQty;
                    if (_resources.HitNode(node, 10, out dId, out dQty, out bId, out bQty) && !string.IsNullOrEmpty(dId))
                    {
                        _inventory.AddItem(dId, dQty);
                        ItemDefinition iDef = _inventory.GetItemDef(dId);
                        labels.Add("+" + dQty + " " + (iDef != null ? iDef.Name : dId));
                        AwardXP(SkillType.Coleta, 20, "Coletar com Cesto");
                        collectedAny = true;
                    }
                }
            }

            // 3. Coleta itens do chão (frutas, recursos caídos) dentro de 1.8 tiles sem duplicar
            if (_groundItems != null)
            {
                for (int gi = _groundItems.Items.Count - 1; gi >= 0; gi--)
                {
                    WorldGroundItem it = _groundItems.Items[gi];
                    if (!string.Equals(it.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    float ddx = it.X - _player.X, ddy = it.Y - _player.Y;
                    if (ddx * ddx + ddy * ddy <= 1.85f * 1.85f)
                    {
                        if (!_inventory.CanFitItem(it.ItemId, it.Quantity)) continue;
                        _inventory.AddItem(it.ItemId, it.Quantity);
                        ItemDefinition iDef = _inventory.GetItemDef(it.ItemId);
                        labels.Add("+" + it.Quantity + " " + (iDef != null ? iDef.Name : it.ItemId));
                        _groundItems.Items.RemoveAt(gi);
                        collectedAny = true;
                    }
                }
            }

            if (collectedAny)
            {
                string txt = "Cesto: " + string.Join(", ", labels.ToArray());
                _statusBannerText = txt;
                AddFloatingText(labels[0], tx, ty, Color.Gold);
                PlaySound("harvest_pop.wav");
                EvaluateQuestsAndSave();
            }
            return collectedAny;
        }

        private List<string> GetCurrentShopCatalogIds()
        {
            List<string> ids = new List<string>();
            if (_cheats.IsPlantKingUnlocked(_story))
            {
                for (int i = 0; i < CropCatalog.All.Count; i++)
                {
                    string sid = CropCatalog.All[i].SeedId;
                    if (!string.IsNullOrEmpty(sid) && !ids.Contains(sid))
                        ids.Add(sid);
                }
                foreach (var kv in _inventory.Catalog)
                {
                    if (kv.Value != null && kv.Value.Category == ItemCategory.Seed && !ids.Contains(kv.Key))
                        ids.Add(kv.Key);
                }
            }
            else
            {
                List<CropDefinition> seasonCrops = CropCatalog.GetByPrimarySeason(_time.CurrentSeason);
                for (int i = 0; i < seasonCrops.Count; i++)
                    ids.Add(seasonCrops[i].SeedId);
            }
            ids.Add("tool_facao");
            return ids;
        }

        private void HandleShopClick(Point pt)
        {
            int mx = (ClientSize.Width - 620) / 2;
            int my = (ClientSize.Height - 440) / 2;

            if (new Rectangle(mx + 570, my + 12, 36, 30).Contains(pt))
            {
                _showShopModal = false;
                return;
            }

            List<string> catalog = GetCurrentShopCatalogIds();
            int perPage = 5;
            int maxPage = Math.Max(0, (catalog.Count - 1) / perPage);
            if (_shopPage > maxPage) _shopPage = maxPage;

            // Botões de paginação (< Anterior / Próxima >)
            if (new Rectangle(mx + 20, my + 340, 120, 30).Contains(pt) && _shopPage > 0)
            {
                _shopPage--;
                PlaySound("menu_click.wav");
                return;
            }
            if (new Rectangle(mx + 480, my + 340, 120, 30).Contains(pt) && _shopPage < maxPage)
            {
                _shopPage++;
                PlaySound("menu_click.wav");
                return;
            }

            int start = _shopPage * perPage;
            for (int i = 0; i < perPage && start + i < catalog.Count; i++)
            {
                Rectangle buyBtn = new Rectangle(mx + 460, my + 68 + i * 52, 130, 38);
                if (buyBtn.Contains(pt))
                {
                    ItemDefinition def = _inventory.GetItemDef(catalog[start + i]);
                    if (def != null && _player.Gold >= def.BuyPrice)
                    {
                        if (!_inventory.CanFitItem(def.Id, 1))
                        {
                            _statusBannerText = "Mochila cheia! Libere espaço antes de comprar.";
                            return;
                        }
                        _player.Gold -= def.BuyPrice;
                        _inventory.AddItem(def.Id, 1);
                        PlaySound("coin_chime.wav");
                    }
                    else
                    {
                        _statusBannerText = "Ouro insuficiente para comprar " + (def != null ? def.Name : "item") + "!";
                    }
                    return;
                }
            }

            Rectangle sellAllBtn = new Rectangle(mx + 30, my + 350, 560, 46);
            if (sellAllBtn.Contains(pt))
            {
                int totalEarned = 0;
                for (int i = 0; i < InventorySystem.TotalSlots; i++)
                {
                    InventorySlot sl = _inventory.Slots[i];
                    if (sl.IsEmpty()) continue;
                    ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                    if (def != null && (def.Category == ItemCategory.Crop || def.Category == ItemCategory.Fish || def.Id == "concha") && def.SellPrice > 0)
                    {
                        totalEarned += def.SellPrice * sl.Quantity;
                        sl.Clear();
                    }
                }
                if (totalEarned > 0)
                {
                    _player.Gold += totalEarned;
                    PlaySound("coin_chime.wav");
                    _statusBannerText = "Você vendeu toda a sua produção para Helena por +" + totalEarned + " Ouro!";
                }
                else
                {
                    _statusBannerText = "Você não possui colheitas, peixes ou conchas na mochila para vender.";
                }
            }
        }

        private void HandleForgeClick(Point pt)
        {
            int mx = (ClientSize.Width - 620) / 2;
            int my = (ClientSize.Height - 400) / 2;
            if (new Rectangle(mx + 570, my + 12, 36, 30).Contains(pt))
            {
                _showForgeModal = false;
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                Rectangle upgBtn = new Rectangle(mx + 430, my + 80 + i * 64, 160, 44);
                if (upgBtn.Contains(pt))
                {
                    InventorySlot toolSlot = _inventory.Slots[i];
                    if (toolSlot.ToolLevel >= 4) return;

                    int nextLvl = toolSlot.ToolLevel + 1;
                    string reqOre = nextLvl == 2 ? "minerio_cobre" : (nextLvl == 3 ? "minerio_ferro" : "minerio_ouro");
                    int reqGold = nextLvl == 2 ? 150 : (nextLvl == 3 ? 350 : 750);

                    if (_player.Gold >= reqGold && _inventory.GetItemCount(reqOre) >= 5)
                    {
                        _player.Gold -= reqGold;
                        _inventory.RemoveItem(reqOre, 5);
                        toolSlot.ToolLevel = nextLvl;
                        AwardXP(SkillType.Forja, 65, "Aprimorar ferramenta na Forja");
                        _quests.RecordForgeUpgrade();
                        EvaluateQuestsAndSave();
                        PlaySound("coin_chime.wav");
                        _statusBannerText = "Bastião aprimorou sua ferramenta para o nível " + _inventory.GetToolTierName(nextLvl) + "!";
                    }
                    else
                    {
                        _statusBannerText = "Você precisa de " + reqGold + " Ouro e 5x " + reqOre + " para aprimorar!";
                    }
                    return;
                }
            }
        }

        // =====================================================================
        // RENDERING PIPELINE (Scrolling Camera + Organic Water + 7x Buildings + Day/Night)
        // =====================================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;

            if (_charCreation.IsOpen)
            {
                Image titleBg = GetSprite("UI_HUD/title_background_amazonia.png");
                if (titleBg != null) g.DrawImage(titleBg, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height));
                _charCreation.Draw(g, ClientSize.Width, ClientSize.Height);
                return;
            }
            if (_charSelect.IsOpen)
            {
                DrawCharacterSelectionScreen(g);
                return;
            }
            if (_mainMenu.IsOpen)
            {
                DrawTitleScreen(g);
                if (_manual != null && _manual.IsOpen)
                    _manual.Draw(g, ClientSize.Width, ClientSize.Height, BuildManualContext());
                return;
            }

            // World Viewport Pass (termina exatamente na borda superior da barra inferior no Android!)
            int worldVpH = GetWorldViewportHeight();
            GraphicsState worldViewportState = g.Save();
            g.SetClip(new Rectangle(0, 0, ViewWidth, worldVpH));
#if ANDROID
            // Hardware-Accelerated GPU Direct World Render + 1/8 GPU Multiply LightMap (zero 4.6MB CPU scene buffer -> 5x-10x faster!)
            g.Clear(Color.FromArgb(18, 22, 28));
            _zoom.ApplyWorldTransform(g, _camX, _camY);
            DrawBiomeTilesAndOrganicWater(g);
            DrawBridges(g);
            DrawFarmingPlots(g);
            DrawModularFoundationAndFloorLayer(g);
            DrawDynamicShadows(g);
            DrawWorldEntitiesYSorted(g);
            DrawPlacedAndConstructionLayer(g);
            DrawFallingTreesAndActionIndicator(g);
            DrawModularRoofAndBuildOverlayLayer(g);
            _ambient.DrawWorldTracesAndSmoke(g, WorldManager.TileSize);
            if (_fishing.IsActive) DrawFishingWorldLine(g);
            g.ResetTransform();

            if (!_world.IsInteriorBiome(_world.CurrentBiome) && _world.CurrentBiome != "Mina")
            {
                Color seasonTint = _time.GetSeasonTerrainTint();
                if (seasonTint.A > 0)
                {
                    using (Brush sb = new SolidBrush(seasonTint))
                        g.FillRectangle(sb, 0, 0, ViewWidth, ViewHeight);
                }
            }
            _lightMap.SyncWorldLights(_world.CurrentBiome, _world, _placed, _player, _time);
            _lightMap.ApplyAndroidGpuLightMap(g, ViewWidth, worldVpH, _camX, _camY, _zoom.CurrentZoom, WorldManager.TileSize, _world.CurrentBiome, _world.IsInteriorBiome(_world.CurrentBiome), _time, _elapsedSeconds);
#else
            Bitmap sceneBuf = _lightMap.EnsureSceneBuffer(ViewWidth, ViewHeight);
            using (Graphics sg = Graphics.FromImage(sceneBuf))
            {
                sg.InterpolationMode = InterpolationMode.NearestNeighbor;
                sg.PixelOffsetMode = PixelOffsetMode.Half;
                sg.SmoothingMode = SmoothingMode.None;
                sg.Clear(Color.FromArgb(18, 22, 28));

                _zoom.ApplyWorldTransform(sg, _camX, _camY);
                DrawBiomeTilesAndOrganicWater(sg);
                DrawBridges(sg);
                DrawFarmingPlots(sg);
                DrawModularFoundationAndFloorLayer(sg);
                DrawDynamicShadows(sg);
                DrawWorldEntitiesYSorted(sg);
                DrawPlacedAndConstructionLayer(sg);
                DrawFallingTreesAndActionIndicator(sg);
                DrawModularRoofAndBuildOverlayLayer(sg);
                _ambient.DrawWorldTracesAndSmoke(sg, WorldManager.TileSize);
                if (_fishing.IsActive) DrawFishingWorldLine(sg);
                sg.ResetTransform();

                // Subtle seasonal terrain tint (before multiplicative LightMap so night preserves rich cobalt!)
                if (!_world.IsInteriorBiome(_world.CurrentBiome) && _world.CurrentBiome != "Mina")
                {
                    Color seasonTint = _time.GetSeasonTerrainTint();
                    if (seasonTint.A > 0)
                    {
                        using (Brush sb = new SolidBrush(seasonTint))
                            sg.FillRectangle(sb, 0, 0, ViewWidth, ViewHeight);
                    }
                }
            }

            // Sync all real world light sources & apply exact Multiplicative LightMap (DstColor * LightColor)!
            Color ambientLight = _lightMap.GetAmbientLightColor(_time, _world.CurrentBiome, _world.IsInteriorBiome(_world.CurrentBiome));
            _lightMap.SyncWorldLights(_world.CurrentBiome, _world, _placed, _player, _time);
            _lightMap.ApplyMultiplicativeLightMap(sceneBuf, ambientLight, _world.CurrentBiome, _camX, _camY, _zoom.CurrentZoom, WorldManager.TileSize, _elapsedSeconds);

            // Blit lit world scene to screen (pixel-perfect, zero blur!)
            g.DrawImageUnscaled(sceneBuf, 0, 0);
#endif

            // World-space flame particles (torches) & floating texts above the LightMap so sparks glow brightly!
            _zoom.ApplyWorldTransform(g, _camX, _camY);
            DrawTorchFlameParticlesOnly(g);
            DrawFloatingTexts(g);
            g.ResetTransform();

            // Screen-space Weather, Seasonal Particles, Twinkling Stars, Moon Phases, Clouds & Critters
            DrawSkyStarsMoonAndParticles(g);
            _ambient.DrawSkyCloudsCrittersAndAtmosphere(g, ViewWidth, ViewHeight, _world.CurrentBiome, _time, _elapsedSeconds);
            if (_fishing.IsActive) DrawFishingMiniGameHUD(g);
            g.ResetClip();
            g.Restore(worldViewportState);

            if (_introVideo.IsPlaying) return;
            if (_deathRespawn.IsActive)
            {
                _deathRespawn.DrawOverlay(g, ClientSize.Width, ClientSize.Height, GetSprite);
                return;
            }

            if (_intro.IsActive)
            {
                _intro.DrawOverlay(g, ClientSize.Width, ClientSize.Height, GetSprite("NPC_11_Antonio/antonio_portrait.png"), GetSprite, GetProtagonistPortrait());
                return;
            }

            // Indicação discreta da trilha para a vila após o MOMENTO 1 (sem revelar o nome ainda)
            if (_world.CurrentBiome == "Fazenda" && _story.Progress != null
                && _story.Progress.introducao_destrocos_concluida && !_story.Progress.nome_recuperado_na_vila)
            {
                float pulse = 0.65f + 0.35f * (float)Math.Sin(_elapsedSeconds * 3.2f);
                int alpha = (int)(pulse * 220);
                Rectangle cueRect = new Rectangle(ViewWidth - 216, ViewHeight / 2 - 22, 198, 40);
                using (Brush bg = new SolidBrush(Color.FromArgb(Math.Min(210, alpha), 34, 24, 16)))
                using (Pen bd = new Pen(Color.FromArgb(alpha, 214, 174, 92), 1.6f))
                using (Font cf = new Font("Segoe UI", 9.0f, FontStyle.Bold))
                using (Brush tb = new SolidBrush(Color.FromArgb(alpha, 248, 236, 206)))
                {
                    g.FillRectangle(bg, cueRect);
                    g.DrawRectangle(bd, cueRect);
                    g.DrawString("Trilha para a Vila  →", cf, tb, cueRect.X + 16, cueRect.Y + 11);
                }
            }

            // HUD & Modals
            DrawHUD(g);
            DrawMobileTouchBar(g);

            if (_activeAltarModal != null)
            {
                AltarModalRenderer.Draw(g, ClientSize.Width, ClientSize.Height, _activeAltarModal, _story, _inventory, _time);
            }
            if (_iaraTemple.IsIntroActive && _iaraTemple.CurrentStep != null)
            {
                IaraTempleSceneStep istep = _iaraTemple.CurrentStep;
                Rectangle box = new Rectangle(Math.Max(24, (ClientSize.Width - 780) / 2), ClientSize.Height - 230, Math.Min(780, ClientSize.Width - 48), 174);
                Image iPort = GetSprite("Magic/iara_portrait.png") ?? GetSprite("Magic/iara_spirit.png");
                AmazonianDialogueBox.DrawDialogue(g, box, "IARA — ESPÍRITO DA FLORESTA", istep.HeaderTag + "  •  [Espaço / Toque para continuar]", istep.Dialogue, iPort, _elapsedSeconds, GetSprite);
            }
            if (_caipora.IsCinematicActive && _caipora.CurrentStep != null)
            {
                CaiporaSceneStep step = _caipora.CurrentStep;
                Rectangle box = new Rectangle(Math.Max(24, (ClientSize.Width - 760) / 2), ClientSize.Height - 220, Math.Min(760, ClientSize.Width - 48), 164);
                Image cPort = GetSprite("Temple/caipora_portrait.png") ?? GetSprite("Temple/caipora_spirit.png");
                AmazonianDialogueBox.DrawDialogue(g, box, "CAIPORA — GUARDIÃ DA FLORESTA", step.Title + "  •  [Espaço / Toque para continuar]", step.Dialogue, cPort, _elapsedSeconds, GetSprite);
            }
            _craftUi.DrawModularBuildModeBanner(g, ViewWidth, _modular, _inventory, GetSprite);

            if (_activeDialogueNpc != null)
                DrawDialogueBox(g);
            if (_showShopModal)
                DrawShopModal(g);
            if (_showFishingShopModal)
                DrawFishingShopModal(g);
            if (_showForgeModal)
                DrawForgeModal(g);
            if (_showInventoryModal)
                DrawInventoryModal(g);
            if (_showFishCatalogModal)
                DrawFishCatalogModal(g);
            if (_selectedAnimalModal != null)
                DrawAnimalInfoModal(g);
            if (_showHelpModal)
                DrawHelpModal(g);
            if (_showCraftingModal)
                _craftUi.DrawCraftingModal(g, ClientSize.Width, ClientSize.Height, _crafting, _inventory, _skills, GetSprite, _admin.IsActive || _cheats.IsCreativeActive(_story));
            if (_showSkillsModal)
                _craftUi.DrawSkillsModal(g, ClientSize.Width, ClientSize.Height, _skills, _crafting, GetSprite);
            if (_showConstructionModal)
                _craftUi.DrawConstructionModal(g, ClientSize.Width, ClientSize.Height, _house, _inventory, GetSprite);
            if (_activeCampfireModal != null)
                DrawCampfireModal(g);
            if (_manual != null && _manual.IsOpen)
                _manual.Draw(g, ClientSize.Width, ClientSize.Height, BuildManualContext());
            if (_activeBarrelModal != null)
                DrawBarrelModal(g);
            if (_showShippingBinModal)
                _craftUi.DrawShippingBinModal(g, ClientSize.Width, ClientSize.Height, _shipping, _inventory, GetSprite);
            if (_activeContainerModal != null)
                _craftUi.DrawContainerModal(g, ClientSize.Width, ClientSize.Height, _activeContainerModal, _inventory, GetSprite);
            if (_mainPanel.IsOpen)
                _mainPanel.Draw(g, ClientSize.Width, ClientSize.Height, BuildMainPanelContext());
            if (_pauseMenu.IsOpen)
                _pauseMenu.Draw(g, ClientSize.Width, ClientSize.Height, _settings);
            if (_cheats.IsGodInventoryOpen)
                CheatConsoleAndGodUI.DrawGodInventoryModal(g, ClientSize.Width, ClientSize.Height, _cheats, _inventory, GetSprite, _elapsedSeconds);
            if (_cheats.IsConsoleOpen)
                CheatConsoleAndGodUI.DrawConsoleOverlay(g, ClientSize.Width, ClientSize.Height, _cheats, _story, _elapsedSeconds);
            DrawDraggedItemAndStarterPopup(g);
            if (_postVideoFadeAlpha > 0.01f)
            {
                int fa = Math.Max(0, Math.Min(255, (int)(_postVideoFadeAlpha * 255f)));
                using (Brush fb = new SolidBrush(Color.FromArgb(fa, 0, 0, 0)))
                    g.FillRectangle(fb, 0, 0, ClientSize.Width, ClientSize.Height);
            }

            // End-of-Day Dark Transition & Daily Accounting Overlay (drawn above all UI!)
            if (_shipping.ClosingPhase == EndOfDayPhase.FadingOut || _shipping.ClosingPhase == EndOfDayPhase.FadingIn)
            {
                int a = Math.Max(0, Math.Min(255, (int)(_shipping.FadeAlpha * 255f)));
                using (Brush fadeB = new SolidBrush(Color.FromArgb(a, 8, 10, 16)))
                    g.FillRectangle(fadeB, 0, 0, ClientSize.Width, ClientSize.Height);
            }
            else if (_shipping.ClosingPhase == EndOfDayPhase.ShowingAccounting)
            {
                _craftUi.DrawDailyAccountingScreen(g, ClientSize.Width, ClientSize.Height, _shipping.ActiveReport, GetSprite);
            }
        }

        private void DrawPlacedAndConstructionLayer(Graphics g)
        {
            int ts = WorldManager.TileSize;
            using (Font bf = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            {
                // 1. Player's Constructed Amazonian House (progressive stages 1..6 & finished levels 1..4)
                if (_house.Data.HasSitePlaced && string.Equals(_world.CurrentBiome, _house.Data.Biome, StringComparison.OrdinalIgnoreCase))
                {
                    Rectangle hr = new Rectangle(_house.Data.TileX * ts, _house.Data.TileY * ts, _house.Data.WidthTiles * ts, _house.Data.HeightTiles * ts);
                    Image hImg = GetSprite(_house.GetCurrentSpriteKey());
                    if (hImg != null) DrawSpritePreserveAspect(g, hImg, hr);
                    string lbl = _house.IsHouseFinished ? _house.GetHouseLevelTitle() : string.Format("Obra ({0}/7) — [E] Construir", _house.Data.Stage);
                    g.DrawString(lbl, bf, Brushes.Black, hr.X + 5, hr.Y - 13);
                    g.DrawString(lbl, bf, _house.IsHouseFinished ? Brushes.Gold : Brushes.LightGreen, hr.X + 4, hr.Y - 14);
                }

                // 1b. Modular Walls, Pillars, Door Frames, Doors & Windows (Layers 1 & 2)
                int minX, maxX, minY, maxY;
                GetVisibleTileRange(out minX, out maxX, out minY, out maxY);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        ModularPiece wallP = _modular.GetPieceOnLayer(_world.CurrentBiome, x, y, ModularLayer.WallStructure);
                        if (wallP != null)
                        {
                            Image wImg = GetSprite(wallP.SpriteKey);
                            if (wImg != null) g.DrawImage(wImg, x * ts, y * ts - 8, ts, ts + 8);
                        }
                        ModularPiece openP = _modular.GetPieceOnLayer(_world.CurrentBiome, x, y, ModularLayer.OpeningFixture);
                        if (openP != null)
                        {
                            string oKey = openP.SpriteKey;
                            if (openP.IsDoor && openP.IsDoorOpen)
                                oKey = oKey.Replace(".png", "_aberta.png");
                            Image oImg = GetSprite(oKey);
                            if (oImg != null) g.DrawImage(oImg, x * ts, y * ts - 8, ts, ts + 8);
                        }
                    }
                }

                // 2. Player-Placed Objects, Furniture, Containers & Masonry Stations
                for (int i = 0; i < _placed.PlacedObjects.Count; i++)
                {
                    PlacedObject po = _placed.PlacedObjects[i];
                    if (!string.Equals(po.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    string key = po.SpriteKey;
                    if (po.StationType == ProductionStationType.BrickKiln && po.IsProcessing)
                        key = "Construction/station_forno_lit.png";
                    else if (po.StationType == ProductionStationType.BrickMold && po.IsProcessing)
                        key = "Construction/station_molde_wet.png";
                    else if (po.ItemId == "item_barril" && BarrelFermentationSystem.IsBarrelBusy(po))
                    {
                        key = BarrelFermentationSystem.IsBarrelReady(po, GetCurrentTotalDay())
                            ? "Props/barril_pronto.png" : "Props/barril_processando.png";
                    }
                    else if (po.ItemId == "item_armadilha_laco")
                    {
                        key = !string.IsNullOrEmpty(po.TrapCapturedAnimalId)
                            ? "Props/armadilha_capturada.png"
                            : (po.TrapArmedSeconds >= SnareTrapSystem.MinArmDelaySeconds ? "Props/armadilha_armada.png" : "Props/armadilha_vazia.png");
                    }
                    else if (po.StationType == ProductionStationType.Campfire)
                        key = po.IsLit
                            ? ("Furniture/fogueira_" + (((int)(_elapsedSeconds * 6f)) % 3) + ".png")
                            : "Furniture/fogueira_apagada.png";

                    Rectangle pr = new Rectangle(po.TileX * ts - 2, po.TileY * ts - 2, ts + 4, ts + 4);
                    Image pImg = GetSprite(key);
                    if (pImg != null)
                    {
                        using (Brush sh = new SolidBrush(Color.FromArgb(48, 18, 12, 10)))
                            g.FillEllipse(sh, pr.X + 4, pr.Bottom - 10, pr.Width - 8, 9);
                        DrawSpritePreserveAspect(g, pImg, pr);
                    }
                    if (po.StationType == ProductionStationType.Campfire && po.IsLit)
                    {
                        // Animated rising embers & light smoke particles above lit campfire
                        for (int sp = 0; sp < 4; sp++)
                        {
                            float phase = (_elapsedSeconds * 1.4f + sp * 0.27f + po.TileX * 0.13f) % 1.0f;
                            float pxS = pr.X + pr.Width * 0.5f + (float)Math.Sin(_elapsedSeconds * 3.5f + sp * 2.1f) * 6f;
                            float pyS = pr.Y + 8f - phase * 24f;
                            int alphaS = Math.Max(0, (int)((1f - phase) * 160f));
                            if (sp < 2)
                            {
                                using (Brush emb = new SolidBrush(Color.FromArgb(alphaS, 255, 195, 60)))
                                    g.FillRectangle(emb, pxS, pyS, 3, 3);
                            }
                            else
                            {
                                using (Brush smk = new SolidBrush(Color.FromArgb(alphaS / 2, 210, 210, 215)))
                                    g.FillEllipse(smk, pxS - 3, pyS - 3, 7, 7);
                            }
                        }
                        if (po.IsCookedReady)
                        {
                            g.DrawString("CARNE PRONTA! [E]", bf, Brushes.Black, pr.X - 18, pr.Y - 13);
                            g.DrawString("CARNE PRONTA! [E]", bf, Brushes.Gold, pr.X - 19, pr.Y - 14);
                        }
                        else if (!string.IsNullOrEmpty(po.CookingInputItemId))
                        {
                            int pct = (int)Math.Min(99, Math.Round((po.CookingProgressSeconds / Math.Max(0.5f, po.CookingDurationSeconds)) * 100f));
                            g.DrawString("Assando " + pct + "%", bf, Brushes.Orange, pr.X - 6, pr.Y - 13);
                        }
                    }
                    else if (po.IsOutputReady)
                    {
                        g.DrawString("PRONTO! [E]", bf, Brushes.Black, pr.X - 5, pr.Y - 13);
                        g.DrawString("PRONTO! [E]", bf, Brushes.Gold, pr.X - 6, pr.Y - 14);
                    }
                    else if (po.IsProcessing)
                    {
                        string tLbl = string.Format("{0:0.0}h", po.HoursRemaining);
                        g.DrawString(tLbl, bf, Brushes.Orange, pr.X + 4, pr.Y - 12);
                    }
                }

                // 3. Green / Red Placement Preview Overlay (House Site OR Equipped Placeable Item!)
                if (_house.IsInPlacementMode)
                {
                    Rectangle gr = new Rectangle(_house.PreviewTileX * ts, _house.PreviewTileY * ts, _house.Data.WidthTiles * ts, _house.Data.HeightTiles * ts);
                    Color fillC = _house.PreviewIsValid ? Color.FromArgb(95, 40, 210, 80) : Color.FromArgb(110, 220, 45, 45);
                    using (Brush b = new SolidBrush(fillC))
                    using (Pen p = new Pen(_house.PreviewIsValid ? Color.Lime : Color.Red, 2.5f))
                    {
                        g.FillRectangle(b, gr);
                        g.DrawRectangle(p, gr);
                    }
                    g.DrawString(_house.PreviewIsValid ? "TERRENO VÁLIDO — [Espaço] Confirmar | [R] Girar | [ESC] Cancelar" : "TERRENO BLOQUEADO!",
                        bf, Brushes.White, gr.X, gr.Y - 16);
                }
                else
                {
                    InventorySlot sel = _inventory.GetSelectedSlot();
                    if (!sel.IsEmpty() && MasonryAndPlacementSystem.IsPlaceableItem(sel.ItemId))
                    {
                        int tx, ty;
                        _player.GetTargetTile(out tx, out ty);
                        bool valid = !_world.IsTileBlocked(_world.CurrentBiome, tx, ty) && !_world.IsWaterTile(_world.CurrentBiome, tx, ty)
                            && _resources.GetNodeAt(_world.CurrentBiome, tx, ty) == null && _placed.GetAt(_world.CurrentBiome, tx, ty) == null
                            && !_house.BlocksTile(_world.CurrentBiome, tx, ty);
                        Rectangle pr = new Rectangle(tx * ts, ty * ts, ts, ts);
                        using (Brush b = new SolidBrush(valid ? Color.FromArgb(90, 50, 220, 90) : Color.FromArgb(100, 220, 50, 50)))
                        using (Pen p = new Pen(valid ? Color.Lime : Color.Red, 2f))
                        {
                            g.FillRectangle(b, pr);
                            g.DrawRectangle(p, pr);
                        }
                    }
                }
            }
        }

        private void DrawModularFoundationAndFloorLayer(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int minX, maxX, minY, maxY;
            GetVisibleTileRange(out minX, out maxX, out minY, out maxY);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    ModularPiece fp = _modular.GetPieceOnLayer(_world.CurrentBiome, x, y, ModularLayer.FoundationFloor);
                    if (fp != null)
                    {
                        Image fImg = GetSprite(fp.SpriteKey);
                        if (fImg != null) g.DrawImage(fImg, x * ts, y * ts, ts, ts);
                    }
                }
            }
        }

        private void DrawModularRoofAndBuildOverlayLayer(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int minX, maxX, minY, maxY;
            GetVisibleTileRange(out minX, out maxX, out minY, out maxY);
            bool hideRoofForInterior = _modular.IsPlayerInsideAnyModularRoom || _modular.IsBuildModeActive;

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    ModularPiece beamP = _modular.GetPieceOnLayer(_world.CurrentBiome, x, y, ModularLayer.BeamLayer);
                    if (beamP != null && !hideRoofForInterior)
                    {
                        Image bImg = GetSprite(beamP.SpriteKey);
                        if (bImg != null) g.DrawImage(bImg, x * ts, y * ts - 6, ts, ts);
                    }

                    ModularPiece roofP = _modular.GetPieceOnLayer(_world.CurrentBiome, x, y, ModularLayer.RoofLayer);
                    if (roofP != null)
                    {
                        bool cutawayThisRoof = _modular.IsBuildModeActive ||
                            (_modular.IsPlayerInsideAnyModularRoom &&
                             (string.IsNullOrEmpty(_modular.ActiveInsideHouseGroup) ||
                              string.Equals(roofP.HouseGroupId, _modular.ActiveInsideHouseGroup, StringComparison.OrdinalIgnoreCase)));

                        if (!cutawayThisRoof)
                        {
                            Image rImg = GetSprite(roofP.SpriteKey);
                            if (rImg != null) g.DrawImage(rImg, x * ts, y * ts - 8, ts, ts + 4);
                        }
                        else
                        {
                            // Subtle roof eave outline so the player sees the room bounds while walking inside!
                            using (Pen roofRim = new Pen(Color.FromArgb(65, 220, 185, 110), 1f))
                                g.DrawRectangle(roofRim, x * ts, y * ts, ts, ts);
                        }
                    }
                }
            }

            // Tinkerlands Build Mode Grid & Green/Red Translucent Piece Preview!
            if (_modular.IsBuildModeActive)
            {
                int cx = _modular.CursorTileX;
                int cy = _modular.CursorTileY;
                using (Pen gridPen = new Pen(Color.FromArgb(65, 235, 225, 190), 1f))
                {
                    for (int gy = cy - 4; gy <= cy + 4; gy++)
                        for (int gx = cx - 4; gx <= cx + 4; gx++)
                            g.DrawRectangle(gridPen, gx * ts, gy * ts, ts, ts);
                }

                Rectangle cr = new Rectangle(cx * ts, cy * ts, ts, ts);
                ItemDefinition pDef = _inventory.GetItemDef(_modular.SelectedPieceItemId);
                Image pSpr = pDef != null ? GetSprite(pDef.SpriteKey) : null;
                if (pSpr != null) g.DrawImage(pSpr, cr);

                Color tint = _modular.CursorIsValid ? Color.FromArgb(105, 45, 230, 85) : Color.FromArgb(120, 235, 45, 45);
                using (Brush tb = new SolidBrush(tint))
                using (Pen tp = new Pen(_modular.CursorIsValid ? Color.Lime : Color.Red, 2.5f))
                {
                    g.FillRectangle(tb, cr);
                    g.DrawRectangle(tp, cr);
                }
            }

            // Admin Hover Outline [F7/F8] & Admin World-Object Placement Preview!
            if (_admin.IsActive)
            {
                if (_admin.IsRemovalToolActive || _admin.IsDemolishHouseToolActive)
                {
                    int hx = _admin.HoveredTileX;
                    int hy = _admin.HoveredTileY;
                    Rectangle hr = new Rectangle(hx * ts, hy * ts, ts, ts);
                    Color outCol = _admin.IsDemolishHouseToolActive ? Color.OrangeRed : Color.Gold;
                    using (Brush hb = new SolidBrush(Color.FromArgb(75, outCol)))
                    using (Pen hp = new Pen(outCol, 2.5f))
                    {
                        g.FillRectangle(hb, hr);
                        g.DrawRectangle(hp, hr);
                    }
                    if (!string.IsNullOrEmpty(_admin.HoveredObjectLabel))
                    {
                        using (Font hf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                        using (Brush bgB = new SolidBrush(Color.FromArgb(205, 22, 18, 14)))
                        {
                            string tag = (_admin.IsDemolishHouseToolActive ? "[DEMOLIR] " : "[RETIRAR] ") + _admin.HoveredObjectLabel;
                            SizeF sz = g.MeasureString(tag, hf);
                            g.FillRectangle(bgB, hr.X - 6, hr.Y - sz.Height - 8, sz.Width + 12, sz.Height + 4);
                            g.DrawString(tag, hf, Brushes.Gold, hr.X, hr.Y - sz.Height - 6);
                        }
                    }
                }
                else
                {
                    InventorySlot hotSel = _inventory.GetSelectedSlot();
                    if (hotSel != null && !hotSel.IsEmpty() && AdminModeSystem.IsAdminWorldPlaceableItem(hotSel.ItemId))
                    {
                        int px = _player.MouseTargetTileX;
                        int py = _player.MouseTargetTileY;
                        string vReason;
                        bool valid = _admin.ValidateAdminItemPlacement(hotSel.ItemId, _world.CurrentBiome, px, py, _world, _resources, _modular, _placed, _npcs, out vReason);
                        Rectangle pr = new Rectangle(px * ts, py * ts, ts, ts);
                        ItemDefinition def = _inventory.GetItemDef(hotSel.ItemId);
                        Image spr = def != null ? GetSprite(def.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, pr);
                        using (Brush pb = new SolidBrush(valid ? Color.FromArgb(90, 45, 230, 85) : Color.FromArgb(110, 235, 45, 45)))
                        using (Pen pp = new Pen(valid ? Color.Lime : Color.Red, 2.5f))
                        {
                            g.FillRectangle(pb, pr);
                            g.DrawRectangle(pp, pr);
                        }
                    }
                }
            }
        }

        private void GetVisibleTileRange(out int minX, out int maxX, out int minY, out int maxY)
        {
            int ts = WorldManager.TileSize;
            int mapCols = _world.GetBiomeWidth(_world.CurrentBiome);
            int mapRows = _world.GetBiomeHeight(_world.CurrentBiome);
            float z = Math.Max(0.4f, _zoom.CurrentZoom);
            float visW = ViewWidth / z;
            float visH = ViewHeight / z;

            minX = Math.Max(0, (int)Math.Floor(_camX / ts) - 1);
            maxX = Math.Min(mapCols - 1, (int)Math.Ceiling((_camX + visW) / ts) + 1);
            minY = Math.Max(0, (int)Math.Floor(_camY / ts) - 1);
            maxY = Math.Min(mapRows - 1, (int)Math.Ceiling((_camY + visH) / ts) + 1);
        }

        private void DrawBiomeTilesAndOrganicWater(Graphics g)
        {
            int ts = WorldManager.TileSize;
            string biome = _world.CurrentBiome;
            bool isInterior = _world.IsInteriorBiome(biome);

            HouseInteriorDef interiorDef = null;
            if (isInterior) _world.Interiors.TryGetValue(biome, out interiorDef);

            string bgKey = "Terrain/fazenda_grass_0.png";
            if (isInterior) bgKey = (interiorDef != null && interiorDef.StoneFloor) ? "Bioma_Vila/calcamento_vila.png" : "Casa_Player/piso_madeira.png";
            else if (biome == "Vila") bgKey = "Terrain/fazenda_grass_0.png";
            else if (biome == "Montanha") bgKey = "Terrain/montanha_soil_0.png";
            else if (biome == "Praia") bgKey = "Terrain/praia_sand_0.png";
            else if (biome == "Mina") bgKey = "Terrain/mina_floor_0.png";
            else if (biome == "Templo_Asteca") bgKey = "Bioma_Vila/calcamento_vila.png";

            Image baseTile = GetSprite(bgKey) ?? GetSprite("Fazenda_Solo/grama.png");
            Image pathTile = GetSprite("Terrain/fazenda_path.png") ?? GetSprite("Fazenda_Solo/caminho_terra.png");
            Image stoneTile = GetSprite("Bioma_Vila/calcamento_vila.png");

            // Carrega as 8 variações orgânicas de grama pixel art + conjunto aquático completo (spritesagua.jpg: 8 frames animados, areias e autotiles de margens)
            Image[] grassTiles = new Image[TerrainAndWaterRenderer.GrassSpriteKeys.Length];
            TerrainAndWaterRenderer.LoadGrassTiles(GetSprite, baseTile, grassTiles);
            if (!_aquaticSpritesLoaded)
            {
                TerrainAndWaterRenderer.PopulateAquaticSpriteSet(GetSprite, GetSprite("Terrain/praia_sand_0.png") ?? baseTile, _aquaticSprites);
                _aquaticSpritesLoaded = true;
            }

            Image[] fazDirt = {
                GetSprite("Terrain/fazenda_dirt_0.png") ?? pathTile,
                GetSprite("Terrain/fazenda_dirt_1.png") ?? pathTile,
                GetSprite("Terrain/fazenda_dirt_2.png") ?? pathTile
            };
            Image fazRoots = GetSprite("Terrain/fazenda_roots.png") ?? grassTiles[(int)GrassVariant.Undergrowth];

            Image[] vilaDirt = {
                GetSprite("Terrain/vila_dirt_0.png") ?? pathTile,
                GetSprite("Terrain/vila_dirt_1.png") ?? pathTile,
                GetSprite("Terrain/vila_dirt_2.png") ?? pathTile
            };
            Image[] mtnSoil = {
                GetSprite("Terrain/montanha_soil_0.png") ?? baseTile,
                GetSprite("Terrain/montanha_soil_1.png") ?? baseTile,
                GetSprite("Terrain/montanha_soil_2.png") ?? baseTile,
                GetSprite("Terrain/montanha_soil_3.png") ?? baseTile
            };
            Image[] praiaSand = {
                GetSprite("Terrain/praia_sand_0.png") ?? baseTile,
                GetSprite("Terrain/praia_sand_1.png") ?? baseTile,
                GetSprite("Terrain/praia_sand_2.png") ?? baseTile,
                GetSprite("Terrain/praia_sand_3.png") ?? baseTile
            };
            Image[] minaFloor = {
                GetSprite("Terrain/mina_floor_0.png") ?? baseTile,
                GetSprite("Terrain/mina_floor_1.png") ?? baseTile,
                GetSprite("Terrain/mina_floor_2.png") ?? baseTile,
                GetSprite("Terrain/mina_floor_3.png") ?? baseTile
            };

            int minX, maxX, minY, maxY;
            GetVisibleTileRange(out minX, out maxX, out minY, out maxY);

            // Aplica a reformulação de grama e água orgânica em TODO O MAPA externo (Fazenda, Vila, todas as 6 Florestas, Praia, Montanha e Ilha Ancestral)!
            bool hasOrganicWater = TerrainAndWaterRenderer.BiomeSupportsOrganicTerrainAndWater(biome, isInterior);
            float t = _elapsedSeconds;
            float hour24 = _time != null ? _time.GetNormalizedHour24() : 12f;
            bool isRain = _time != null && _time.Weather == WeatherType.Chuvoso;

            // Paleta oficial reformulada baseada em spritesagua.jpg: areia dourada -> areia úmida -> turquesa rasa -> azul oceano/rio + espuma branca animada
            Color bankOuter     = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(247, 211, 130) : Color.FromArgb(228, 190, 118);
            Color bankWet       = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(204, 154, 86)  : Color.FromArgb(174, 132, 78);
            Color shoreContour  = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(156, 116, 66)  : Color.FromArgb(124, 90, 54);
            Color shallowA      = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(32, 184, 198)  : Color.FromArgb(20, 174, 182);
            Color midWaterA     = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(24, 128, 212)  : Color.FromArgb(14, 148, 162);
            Color deepA         = (biome == "Praia" || biome == "Ilha_Ancestral") ? Color.FromArgb(12, 78, 162)   : Color.FromArgb(14, 86, 152);
            Color canopyRef     = Color.FromArgb(46, 14, 58, 72);
            Color shoreRipple   = Color.FromArgb(215, 224, 252, 255);
            Color glintCol      = Color.FromArgb(195, 220, 250, 255);
            Color waterEnvTint  = TerrainAndWaterRenderer.GetWaterEnvironmentTint(hour24, isRain);

            using (Brush casaDark = new SolidBrush(Color.FromArgb(20, 18, 28)))
            using (Brush wallBrush = new SolidBrush(interiorDef != null ? interiorDef.WallColor : Color.FromArgb(88, 66, 52)))
            using (Brush wornDirt = new SolidBrush(Color.FromArgb(48, 58, 38, 20)))
            using (Brush grassBorder = new SolidBrush(Color.FromArgb(165, 52, 96, 44)))
            using (Brush dirtBorder = new SolidBrush(Color.FromArgb(135, 148, 96, 54)))
            using (Brush stoneAccent = new SolidBrush(Color.FromArgb(145, 76, 82, 92)))
            using (Brush bBankOuter = new SolidBrush(bankOuter))
            using (Brush bBankWet = new SolidBrush(bankWet))
            using (Brush bShoreContour = new SolidBrush(shoreContour))
            using (Brush bBankShadow = new SolidBrush(Color.FromArgb(65, 18, 20, 34)))
            using (Brush bShallow = new SolidBrush(shallowA))
            using (Brush bMidWater = new SolidBrush(midWaterA))
            using (Brush bDeep = new SolidBrush(deepA))
            using (Brush bCanopyRef = new SolidBrush(canopyRef))
            using (Brush bShoreRipple = new SolidBrush(shoreRipple))
            using (Brush bGlint = new SolidBrush(glintCol))
            using (Brush bWaterEnvTint = waterEnvTint.IsEmpty ? null : new SolidBrush(waterEnvTint))
            using (Brush bRainGrassTint = isRain ? new SolidBrush(Color.FromArgb(24, 18, 34, 48)) : null)
            using (Brush bWindBladeHi = new SolidBrush(Color.FromArgb(210, 118, 160, 74)))
            using (Brush bWindBladeShad = new SolidBrush(Color.FromArgb(135, 34, 58, 30)))
            using (Brush bForestShade = new SolidBrush(Color.FromArgb(22, 16, 36, 22)))
            using (Brush bPebble = new SolidBrush(Color.FromArgb(96, 82, 72)))
            using (Brush bReed = new SolidBrush(Color.FromArgb(46, 98, 48)))
            using (Pen wavePen = new Pen(Color.FromArgb(135, 154, 186, 236), 1.6f))
            using (Pen ripplePen = new Pen(Color.FromArgb(150, 174, 208, 248), 1.4f))
            {
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        Rectangle r = new Rectangle(x * ts, y * ts, ts, ts);
                        int th = Math.Abs((x * 73856093) ^ (y * 19349663));

                        if (isInterior)
                        {
                            if (x >= 7 && x <= 18 && y == 8)
                            {
                                g.FillRectangle(wallBrush, r);
                                if (x == 9 || x == 16)
                                {
                                    g.FillRectangle(Brushes.LightSkyBlue, r.X + 8, r.Y + 8, ts - 16, ts - 16);
                                    g.DrawRectangle(Pens.SaddleBrown, r.X + 8, r.Y + 8, ts - 16, ts - 16);
                                }
                                continue;
                            }
                            if (x < 7 || x > 18 || y < 9 || y > 19)
                            {
                                g.FillRectangle(casaDark, r);
                                continue;
                            }
                            if (baseTile != null) g.DrawImage(baseTile, r);
                            else g.FillRectangle(Brushes.BurlyWood, r);
                            if (y == 19 && (x == 12 || x == 13))
                                g.FillRectangle(Brushes.DarkGoldenrod, r.X + 4, r.Y + 10, ts - 8, ts - 14);
                            continue;
                        }

                        if (!hasOrganicWater)
                        {
                            // Mina underground floor with depth-based soil, gravel, moss & crystal variations!
                            if (biome == "Mina")
                            {
                                int mVar = (th % 11 == 0) ? 3 : ((th % 5 == 0) ? 2 : ((th % 3 == 0) ? 1 : 0));
                                Image mf = minaFloor[mVar];
                                if (mf != null) g.DrawImage(mf, r);
                                else g.FillRectangle(Brushes.DarkSlateGray, r);
                            }
                            else if (baseTile != null) g.DrawImage(baseTile, r);
                            else g.FillRectangle(Brushes.ForestGreen, r);
                            continue;
                        }

                        float sdfCenter = _world.GetWaterSignedDistance(biome, x + 0.5f, y + 0.5f);

                        if (sdfCenter < -1.15f)
                        {
                            TerrainAndWaterRenderer.DrawAnimatedWaterTile(
                                g, _world, biome, r, x, y, sdfCenter, t, isRain,
                                _aquaticSprites, bDeep, bMidWater,
                                bGlint, bWaterEnvTint, ripplePen);

                            // Reflexo sutil de copa próximo às margens de rios e lagoas
                            if (biome != "Praia" && sdfCenter > -2.35f && ((x + y) % 2 == 0))
                            {
                                int refW = 14 + (int)(Math.Sin(t * 1.4f + y) * 3);
                                g.FillRectangle(bCanopyRef, r.X + 6, r.Y + 10, refW, 7);
                                g.FillRectangle(bCanopyRef, r.X + 14, r.Y + 22, refW - 4, 5);
                            }
                            continue;
                        }

                        // Renderização Orgânica das 8 Variações de Grama Pixel Art em todo o mapa!
                        GrassVariant chosenGrass = GrassVariant.Common0;
                        bool drewGrassTile = false;

                        if (biome == "Fazenda")
                        {
                            bool isRoad = WorldManager.IsFazendaRoadTile(x, y);
                            ResourceNode nearNode = _resources.GetNodeAt("Fazenda", x, y - 1) ?? _resources.GetNodeAt("Fazenda", x + 1, y);
                            bool nearTree = (nearNode != null && nearNode.NodeType == ResourceNodeType.Tree);

                            if (isRoad)
                            {
                                Image pVar = (th % 5 == 0) ? fazDirt[2] : pathTile;
                                if (pVar != null) g.DrawImage(pVar, r);
                                bool roadN = WorldManager.IsFazendaRoadTile(x, y - 1);
                                bool roadS = WorldManager.IsFazendaRoadTile(x, y + 1);
                                bool roadW = WorldManager.IsFazendaRoadTile(x - 1, y);
                                bool roadE = WorldManager.IsFazendaRoadTile(x + 1, y);
                                if (!roadN) g.FillRectangle(grassBorder, r.X, r.Y, ts, 3);
                                if (!roadS) g.FillRectangle(grassBorder, r.X, r.Bottom - 3, ts, 3);
                                if (!roadW) g.FillRectangle(grassBorder, r.X, r.Y, 3, ts);
                                if (!roadE) g.FillRectangle(grassBorder, r.Right - 3, r.Y, 3, ts);
                            }
                            else if (sdfCenter < 1.35f)
                            {
                                Image cDirt = (sdfCenter < 0.85f) ? fazDirt[1] : grassTiles[(int)GrassVariant.Shore];
                                if (cDirt != null) g.DrawImage(cDirt, r);
                                drewGrassTile = (sdfCenter >= 0.85f);
                                chosenGrass = GrassVariant.Shore;
                            }
                            else if (nearTree && (th % 4 == 0))
                            {
                                if (fazRoots != null) g.DrawImage(fazRoots, r);
                            }
                            else
                            {
                                chosenGrass = TerrainAndWaterRenderer.SelectGrassVariant(biome, x, y, sdfCenter, nearTree, isRain);
                                Image gImg = grassTiles[(int)chosenGrass];
                                if (gImg != null) g.DrawImage(gImg, r);
                                drewGrassTile = true;
                            }
                        }
                        else if (biome.StartsWith("Floresta", StringComparison.OrdinalIgnoreCase) || biome == "Ilha_Ancestral")
                        {
                            ResourceNode nearNode = _resources.GetNodeAt(biome, x, y - 1);
                            bool nearTree = (nearNode != null && nearNode.NodeType == ResourceNodeType.Tree);
                            chosenGrass = TerrainAndWaterRenderer.SelectGrassVariant(biome, x, y, sdfCenter, nearTree, isRain);
                            Image fg = grassTiles[(int)chosenGrass];
                            if (fg != null) g.DrawImage(fg, r);
                            if (biome.StartsWith("Floresta", StringComparison.OrdinalIgnoreCase))
                                g.FillRectangle(bForestShade, r);
                            drewGrassTile = true;
                        }
                        else if (biome == "Vila")
                        {
                            bool inPlaza = (x >= 47 && x <= 62 && y >= 35 && y <= 47);
                            bool onRoad = WorldManager.IsVilaRoadTile(x, y);

                            if (inPlaza && stoneTile != null)
                            {
                                g.DrawImage(stoneTile, r);
                                if (x == 47) g.FillRectangle(stoneAccent, r.X, r.Y, 3, ts);
                                if (x == 62) g.FillRectangle(stoneAccent, r.Right - 3, r.Y, 3, ts);
                                if (y == 35) g.FillRectangle(stoneAccent, r.X, r.Y, ts, 3);
                                if (y == 47) g.FillRectangle(stoneAccent, r.X, r.Bottom - 3, ts, 3);
                            }
                            else if (onRoad)
                            {
                                int vIdx = (th % 7 == 0) ? 2 : ((th % 3 == 0) ? 1 : 0);
                                Image vd = vilaDirt[vIdx];
                                if (vd != null) g.DrawImage(vd, r);

                                if (!WorldManager.IsVilaRoadTile(x, y - 1)) g.FillRectangle(grassBorder, r.X, r.Y, ts, 3);
                                if (!WorldManager.IsVilaRoadTile(x, y + 1)) g.FillRectangle(grassBorder, r.X, r.Bottom - 3, ts, 3);
                                if (!WorldManager.IsVilaRoadTile(x - 1, y)) g.FillRectangle(grassBorder, r.X, r.Y, 3, ts);
                                if (!WorldManager.IsVilaRoadTile(x + 1, y)) g.FillRectangle(grassBorder, r.Right - 3, r.Y, 3, ts);
                            }
                            else
                            {
                                chosenGrass = TerrainAndWaterRenderer.SelectGrassVariant(biome, x, y, sdfCenter, false, isRain);
                                Image vg = grassTiles[(int)chosenGrass];
                                if (vg != null) g.DrawImage(vg, r);
                                drewGrassTile = true;
                            }
                        }
                        else if (biome == "Montanha")
                        {
                            int mIdx = (sdfCenter < 1.8f) ? 3 : ((th % 7 == 0) ? 2 : ((th % 3 == 0) ? 1 : 0));
                            Image ms = mtnSoil[mIdx];
                            if (ms != null) g.DrawImage(ms, r);
                        }
                        else if (biome == "Praia")
                        {
                            Image ps = TerrainAndWaterRenderer.SelectSandSprite(_aquaticSprites, x, y, sdfCenter) ?? praiaSand[0];
                            if (ps != null) g.DrawImage(ps, r);
                            if (y <= 3)
                            {
                                Image shoreG = grassTiles[(int)GrassVariant.Shore];
                                if (shoreG != null && y <= 1) g.DrawImage(shoreG, r);
                                else
                                {
                                    using (Brush softGrass = new SolidBrush(Color.FromArgb(Math.Max(30, (4 - y) * 44), 66, 110, 50)))
                                        g.FillRectangle(softGrass, r);
                                }
                            }
                        }
                        else
                        {
                            chosenGrass = TerrainAndWaterRenderer.SelectGrassVariant(biome, x, y, sdfCenter, false, isRain);
                            Image gFallback = grassTiles[(int)chosenGrass] ?? baseTile;
                            if (gFallback != null) g.DrawImage(gFallback, r);
                            drewGrassTile = true;
                        }

                        if (drewGrassTile)
                        {
                            if (bRainGrassTint != null)
                                g.FillRectangle(bRainGrassTint, r);
                            if (chosenGrass == GrassVariant.Tall || chosenGrass == GrassVariant.Undergrowth)
                                TerrainAndWaterRenderer.DrawWindSwayBlades(g, r, x, y, t, bWindBladeHi, bWindBladeShad);
                        }

                        // Margens com autotiling de spritesagua.jpg (espuma animada em praias/lagos e margens orgânicas em rios) + fallback 5x5!
                        if (sdfCenter <= 1.25f)
                        {
                            TerrainAndWaterRenderer.DrawAutotiledShoreAndBank(
                                g, _world, biome, x, y, ts, sdfCenter, t, _aquaticSprites,
                                bDeep, bMidWater, bShallow, bShoreContour,
                                bBankWet, bBankOuter, bShoreRipple, bBankShadow, bWaterEnvTint);

                            if (sdfCenter <= -0.1f)
                                DrawWaterSurfaceAnimation(g, biome, x, y, ts, t, wavePen, ripplePen, bGlint);

                            if (sdfCenter > 0.35f && sdfCenter < 0.95f && !_world.IsOnBridge(biome, x, y))
                            {
                                int mod = th % 7;
                                if (mod == 0)
                                {
                                    g.FillEllipse(bPebble, r.X + 8, r.Y + 18, 9, 6);
                                    g.FillEllipse(bPebble, r.X + 20, r.Y + 24, 6, 4);
                                }
                                else if (mod == 1 && biome != "Praia")
                                {
                                    int rSway = (int)Math.Round(Math.Sin(t * 2.2f + x) * 1.4f);
                                    g.FillRectangle(bReed, r.X + 12 + rSway, r.Y + 10, 3, 14);
                                    g.FillRectangle(bReed, r.X + 17 + rSway, r.Y + 13, 3, 11);
                                    g.FillRectangle(bReed, r.X + 22 + rSway, r.Y + 9, 3, 15);
                                }
                            }
                        }
                    }
                }

                // Interactive Water Ripples: Player walking in shallow water & Fishing Bobber ripples!
                if (hasOrganicWater)
                {
                    float playerSdf = _world.GetWaterSignedDistance(biome, _player.X, _player.Y);
                    if (playerSdf < 0.35f && !_world.IsOnBridge(biome, _player.X, _player.Y))
                    {
                        float pPulse = (t * 2.8f) % 1.0f;
                        int rw = (int)(14 + pPulse * 22);
                        int rh = (int)(8 + pPulse * 12);
                        int pcx = (int)(_player.X * ts + ts * 0.5f);
                        int pcy = (int)(_player.Y * ts + ts - 6);
                        g.DrawEllipse(ripplePen, pcx - rw / 2, pcy - rh / 2, rw, rh);
                    }
                    if (_fishing.IsActive)
                    {
                        float bPulse = (t * 2.2f) % 1.0f;
                        int bw = (int)(10 + bPulse * 24);
                        int bh = (int)(6 + bPulse * 14);
                        int bcx = (int)(_fishing.BobberTileX * ts + ts * 0.5f);
                        int bcy = (int)(_fishing.BobberTileY * ts + ts * 0.5f);
                        g.DrawEllipse(ripplePen, bcx - bw / 2, bcy - bh / 2, bw, bh);
                    }
                }
            }

            // Draw Animated Pixel-Art Directional Arrows for real map entrances & exits (replaces old yellow dot markers!)
            DrawAnimatedPortalArrows(g, biome, ts, minX, maxX, minY, maxY);
        }

        private void DrawAnimatedPortalArrows(Graphics g, string biome, int ts, int minX, int maxX, int minY, int maxY)
        {
            List<PortalInfo> portals;
            if (!_world.Portals.TryGetValue(biome, out portals) || portals == null || portals.Count == 0)
                return;

            int mapW = _world.GetBiomeWidth(biome);
            int mapH = _world.GetBiomeHeight(biome);

            // Group portal tiles by TargetBiome so each real passage shows ONE clean centered animated directional arrow!
            Dictionary<string, List<PortalInfo>> groups = new Dictionary<string, List<PortalInfo>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < portals.Count; i++)
            {
                PortalInfo p = portals[i];
                string key = (p.TargetBiome ?? "") + "_" + (p.TileX <= 2 ? "W" : (p.TileX >= mapW - 3 ? "E" : (p.TileY <= 2 ? "N" : "S")));
                List<PortalInfo> grp;
                if (!groups.TryGetValue(key, out grp))
                {
                    grp = new List<PortalInfo>();
                    groups[key] = grp;
                }
                grp.Add(p);
            }

            float pulse = (float)Math.Sin(_elapsedSeconds * 5.2f);
            float glide = pulse * 5.5f;
            int alphaFill = 215 + (int)(pulse * 35f);

            using (Brush fillB = new SolidBrush(Color.FromArgb(alphaFill, 255, 214, 68)))
            using (Brush hiB = new SolidBrush(Color.FromArgb(alphaFill, 255, 246, 178)))
            using (Pen outP = new Pen(Color.FromArgb(240, 58, 34, 14), 2f))
            {
                foreach (List<PortalInfo> grp in groups.Values)
                {
                    float avgX = 0f, avgY = 0f;
                    for (int i = 0; i < grp.Count; i++) { avgX += grp[i].TileX; avgY += grp[i].TileY; }
                    avgX /= grp.Count;
                    avgY /= grp.Count;

                    if (avgX < minX - 2 || avgX > maxX + 2 || avgY < minY - 2 || avgY > maxY + 2) continue;

                    // Determine passage direction (0=Right, 1=Left, 2=Up, 3=Down)
                    int dir;
                    float cx = avgX * ts + ts * 0.5f;
                    float cy = avgY * ts + ts * 0.5f;
                    if (avgX <= 1.5f) { dir = 1; cx += 14f - glide; }
                    else if (avgX >= mapW - 2.5f) { dir = 0; cx -= 14f - glide; }
                    else if (avgY <= 1.5f) { dir = 2; cy += 14f - glide; }
                    else { dir = 3; cy -= 14f - glide; }

                    PointF[] arrow;
                    if (dir == 0) // Right ->
                    {
                        arrow = new[] { new PointF(cx - 12, cy - 6), new PointF(cx, cy - 6), new PointF(cx, cy - 12), new PointF(cx + 13, cy), new PointF(cx, cy + 12), new PointF(cx, cy + 6), new PointF(cx - 12, cy + 6) };
                    }
                    else if (dir == 1) // Left <-
                    {
                        arrow = new[] { new PointF(cx + 12, cy - 6), new PointF(cx, cy - 6), new PointF(cx, cy - 12), new PointF(cx - 13, cy), new PointF(cx, cy + 12), new PointF(cx, cy + 6), new PointF(cx + 12, cy + 6) };
                    }
                    else if (dir == 2) // Up ^
                    {
                        arrow = new[] { new PointF(cx - 6, cy + 12), new PointF(cx - 6, cy), new PointF(cx - 12, cy), new PointF(cx, cy - 13), new PointF(cx + 12, cy), new PointF(cx + 6, cy), new PointF(cx + 6, cy + 12) };
                    }
                    else // Down v
                    {
                        arrow = new[] { new PointF(cx - 6, cy - 12), new PointF(cx - 6, cy), new PointF(cx - 12, cy), new PointF(cx, cy + 13), new PointF(cx + 12, cy), new PointF(cx + 6, cy), new PointF(cx + 6, cy - 12) };
                    }

                    using (Brush shB = new SolidBrush(Color.FromArgb(85, 18, 12, 8)))
                        g.FillEllipse(shB, cx - 12, cy + 8, 24, 8);
                    g.FillPolygon(fillB, arrow);
                    g.DrawPolygon(outP, arrow);
                    g.FillEllipse(hiB, cx - 3, cy - 3, 6, 6);
                }
            }
        }

        private void DrawWaterSurfaceAnimation(Graphics g, string biome, int x, int y, int ts, float t, Pen wavePen, Pen ripplePen, Brush bGlint)
        {
            int px = x * ts;
            int py = y * ts;

            if (biome == "Praia")
            {
                // Rolling ocean waves advancing smoothly toward the curved beach
                float phase = (t * 28f + (x % 3) * 11f) % ts;
                int wy = py + ts - (int)phase;
                if ((x + y) % 2 == 0)
                {
                    g.DrawArc(wavePen, px + 3, wy, ts - 6, 10, 190, 160);
                }
                else if ((x * 3 + y) % 5 == 0)
                {
                    int gx = px + (int)((Math.Sin(t * 2.0f + x) * 0.5 + 0.5) * 24) + 4;
                    g.FillRectangle(bGlint, gx, py + 16, 10, 3);
                }
            }
            else if (biome == "Vila" || biome == "Montanha" || biome == "Floresta")
            {
                // rio.jpg-style turquoise current ribbons, 4-point pixel sparkles, and floating lily pads!
                float flow = (t * (biome == "Montanha" ? 56f : 34f) + x * 17f + y * 13f) % ts;
                if ((x + y) % 2 == 0)
                {
                    int cy = py + (int)flow;
                    g.DrawLine(wavePen, px + 11, cy, px + 11, Math.Min(py + ts - 2, cy + 10));
                    g.DrawLine(wavePen, px + 24, (py + ((int)flow + 14) % ts), px + 24, Math.Min(py + ts - 2, (py + ((int)flow + 14) % ts) + 8));
                }
                // Crisp 4-point pixel sparkle like rio.jpg
                if ((x * 5 + y * 3) % 4 == 0)
                {
                    float pulse = (float)(Math.Sin(t * 3.4f + x * 1.7f + y * 1.1f) * 0.5 + 0.5);
                    if (pulse > 0.35f)
                    {
                        int sx = px + 8 + ((x * 11 + y * 7) % 16);
                        int sy = py + 8 + ((x * 7 + y * 13) % 16);
                        g.FillRectangle(bGlint, sx - 2, sy, 5, 1);
                        g.FillRectangle(bGlint, sx, sy - 2, 1, 5);
                    }
                }
                // Floating emerald water-lily pad & white lotus flower on calm Vila/Floresta pools
                if (biome != "Montanha" && (x * 13 + y * 17) % 19 == 0)
                {
                    int bob = (int)(Math.Sin(t * 2.0f + x) * 1.5f);
                    using (Brush padDark = new SolidBrush(Color.FromArgb(42, 108, 44)))
                    using (Brush padLit = new SolidBrush(Color.FromArgb(92, 174, 66)))
                    using (Brush lotus = new SolidBrush(Color.FromArgb(248, 246, 236)))
                    {
                        g.FillEllipse(padDark, px + 9, py + 13 + bob, 14, 10);
                        g.FillEllipse(padLit, px + 10, py + 12 + bob, 12, 8);
                        if ((x + y) % 2 == 0)
                        {
                            g.FillRectangle(lotus, px + 14, py + 13 + bob, 4, 4);
                            g.FillRectangle(Brushes.Gold, px + 15, py + 14 + bob, 2, 2);
                        }
                    }
                }
            }
            else if (biome == "Fazenda")
            {
                // Natural Brazilian creek flowing continuously downstream along its curved path
                float fx, fy;
                _world.GetFazendaCreekFlowDir(y + 0.5f, out fx, out fy);
                float phase = (t * 42f + x * 17f + y * 13f) % ts;
                float sx = px + ts * 0.5f + fx * (phase - ts * 0.5f);
                float sy = py + ts * 0.5f + fy * (phase - ts * 0.5f);
                if ((x + y) % 2 == 0)
                {
                    g.DrawLine(wavePen, sx, sy, sx + fx * 11f, sy + fy * 11f);
                }
                if ((x * 5 + y * 3) % 4 == 0)
                {
                    float phase2 = (t * 28f + x * 11f + y * 19f) % ts;
                    float gx = px + ts * 0.5f + fx * (phase2 - ts * 0.5f);
                    float gy = py + ts * 0.5f + fy * (phase2 - ts * 0.5f);
                    g.FillRectangle(bGlint, gx, gy, 4, 4);
                }
                if ((x * 7 + y * 11) % 7 == 0)
                {
                    float pulse = (t * 1.15f + x * 0.4f + y * 0.7f) % 1.0f;
                    int radW = (int)(7 + pulse * 18);
                    int radH = (int)(4 + pulse * 9);
                    g.DrawEllipse(ripplePen, px + 20 - radW / 2, py + 20 - radH / 2, radW, radH);
                }
            }
        }

        private void DrawBridges(Graphics g)
        {
            List<BridgeRect> list;
            if (!_world.Bridges.TryGetValue(_world.CurrentBiome, out list) || list.Count == 0)
                return;

            int ts = WorldManager.TileSize;
            Image wood = GetSprite("Casa_Player/piso_madeira.png");

            using (Brush railBrush = new SolidBrush(Color.FromArgb(118, 72, 36)))
            using (Pen plankPen = new Pen(Color.FromArgb(95, 58, 28), 1.5f))
            {
                foreach (BridgeRect b in list)
                {
                    Rectangle br = new Rectangle(b.X * ts, b.Y * ts, b.Width * ts, b.Height * ts);
                    // Subtle bridge shadow on water
                    using (Brush sh = new SolidBrush(Color.FromArgb(65, 10, 20, 35)))
                        g.FillRectangle(sh, br.X + 4, br.Y + 6, br.Width, br.Height);

                    for (int ty = b.Y; ty < b.Y + b.Height; ty++)
                    {
                        for (int tx = b.X; tx < b.X + b.Width; tx++)
                        {
                            Rectangle tr = new Rectangle(tx * ts, ty * ts, ts, ts);
                            if (wood != null) g.DrawImage(wood, tr);
                            else g.FillRectangle(Brushes.SaddleBrown, tr);
                            g.DrawRectangle(plankPen, tr);
                        }
                    }

                    // Wooden railings along long sides
                    if (b.Width >= b.Height)
                    {
                        g.FillRectangle(railBrush, br.X, br.Y, br.Width, 6);
                        g.FillRectangle(railBrush, br.X, br.Bottom - 6, br.Width, 6);
                    }
                    else
                    {
                        g.FillRectangle(railBrush, br.X, br.Y, 6, br.Height);
                        g.FillRectangle(railBrush, br.Right - 6, br.Y, 6, br.Height);
                    }
                }
            }
        }

        private void DrawFarmingPlots(Graphics g)
        {
            if (_world.CurrentBiome != "Fazenda") return;
            int ts = WorldManager.TileSize;
            Image tilledImg = GetSprite("Fazenda_Solo/terra_arada.png");
            Image wateredImg = GetSprite("Fazenda_Solo/terra_molhada.png");

            // 1. Renderizar valas de irrigação com conexão visual automática (seca ou com água)
            if (_farming.Irrigation != null)
            {
                foreach (var kv in _farming.Irrigation.Ditches)
                {
                    IrrigationDitchTile d = kv.Value;
                    int mask = _farming.Irrigation.GetAutoTileMask(d.X, d.Y, _world);
                    string key = (d.HasWater ? "Irrigation/vala_agua_" : "Irrigation/vala_seca_") + mask + ".png";
                    Image dImg = GetSprite(key);
                    Rectangle dr = new Rectangle(d.X * ts, d.Y * ts, ts, ts);
                    if (dImg != null)
                        g.DrawImage(dImg, dr);
                    else
                    {
                        using (Brush fb = new SolidBrush(d.HasWater ? Color.DeepSkyBlue : Color.SaddleBrown))
                            g.FillRectangle(fb, dr);
                    }
                }
            }

            // 2. Renderizar solo arado/molhado e todas as 60 culturas brasileiras
            foreach (var kv in _farming.Tiles)
            {
                FarmTileData td = kv.Value;
                Rectangle r = new Rectangle(td.X * ts, td.Y * ts, ts, ts);
                if (td.State == SoilState.Watered && wateredImg != null)
                    g.DrawImage(wateredImg, r);
                else if (td.State != SoilState.Untilled && tilledImg != null)
                    g.DrawImage(tilledImg, r);

                if (td.IrrigatedByDitch)
                {
                    using (Brush dropB = new SolidBrush(Color.FromArgb(200, 72, 198, 255)))
                        g.FillEllipse(dropB, r.Right - 11, r.Y + 3, 8, 8);
                }

                if (td.HasCrop())
                {
                    int stg = td.GetVisualStage();
                    CropDefinition cDef = CropCatalog.GetByCropId(td.CropId);
                    Image cImg = cDef != null ? GetSprite(cDef.GetStageSpriteKey(stg)) : null;
                    if (cImg == null)
                    {
                        string legacyKey = stg >= 4
                            ? string.Format("Plantacoes/{0}_maduro.png", td.CropId)
                            : string.Format("Plantacoes/{0}_estagio_{1}.png", td.CropId, stg);
                        cImg = GetSprite(legacyKey);
                    }
                    if (cImg != null)
                        g.DrawImage(cImg, r);

                    if (td.IsReadyToHarvest())
                    {
                        using (Font f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                        using (Brush b = new SolidBrush(Color.Gold))
                        {
                            g.DrawString("PRONTO!", f, b, td.X * ts - 2, td.Y * ts - 10);
                        }
                    }
                }
            }
        }

        private void DrawDynamicShadows(Graphics g)
        {
            if (_world.IsInteriorBiome(_world.CurrentBiome) || _world.CurrentBiome == "Mina") return;
            float nightF = _time.GetNightFactor();
            if (nightF > 0.85f) return;

            float h = _time.GetNormalizedHour24();
            float shadowLen = _time.GetShadowLengthFactor();
            // Sun sweeps from East (morning: shadow leans left) to West (afternoon: shadow leans right)
            float dirX = (h - 12.5f) * 3.8f;
            float alpha = (1.0f - nightF) * 72f;
            int ts = WorldManager.TileSize;

            using (Brush shBrush = new SolidBrush(Color.FromArgb((int)alpha, 12, 18, 28)))
            {
                // Building shadows
                List<BuildingObject> bList;
                if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
                {
                    foreach (BuildingObject b in bList)
                    {
                        int bw = b.WidthTiles * ts;
                        int bh = (int)(b.HeightTiles * ts * 0.28f * (0.6f + shadowLen * 0.5f));
                        int sx = (int)(b.TileX * ts + dirX * shadowLen * 1.4f);
                        int sy = b.TileY * ts + b.HeightTiles * ts - bh / 2;
                        g.FillEllipse(shBrush, sx, sy, bw, bh);
                    }
                }

                // Tree & Bush shadows (only visible range for 60 FPS performance)
                int minX, maxX, minY, maxY;
                GetVisibleTileRange(out minX, out maxX, out minY, out maxY);
                List<ResourceNode> rList = _resources.Nodes;
                for (int i = 0; i < rList.Count; i++)
                {
                    ResourceNode n = rList[i];
                    if (!string.Equals(n.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    if (n.X < minX - 3 || n.X > maxX + 3 || n.Y < minY - 3 || n.Y > maxY + 4) continue;

                    if (n.NodeType == ResourceNodeType.Tree)
                    {
                        float sv = n.ScaleVariant > 0f ? n.ScaleVariant : 1.0f;
                        int sw = (int)(116f * sv);
                        int sh = (int)(36f * sv * (0.7f + shadowLen * 0.4f));
                        int sx = (int)(n.X * ts + ts * 0.5f - sw * 0.5f + dirX * shadowLen * 1.1f);
                        int sy = n.Y * ts + ts - sh / 2 - 4;
                        g.FillEllipse(shBrush, sx, sy, sw, sh);
                    }
                    else if (n.NodeType == ResourceNodeType.Bush)
                    {
                        g.FillEllipse(shBrush, n.X * ts + 2 + (int)(dirX * 0.35f), n.Y * ts + ts - 12, ts - 2, 13);
                    }
                }

                // Player shadow
                int psx = (int)(_player.X * ts + 4 + dirX * 0.45f);
                int psy = (int)(_player.Y * ts + ts - 10);
                g.FillEllipse(shBrush, psx, psy, (int)(ts * 0.8f * (0.85f + shadowLen * 0.25f)), 12);
            }
        }

        private struct YSortItem
        {
            public float SortY;
            public int Kind; // 0=Building, 1=Lamp, 2=ResourceNode, 3=NPC, 4=Player
            public object Payload;
        }

        private readonly List<YSortItem> _ySortBuffer = new List<YSortItem>(256);

        private void DrawWorldEntitiesYSorted(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int minX, maxX, minY, maxY;
            GetVisibleTileRange(out minX, out maxX, out minY, out maxY);

            // Draw target tile indicator underneath characters/trees
            int tx, ty;
            _player.GetTargetTile(out tx, out ty);
            using (Pen targetPen = new Pen(Color.FromArgb(145, 255, 255, 255), 1.5f))
                g.DrawRectangle(targetPen, tx * ts + 2, ty * ts + 2, ts - 4, ts - 4);

            // Draw Mine Ladders on floor
            if (_world.CurrentBiome == "Mina")
            {
                Image ladderImg = GetSprite("Bioma_Mina/escada_descida.png");
                Rectangle exitRect = new Rectangle(10 * ts, 1 * ts, ts, ts);
                if (ladderImg != null) g.DrawImage(ladderImg, exitRect);
                if (_mining.LadderRevealed)
                {
                    Rectangle downRect = new Rectangle(_mining.LadderX * ts, _mining.LadderY * ts, ts, ts);
                    if (ladderImg != null) g.DrawImage(ladderImg, downRect);
                    using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
                        g.DrawString("Descer [E]", f, Brushes.Cyan, downRect.X - 8, downRect.Y - 14);
                }
            }

            _ySortBuffer.Clear();

            // 1. Buildings
            List<BuildingObject> bList;
            if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
            {
                for (int i = 0; i < bList.Count; i++)
                {
                    BuildingObject b = bList[i];
                    _ySortBuffer.Add(new YSortItem { SortY = (b.TileY + b.HeightTiles) * ts, Kind = 0, Payload = b });
                }
            }

            // 2. Street Lamps
            List<StreetLamp> lamps;
            if (_world.Lamps.TryGetValue(_world.CurrentBiome, out lamps))
            {
                for (int i = 0; i < lamps.Count; i++)
                {
                    StreetLamp l = lamps[i];
                    if (l.TileX < minX - 2 || l.TileX > maxX + 2 || l.TileY < minY - 2 || l.TileY > maxY + 3) continue;
                    _ySortBuffer.Add(new YSortItem { SortY = (l.TileY + 1) * ts, Kind = 1, Payload = l });
                }
            }

            // 3. Resources / 8x Brazilian Trees / Rocks / Bushes (culled to viewport + generous canopy margin)
            List<ResourceNode> nodes = _world.CurrentBiome == "Mina" ? _mining.FloorNodes : _resources.Nodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode n = nodes[i];
                if (!string.Equals(n.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                int marginX = (n.NodeType == ResourceNodeType.Tree) ? 4 : 1;
                int marginTop = (n.NodeType == ResourceNodeType.Tree) ? 2 : 1;
                int marginBot = (n.NodeType == ResourceNodeType.Tree) ? 6 : 2;
                if (n.X < minX - marginX || n.X > maxX + marginX || n.Y < minY - marginTop || n.Y > maxY + marginBot)
                    continue;

                _ySortBuffer.Add(new YSortItem { SortY = (n.Y + 1) * ts, Kind = 2, Payload = n });
            }

            // Draw decorated House Interior Furniture (rugs underneath, solid furniture neatly shaded)
            HouseInteriorDef interiorDef;
            if (_world.Interiors.TryGetValue(_world.CurrentBiome, out interiorDef))
            {
                DrawInteriorFurnitureLayer(g, interiorDef);
            }

            // 4. NPCs
            for (int i = 0; i < _npcs.Villagers.Count; i++)
            {
                NPCData npc = _npcs.Villagers[i];
                if (!string.Equals(npc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                _ySortBuffer.Add(new YSortItem { SortY = (npc.Y + 1f) * ts, Kind = 3, Payload = npc });
            }

            // 4b. Town Props (Benches, FlowerBeds, Crates, Barrels, TrashBins, Fences)
            List<WorldProp> propList;
            if (_world.Props.TryGetValue(_world.CurrentBiome, out propList))
            {
                for (int i = 0; i < propList.Count; i++)
                {
                    WorldProp p = propList[i];
                    if (p.TileX < minX - 1 || p.TileX > maxX + 1 || p.TileY < minY - 1 || p.TileY > maxY + 1) continue;
                    _ySortBuffer.Add(new YSortItem { SortY = (p.TileY + 1) * ts - (p.BlocksMovement ? 0 : 20), Kind = 5, Payload = p });
                }
            }

            // 4c. Farm Animals (Coelhos, Galinhas, Patos, Pacas)
            for (int i = 0; i < _animals.Animals.Count; i++)
            {
                AnimalData a = _animals.Animals[i];
                if (!string.Equals(a.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                if (a.X < minX - 2 || a.X > maxX + 2 || a.Y < minY - 2 || a.Y > maxY + 2) continue;
                _ySortBuffer.Add(new YSortItem { SortY = (a.Y + 1f) * ts, Kind = 6, Payload = a });
            }

            // 5. Player
            _ySortBuffer.Add(new YSortItem { SortY = (_player.Y + 1f) * ts, Kind = 4, Payload = _player });

            // Sort back-to-front by base Y coordinate
            _ySortBuffer.Sort((a, b) => a.SortY.CompareTo(b.SortY));

            using (Font bf = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (Font nf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Brush labelBg = new SolidBrush(Color.FromArgb(145, 16, 20, 30)))
            {
                for (int i = 0; i < _ySortBuffer.Count; i++)
                {
                    YSortItem item = _ySortBuffer[i];
                    if (item.Kind == 0) DrawSingleBuilding(g, (BuildingObject)item.Payload, bf, labelBg);
                    else if (item.Kind == 1) DrawSingleLamp(g, (StreetLamp)item.Payload);
                    else if (item.Kind == 2) DrawSingleResourceNode(g, (ResourceNode)item.Payload);
                    else if (item.Kind == 3) DrawSingleNPC(g, (NPCData)item.Payload, nf);
                    else if (item.Kind == 4) DrawPlayerSpriteOnly(g);
                    else if (item.Kind == 5) DrawSingleWorldProp(g, (WorldProp)item.Payload);
                    else if (item.Kind == 6) DrawSingleAnimal(g, (AnimalData)item.Payload, nf);
                }

                // 6. Rare Onça-Pintada World Event (drawn with shadow, HP bar & warning alert)
                if (_wildlife.Jaguar != null && _wildlife.Jaguar.IsActive
                    && string.Equals(_wildlife.Jaguar.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                {
                    JaguarEventState jg = _wildlife.Jaguar;
                    float jx = jg.X * ts;
                    float jy = jg.Y * ts;
                    float jsz = ts * 1.25f;
                    using (Brush jsh = new SolidBrush(Color.FromArgb(72, 10, 14, 18)))
                        g.FillEllipse(jsh, jx + 4, jy + ts - 10, ts, 11);
                    Image jSpr = GetSprite(jg.GetSpriteKey()) ?? GetSprite("Animals/Oncas/onca.png");
                    if (jSpr != null)
                    {
                        bool flipL = (jg.Facing == 2);
                        PointF[] dest = flipL
                            ? new[] { new PointF(jx + jsz, jy - 8), new PointF(jx, jy - 8), new PointF(jx + jsz, jy - 8 + jsz) }
                            : new[] { new PointF(jx, jy - 8), new PointF(jx + jsz, jy - 8), new PointF(jx, jy - 8 + jsz) };
                        g.DrawImage(jSpr, dest);
                    }
                    g.DrawString("⚠ ONÇA-PINTADA", nf, Brushes.OrangeRed, jx - 16, jy - 24);
                }

                // 6b. Criaturas Noturnas (Saci-Pererê, Slimes, Anacondas, Fantasmas) e seus projéteis animados
                DrawNocturnalCreaturesAndProjectiles(g, ts, nf);

                // 7. Aerial Flying Toucans (above tree canopies — zero ground collision!)
                for (int ti = 0; ti < _wildlife.Toucans.Count; ti++)
                {
                    FlyingToucan tc = _wildlife.Toucans[ti];
                    if (!string.Equals(tc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    float txp = tc.X * ts;
                    float typ = tc.Y * ts;
                    using (Brush tsh = new SolidBrush(Color.FromArgb(44, 10, 14, 18)))
                        g.FillEllipse(tsh, txp + 6, typ + ts - 10, 22, 8);
                    Image tSpr = GetSprite(tc.GetSpriteKey()) ?? GetSprite("Animals/Tucanos/tucano_fly_0.png");
                    if (tSpr != null)
                    {
                        float tsz = ts * 0.90f;
                        float drawY = typ - tc.Altitude;
                        PointF[] dest = tc.FacingLeft
                            ? new[] { new PointF(txp + tsz, drawY), new PointF(txp, drawY), new PointF(txp + tsz, drawY + tsz) }
                            : new[] { new PointF(txp, drawY), new PointF(txp + tsz, drawY), new PointF(txp, drawY + tsz) };
                        g.DrawImage(tSpr, dest);
                    }
                }
            }
        }

        private void DrawSingleAnimal(Graphics g, AnimalData a, Font nf)
        {
            if (a.IsDeadAndRemoved) return;

            int ts = WorldManager.TileSize;
            float ax = a.X * ts;
            float ay = a.Y * ts;

            // 1. Cozy Egg Nest on ground beside Chicken/Duck when an egg has been laid!
            if (a.HasProductReady && (a.Species == AnimalSpecies.Galinha || a.Species == AnimalSpecies.Pato))
            {
                Image nestImg = GetSprite("Hunting/ninho_ovo.png");
                Image eggImg = GetSprite(a.Species == AnimalSpecies.Pato ? "Hunting/ovo_pato.png" : "Hunting/ovo_galinha.png");
                Rectangle nestRect = new Rectangle((int)(ax - 12), (int)(ay + ts - 24), 26, 26);
                if (nestImg != null) g.DrawImage(nestImg, nestRect);
                else if (eggImg != null) g.DrawImage(eggImg, nestRect);
            }

            // 2. Soft ground shadow under every animal (except when swimming)
            if (a.State != AnimalState.Nadando)
            {
                using (Brush aSh = new SolidBrush(Color.FromArgb(62, 10, 16, 24)))
                    g.FillEllipse(aSh, ax + 6, ay + ts - 10, ts - 12, 10);
            }

            // 3. Water ripple rings & entry/exit splash droplets when Duck/Paca swims or enters water!
            if (a.State == AnimalState.Nadando || a.WaterSplashTimer > 0f)
            {
                float rPulse = (float)(Math.Sin(_elapsedSeconds * 4.5f + a.X) * 4.5);
                using (Pen rp = new Pen(Color.FromArgb(185, 225, 250, 255), 1.6f))
                {
                    g.DrawEllipse(rp, ax + 2 - rPulse * 0.5f, ay + ts - 14, ts - 4 + rPulse, 12);
                    g.DrawEllipse(rp, ax - 3 - rPulse, ay + ts - 17, ts + 6 + rPulse * 1.5f, 16);
                }
                if (a.WaterSplashTimer > 0f)
                {
                    float sp = (0.50f - a.WaterSplashTimer) * 26f;
                    using (Brush sb = new SolidBrush(Color.FromArgb(220, 238, 252, 255)))
                    {
                        g.FillRectangle(sb, ax + 6 - sp * 0.5f, ay + ts - 16 - sp, 3, 3);
                        g.FillRectangle(sb, ax + ts - 10 + sp * 0.5f, ay + ts - 18 - sp * 0.8f, 3, 3);
                        g.FillRectangle(sb, ax + ts * 0.5f, ay + ts - 20 - sp * 1.1f, 4, 4);
                    }
                }
            }

            // 4. Hop, wing-flap, egg-laying & hidden-in-cover offsets
            float hop = 0f;
            if (a.State == AnimalState.Caminhando || a.State == AnimalState.Fugindo)
            {
                if (a.Species == AnimalSpecies.Coelho)
                    hop = (float)Math.Abs(Math.Sin(a.AnimPhase)) * 8.5f;
                else if (a.Species == AnimalSpecies.Galinha && a.State == AnimalState.Fugindo)
                    hop = (float)Math.Abs(Math.Sin(a.WingFlapPhase)) * 5.0f;
                else
                    hop = (float)Math.Abs(Math.Sin(a.AnimPhase)) * 2.8f;
            }
            else if (a.State == AnimalState.Alimentando)
                hop = -(float)Math.Abs(Math.Sin(a.AnimPhase)) * 2.0f;
            else if (a.State == AnimalState.Escondido)
                hop = -4.0f;

            if (a.EggLayAnimTimer > 0f)
                hop += (float)Math.Sin(a.EggLayAnimTimer * 12f) * 3.0f;
            if (a.InteractionAnimTimer > 0f)
                hop += (float)Math.Sin(a.InteractionAnimTimer * 14f) * 4f;

            string animKey = a.GetCurrentAnimationSpriteKey(_elapsedSeconds);
            Image spr = GetSprite(animKey)
                ?? GetSprite(a.SpriteKey)
                ?? GetSprite(a.GetSpeciesFallbackAnimationSpriteKey(_elapsedSeconds))
                ?? GetSprite(AnimalData.GetDefaultSpriteKeyForSpecies(a.Species));
            float sz = (a.Species == AnimalSpecies.Paca) ? ts * 1.05f : (a.Species == AnimalSpecies.Jacare ? ts * 1.28f : ts * 0.92f);
            if (a.IsBaby) sz *= 0.62f;
            if (a.State == AnimalState.Escondido) sz *= 0.82f;
            float left = ax + (ts - sz) * 0.5f;
            float top = ay + ts - sz - hop;

            // 5. Progressive Non-Instantaneous Death Animation (topples 0..90 degrees onto the ground!)
            if (a.IsDying || a.State == AnimalState.Morto)
            {
                if (spr != null)
                {
                    float stepped = (float)Math.Floor(a.DeathAnimProgress * 6f) / 6f;
                    float angle = stepped * 1.52f;
                    float pivotX = ax + ts * 0.5f;
                    float pivotY = ay + ts - 4f;
                    float cos = (float)Math.Cos(angle);
                    float sin = (float)Math.Sin(angle);
                    float ux = sin * sz;
                    float uy = -cos * sz;
                    float rx = cos * sz * 0.5f;
                    float ry = sin * sz * 0.5f;
                    PointF tl = new PointF(pivotX + ux - rx, pivotY + uy - ry);
                    PointF tr = new PointF(pivotX + ux + rx, pivotY + uy + ry);
                    PointF bl = new PointF(pivotX - rx, pivotY - ry);
                    g.DrawImage(spr, new[] { tl, tr, bl });
                }
                return;
            }

            if (spr != null)
            {
                bool flipLeft = (a.Facing == 2);
                PointF[] dest = flipLeft
                    ? new[] { new PointF(left + sz, top), new PointF(left, top), new PointF(left + sz, top + sz) }
                    : new[] { new PointF(left, top), new PointF(left + sz, top), new PointF(left, top + sz) };
                g.DrawImage(spr, dest);
            }
            else
            {
                g.FillEllipse(Brushes.Wheat, left, top, sz, sz);
            }

            // Hit flash & compact pixel-art HP bar when wounded
                if (a.HitFlashTimer > 0f)
                {
                    using (Brush hb = new SolidBrush(Color.FromArgb(125, 240, 45, 35)))
                        g.FillEllipse(hb, left + 2, top + 2, sz - 4, sz - 4);
                }
            if (a.HP < a.MaxHP && a.HP > 0)
            {
                int bw = 28;
                int bx = (int)(ax + (ts - bw) * 0.5f);
                int by = (int)(top - 8);
                float ratio = Math.Max(0f, Math.Min(1f, (float)a.HP / Math.Max(1, a.MaxHP)));
                g.FillRectangle(Brushes.Black, bx - 1, by - 1, bw + 2, 5);
                g.FillRectangle(Brushes.Crimson, bx, by, (int)(bw * ratio), 3);
            }

            // Status badges above animal
            if (a.State == AnimalState.Alertado || (a.State == AnimalState.Fugindo && a.StateTimer > 1.8f))
            {
                g.DrawString("!", nf, Brushes.Black, left + sz * 0.42f + 1, top - 15);
                g.DrawString("!", nf, Brushes.OrangeRed, left + sz * 0.42f, top - 16);
            }
            else if (a.HasProductReady)
            {
                g.DrawString("🥚", nf, Brushes.Gold, left + sz * 0.35f, top - 14);
            }
            else if (a.State == AnimalState.Dormindo)
            {
                g.DrawString("Zzz", nf, Brushes.LightSkyBlue, left + 4, top - 12);
            }
        }

        private void DrawInteriorFurnitureLayer(Graphics g, HouseInteriorDef interior)
        {
            int ts = WorldManager.TileSize;
            using (Font ff = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            {
                // Pass 1: Rugs underneath all other furniture
                foreach (InteriorFurniture f in interior.Furniture)
                {
                    if (f.Kind != "Rug") continue;
                    Rectangle r = new Rectangle(f.TileX * ts, f.TileY * ts, f.WidthTiles * ts, f.HeightTiles * ts);
                    Image rugSpr = GetSprite("Casa_Player/tapete.png");
                    if (rugSpr != null) g.DrawImage(rugSpr, r);
                }

                // Pass 2: Solid 16-bit Pixel Art Furniture (matched to official barrel.png standard!)
                foreach (InteriorFurniture f in interior.Furniture)
                {
                    if (f.Kind == "Rug") continue;
                    Rectangle r = new Rectangle(f.TileX * ts + 2, f.TileY * ts + 2, f.WidthTiles * ts - 4, f.HeightTiles * ts - 4);
                    string sprKey = null;
                    switch (f.Kind)
                    {
                        case "Bed":       sprKey = "Casa_Player/cama.png"; break;
                        case "Table":     sprKey = "Interior/table.png"; break;
                        case "Desk":      sprKey = "Interior/desk.png"; break;
                        case "Bookshelf": sprKey = "Interior/bookshelf.png"; break;
                        case "Workbench": sprKey = "Interior/workbench.png"; break;
                        case "Stove":     sprKey = "Interior/stove.png"; break;
                        case "Lamp":      sprKey = "Interior/lamp.png"; break;
                        case "Plant":     sprKey = "Interior/plant.png"; break;
                        case "Painting":  sprKey = "Interior/painting.png"; break;
                        case "Net":       sprKey = "Interior/net_rack.png"; break;
                        case "Barrel":    sprKey = "Props/barrel.png"; break;
                        case "Crate":     sprKey = "Props/crate.png"; break;
                    }

                    Image fSpr = GetSprite(sprKey);
                    if (fSpr != null)
                    {
                        if (f.Kind != "Painting")
                        {
                            using (Brush sh = new SolidBrush(Color.FromArgb(48, 18, 12, 10)))
                                g.FillEllipse(sh, r.X + 4, r.Bottom - 10, r.Width - 8, 10);
                        }
                        DrawSpritePreserveAspect(g, fSpr, r);
                    }
                    if (f.Kind != "Plant" && f.Kind != "Lamp")
                    {
                        g.DrawString(f.Name, ff, Brushes.Black, r.X + 3, r.Y - 11);
                        g.DrawString(f.Name, ff, Brushes.Wheat, r.X + 2, r.Y - 12);
                    }
                }
            }
        }

        private void DrawSingleWorldProp(Graphics g, WorldProp p)
        {
            int ts = WorldManager.TileSize;
            int x = p.TileX * ts;
            int y = p.TileY * ts;

            // Render authentic 16-bit pixel art sprites matching our official reference barrel.png!
            string propSpriteKey = null;
            int drawPad = 4;
            bool castShadow = true;
            switch (p.PropType)
            {
                case WorldPropType.Bench:         propSpriteKey = "Props/bench.png"; drawPad = 8; break;
                case WorldPropType.FlowerBed:     propSpriteKey = "Props/flowerbed.png"; drawPad = 6; break;
                case WorldPropType.Crate:         propSpriteKey = "Props/crate.png"; drawPad = 4; break;
                case WorldPropType.Barrel:        propSpriteKey = "Props/barrel.png"; drawPad = 4; break;
                case WorldPropType.FallenLog:     propSpriteKey = "Props/fallen_log.png"; drawPad = 10; break;
                case WorldPropType.Mushroom:      propSpriteKey = "Props/mushroom.png"; drawPad = 2; break;
                case WorldPropType.StreetSign:    propSpriteKey = "Props/street_sign.png"; drawPad = 6; break;
                case WorldPropType.Mailbox:       propSpriteKey = "Props/mailbox.png"; drawPad = 4; break;
                case WorldPropType.Boat:          propSpriteKey = "Props/boat.png"; drawPad = 16; break;
                case WorldPropType.MineCart:      propSpriteKey = "Props/minecart.png"; drawPad = 8; break;
                case WorldPropType.MineCrystal:   propSpriteKey = "Props/crystal.png"; drawPad = 6; break;
                case WorldPropType.MarketCart:    propSpriteKey = "Props/market_cart.png"; drawPad = 12; break;
                case WorldPropType.TrashBin:      propSpriteKey = "Props/trash_bin.png"; drawPad = 4; break;
                case WorldPropType.FenceH:        propSpriteKey = "Props/fence_h.png"; drawPad = 2; break;
                case WorldPropType.FenceV:        propSpriteKey = "Props/fence_v.png"; drawPad = 2; break;
                case WorldPropType.GardenPlanter: propSpriteKey = "Props/garden_planter.png"; drawPad = 4; break;
                case WorldPropType.Wildflowers:   propSpriteKey = "Props/wildflowers.png"; drawPad = 0; castShadow = false; break;
                case WorldPropType.FarmTools:     propSpriteKey = "Props/farm_tools.png"; drawPad = 4; break;
                case WorldPropType.Bunting:       propSpriteKey = "Props/bunting.png"; drawPad = 4; castShadow = false; break;
                case WorldPropType.Bicycle:       propSpriteKey = "Props/bicycle.png"; drawPad = 8; break;
                case WorldPropType.MiniGarden:    propSpriteKey = "Props/mini_garden.png"; drawPad = 4; castShadow = false; break;
                case WorldPropType.Starfish:      propSpriteKey = "Props/starfish.png"; drawPad = -6; castShadow = false; break;
                case WorldPropType.FishingNet:    propSpriteKey = "Props/fishing_net.png"; drawPad = 4; break;
                case WorldPropType.Buoy:          propSpriteKey = "Props/buoy.png"; drawPad = 2; castShadow = false; break;
                case WorldPropType.MineRail:      propSpriteKey = "Props/mine_rail.png"; drawPad = 0; castShadow = false; break;
                case WorldPropType.MineLantern:   propSpriteKey = "Props/mine_lantern.png"; drawPad = 2; break;
                case WorldPropType.SignArrowNorth: propSpriteKey = "Props/placa_seta_norte.png"; drawPad = 8; break;
                case WorldPropType.SignArrowSouth: propSpriteKey = "Props/placa_seta_sul.png";   drawPad = 8; break;
                case WorldPropType.SignArrowEast:  propSpriteKey = "Props/placa_seta_leste.png"; drawPad = 8; break;
                case WorldPropType.SignArrowWest:  propSpriteKey = "Props/placa_seta_oeste.png"; drawPad = 8; break;
            }

            if (!string.IsNullOrEmpty(propSpriteKey))
            {
                Image pImg = GetSprite(propSpriteKey);
                if (pImg != null)
                {
                    int bobOffset = (p.PropType == WorldPropType.Buoy) ? (int)(Math.Sin(_elapsedSeconds * 3.5f + x) * 2.5f) : 0;
                    if (castShadow)
                    {
                        using (Brush sh = new SolidBrush(Color.FromArgb(52, 18, 14, 12)))
                            g.FillEllipse(sh, x + 2, y + ts - 10, ts - 4, 10);
                    }
                    DrawSpritePreserveAspect(g, pImg, new Rectangle(x - drawPad / 2, y - drawPad / 2 + bobOffset, ts + drawPad, ts + drawPad));
                    bool isSign = p.PropType == WorldPropType.StreetSign
                               || p.PropType == WorldPropType.SignArrowNorth
                               || p.PropType == WorldPropType.SignArrowSouth
                               || p.PropType == WorldPropType.SignArrowEast
                               || p.PropType == WorldPropType.SignArrowWest;
                    if (isSign && !string.IsNullOrEmpty(p.Label))
                    {
                        using (Font sf = new Font("Segoe UI", 7.2f, FontStyle.Bold))
                        {
                            g.DrawString(p.Label, sf, Brushes.Black, x - 9, y - 13);
                            g.DrawString(p.Label, sf, Brushes.Wheat, x - 10, y - 14);
                        }
                    }
                    return;
                }
            }

            switch (p.PropType)
            {
                case WorldPropType.Bench:
                    g.FillRectangle(Brushes.SaddleBrown, x + 3, y + 12, ts - 6, 16);
                    g.FillRectangle(Brushes.Peru, x + 3, y + 8, ts - 6, 6);
                    g.DrawRectangle(Pens.Black, x + 3, y + 8, ts - 6, 20);
                    break;
                case WorldPropType.FlowerBed:
                    g.FillRectangle(Brushes.Sienna, x + 2, y + 6, ts - 4, ts - 10);
                    g.FillRectangle(Brushes.ForestGreen, x + 5, y + 9, ts - 10, ts - 16);
                    g.FillEllipse(Brushes.Gold, x + 8, y + 12, 7, 7);
                    g.FillEllipse(Brushes.HotPink, x + 22, y + 14, 7, 7);
                    g.FillEllipse(Brushes.OrangeRed, x + 14, y + 22, 7, 7);
                    break;
                case WorldPropType.Crate:
                    g.FillRectangle(Brushes.Peru, x + 6, y + 8, ts - 12, ts - 12);
                    g.DrawRectangle(Pens.SaddleBrown, x + 6, y + 8, ts - 12, ts - 12);
                    g.DrawLine(Pens.SaddleBrown, x + 6, y + 8, x + ts - 6, y + ts - 4);
                    break;
                case WorldPropType.Barrel:
                    g.FillEllipse(Brushes.SaddleBrown, x + 8, y + 6, ts - 16, ts - 10);
                    g.DrawEllipse(Pens.Black, x + 8, y + 6, ts - 16, ts - 10);
                    g.DrawLine(Pens.DarkGray, x + 9, y + 16, x + ts - 9, y + 16);
                    g.DrawLine(Pens.DarkGray, x + 9, y + 26, x + ts - 9, y + 26);
                    break;
                case WorldPropType.TrashBin:
                    g.FillRectangle(Brushes.DimGray, x + 10, y + 10, ts - 20, ts - 14);
                    g.FillRectangle(Brushes.SlateGray, x + 8, y + 7, ts - 16, 5);
                    g.DrawRectangle(Pens.Black, x + 10, y + 10, ts - 20, ts - 14);
                    break;
                case WorldPropType.FenceH:
                    g.FillRectangle(Brushes.BurlyWood, x, y + 14, ts, 6);
                    g.FillRectangle(Brushes.SaddleBrown, x + 4, y + 8, 6, 22);
                    g.FillRectangle(Brushes.SaddleBrown, x + ts - 10, y + 8, 6, 22);
                    break;
                case WorldPropType.FenceV:
                    g.FillRectangle(Brushes.BurlyWood, x + 16, y, 8, ts);
                    g.FillRectangle(Brushes.SaddleBrown, x + 14, y + 4, 12, 6);
                    g.FillRectangle(Brushes.SaddleBrown, x + 14, y + ts - 10, 12, 6);
                    break;
                case WorldPropType.GardenPlanter:
                    g.FillRectangle(Brushes.SaddleBrown, x + 4, y + 16, ts - 8, 16);
                    g.FillEllipse(Brushes.SeaGreen, x + 6, y + 6, ts - 12, 16);
                    g.FillEllipse(Brushes.Yellow, x + 16, y + 10, 6, 6);
                    break;
                case WorldPropType.FallenLog:
                    g.FillRectangle(Brushes.SaddleBrown, x + 2, y + 16, ts - 4, 14);
                    g.FillEllipse(Brushes.BurlyWood, x + ts - 10, y + 16, 8, 14);
                    g.FillEllipse(Brushes.ForestGreen, x + 10, y + 14, 10, 6);
                    break;
                case WorldPropType.Mushroom:
                    g.FillRectangle(Brushes.Wheat, x + 16, y + 22, 6, 10);
                    g.FillEllipse(Brushes.Crimson, x + 10, y + 14, 18, 11);
                    g.FillEllipse(Brushes.White, x + 14, y + 17, 3, 3);
                    g.FillEllipse(Brushes.White, x + 21, y + 18, 3, 3);
                    break;
                case WorldPropType.Wildflowers:
                    g.FillEllipse(Brushes.Yellow, x + 8, y + 14, 6, 6);
                    g.FillEllipse(Brushes.HotPink, x + 22, y + 10, 6, 6);
                    g.FillEllipse(Brushes.CornflowerBlue, x + 15, y + 24, 6, 6);
                    break;
                case WorldPropType.FarmTools:
                    g.DrawLine(new Pen(Color.SaddleBrown, 3f), x + 10, y + 32, x + 18, y + 8);
                    g.DrawLine(new Pen(Color.SaddleBrown, 3f), x + 26, y + 32, x + 20, y + 10);
                    g.FillRectangle(Brushes.Silver, x + 15, y + 6, 10, 5);
                    break;
                case WorldPropType.StreetSign:
                    g.FillRectangle(Brushes.SaddleBrown, x + 18, y + 12, 4, 24);
                    g.FillRectangle(Brushes.BurlyWood, x + 4, y + 6, ts - 8, 12);
                    g.DrawRectangle(Pens.SaddleBrown, x + 4, y + 6, ts - 8, 12);
                    if (!string.IsNullOrEmpty(p.Label))
                        using (Font sf = new Font("Segoe UI", 6.5f, FontStyle.Bold))
                            g.DrawString(p.Label, sf, Brushes.Black, x - 6, y - 6);
                    break;
                case WorldPropType.Mailbox:
                    g.FillRectangle(Brushes.SaddleBrown, x + 18, y + 18, 4, 16);
                    g.FillRectangle(Brushes.SteelBlue, x + 12, y + 10, 16, 10);
                    g.FillRectangle(Brushes.Crimson, x + 26, y + 8, 3, 7);
                    break;
                case WorldPropType.Bunting:
                    g.DrawLine(Pens.White, x, y + 6, x + ts, y + 6);
                    g.FillPolygon(Brushes.Gold, new[] { new Point(x + 4, y + 6), new Point(x + 12, y + 6), new Point(x + 8, y + 16) });
                    g.FillPolygon(Brushes.Crimson, new[] { new Point(x + 16, y + 6), new Point(x + 24, y + 6), new Point(x + 20, y + 16) });
                    g.FillPolygon(Brushes.DodgerBlue, new[] { new Point(x + 28, y + 6), new Point(x + 36, y + 6), new Point(x + 32, y + 16) });
                    break;
                case WorldPropType.MarketCart:
                    g.FillRectangle(Brushes.SaddleBrown, x + 4, y + 14, ts - 8, 16);
                    g.FillRectangle(Brushes.Crimson, x + 2, y + 4, ts - 4, 10);
                    g.FillEllipse(Brushes.Black, x + 6, y + 26, 10, 10);
                    g.FillEllipse(Brushes.Black, x + ts - 16, y + 26, 10, 10);
                    break;
                case WorldPropType.Bicycle:
                    g.DrawEllipse(new Pen(Color.Black, 2f), x + 4, y + 20, 12, 12);
                    g.DrawEllipse(new Pen(Color.Black, 2f), x + 24, y + 20, 12, 12);
                    g.DrawLine(new Pen(Color.Firebrick, 2f), x + 10, y + 26, x + 20, y + 16);
                    g.DrawLine(new Pen(Color.Firebrick, 2f), x + 20, y + 16, x + 30, y + 26);
                    break;
                case WorldPropType.MiniGarden:
                    g.FillRectangle(Brushes.SaddleBrown, x + 2, y + 6, ts - 4, ts - 8);
                    g.FillRectangle(Brushes.ForestGreen, x + 6, y + 10, 10, 10);
                    g.FillRectangle(Brushes.LimeGreen, x + 22, y + 10, 10, 10);
                    g.FillRectangle(Brushes.Tomato, x + 14, y + 22, 10, 8);
                    break;
                case WorldPropType.Waterfall:
                    int wf = (int)((_elapsedSeconds * 55f) % 16);
                    g.FillRectangle(Brushes.DeepSkyBlue, x + 4, y, ts - 8, ts);
                    g.FillRectangle(Brushes.LightCyan, x + 10, y + wf, 6, 14);
                    g.FillRectangle(Brushes.White, x + 20, y + ((wf + 8) % 16), 6, 12);
                    g.FillEllipse(Brushes.White, x + 2, y + ts - 10, ts - 4, 10);
                    break;
                case WorldPropType.Starfish:
                    g.FillEllipse(Brushes.Coral, x + 12, y + 14, 14, 14);
                    g.FillEllipse(Brushes.OrangeRed, x + 16, y + 18, 6, 6);
                    break;
                case WorldPropType.Boat:
                    g.FillPolygon(Brushes.SaddleBrown, new[] { new Point(x - 10, y + 18), new Point(x + ts + 10, y + 18), new Point(x + ts, y + 34), new Point(x, y + 34) });
                    g.FillRectangle(Brushes.BurlyWood, x + 6, y + 20, ts - 12, 6);
                    break;
                case WorldPropType.FishingNet:
                    g.DrawRectangle(Pens.Wheat, x + 4, y + 10, ts - 8, ts - 16);
                    g.DrawLine(Pens.Wheat, x + 4, y + 18, x + ts - 4, y + 18);
                    g.DrawLine(Pens.Wheat, x + 14, y + 10, x + 14, y + ts - 6);
                    g.DrawLine(Pens.Wheat, x + 26, y + 10, x + 26, y + ts - 6);
                    break;
                case WorldPropType.Buoy:
                    int byBob = (int)(Math.Sin(_elapsedSeconds * 3.5f + x) * 2.5f);
                    g.FillEllipse(Brushes.Red, x + 12, y + 12 + byBob, 14, 14);
                    g.FillRectangle(Brushes.White, x + 13, y + 17 + byBob, 12, 4);
                    break;
                case WorldPropType.MineCrystal:
                    g.FillPolygon(Brushes.Cyan, new[] { new Point(x + 18, y + 4), new Point(x + 28, y + 24), new Point(x + 20, y + 34), new Point(x + 10, y + 22) });
                    g.FillPolygon(Brushes.DeepSkyBlue, new[] { new Point(x + 26, y + 12), new Point(x + 34, y + 28), new Point(x + 24, y + 34) });
                    break;
                case WorldPropType.MineRail:
                    g.FillRectangle(Brushes.SaddleBrown, x + 6, y + 10, 4, 20);
                    g.FillRectangle(Brushes.SaddleBrown, x + 24, y + 10, 4, 20);
                    g.FillRectangle(Brushes.Silver, x, y + 13, ts, 3);
                    g.FillRectangle(Brushes.Silver, x, y + 24, ts, 3);
                    break;
                case WorldPropType.MineCart:
                    g.FillRectangle(Brushes.DarkSlateGray, x + 4, y + 8, ts - 8, 20);
                    g.FillEllipse(Brushes.Gold, x + 10, y + 10, 10, 8);
                    g.FillEllipse(Brushes.Black, x + 8, y + 26, 8, 8);
                    g.FillEllipse(Brushes.Black, x + 24, y + 26, 8, 8);
                    break;
                case WorldPropType.MineLantern:
                    g.FillRectangle(Brushes.DimGray, x + 15, y + 12, 10, 18);
                    g.FillEllipse(Brushes.Gold, x + 16, y + 15, 8, 10);
                    break;
            }
        }

        private void DrawSingleBuilding(Graphics g, BuildingObject b, Font bf, Brush labelBg)
        {
            int ts = WorldManager.TileSize;
            Rectangle r = new Rectangle(b.TileX * ts, b.TileY * ts, b.WidthTiles * ts, b.HeightTiles * ts);
            Image spr = GetSprite(b.SpriteKey);
            if (spr != null)
            {
                DrawSpritePreserveAspect(g, spr, r);
            }
            else
            {
                using (Brush wallB = new SolidBrush(b.WallColor))
                using (Brush roofB = new SolidBrush(b.RoofColor))
                using (Pen borderP = new Pen(Color.FromArgb(45, 30, 20), 2f))
                {
                    g.FillRectangle(wallB, r);
                    g.FillRectangle(roofB, new Rectangle(r.X, r.Y, r.Width, r.Height / 2));
                    g.DrawRectangle(borderP, r);
                }
            }

            // Nomes permanentes acima de prédios removidos para manter o mundo visualmente limpo!
        }

        private void DrawSingleLamp(Graphics g, StreetLamp lamp)
        {
            int ts = WorldManager.TileSize;
            if (lamp.IsTorch)
            {
                Image torchImg = GetSprite("Furniture/tocha_acesa.png");
                float flick = (float)Math.Sin(_elapsedSeconds * 10.5f + lamp.TileX * 1.7f + lamp.TileY) * 2.5f;
                int glowR = (int)(ts * 0.95f + flick);
                using (Brush glowB = new SolidBrush(Color.FromArgb(72, 255, 178, 56)))
                    g.FillEllipse(glowB, lamp.TileX * ts + ts / 2 - glowR / 2, lamp.TileY * ts + ts / 3 - glowR / 2, glowR, glowR);
                if (torchImg != null)
                {
                    DrawSpritePreserveAspect(g, torchImg, new Rectangle(lamp.TileX * ts, lamp.TileY * ts, ts, ts));
                }
                else
                {
                    using (Brush woodB = new SolidBrush(Color.SaddleBrown))
                    using (Brush flameB = new SolidBrush(Color.OrangeRed))
                    using (Brush coreB = new SolidBrush(Color.Gold))
                    {
                        g.FillRectangle(woodB, lamp.TileX * ts + 14, lamp.TileY * ts + 14, 4, 16);
                        g.FillEllipse(flameB, lamp.TileX * ts + 11, lamp.TileY * ts + 6, 10, 11);
                        g.FillEllipse(coreB, lamp.TileX * ts + 13, lamp.TileY * ts + 9, 6, 6);
                    }
                }
                return;
            }
            Image lampImg = GetSprite("Bioma_Vila/poste_luz.png");
            if (lampImg != null)
            {
                DrawSpritePreserveAspect(g, lampImg, new Rectangle(lamp.TileX * ts, lamp.TileY * ts, ts, ts));
            }
            else
            {
                Rectangle lr = new Rectangle(lamp.TileX * ts, lamp.TileY * ts - ts / 2, ts, ts + ts / 2);
                using (Brush postB = new SolidBrush(Color.FromArgb(65, 65, 78)))
                using (Brush bulbB = new SolidBrush(_time.IsNightLightingActive() ? Color.Gold : Color.LightYellow))
                {
                    g.FillRectangle(postB, lr.X + 17, lr.Y + 12, 6, lr.Height - 14);
                    g.FillEllipse(bulbB, lr.X + 13, lr.Y + 4, 14, 14);
                }
            }
        }

        private void DrawSingleResourceNode(Graphics g, ResourceNode n)
        {
            int ts = WorldManager.TileSize;
            if (n.NodeType == ResourceNodeType.Tree)
            {
                string key = ResourceSystem.GetSpeciesSpriteKey(n.Species, _world.CurrentBiome);
                Image img = GetSprite(key) ?? GetSprite("Recursos_Madeira/arvore_inteira.png");
                if (img == null) return;

                // 8x larger visual area (~172px base height preserving original pixel art aspect ratio!)
                float sv = n.ScaleVariant > 0f ? n.ScaleVariant : 1.0f;
                float drawH = 172f * sv;
                float aspect = (float)img.Width / Math.Max(1, img.Height);
                float drawW = drawH * aspect;

                float baseX = n.X * ts + ts * 0.5f;
                float baseY = n.Y * ts + ts;
                float left = baseX - drawW * 0.5f;
                float top = baseY - drawH;

                // Subtle wind sway + axe impact recoil shake
                float sway = (float)Math.Sin(_elapsedSeconds * 1.85f + n.X * 0.65f + n.Y * 0.45f) * 3.0f;
                float hitRecoil = (n.HitShakeTimer > 0f) ? (float)Math.Sin(n.HitShakeTimer * 52f) * 7.5f * (1f + n.GetCrackStage() * 0.35f) : 0f;
                PointF[] dest = new PointF[]
                {
                    new PointF(left + sway + hitRecoil, top),
                    new PointF(left + drawW + sway + hitRecoil, top),
                    new PointF(left + hitRecoil * 0.25f, baseY)
                };
                // Transparência dinâmica suave (40%) quando o protagonista passa atrás da árvore!
                bool playerBehindTree = (_player != null)
                    && (n.Y >= _player.Y - 0.1f && n.Y <= _player.Y + 3.4f && Math.Abs(n.X - _player.X) <= 1.85f);
                string treeKey = n.Biome + ":" + n.X + ":" + n.Y;
                float curAlpha;
                if (!_treeOpacityMap.TryGetValue(treeKey, out curAlpha)) curAlpha = 1.0f;
                float targetAlpha = playerBehindTree ? 0.40f : 1.0f;
                curAlpha += (targetAlpha - curAlpha) * 0.22f;
                if (Math.Abs(curAlpha - 1.0f) < 0.02f) _treeOpacityMap.Remove(treeKey);
                else _treeOpacityMap[treeKey] = curAlpha;

                if (curAlpha < 0.98f)
                {
                    using (var ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = curAlpha };
                        ia.SetColorMatrix(cm);
                        g.DrawImage(img, new Rectangle((int)(left + sway + hitRecoil), (int)top, (int)drawW, (int)drawH), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                else
                {
                    g.DrawImage(img, dest);
                }

                // Progressive pixel-art trunk notch/crack marks as tree takes axe strikes!
                int cracks = n.GetCrackStage();
                if (cracks > 0)
                {
                    int cx = (int)baseX - 8;
                    int cy = (int)baseY - 26;
                    g.FillRectangle(Brushes.Black, cx, cy, 6 + cracks * 4, 3);
                    g.FillRectangle(Brushes.BurlyWood, cx + 2, cy + 3, 4 + cracks * 3, 2);
                    if (cracks >= 2)
                        g.FillRectangle(Brushes.Black, cx + 4, cy - 5, 4 + cracks * 2, 2);
                }
                return;
            }

            if (n.NodeType == ResourceNodeType.Bush)
            {
                Image bImg = GetSprite("Recursos_Flora/arbusto.png");
                Rectangle br = new Rectangle(n.X * ts - 4, n.Y * ts - 8, ts + 8, ts + 8);
                if (bImg != null) DrawSpritePreserveAspect(g, bImg, br);
                else g.FillEllipse(Brushes.ForestGreen, br);
                return;
            }

            string rKey = "Recursos_Pedra/rocha_comum.png";
            switch (n.NodeType)
            {
                case ResourceNodeType.Stump: rKey = "Recursos_Madeira/toco_madeira.png"; break;
                case ResourceNodeType.Rock: rKey = "Recursos_Pedra/rocha_comum.png"; break;
                case ResourceNodeType.CopperRock: rKey = "Recursos_Pedra/minerio_cobre.png"; break;
                case ResourceNodeType.CoalRock:   rKey = "Recursos_Pedra/rocha_carvao.png"; break;
                case ResourceNodeType.IronRock: rKey = "Recursos_Pedra/minerio_ferro.png"; break;
                case ResourceNodeType.GoldRock: rKey = "Recursos_Pedra/minerio_ouro.png"; break;
                case ResourceNodeType.SeaShell: rKey = "Bioma_Praia/concha.png"; break;
            }
            Image rImg = GetSprite(rKey);
            if (rImg != null) g.DrawImage(rImg, new Rectangle(n.X * ts, n.Y * ts, ts, ts));
        }

        private void DrawFallingTreesAndActionIndicator(Graphics g)
        {
            int ts = WorldManager.TileSize;

            // 1. Wood chip particles from axe hits
            for (int i = 0; i < _resources.HitParticles.Count; i++)
            {
                FallingTreeParticle hp = _resources.HitParticles[i];
                using (Brush hb = new SolidBrush(hp.Color))
                    g.FillRectangle(hb, (int)hp.X, (int)hp.Y, hp.Size, hp.Size);
            }

            // 2. Active Falling Trees (stepped pixel-art rotation + falling leaves & ground impact dust!)
            for (int i = 0; i < _resources.FallingTrees.Count; i++)
            {
                FallingTreeAnimation ft = _resources.FallingTrees[i];
                if (!string.Equals(ft.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                if (!ft.ImpactTriggered || ft.ImpactDustTimer > 0.22f)
                {
                    string key = ResourceSystem.GetSpeciesSpriteKey(ft.Species, _world.CurrentBiome);
                    Image img = GetSprite(key) ?? GetSprite("Recursos_Madeira/arvore_inteira.png");
                    if (img != null)
                    {
                        float sv = ft.ScaleVariant > 0f ? ft.ScaleVariant : 1.0f;
                        float drawH = 172f * sv;
                        float drawW = drawH * ((float)img.Width / Math.Max(1, img.Height));

                        float pivotX = ft.TileX * ts + ts * 0.5f;
                        float pivotY = ft.TileY * ts + ts - 6f;

                        // Stepped 10-frame pixel-art angle (0..86 degrees) so pixel clusters remain crisp!
                        float stepped = (float)Math.Floor(ft.Progress * 10f) / 10f;
                        float angleRad = stepped * 1.48f * ft.FallDirection;
                        float cos = (float)Math.Cos(angleRad);
                        float sin = (float)Math.Sin(angleRad);

                        // Vector up along trunk (ux, uy) and right across canopy (rx, ry)
                        float ux = sin * drawH;
                        float uy = -cos * drawH;
                        float rx = cos * drawW * 0.5f;
                        float ry = sin * drawW * 0.5f;

                        PointF topLeft  = new PointF((int)(pivotX + ux - rx), (int)(pivotY + uy - ry));
                        PointF topRight = new PointF((int)(pivotX + ux + rx), (int)(pivotY + uy + ry));
                        PointF botLeft  = new PointF((int)(pivotX - rx),      (int)(pivotY - ry));

                        g.DrawImage(img, new[] { topLeft, topRight, botLeft });
                    }
                }

                for (int p = 0; p < ft.Particles.Count; p++)
                {
                    FallingTreeParticle pt = ft.Particles[p];
                    using (Brush pb = new SolidBrush(pt.Color))
                        g.FillRectangle(pb, (int)pt.X, (int)pt.Y, pt.Size, pt.Size);
                }
            }

            // 3. Discreet Pixel-Art Mouse Action Area Indicator (works at all camera zoom levels!)
            if (!_modular.IsBuildModeActive && !_house.IsInPlacementMode && _player.UseMouseTargeting)
            {
                int mx = _player.MouseTargetTileX * ts;
                int my = _player.MouseTargetTileY * ts;
                bool ok = _player.IsMouseTargetInRange && !_player.IsMouseTargetBlockedByObstacle;
                Color cMain = ok ? Color.FromArgb(225, 252, 224, 92) : Color.FromArgb(215, 232, 68, 54);
                Color cDark = Color.FromArgb(220, 24, 16, 14);

                using (Brush bMain = new SolidBrush(cMain))
                using (Brush bDark = new SolidBrush(cDark))
                {
                    // 4 crisp pixel-art corner brackets (does not cover the target sprite!)
                    int[,] cns = { { mx, my, 1, 1 }, { mx + ts - 2, my, -1, 1 }, { mx, my + ts - 2, 1, -1 }, { mx + ts - 2, my + ts - 2, -1, -1 } };
                    for (int i = 0; i < 4; i++)
                    {
                        int cx = cns[i, 0], cy = cns[i, 1], dx = cns[i, 2], dy = cns[i, 3];
                        int hx = dx > 0 ? cx : cx - 8;
                        int vy = dy > 0 ? cy : cy - 8;
                        g.FillRectangle(bDark, hx - 1, cy - 1, 12, 4);
                        g.FillRectangle(bDark, cx - 1, vy - 1, 4, 12);
                        g.FillRectangle(bMain, hx, cy, 10, 2);
                        g.FillRectangle(bMain, cx, vy, 2, 10);
                    }
                }
            }

            // 4. Bow & Arrow Projectiles, Recoverable Grounded Arrows, Hunting Loot Drops & Bow Aim HUD!
            DrawBowProjectilesAndHuntingLoot(g, ts);

            // 5. Espírito Noturno Iara & Efeitos de Magia da Floresta (Vendaval + Partículas)
            DrawIaraAndMagicEffects(g, ts);
        }

        private void TryCastActiveMagicPower()
        {
            if (!_magic.HasAnyUnlockedPower(_story)) return;
            float dx = 0f, dy = 1f;
            switch (_player.Facing)
            {
                case FacingDirection.Up: dx = 0f; dy = -1f; break;
                case FacingDirection.Down: dx = 0f; dy = 1f; break;
                case FacingDirection.Left: dx = -1f; dy = 0f; break;
                case FacingDirection.Right: dx = 1f; dy = 0f; break;
            }
#if !ANDROID
            if (_player.UseMouseTargeting)
            {
                float mdx = _mouseWorldX - _player.X;
                float mdy = _mouseWorldY - _player.Y;
                if (mdx * mdx + mdy * mdy > 0.25f) { dx = mdx; dy = mdy; }
            }
#endif
            MagicCastResult res = _magic.TryCastPower(
                _magic.SelectedPowerId, _world.CurrentBiome, _player.X, _player.Y, dx, dy, _story, _npcs);
            if (res.Success)
            {
                _anim.TriggerAction(AnimationState.Interact, 0.24f);
                PlaySound("magic_vendaval.wav");
                AddFloatingText("Vendaval!", _player.X, _player.Y - 0.6f, Color.Aquamarine);
                EvaluateQuestsAndSave();
            }
            else if (!string.IsNullOrEmpty(res.Message))
            {
                _statusBannerText = res.Message;
                if (res.FailureReason == MagicCastFailureReason.NearNpc)
                    AddFloatingText("Morador por perto!", _player.X, _player.Y - 0.6f, Color.Khaki);
            }
        }

        private void HandleAltarModalClick(Point pt)
        {
            if (_activeAltarModal == null) return;
            Rectangle box = AltarModalRenderer.GetModalRect(ClientSize.Width, ClientSize.Height);
            if (AltarModalRenderer.GetCloseButtonRect(box).Contains(pt) || !box.Contains(pt))
            {
                _activeAltarModal = null;
                PlaySound("menu_click.wav");
                return;
            }

            AltarDepositResult res = null;
            if (AltarModalRenderer.GetDepositAllButtonRect(box).Contains(pt))
            {
                res = _altars.DepositFromInventory(_activeAltarModal.Number, -1, false, _inventory, _story, _time);
            }
            else
            {
                for (int i = 0; i < _activeAltarModal.Offerings.Count; i++)
                {
                    if (AltarModalRenderer.GetRowDepositOneRect(box, i).Contains(pt))
                    {
                        res = _altars.DepositFromInventory(_activeAltarModal.Number, i, true, _inventory, _story, _time);
                        break;
                    }
                }
            }

            if (res != null)
            {
                if (!string.IsNullOrEmpty(res.Message)) _statusBannerText = res.Message;
                if (res.AltarJustCompleted)
                {
                    AltarDefinition completedAltar = _activeAltarModal;
                    _activeAltarModal = null;
                    if (_story != null && _story.Progress != null)
                        _story.Progress.LastCompletedAltarNumber = completedAltar.Number;
                    PlaySound("altar_chime.wav");
                    SyncRestoredWorldVisuals();
                    _caipora.StartAltarCinematic(completedAltar.Number, completedAltar, _story, _creatures);
                    EvaluateQuestsAndSave();
                    SaveCurrentGame();
                }
                else if (res.Success)
                {
                    PlaySound("coin_chime.wav");
                    SaveCurrentGame();
                }
                else
                {
                    PlaySound("menu_click.wav");
                }
            }
        }

        private void DrawIaraAndMagicEffects(Graphics g, int ts)
        {
            // 0-fest. Decoração física dinâmica das 8 Festividades Brasileiras na Vila!
            if (string.Equals(_world.CurrentBiome, "Vila", StringComparison.OrdinalIgnoreCase) && _festivals.ActiveFestival != null)
            {
                FestivalWorldRenderer.DrawActiveFestivalInVila(g, ts, _festivals, _npcs, _story);
            }

            // 0. Dez Altares do Templo Asteca + Barco Restaurado + Caipora Cinematográfica
            if (string.Equals(_world.CurrentBiome, "Templo_Asteca", StringComparison.OrdinalIgnoreCase))
            {
                Image aIdle = GetSprite("Temple/altar_pedra.png");
                Image aDone = GetSprite("Temple/altar_ativado.png");
                using (Font af = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                {
                    for (int i = 0; i < _altars.Altars.Count; i++)
                    {
                        AltarDefinition a = _altars.Altars[i];
                        AltarSaveRecord rec = TenAltarsSystem.GetOrCreateRecord(_story, a.Number);
                        Rectangle ar = new Rectangle(a.TileX * ts - 8, a.TileY * ts - 12, ts + 16, ts + 16);
                        Image spr = rec.Completed ? (aDone ?? aIdle) : aIdle;
                        if (spr != null) g.DrawImage(spr, ar);
                        else g.FillRectangle(rec.Completed ? Brushes.Gold : Brushes.Gray, ar);

                        string lbl = rec.Completed ? ("Altar " + a.Number + " ✓") : ("Altar " + a.Number + " [E]");
                        g.DrawString(lbl, af, Brushes.Black, ar.X + 2, ar.Y - 13);
                        g.DrawString(lbl, af, rec.Completed ? Brushes.LightGreen : Brushes.Gold, ar.X + 1, ar.Y - 14);
                    }
                }
            }

            if (_boat.IsBoatUnlocked(_story) && string.Equals(_boat.BoatBiome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
            {
                float bx = _boat.BoatX * ts, by = _boat.BoatY * ts + (float)Math.Sin(_elapsedSeconds * 3.2f) * 2.2f;
                Image bSpr = GetSprite("Temple/barco_restaurado.png");
                Rectangle br = new Rectangle((int)bx - 12, (int)by - 8, ts + 24, ts + 12);
                if (bSpr != null) g.DrawImage(bSpr, br);
                else g.FillEllipse(Brushes.SaddleBrown, br);
            }

            // 0b. Aparição cinematográfica de Iara na entrada do Templo + Iara residente em visitas posteriores
            if (_iaraTemple.IsIntroActive && string.Equals(_iaraTemple.ActiveIaraBiome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
            {
                float bob = (float)Math.Sin(_iaraTemple.AuraPhase) * 4.0f;
                float ix = _iaraTemple.ActiveIaraX * ts + ts * 0.5f;
                float iy = _iaraTemple.ActiveIaraY * ts + ts * 0.4f + bob;
                int a1 = (int)(70 * _iaraTemple.SpawnAlpha);
                int a2 = (int)(120 * _iaraTemple.SpawnAlpha);
                using (Brush g1 = new SolidBrush(Color.FromArgb(a1, 72, 245, 215)))
                using (Brush g2 = new SolidBrush(Color.FromArgb(a2, 165, 255, 235)))
                {
                    float r1 = ts * 1.45f;
                    float r2 = ts * 0.85f;
                    g.FillEllipse(g1, ix - r1, iy - r1, r1 * 2f, r1 * 2f);
                    g.FillEllipse(g2, ix - r2, iy - r2, r2 * 2f, r2 * 2f);
                }
                using (Brush wisp = new SolidBrush(Color.FromArgb((int)(220 * _iaraTemple.SpawnAlpha), 210, 255, 245)))
                {
                    for (int k = 0; k < 6; k++)
                    {
                        double ang = _iaraTemple.AuraPhase + k * (Math.PI / 3.0);
                        float wx = ix + (float)Math.Cos(ang) * (ts * 0.95f);
                        float wy = iy + (float)Math.Sin(ang) * (ts * 0.45f) - (float)((_iaraTemple.AuraPhase * 8f + k * 7f) % 18f);
                        g.FillEllipse(wisp, wx - 3f, wy - 3f, 6f, 6f);
                    }
                }
                Image iSpr = GetSprite("Magic/iara_spirit.png");
                Rectangle ir = new Rectangle((int)(ix - ts * 0.65f), (int)(iy - ts * 1.0f), (int)(ts * 1.3f), (int)(ts * 1.7f));
                if (iSpr != null) g.DrawImage(iSpr, ir);
                else g.FillEllipse(Brushes.Cyan, ir);
            }
            else if (_iaraTemple.IsSubsequentVisitIaraVisible(_world.CurrentBiome, _story))
            {
                float bob = (float)Math.Sin(_iaraTemple.AuraPhase) * 3.0f;
                float ix = IaraTempleEncounterSystem.SubsequentVisitIaraX * ts + ts * 0.5f;
                float iy = IaraTempleEncounterSystem.SubsequentVisitIaraY * ts + ts * 0.4f + bob;
                using (Brush g1 = new SolidBrush(Color.FromArgb(55, 72, 245, 210)))
                    g.FillEllipse(g1, ix - ts, iy - ts, ts * 2f, ts * 2f);
                Image iSpr = GetSprite("Magic/iara_spirit.png");
                Rectangle ir = new Rectangle((int)(ix - ts * 0.60f), (int)(iy - ts * 0.95f), (int)(ts * 1.2f), (int)(ts * 1.6f));
                if (iSpr != null) g.DrawImage(iSpr, ir);
                else g.FillEllipse(Brushes.Cyan, ir);

                if (_iaraTemple.IsPlayerNearTempleIara(_world.CurrentBiome, _player.X, _player.Y, _story, 3.0f))
                {
                    using (Font pf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    {
                        g.DrawString("Iara [E]", pf, Brushes.Black, ix - 21, ir.Y - 15);
                        g.DrawString("Iara [E]", pf, Brushes.LightCyan, ix - 22, ir.Y - 16);
                    }
                }
            }

            if (_caipora.IsCinematicActive && _caipora.CurrentStep != null)
            {
                CaiporaSceneStep cs = _caipora.CurrentStep;
                float cx = cs.CaiporaX * ts + ts * 0.5f, cy = cs.CaiporaY * ts + ts * 0.4f;
                if (cs.TriggerWaveEffect)
                {
                    float wr = _caipora.WaveRadiusTiles * ts;
                    using (Pen wp = new Pen(Color.FromArgb(180, 96, 245, 165), 3.5f))
                        g.DrawEllipse(wp, cx - wr, cy - wr, wr * 2f, wr * 2f);
                }
                Image cSpr = GetSprite("Temple/caipora_spirit.png");
                Rectangle cr = new Rectangle((int)(cx - ts * 0.65f), (int)(cy - ts * 1.0f), (int)(ts * 1.3f), (int)(ts * 1.7f));
                if (cSpr != null) g.DrawImage(cSpr, cr);
                else g.FillEllipse(Brushes.LimeGreen, cr);
            }
            // 1. Iara — Espírito Guardião da Floresta (somente à noite na floresta sorteada)
            if (_iara.IsActive && string.Equals(_iara.ActiveBiome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
            {
                float bob = (float)Math.Sin(_iara.AuraPhase) * 3.5f;
                float cx = _iara.X * ts + ts * 0.5f;
                float cy = _iara.Y * ts + ts * 0.4f + bob;
                int a1 = (int)(55 * _iara.SpawnFadeAlpha);
                int a2 = (int)(95 * _iara.SpawnFadeAlpha);
                using (Brush glow1 = new SolidBrush(Color.FromArgb(a1, 72, 245, 210)))
                using (Brush glow2 = new SolidBrush(Color.FromArgb(a2, 130, 255, 232)))
                {
                    float pulse = 1f + 0.12f * (float)Math.Sin(_iara.AuraPhase * 1.5f);
                    float r1 = ts * 1.05f * pulse;
                    float r2 = ts * 0.62f * pulse;
                    if (_iara.MagicGiftEffectTimer > 0f)
                    {
                        float tNorm = 1f - Math.Min(1f, _iara.MagicGiftEffectTimer / 3.2f);
                        float waveR = ts * (0.8f + tNorm * 3.2f);
                        int waveA = Math.Max(20, (int)(220 * (1f - tNorm)));
                        using (Pen wp = new Pen(Color.FromArgb(waveA, 110, 255, 220), 3.5f))
                            g.DrawEllipse(wp, cx - waveR, cy - waveR, waveR * 2f, waveR * 2f);
                    }
                    g.FillEllipse(glow1, cx - r1, cy - r1, r1 * 2f, r1 * 2f);
                    g.FillEllipse(glow2, cx - r2, cy - r2, r2 * 2f, r2 * 2f);
                }

                // Partículas orbitais discretas ao redor de Iara
                using (Brush wisp = new SolidBrush(Color.FromArgb((int)(210 * _iara.SpawnFadeAlpha), 190, 255, 242)))
                {
                    for (int k = 0; k < 4; k++)
                    {
                        double ang = _iara.AuraPhase * 0.9 + k * (Math.PI * 0.5);
                        float wx = cx + (float)Math.Cos(ang) * (ts * 0.68f);
                        float wy = cy + (float)Math.Sin(ang) * (ts * 0.36f);
                        g.FillEllipse(wisp, wx - 2.5f, wy - 2.5f, 5f, 5f);
                    }
                }

                Image iaraSpr = GetSprite("Magic/iara_spirit.png");
                Rectangle ir = new Rectangle((int)(cx - ts * 0.60f), (int)(cy - ts * 0.95f), (int)(ts * 1.20f), (int)(ts * 1.60f));
                if (iaraSpr != null)
                    g.DrawImage(iaraSpr, ir);
                else
                    g.FillEllipse(Brushes.Cyan, new Rectangle((int)(cx - 14), (int)(cy - 18), 28, 36));

                if (_iara.IsPlayerNearIara(_world.CurrentBiome, _player.X, _player.Y, 3.0f))
                {
                    using (Font pf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                    {
                        g.DrawString("Iara [E]", pf, Brushes.Black, cx - 21, ir.Y - 15);
                        g.DrawString("Iara [E]", pf, Brushes.LightCyan, cx - 22, ir.Y - 16);
                    }
                }
            }

            // 2. Redemoinhos ativos de Vendaval (visual distinto esmeralda-turquesa com rotação!)
            Image vortexSpr = GetSprite("Magic/vendaval_vortex.png");
            for (int i = 0; i < _magic.ActiveVortices.Count; i++)
            {
                ActiveWindVortex v = _magic.ActiveVortices[i];
                if (!string.Equals(v.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float vx = v.X * ts + ts * 0.5f;
                float vy = v.Y * ts + ts * 0.5f;
                float sz = ts * 1.35f;

                using (Brush aura = new SolidBrush(Color.FromArgb(70, 56, 232, 188)))
                    g.FillEllipse(aura, vx - sz * 0.55f, vy - sz * 0.55f, sz * 1.1f, sz * 1.1f);

                if (vortexSpr != null)
                {
                    DrawRotatedArrowSprite(g, vortexSpr, vx, vy, v.SpinPhase, sz);
                }
                else
                {
                    using (Pen wp = new Pen(Color.Aquamarine, 3f))
                        g.DrawEllipse(wp, vx - sz * 0.4f, vy - sz * 0.4f, sz * 0.8f, sz * 0.8f);
                }
            }

            // 3. Partículas mágicas de vento e folhas
            for (int p = 0; p < _magic.Particles.Count; p++)
            {
                MagicParticle mp = _magic.Particles[p];
                float alpha = Math.Max(0f, Math.Min(1f, mp.Life / Math.Max(0.01f, mp.MaxLife)));
                Color col = mp.Kind == 0
                    ? Color.FromArgb((int)(220 * alpha), 110, 245, 130)
                    : Color.FromArgb((int)(210 * alpha), 130, 255, 235);
                using (Brush pb = new SolidBrush(col))
                    g.FillEllipse(pb, mp.X * ts + ts * 0.5f - mp.Size * 0.5f, mp.Y * ts + ts * 0.5f - mp.Size * 0.5f, mp.Size, mp.Size);
            }
        }

        private void DrawBowProjectilesAndHuntingLoot(Graphics g, int ts)
        {
            Image arrowSpr = GetSprite("Hunting/flecha_projetil.png") ?? GetSprite("Hunting/flecha_item.png");

            // 1. Recoverable Grounded Arrows stuck in ground/trees
            for (int i = 0; i < _bow.GroundedArrows.Count; i++)
            {
                GroundedArrow ga = _bow.GroundedArrows[i];
                if (!string.Equals(ga.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                DrawRotatedArrowSprite(g, arrowSpr, ga.X * ts + ts * 0.5f, ga.Y * ts + ts * 0.5f, ga.AngleRad, 22f);
            }

            // 2b. Player-Dropped Collectible Ground Items (dragged onto ground)
            for (int i = 0; i < _groundItems.Items.Count; i++)
            {
                WorldGroundItem gi = _groundItems.Items[i];
                if (!string.Equals(gi.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float bob = (float)Math.Sin(_elapsedSeconds * 4.2f + gi.X * 1.7f) * 2.5f;
                int gx = (int)(gi.X * ts);
                int gy = (int)(gi.Y * ts + bob);
                using (Brush sh = new SolidBrush(Color.FromArgb(72, 12, 10, 8)))
                    g.FillEllipse(sh, gx + 7, (int)(gi.Y * ts) + 26, 22, 8);
                ItemDefinition gDef = _inventory.GetItemDef(gi.ItemId);
                Image gSpr = gDef != null ? GetSprite(gDef.SpriteKey) : null;
                if (gSpr != null)
                    g.DrawImage(gSpr, gx + 6, gy + 4, 26, 26);
                if (gi.Quantity > 1)
                {
                    using (Font qf = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    {
                        g.DrawString("x" + gi.Quantity, qf, Brushes.Black, gx + 20, gy + 21);
                        g.DrawString("x" + gi.Quantity, qf, Brushes.Gold, gx + 19, gy + 20);
                    }
                }
            }

            // 2. Bobbing Hunting Loot Drops (Carne, Pena, Pele, Osso) on ground
            using (Font lf = new Font("Segoe UI", 7.2f, FontStyle.Bold))
            {
                for (int i = 0; i < _bow.DroppedLoot.Count; i++)
                {
                    DroppedHuntingItem dl = _bow.DroppedLoot[i];
                    if (!string.Equals(dl.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                    ItemDefinition def = _inventory.GetItemDef(dl.ItemId);
                    Image lImg = def != null ? GetSprite(def.SpriteKey) : null;
                    float bob = (float)Math.Sin(dl.BobPhase) * 3.0f;
                    int lx = (int)(dl.X * ts + 6);
                    int ly = (int)(dl.Y * ts + 6 - bob);
                    using (Brush sh = new SolidBrush(Color.FromArgb(65, 12, 16, 22)))
                        g.FillEllipse(sh, lx + 2, (int)(dl.Y * ts + ts - 10), 22, 7);
                    if (lImg != null)
                        g.DrawImage(lImg, new Rectangle(lx, ly, 26, 26));
                    else
                        g.FillEllipse(Brushes.Gold, lx, ly, 20, 20);
                }
            }

            // 3. Flying Arrow Projectiles
            for (int i = 0; i < _bow.ActiveProjectiles.Count; i++)
            {
                ArrowProjectile ap = _bow.ActiveProjectiles[i];
                if (!ap.IsActive || !string.Equals(ap.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float px = ap.X * ts + ts * 0.5f;
                float py = ap.Y * ts + ts * 0.5f;
                // Subtle ground shadow below flying arrow
                using (Brush ash = new SolidBrush(Color.FromArgb(55, 10, 14, 20)))
                    g.FillEllipse(ash, px - 8, py + 10, 16, 5);
                DrawRotatedArrowSprite(g, arrowSpr, px, py, ap.AngleRad, 26f);
            }

            // 4. Drawn Bow Charge Bar & Aim Indicator around Player
            if (_bow.IsDrawingBow)
            {
                float pCx = _player.X * ts + ts * 0.5f;
                float pCy = _player.Y * ts + ts * 0.42f;
                float dx = (float)Math.Cos(_bow.AimAngleRad);
                float dy = (float)Math.Sin(_bow.AimAngleRad);

                // Dotted aim guide
                using (Brush dotB = new SolidBrush(Color.FromArgb(185, 252, 224, 92)))
                {
                    for (int step = 1; step <= 4; step++)
                    {
                        float gx = pCx + dx * (step * 18f);
                        float gy = pCy + dy * (step * 18f);
                        g.FillRectangle(dotB, gx - 2, gy - 2, 4, 4);
                    }
                }

                // Equipped bow sprite held in aim direction
                Image bowSpr = GetSprite(string.Equals(_bow.ActiveBowItemId, "tool_arco_reforcado", StringComparison.OrdinalIgnoreCase)
                    ? "Hunting/arco_reforcado.png" : "Hunting/arco_simples.png");
                if (bowSpr != null)
                {
                    g.DrawImage(bowSpr, new Rectangle((int)(pCx + dx * 14f - 13), (int)(pCy + dy * 14f - 13), 26, 26));
                }

                // Pixel-art Bow Tension Charge Bar above player
                int barW = 34;
                int barX = (int)(pCx - barW * 0.5f);
                int barY = (int)(_player.Y * ts - 18);
                g.FillRectangle(Brushes.Black, barX - 1, barY - 1, barW + 2, 7);
                Color cBar = _bow.BowChargeProgress >= 0.85f ? Color.Gold : Color.LimeGreen;
                using (Brush cb = new SolidBrush(cBar))
                    g.FillRectangle(cb, barX, barY, (int)(barW * _bow.BowChargeProgress), 5);
            }
        }

        private static void DrawRotatedArrowSprite(Graphics g, Image spr, float cx, float cy, float angleRad, float size)
        {
            if (spr == null)
            {
                float dx = (float)Math.Cos(angleRad) * 12f;
                float dy = (float)Math.Sin(angleRad) * 12f;
                g.DrawLine(Pens.BurlyWood, cx - dx, cy - dy, cx + dx, cy + dy);
                return;
            }
            float cos = (float)Math.Cos(angleRad);
            float sin = (float)Math.Sin(angleRad);
            float hw = size * 0.5f;
            float hh = size * 0.5f;
            PointF tl = new PointF(cx - cos * hw + sin * hh, cy - sin * hw - cos * hh);
            PointF tr = new PointF(cx + cos * hw + sin * hh, cy + sin * hw - cos * hh);
            PointF bl = new PointF(cx - cos * hw - sin * hh, cy - sin * hw + cos * hh);
            g.DrawImage(spr, new[] { tl, tr, bl });
        }

        private void DrawSingleNPC(Graphics g, NPCData npc, Font nf)
        {
            int ts = WorldManager.TileSize;
            string sprKey = npc.GetCurrentAnimationSpriteKey();
            Image spr = GetSprite(sprKey) ?? GetSprite(npc.SpritePath);
            if (spr != null)
            {
                AnimationController.DrawCharacterAligned(
                    g, spr, npc.X, npc.Y, ts, npc.Facing, npc.IsMoving, npc.WalkAnimPhase, _elapsedSeconds * 2.0f + npc.X, 0f, true);
            }
            else
            {
                g.FillEllipse(Brushes.Orange, new Rectangle((int)(npc.X * ts), (int)(npc.Y * ts), ts, ts));
            }

            string workIcon = "";
            if (npc.Activity == NPCActivityState.Working)
            {
                if (npc.Id.Contains("Ferreiro")) workIcon = " ⚒";
                else if (npc.Id.Contains("Prefeito")) workIcon = " 📜";
                else if (npc.Id.Contains("Vendedora")) workIcon = " 📦";
                else if (npc.Id.Contains("Pescador")) workIcon = " 🎣";
                else if (npc.Id.Contains("Cozinheira")) workIcon = " ♨";
                else if (npc.Id.Contains("Agricultora")) workIcon = " 🌱";
                else if (npc.Id.Contains("Artesao")) workIcon = " 🎨";
            }

            // Nomes permanentes acima de NPCs removidos para manter o mundo visualmente limpo (exibidos em diálogos/painéis).
        }

        private float _meleeAutoAttackCooldown = 0f;
        private readonly Dictionary<string, float> _treeOpacityMap = new Dictionary<string, float>();

        public static bool IsMeleeAutoAttackWeapon(string itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return false;
            return itemId == "tool_facao" || itemId == "tool_lanca_madeira" || itemId == "tool_machado" || itemId == "tool_picareta";
        }

        private NocturnalCreature FindTappedNocturnalCreature(float worldPxX, float worldPxY)
        {
            float tx = worldPxX / WorldManager.TileSize;
            float ty = worldPxY / WorldManager.TileSize;
            NocturnalCreature best = null;
            float bestD2 = 1.65f * 1.65f;
            for (int i = 0; i < _creatures.Creatures.Count; i++)
            {
                NocturnalCreature c = _creatures.Creatures[i];
                if (c.IsDead || !string.Equals(c.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = c.X + 0.5f - tx, dy = c.Y + 0.5f - ty;
                float d2 = dx * dx + dy * dy;
                if (d2 < bestD2) { bestD2 = d2; best = c; }
            }
            return best;
        }

        private bool HasSolidObstacleOnLine(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
            int steps = Math.Max(2, (int)(dist * 3f));
            for (int i = 1; i < steps; i++)
            {
                float t = i / (float)steps;
                int tx = (int)Math.Round(x0 + dx * t);
                int ty = (int)Math.Round(y0 + dy * t);
                if (IsWallOrBuildingObstacle(tx, ty)) return true;
            }
            return false;
        }

        private void UpdateMeleeAutoAttack(float dt, InventorySlot heldSlot)
        {
            if (_meleeAutoAttackCooldown > 0f) _meleeAutoAttackCooldown = Math.Max(0f, _meleeAutoAttackCooldown - dt);
            if (_settings == null || !_settings.AutoAttackEnabled || _meleeAutoAttackCooldown > 0f) return;
            if (heldSlot == null || heldSlot.IsEmpty() || !IsMeleeAutoAttackWeapon(heldSlot.ItemId)) return;

            float reach = heldSlot.ItemId == "tool_lanca_madeira" ? 3.2f : 2.45f;
            int dmg = heldSlot.ItemId == "tool_lanca_madeira" ? (18 + heldSlot.ToolLevel * 4)
                    : (heldSlot.ItemId == "tool_facao" ? (16 + heldSlot.ToolLevel * 4) : (12 + heldSlot.ToolLevel * 3));
            float kb = heldSlot.ItemId == "tool_lanca_madeira" ? 0.95f : (heldSlot.ItemId == "tool_facao" ? 0.75f : 0.60f);

            NocturnalCreature nearest = null;
            float bestD2 = reach * reach;
            for (int i = 0; i < _creatures.Creatures.Count; i++)
            {
                NocturnalCreature c = _creatures.Creatures[i];
                if (c.IsDead || !string.Equals(c.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float dx = c.X - _player.X, dy = c.Y - _player.Y;
                float d2 = dx * dx + dy * dy;
                if (d2 <= bestD2) { bestD2 = d2; nearest = c; }
            }

            if (nearest != null)
            {
                _player.FaceTowardTile((int)Math.Round(nearest.X), (int)Math.Round(nearest.Y));
                _anim.TriggerAction(AnimationState.UseAxe, 0.22f);
                _audio.Play("Tools/machete_swing.wav", AudioCategory.Sfx, 0.75f, 0.08f, 0f, 90);
                bool killed;
                if (_creatures.DamageCreature(nearest, dmg, _player.X, _player.Y, out killed, kb, _world, _resources))
                {
                    AddFloatingText(killed ? "Derrotado!" : ("-" + dmg + " HP"), nearest.X, nearest.Y - 0.5f, killed ? Color.Gold : Color.OrangeRed);
                    AwardXP(SkillType.Caca, killed ? 60 : 18, "Ataque Automático");
                    if (killed) _player.Gold += 15;
                }
                _meleeAutoAttackCooldown = heldSlot.ItemId == "tool_facao" ? 0.48f : 0.60f;
            }
        }

        private void ApplyDamageToPlayer(int rawDamage, float srcX, float srcY, string sourceLabel)
        {
            int applied;
            if (!_player.TryApplyDamage(rawDamage, srcX, srcY, out applied) || applied <= 0)
                return;

            // Efeito sonoro curto e moderado reproduzido SOMENTE quando o dano realmente é aplicado
            if (_audio != null)
                _audio.Play("player_hurt.wav", AudioCategory.Sfx, 0.65f, 0.06f, 0f, 180);

            AddFloatingText("-" + applied + " Vida", _player.X, _player.Y - 0.85f, Color.Crimson);
            if (!string.IsNullOrEmpty(sourceLabel))
                _statusBannerText = string.Format("Você foi atingido por {0} (-{1} Vida)", sourceLabel, applied);

            if (_player.Health <= 0 && !_deathRespawn.IsActive)
            {
                _touchNav.Cancel();
                _deathRespawn.TriggerDeath(_player, _world, _npcs);
            }
        }

        private void DrawNocturnalCreaturesAndProjectiles(Graphics g, int ts, Font nf)
        {
            // 1. Criaturas noturnas com animação por spritesheet (quadros alinhados, flip horizontal, salto, camuflagem e barra de vida)
            for (int i = 0; i < _creatures.Creatures.Count; i++)
            {
                NocturnalCreature nc = _creatures.Creatures[i];
                if (!string.Equals(nc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                float px = nc.X * ts;
                float py = nc.Y * ts;
                float drawW = (nc.Type == NocturnalCreatureType.Anaconda) ? ts * 1.45f : ts * 1.15f;
                float drawH = ts * 1.15f;
                float drawX = px + (ts - drawW) * 0.5f;
                float drawY = py + ts - drawH - (nc.JumpHeight * ts * 0.55f);

                // Sombra no chão
                using (Brush sh = new SolidBrush(Color.FromArgb(nc.IsCamouflaged ? 35 : 75, 8, 10, 14)))
                    g.FillEllipse(sh, px + 4, py + ts - 10, ts - 8, 10);

                Image sheet = GetSprite(nc.GetSpriteSheetKey());
                if (sheet != null)
                {
                    int fw = nc.GetSheetFrameWidth();
                    int fh = nc.GetSheetFrameHeight();
                    int srcX = nc.GetSheetCol() * fw;
                    int srcY = nc.GetSheetRow() * fh;
                    Rectangle srcRect = new Rectangle(srcX, srcY, fw, fh);
                    Rectangle dstRect = new Rectangle((int)drawX, (int)drawY, (int)drawW, (int)drawH);

                    if (nc.FacingLeft)
                    {
                        var st = g.Save();
                        g.TranslateTransform(drawX + drawW * 0.5f, 0);
                        g.ScaleTransform(-1f, 1f);
                        g.DrawImage(sheet, new Rectangle((int)(-drawW * 0.5f), (int)drawY, (int)drawW, (int)drawH), srcRect, GraphicsUnit.Pixel);
                        g.Restore(st);
                    }
                    else
                    {
                        g.DrawImage(sheet, dstRect, srcRect, GraphicsUnit.Pixel);
                    }
                }

                // Barra de vida discreta quando ferida
                if (!nc.IsDead && nc.HP < nc.MaxHP)
                {
                    float bw = 34f, bh = 4f;
                    float bx = px + (ts - bw) * 0.5f, by = drawY - 6f;
                    g.FillRectangle(Brushes.Black, bx - 1, by - 1, bw + 2, bh + 2);
                    g.FillRectangle(Brushes.Crimson, bx, by, bw * Math.Max(0f, (float)nc.HP / Math.Max(1, nc.MaxHP)), bh);
                }
            }

            // 2. Projéteis especiais (Redemoinho do Saci e Orbe do Fantasma)
            for (int p = 0; p < _creatures.Projectiles.Count; p++)
            {
                CreatureProjectile pr = _creatures.Projectiles[p];
                if (!string.Equals(pr.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;
                float px = pr.X * ts;
                float py = pr.Y * ts;

                if (pr.IsWhirlwind)
                {
                    Image wh = GetSprite("Creatures/saci_whirlwind.png");
                    int col = ((int)(pr.AnimTimer * 10f)) % 4;
                    int row = pr.GetWhirlwindRow();
                    if (wh != null)
                        g.DrawImage(wh, new Rectangle((int)(px - 8), (int)(py - 12), (int)(ts * 1.25f), (int)(ts * 1.25f)), new Rectangle(col * 48, row * 48, 48, 48), GraphicsUnit.Pixel);
                }
                else
                {
                    Image orb = GetSprite("Creatures/ghost_orb.png");
                    int col = ((int)(pr.AnimTimer * 10f)) % 4;
                    if (orb != null)
                        g.DrawImage(orb, new Rectangle((int)(px + 2), (int)(py + 2), 26, 26), new Rectangle(col * 24, 0, 24, 24), GraphicsUnit.Pixel);
                }
            }

            // 3. Feedback visual discreto de dano no protagonista (flash breve ao ser atingido)
            if (_player.HurtFlashTimer > 0f)
            {
                int a = (int)(Math.Min(1f, _player.HurtFlashTimer / 0.28f) * 140);
                using (Brush hb = new SolidBrush(Color.FromArgb(a, 235, 48, 48)))
                    g.FillEllipse(hb, _player.X * ts + 2, _player.Y * ts + 2, ts - 4, ts - 4);
            }
        }

        private Image GetProtagonistPortrait()
        {
            if (_player == null) return null;
            if (_player.Appearance != null && _playerSpriteCache != null)
            {
                Image custom = _playerSpriteCache.GetFrame(_player.Appearance, FacingDirection.Down, false, 0, AnimationState.Idle, false);
                if (custom != null) return custom;
            }
            PlayableCharacterDef ch = PlayableCharacterCatalog.GetById(_player.SelectedCharacterId);
            if (ch != null)
                return GetSprite(ch.GetIdleDirectionalKey(FacingDirection.Down)) ?? GetSprite(ch.IdleSpriteKey);
            return null;
        }

        private void DrawPlayerSpriteOnly(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int tx, ty;
            _player.GetTargetTile(out tx, out ty);

            PlayableCharacterDef ch = PlayableCharacterCatalog.GetById(_player.SelectedCharacterId);
            bool isWalking = (_anim.CurrentState == AnimationState.Walk);
            int walkFrame = (int)Math.Floor(_anim.WalkPhase);

            Image pImg = null;
            if (_player.Appearance != null)
            {
                pImg = _playerSpriteCache.GetFrame(_player.Appearance, _player.Facing, isWalking, walkFrame, _anim.CurrentState, _anim.ActionTimer > 0f);
            }
            if (pImg == null)
            {
                if (_anim.ActionTimer > 0f)
                    pImg = GetSprite(ch.GetActionPoseKey(_anim.CurrentState)) ?? GetSprite(ch.GetIdleDirectionalKey(_player.Facing));
                else if (isWalking)
                    pImg = GetSprite(ch.GetWalkDirectionalKey(_player.Facing, walkFrame)) ?? GetSprite(ch.GetIdleDirectionalKey(_player.Facing));
                else
                    pImg = GetSprite(ch.GetIdleDirectionalKey(_player.Facing)) ?? GetSprite(ch.IdleSpriteKey);
            }

            float actionProg = (_anim.ActionTimer > 0f) ? (1f - (_anim.ActionTimer / Math.Max(0.01f, _anim.ActionDuration))) : 0f;
            int drawFacing = (int)_player.Facing;

            if (pImg != null)
            {
                AnimationController.DrawCharacterAligned(
                    g, pImg, _player.X, _player.Y, ts, drawFacing,
                    isWalking, _anim.WalkPhase, _anim.IdleBreathPhase, actionProg, true);
            }
            else
            {
                g.FillEllipse(Brushes.DodgerBlue, new Rectangle((int)(_player.X * ts), (int)(_player.Y * ts), ts, ts));
            }

            // Marca cosmética de tatuagem artística feita pela Elisa (puramente visual, sem bônus de combate!)
            if (_story != null && _story.Progress != null && !string.IsNullOrEmpty(_story.Progress.AppliedTattooId))
            {
                Color inkColor = Color.FromArgb(195, 22, 62, 68);
                if (_story.Progress.AppliedTattooId == "tatuagem_folha_ipe") inkColor = Color.FromArgb(195, 34, 88, 42);
                else if (_story.Progress.AppliedTattooId == "tatuagem_tracos_serra") inkColor = Color.FromArgb(195, 65, 36, 26);

                float px = _player.X * ts;
                float py = _player.Y * ts;
                using (Pen tatPen = new Pen(inkColor, 1.8f))
                {
                    g.DrawLine(tatPen, px + ts * 0.62f, py + ts * 0.20f, px + ts * 0.74f, py + ts * 0.30f);
                    g.DrawLine(tatPen, px + ts * 0.62f, py + ts * 0.30f, px + ts * 0.74f, py + ts * 0.40f);
                }
            }

            if (_player.ToolSwingTimer > 0 || _anim.ActionTimer > 0)
            {
                InventorySlot sl = _inventory.GetSelectedSlot();
                ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                if (def != null)
                {
                    Image tImg = GetSprite(def.SpriteKey);
                    if (tImg != null)
                        g.DrawImage(tImg, new Rectangle(tx * ts + 6, ty * ts + 6, ts - 12, ts - 12));
                }
            }
        }

        private void DrawSpritePreserveAspect(Graphics g, Image img, Rectangle footprint)
        {
            float aspect = (float)img.Width / Math.Max(1, img.Height);
            int drawW = footprint.Width;
            int drawH = (int)Math.Round(drawW / aspect);

            // If sprite is much taller than footprint, allow natural roof overhang upward while keeping base anchored!
            int drawX = footprint.X + (footprint.Width - drawW) / 2;
            int drawY = footprint.Bottom - drawH;
            g.DrawImage(img, new Rectangle(drawX, drawY, drawW, drawH));
        }

        private void DrawBuildings(Graphics g)
        {
            int ts = WorldManager.TileSize;
            List<BuildingObject> bList;
            if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
            {
                using (Font bf = new Font("Segoe UI", 9f, FontStyle.Bold))
                using (Brush labelBg = new SolidBrush(Color.FromArgb(145, 16, 20, 30)))
                {
                    foreach (BuildingObject b in bList)
                    {
                        Rectangle r = new Rectangle(b.TileX * ts, b.TileY * ts, b.WidthTiles * ts, b.HeightTiles * ts);
                        Image spr = GetSprite(b.SpriteKey);
                        if (spr != null)
                        {
                            DrawSpritePreserveAspect(g, spr, r);
                        }
                        else
                        {
                            using (Brush wallB = new SolidBrush(b.WallColor))
                            using (Brush roofB = new SolidBrush(b.RoofColor))
                            using (Pen borderP = new Pen(Color.FromArgb(45, 30, 20), 2f))
                            {
                                g.FillRectangle(wallB, r);
                                g.FillRectangle(roofB, new Rectangle(r.X, r.Y, r.Width, r.Height / 2));
                                g.DrawRectangle(borderP, r);
                            }
                        }

                        // Nomes permanentes acima de prédios removidos para manter o mundo visualmente limpo!
                    }
                }
            }

            // Draw Mine Ladders
            if (_world.CurrentBiome == "Mina")
            {
                Image ladderImg = GetSprite("Bioma_Mina/escada_descida.png");
                Rectangle exitRect = new Rectangle(10 * ts, 1 * ts, ts, ts);
                if (ladderImg != null) g.DrawImage(ladderImg, exitRect);
                if (_mining.LadderRevealed)
                {
                    Rectangle downRect = new Rectangle(_mining.LadderX * ts, _mining.LadderY * ts, ts, ts);
                    if (ladderImg != null) g.DrawImage(ladderImg, downRect);
                    using (Font f = new Font("Segoe UI", 8f, FontStyle.Bold))
                        g.DrawString("Descer [E]", f, Brushes.Cyan, downRect.X - 8, downRect.Y - 14);
                }
            }
        }

        private void DrawStreetLamps(Graphics g)
        {
            List<StreetLamp> lamps;
            if (!_world.Lamps.TryGetValue(_world.CurrentBiome, out lamps) || lamps.Count == 0)
                return;

            int ts = WorldManager.TileSize;
            Image lampImg = GetSprite("Bioma_Vila/poste_luz.png");
            foreach (StreetLamp lamp in lamps)
            {
                if (lamp.IsTorch)
                {
                    DrawSingleLamp(g, lamp);
                    continue;
                }
                Rectangle lr = new Rectangle(lamp.TileX * ts, lamp.TileY * ts - ts / 2, ts, ts + ts / 2);
                if (lampImg != null)
                {
                    DrawSpritePreserveAspect(g, lampImg, new Rectangle(lamp.TileX * ts, lamp.TileY * ts, ts, ts));
                }
                else
                {
                    using (Brush postB = new SolidBrush(Color.FromArgb(65, 65, 78)))
                    using (Brush bulbB = new SolidBrush(_time.IsNightLightingActive() ? Color.Gold : Color.LightYellow))
                    {
                        g.FillRectangle(postB, lr.X + 17, lr.Y + 12, 6, lr.Height - 14);
                        g.FillEllipse(bulbB, lr.X + 13, lr.Y + 4, 14, 14);
                    }
                }
            }
        }

        private void DrawResourcesAndMineNodes(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int minX, maxX, minY, maxY;
            GetVisibleTileRange(out minX, out maxX, out minY, out maxY);

            List<ResourceNode> list = _world.CurrentBiome == "Mina" ? _mining.FloorNodes : _resources.Nodes;
            foreach (ResourceNode n in list)
            {
                if (!string.Equals(n.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (n.X < minX - 1 || n.X > maxX + 1 || n.Y < minY - 1 || n.Y > maxY + 2)
                    continue;

                string key = "Recursos_Pedra/rocha_comum.png";
                bool isTallTree = false;
                switch (n.NodeType)
                {
                    case ResourceNodeType.Tree:
                        key = (_world.CurrentBiome == "Montanha")
                            ? "Bioma_Montanha/pinheiro_montanha.png"
                            : "Recursos_Madeira/arvore_inteira.png";
                        isTallTree = true;
                        break;
                    case ResourceNodeType.Stump: key = "Recursos_Madeira/toco_madeira.png"; break;
                    case ResourceNodeType.Rock: key = "Recursos_Pedra/rocha_comum.png"; break;
                    case ResourceNodeType.CopperRock: key = "Recursos_Pedra/minerio_cobre.png"; break;
                    case ResourceNodeType.CoalRock:   key = "Recursos_Pedra/rocha_carvao.png"; break;
                    case ResourceNodeType.IronRock: key = "Recursos_Pedra/minerio_ferro.png"; break;
                    case ResourceNodeType.GoldRock: key = "Recursos_Pedra/minerio_ouro.png"; break;
                    case ResourceNodeType.SeaShell: key = "Bioma_Praia/concha.png"; break;
                }
                Image img = GetSprite(key);
                Rectangle r = isTallTree
                    ? new Rectangle(n.X * ts, n.Y * ts - (ts / 2), ts, ts + (ts / 2))
                    : new Rectangle(n.X * ts, n.Y * ts, ts, ts);
                if (img != null) g.DrawImage(img, r);
            }
        }

        private void DrawNPCs(Graphics g)
        {
            int ts = WorldManager.TileSize;
            using (Font nf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                foreach (NPCData npc in _npcs.Villagers)
                {
                    if (!string.Equals(npc.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                        continue;

                    Rectangle r = new Rectangle(npc.TileX * ts, npc.TileY * ts - (ts / 2), ts, ts + (ts / 2));
                    Image spr = GetSprite(npc.SpritePath);
                    if (spr != null) g.DrawImage(spr, r);
                    else g.FillEllipse(Brushes.Orange, new Rectangle(npc.TileX * ts, npc.TileY * ts, ts, ts));
                    // Sem corações ou indicadores flutuantes sobre os NPCs (amizade consultada apenas na aba Relações).
                }
            }
        }

        private void DrawPlayer(Graphics g)
        {
            int ts = WorldManager.TileSize;
            int tx, ty;
            _player.GetTargetTile(out tx, out ty);
            using (Pen targetPen = new Pen(Color.FromArgb(140, 255, 255, 255), 1.5f))
            {
                g.DrawRectangle(targetPen, tx * ts + 2, ty * ts + 2, ts - 4, ts - 4);
            }

            string dirName = "down";
            switch (_player.Facing)
            {
                case FacingDirection.Up: dirName = "up"; break;
                case FacingDirection.Left: dirName = "left"; break;
                case FacingDirection.Right: dirName = "right"; break;
            }

            bool isMoving = _pressedKeys.Contains(Keys.W) || _pressedKeys.Contains(Keys.S) ||
                            _pressedKeys.Contains(Keys.A) || _pressedKeys.Contains(Keys.D) ||
                            _pressedKeys.Contains(Keys.Up) || _pressedKeys.Contains(Keys.Down) ||
                            _pressedKeys.Contains(Keys.Left) || _pressedKeys.Contains(Keys.Right);

            string fKey = string.Format("Player/player_{0}.png", dirName);
            if (_player.ToolSwingTimer > 0)
            {
                InventorySlot sl = _inventory.GetSelectedSlot();
                if (sl != null && !sl.IsEmpty() && sl.ItemId.StartsWith("tool_"))
                {
                    string tShort = sl.ItemId.Replace("tool_", "");
                    string useKey = string.Format("Player/player_use_{0}.png", tShort);
                    if (GetSprite(useKey) != null)
                        fKey = useKey;
                }
            }
            else if (isMoving)
            {
                int walkStep = ((DateTime.Now.Millisecond / 180) % 2) + 1;
                string walkKey = string.Format("Player/player_{0}_walk_{1}.png", dirName, walkStep);
                if (GetSprite(walkKey) != null)
                    fKey = walkKey;
            }

            Image pImg = GetSprite(fKey) ?? GetSprite(string.Format("Player/player_{0}.png", dirName));
            Rectangle pr = new Rectangle((int)(_player.X * ts), (int)(_player.Y * ts) - (ts / 2), ts, ts + (ts / 2));
            if (pImg != null) g.DrawImage(pImg, pr);
            else g.FillEllipse(Brushes.DodgerBlue, new Rectangle((int)(_player.X * ts), (int)(_player.Y * ts), ts, ts));

            if (_player.ToolSwingTimer > 0)
            {
                InventorySlot sl = _inventory.GetSelectedSlot();
                ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                if (def != null)
                {
                    Image tImg = GetSprite(def.SpriteKey);
                    if (tImg != null)
                        g.DrawImage(tImg, new Rectangle(tx * ts + 6, ty * ts + 6, ts - 12, ts - 12));
                }
            }
        }

        /// <summary>
        /// Draws only the crisp pixel-art animated flame core & rising ember/smoke particles for placed torches
        /// (their actual radial illumination is rendered by StardewLightMapSystem's multiplicative cobalt-blue LightMap!).
        /// </summary>
        private void DrawTorchFlameParticlesOnly(Graphics g)
        {
            int ts = WorldManager.TileSize;
            for (int ci = 0; ci < _placed.PlacedObjects.Count; ci++)
            {
                PlacedObject po = _placed.PlacedObjects[ci];
                if (po.ItemId != "item_tocha" || !string.Equals(po.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase))
                    continue;

                float cx = po.TileX * ts + ts * 0.5f;
                float cy = po.TileY * ts + ts * 0.35f;
                float torchFlicker = 0.92f + 0.09f * (float)Math.Sin(_elapsedSeconds * 8.5f + po.TileX * 1.7f);

                using (Brush flOuter = new SolidBrush(Color.FromArgb(235, 255, 168, 36)))
                using (Brush flCore  = new SolidBrush(Color.FromArgb(245, 255, 240, 165)))
                {
                    g.FillEllipse(flOuter, cx - 4, cy - 12 - (int)(torchFlicker * 3f), 8, 9);
                    g.FillEllipse(flCore,  cx - 2, cy - 10 - (int)(torchFlicker * 2f), 4, 5);
                }
                for (int sp = 0; sp < 2; sp++)
                {
                    float ph = (_elapsedSeconds * 1.6f + sp * 0.5f + po.TileX * 0.2f) % 1.0f;
                    float ex = cx + (float)Math.Sin(_elapsedSeconds * 3.8f + sp * 3f) * 3.5f;
                    float ey = cy - 10f - ph * 16f;
                    int ea = Math.Max(0, (int)((1f - ph) * 160f));
                    using (Brush eb = new SolidBrush(sp == 0 ? Color.FromArgb(ea, 255, 200, 66) : Color.FromArgb(ea / 2, 196, 200, 214)))
                        g.FillEllipse(eb, ex - 2, ey - 2, sp == 0 ? 3 : 5, sp == 0 ? 3 : 5);
                }
            }
        }

        private void DrawSeasonalTintAndAmbientLighting(Graphics g)
        {
            if (_world.IsInteriorBiome(_world.CurrentBiome)) return;

            if (_world.CurrentBiome != "Mina")
            {
                Color seasonTint = _time.GetSeasonTerrainTint();
                if (seasonTint.A > 0)
                {
                    using (Brush sb = new SolidBrush(seasonTint))
                        g.FillRectangle(sb, 0, 0, ViewWidth, ViewHeight);
                }
            }

            Color amb = (_world.CurrentBiome == "Mina")
                ? Color.FromArgb(120, 12, 14, 24)
                : _time.GetAmbientOverlayColor();

            if (amb.A > 0)
            {
                using (Brush ab = new SolidBrush(amb))
                    g.FillRectangle(ab, 0, 0, ViewWidth, ViewHeight);
            }
        }

        private void DrawWarmGlowHalo(Graphics g, float cx, float cy, float radius, float intensity)
        {
            if (intensity <= 0.04f || radius <= 4f) return;
            int aBounce = Math.Min(255, (int)(26 * intensity));
            int aOuter  = Math.Min(255, (int)(48 * intensity));
            int aMid    = Math.Min(255, (int)(82 * intensity));
            int aCore   = Math.Min(255, (int)(138 * intensity));

            using (Brush bBounce = new SolidBrush(Color.FromArgb(aBounce, 255, 172, 68)))
            using (Brush bOuter  = new SolidBrush(Color.FromArgb(aOuter, 255, 198, 86)))
            using (Brush bMid    = new SolidBrush(Color.FromArgb(aMid, 255, 222, 118)))
            using (Brush bCore   = new SolidBrush(Color.FromArgb(aCore, 255, 246, 182)))
            {
                g.FillEllipse(bBounce, cx - radius * 1.28f, cy - radius * 1.28f, radius * 2.56f, radius * 2.56f);
                g.FillEllipse(bOuter,  cx - radius * 0.90f, cy - radius * 0.90f, radius * 1.80f, radius * 1.80f);
                g.FillEllipse(bMid,    cx - radius * 0.52f, cy - radius * 0.52f, radius * 1.04f, radius * 1.04f);
                g.FillEllipse(bCore,   cx - radius * 0.22f, cy - radius * 0.22f, radius * 0.44f, radius * 0.44f);
            }
        }

        private void DrawNightLights(Graphics g)
        {
            float nightF = (_world.CurrentBiome == "Mina") ? 0.92f : _time.GetNightFactor();
            bool lampsOn = (_world.CurrentBiome == "Mina") || _time.IsNightLightingActive() || nightF > 0.12f;

            int ts = WorldManager.TileSize;
            float flicker = 0.94f + 0.06f * (float)Math.Sin(_elapsedSeconds * 5.2f);

            // 1. Lit Building Windows (auto-illuminated at dusk & night)
            if (lampsOn && nightF > 0.10f)
            {
                List<BuildingObject> bList;
                if (_world.Buildings.TryGetValue(_world.CurrentBiome, out bList))
                {
                    foreach (BuildingObject b in bList)
                    {
                        if (b.WindowRelPositions == null) continue;
                        Rectangle r = new Rectangle(b.TileX * ts, b.TileY * ts, b.WidthTiles * ts, b.HeightTiles * ts);
                        foreach (PointF wp in b.WindowRelPositions)
                        {
                            float wx = r.X + r.Width * wp.X;
                            float wy = r.Y + r.Height * wp.Y;
                            DrawWarmGlowHalo(g, wx, wy, 52f * flicker, nightF);
                        }
                    }
                }
            }

            // 2. Street Lamps (automatically ON at dusk/night, OFF during day!)
            if (lampsOn && nightF > 0.10f)
            {
                List<StreetLamp> lamps;
                if (_world.Lamps.TryGetValue(_world.CurrentBiome, out lamps))
                {
                    foreach (StreetLamp lamp in lamps)
                    {
                        float lx = lamp.TileX * ts + ts * 0.5f;
                        float ly = lamp.TileY * ts - 2f;
                        DrawWarmGlowHalo(g, lx, ly, LampLightRadius * flicker, nightF);
                    }
                }
            }

            // 3. Placed Dynamic Light Sources: Torches, Campfires (larger radius!), Placed Street Lamps & Corner Lamps
            for (int ci = 0; ci < _placed.PlacedObjects.Count; ci++)
            {
                PlacedObject po = _placed.PlacedObjects[ci];
                if (!string.Equals(po.Biome, _world.CurrentBiome, StringComparison.OrdinalIgnoreCase)) continue;

                float cx = po.TileX * ts + ts * 0.5f;
                float cy = po.TileY * ts + ts * 0.35f;

                if (po.StationType == ProductionStationType.Campfire && po.IsLit)
                {
                    float fireFlicker = 0.90f + 0.12f * (float)Math.Sin(_elapsedSeconds * 9.5f + po.TileX);
                    float intensity = Math.Max(0.32f, nightF * 1.05f);
                    DrawWarmGlowHalo(g, cx, cy, CampfireLightRadius * fireFlicker, intensity);
                }
                else if ((po.ItemId == "item_tocha" || po.ItemId == "item_poste_tocha") && po.IsLit)
                {
                    bool isPost = (po.ItemId == "item_poste_tocha");
                    float torchFlicker = 0.91f + 0.10f * (float)Math.Sin(_elapsedSeconds * 11.2f + po.TileX * 1.7f);
                    // Discreta durante o dia, bem evidente e acolhedora durante a noite!
                    float intensity = Math.Max(isPost ? 0.14f : 0.10f, nightF * (isPost ? 1.05f : 0.95f));
                    float rad = (isPost ? 92f : TorchLightRadius) * torchFlicker;
                    float flameY = isPost ? (cy - 18f) : (cy - 12f);
                    DrawWarmGlowHalo(g, cx, isPost ? (cy - 12f) : (cy - 4f), rad, intensity);

                    // Animated torch flame + subtle rising ember & smoke particles
                    using (Brush flB = new SolidBrush(Color.FromArgb(225, 255, 185, 42)))
                        g.FillEllipse(flB, cx - 4, flameY - (int)(torchFlicker * 3f), 8, 9);
                    for (int sp = 0; sp < 2; sp++)
                    {
                        float ph = (_elapsedSeconds * 1.7f + sp * 0.5f + po.TileX * 0.2f) % 1.0f;
                        float ex = cx + (float)Math.Sin(_elapsedSeconds * 4f + sp * 3f) * 3.5f;
                        float ey = flameY + 2f - ph * 16f;
                        int ea = Math.Max(0, (int)((1f - ph) * 150f));
                        using (Brush eb = new SolidBrush(sp == 0 ? Color.FromArgb(ea, 255, 196, 62) : Color.FromArgb(ea / 2, 200, 200, 210)))
                            g.FillEllipse(eb, ex - 2, ey - 2, sp == 0 ? 3 : 5, sp == 0 ? 3 : 5);
                    }
                }
                else if ((po.ItemId == "item_poste" || po.ItemId == "item_luminaria") && lampsOn && nightF > 0.10f)
                {
                    float rLight = (po.ItemId == "item_poste") ? LampLightRadius : 68f;
                    DrawWarmGlowHalo(g, cx, cy - 6f, rLight * flicker, nightF);
                }
            }

            // 4. Soft Lantern Aura around Player for cozy night exploration
            if (nightF > 0.12f)
                DrawWarmGlowHalo(g, _player.X * ts + ts * 0.5f, _player.Y * ts + ts * 0.25f, 80f, nightF * 0.62f);
        }

        private void DrawSkyStarsMoonAndParticles(Graphics g)
        {
            if (_world.IsInteriorBiome(_world.CurrentBiome) || _world.CurrentBiome == "Mina") return;

            float t = _elapsedSeconds;
            float nightF = _time.GetNightFactor();

            // 1. Twinkling Stars & Crescent Moon at Night
            if (nightF > 0.25f)
            {
                int starAlphaBase = (int)(Math.Min(1f, (nightF - 0.25f) / 0.55f) * 215f);
                for (int i = 0; i < 36; i++)
                {
                    int sx = (i * 197 + 43) % (ViewWidth - 40) + 20;
                    int sy = 50 + ((i * 89 + 17) % 130);
                    float tw = 0.45f + 0.55f * (float)Math.Sin(t * 2.6f + i * 1.3f);
                    int a = Math.Max(15, (int)(starAlphaBase * tw));
                    using (Brush sb = new SolidBrush(Color.FromArgb(a, 245, 250, 255)))
                        g.FillRectangle(sb, sx, sy, (i % 4 == 0) ? 3 : 2, (i % 4 == 0) ? 3 : 2);
                }

                // Glowing Moon with visual Moon Phases tied to Calendar Day (Nova, Crescente, Cheia, Minguante)
                int moonX = ViewWidth - 360;
                int moonY = 26;
                int phase = (_time.Day % 28) / 7; // 0=Crescente, 1=Cheia, 2=Minguante, 3=Nova
                using (Brush mHalo = new SolidBrush(Color.FromArgb((int)(starAlphaBase * 0.28f), 220, 235, 255)))
                using (Brush mDisc = new SolidBrush(Color.FromArgb(starAlphaBase, 248, 244, 212)))
                using (Brush mCut  = new SolidBrush(Color.FromArgb(starAlphaBase, 18, 24, 58)))
                {
                    g.FillEllipse(mHalo, moonX - 10, moonY - 10, 56, 56);
                    g.FillEllipse(mDisc, moonX, moonY, 36, 36);
                    if (phase == 0) g.FillEllipse(mCut, moonX + 10, moonY - 3, 30, 32);      // Crescente
                    else if (phase == 2) g.FillEllipse(mCut, moonX - 6, moonY - 3, 30, 32);  // Minguante
                    else if (phase == 3) g.FillEllipse(mCut, moonX + 2, moonY + 1, 32, 32);  // Nova
                }
            }

            // 2. Rain
            if (_time.Weather == WeatherType.Chuvoso)
            {
                using (Pen rainPen = new Pen(Color.FromArgb(140, 145, 200, 255), 1.5f))
                {
                    for (int i = 0; i < 75; i++)
                    {
                        float rx = ((i * 173 + t * 240f) % (ViewWidth + 80)) - 40;
                        float ry = ((i * 97 + t * 520f) % ViewHeight);
                        g.DrawLine(rainPen, rx, ry, rx - 6, ry + 14);
                    }
                }
            }

            // 3. Seasonal Atmospheric Particles
            if (_time.CurrentSeason == Season.Primavera)
            {
                using (Brush petal = new SolidBrush(Color.FromArgb(185, 255, 178, 205)))
                {
                    for (int i = 0; i < 24; i++)
                    {
                        float px = ((i * 151 + t * 32f + (float)Math.Sin(t + i) * 18f) % ViewWidth);
                        float py = ((i * 83 + t * 24f) % ViewHeight);
                        g.FillEllipse(petal, px, py, 6, 4);
                    }
                }
            }
            else if (_time.CurrentSeason == Season.Verao && nightF > 0.1f)
            {
                for (int i = 0; i < 22; i++)
                {
                    float fx = ((i * 193 + (float)Math.Sin(t * 0.9f + i) * 45f) % ViewWidth);
                    if (fx < 0) fx += ViewWidth;
                    float fy = 80 + ((i * 107 + (float)Math.Cos(t * 1.1f + i * 2) * 35f) % (ViewHeight - 100));
                    int a = (int)((0.4f + 0.6f * Math.Abs(Math.Sin(t * 3.0f + i))) * 220f * nightF);
                    using (Brush ff = new SolidBrush(Color.FromArgb(a, 240, 255, 110)))
                        g.FillEllipse(ff, fx, fy, 5, 5);
                }
            }
            else if (_time.CurrentSeason == Season.Outono)
            {
                Color[] leafCols = { Color.FromArgb(205, 225, 118, 36), Color.FromArgb(205, 195, 68, 32), Color.FromArgb(205, 235, 172, 42) };
                for (int i = 0; i < 28; i++)
                {
                    float lx = ((i * 163 + t * 44f + (float)Math.Sin(t * 1.6f + i) * 24f) % ViewWidth);
                    float ly = ((i * 91 + t * 34f) % ViewHeight);
                    using (Brush lb = new SolidBrush(leafCols[i % leafCols.Length]))
                        g.FillEllipse(lb, lx, ly, 7, 4);
                }
            }
            else if (_time.CurrentSeason == Season.Inverno)
            {
                using (Brush snow = new SolidBrush(Color.FromArgb(210, 240, 248, 255)))
                {
                    for (int i = 0; i < 55; i++)
                    {
                        float sx = ((i * 139 + t * 18f + (float)Math.Sin(t * 1.4f + i) * 16f) % ViewWidth);
                        float sy = ((i * 67 + t * 48f) % ViewHeight);
                        g.FillEllipse(snow, sx, sy, (i % 3 == 0) ? 5 : 3, (i % 3 == 0) ? 5 : 3);
                    }
                }
            }
        }

        private void DrawFloatingTexts(Graphics g)
        {
            using (Font f = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                foreach (FloatingText ft in _floatingTexts)
                {
                    using (Brush b = new SolidBrush(ft.TextColor))
                    {
                        g.DrawString(ft.Text, f, Brushes.Black, ft.X + 1, ft.Y + 1);
                        g.DrawString(ft.Text, f, b, ft.X, ft.Y);
                    }
                }
            }
        }

        private void DrawHUD(Graphics g)
        {
            using (Font titleF = TextScaleManager.CreateScaledFont("Segoe UI", 9.4f, FontStyle.Bold, "hud_title"))
            using (Font subF = TextScaleManager.CreateScaledFont("Segoe UI", 8.2f, FontStyle.Bold, "hud_sub"))
            using (Font barF = TextScaleManager.CreateScaledFont("Segoe UI", 8.0f, FontStyle.Bold, "hud_bar"))
            using (Font slotF = TextScaleManager.CreateScaledFont("Segoe UI", 8.2f, FontStyle.Bold, "hud_slot"))
            {
                // =============================================================
                // 1. PAINEL DE VIDA E TEMPO (com botão discreto para ocultar/mostrar no PC e Android!)
                // =============================================================
                Rectangle sidePanel = GetRightSideHudPanelRect();
                bool hudHidden = (_settings != null && _settings.HideHudPanel);
                if (!hudHidden)
                {
                    string[] shortDays = { "Seg", "Ter", "Qua", "Qui", "Sex", "Sáb", "Dom" };
                    string weekDayShort = shortDays[(Math.Max(1, _time.Day) - 1) % 7];
                    string biomeName = _world.GetBiomeDisplayName() + (_world.CurrentBiome == "Mina" ? " (Andar " + _mining.CurrentFloor + ")" : "");
                    bool isNight = _time.IsNightLightingActive();

                    PixelArtTheme.DrawRightSideHudPanel(
                        g, sidePanel,
                        _time.GetFormattedTime(), weekDayShort, _time.Day,
                        _time.GetSeasonName(), (int)_time.CurrentSeason, _time.Year,
                        (int)_time.Weather, isNight, _time.GetNormalizedHour24(),
                        _player.Health, _player.MaxHealth,
                        _player.Energy, _player.MaxEnergy,
                        _player.Hunger, _player.MaxHunger,
                        _player.Thirst, _player.MaxThirst,
                        _player.Gold, biomeName,
                        _story.Progress.PauBrasilCollectedToday, StoryManager.MaxPauBrasilPerDay,
                        _elapsedSeconds, GetSprite);

                    // Botões de Zoom (- / 1.00x / +) e Painel Único [TAB] alinhados abaixo do Painel Lateral Direito
                    PixelArtTheme.DrawWoodButton(g, GetZoomOutButtonRect(), "-", Color.SaddleBrown, titleF);
                    string zoomLbl = (_settings == null || _settings.ShowZoomIndicator)
                        ? string.Format("{0:0.00}x", _zoom.CurrentZoom)
                        : "1,0x";
                    PixelArtTheme.DrawWoodButton(g, GetZoomResetButtonRect(), zoomLbl, Color.FromArgb(64, 52, 38), barF);
                    PixelArtTheme.DrawWoodButton(g, GetZoomInButtonRect(), "+", Color.SeaGreen, titleF);
                    PixelArtTheme.DrawWoodButton(g, GetMainPanelHudButtonRect(), "TAB",
                        _mainPanel.IsOpen ? Color.DarkGoldenrod : Color.SteelBlue, barF);
#if ANDROID
                    PixelArtTheme.DrawWoodButton(g, CheatConsoleAndGodUI.GetAndroidConsoleHudButtonRect(10, 10), "CMD",
                        Color.FromArgb(62, 74, 58), barF);
#endif
                }
                // Botão discreto para ocultar/exibir Vida e Tempo (sempre acessível no canto superior direito!)
                PixelArtTheme.DrawWoodButton(g, GetHudToggleButtonRect(), hudHidden ? "HUD+" : "—",
                    hudHidden ? Color.SeaGreen : Color.FromArgb(72, 54, 38), slotF);

                // Indicador compacto de Energia Mágica + Botão de Conjuração (somente após aprender magia com Iara!)
                if (_magic.HasAnyUnlockedPower(_story) && !_mainPanel.IsOpen)
                {
                    Rectangle mBtn = GetMagicHudButtonRect();
                    float cd = _magic.GetCooldownRemaining(_magic.SelectedPowerId);
                    float ratio = Math.Max(0f, Math.Min(1f, _magic.MagicEnergy / Math.Max(1f, _magic.MaxMagicEnergy)));
                    Color mCol = cd > 0.01f ? Color.FromArgb(60, 72, 74) : Color.FromArgb(24, 112, 102);
                    using (Brush mBg = new SolidBrush(Color.FromArgb(225, 16, 36, 36)))
                    using (Pen mPen = new Pen(cd > 0.01f ? Color.Gray : Color.Aquamarine, 2f))
                    {
                        g.FillRectangle(mBg, mBtn);
                        g.DrawRectangle(mPen, mBtn);
                    }
                    Image vIc = GetSprite("Magic/icone_vendaval.png");
                    if (vIc != null) g.DrawImage(vIc, new Rectangle(mBtn.X + 6, mBtn.Y + 6, 26, 26));
                    string mLabel = cd > 0.01f
                        ? string.Format("VENDAVAL {0:0.0}s", cd)
#if ANDROID
                        : "MAGIA";
#else
                        : "[G] Vendaval";
#endif
                    g.DrawString(mLabel, barF, cd > 0.01f ? Brushes.Silver : Brushes.LightCyan, mBtn.X + 36, mBtn.Y + 6);

                    Rectangle eBar = new Rectangle(mBtn.X + 36, mBtn.Y + 24, Math.Max(46, mBtn.Width - 44), 10);
                    using (Brush ebBg = new SolidBrush(Color.FromArgb(200, 12, 22, 24)))
                    using (Brush ebFill = new SolidBrush(mCol == Color.FromArgb(60, 72, 74) ? Color.CadetBlue : Color.MediumAquamarine))
                    using (Pen ebPen = new Pen(Color.Teal, 1f))
                    {
                        g.FillRectangle(ebBg, eBar);
                        g.FillRectangle(ebFill, new Rectangle(eBar.X, eBar.Y, (int)(eBar.Width * ratio), eBar.Height));
                        g.DrawRectangle(ebPen, eBar);
                    }
                }

                // Temporary Rounded Vine-and-Leaf Notification Box (top-center, never overlapping right panel!)
                if (_statusToastTimer > 0f && !string.IsNullOrEmpty(_statusBannerText) && !_mainPanel.IsOpen)
                {
                    int tw = Math.Min(Math.Max(260, sidePanel.X - 36), Math.Max(300, (int)g.MeasureString(_statusBannerText, subF).Width + 56));
                    Rectangle toastRect = new Rectangle(Math.Max(14, (sidePanel.X - tw) / 2), 14, tw, 44);
                    AmazonianDialogueBox.DrawVineToastBox(g, toastRect, null, _statusBannerText, null);
                }

                // =============================================================
                // 2. PARTE INFERIOR: BARRA DE FERRAMENTAS (NO ANDROID OCUPA TODA A FAIXA INFERIOR ABAIXO DO VIEWPORT!)
                // =============================================================
#if ANDROID
                Rectangle dock = GetBottomToolbarDockRect();
                using (Brush dockBg = new SolidBrush(Color.FromArgb(245, 36, 24, 16)))
                using (Pen dockTop = new Pen(Color.FromArgb(240, 212, 168, 92), 2.5f))
                {
                    g.FillRectangle(dockBg, dock);
                    g.DrawLine(dockTop, dock.Left, dock.Top, dock.Right, dock.Top);
                }
#endif
                for (int i = 0; i < InventorySystem.HotbarSize; i++)
                {
                    Rectangle sr = GetHotbarSlotRect(i);
                    bool selected = (i == _inventory.SelectedHotbarIndex);
                    PixelArtTheme.DrawSlotFrame(g, sr, selected);

                    InventorySlot sl = _inventory.Slots[i];
                    if (!sl.IsEmpty() && i != _draggingSlotIndex)
                    {
                        ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                        if (def != null)
                        {
                            string iconKey = (sl.ItemId == "item_cantil_couro" && _player.CanteenWater > 0)
                                ? "Furniture/cantil_couro_cheio.png"
                                : def.SpriteKey;
                            Image icon = GetSprite(iconKey);
                            int iconSz = Math.Max(24, sr.Width - 14);
                            if (icon != null)
                                g.DrawImage(icon, new Rectangle(sr.X + (sr.Width - iconSz) / 2, sr.Y + (sr.Height - iconSz) / 2, iconSz, iconSz));
                            if (sl.ItemId == "item_cantil_couro")
                            {
                                string cw = string.Format("{0}/{1}", _player.CanteenWater, PlayerController.MaxCanteenWater);
                                Brush cBrush = _player.CanteenWater >= PlayerController.MaxCanteenWater
                                    ? Brushes.DeepSkyBlue
                                    : (_player.CanteenWater > 0 ? Brushes.LightSkyBlue : Brushes.LightGray);
                                g.DrawString(cw, slotF, Brushes.Black, sr.Right - 24, sr.Bottom - 16);
                                g.DrawString(cw, slotF, cBrush, sr.Right - 25, sr.Bottom - 17);
                            }
                            else if (sl.Quantity > 1)
                            {
                                g.DrawString(sl.Quantity.ToString(), titleF, Brushes.Black, sr.Right - 21, sr.Bottom - 19);
                                g.DrawString(sl.Quantity.ToString(), titleF, Brushes.White, sr.Right - 22, sr.Bottom - 20);
                            }
                            // Barra visual de durabilidade para armas e equipamentos de combate!
                            if (sl.HasDurability())
                            {
                                float ratio = Math.Max(0f, Math.Min(1f, (float)sl.Durability / Math.Max(1, sl.MaxDurability)));
                                int bw = sr.Width - 10;
                                g.FillRectangle(Brushes.Black, sr.X + 5, sr.Bottom - 7, bw, 4);
                                Brush dBrush = ratio > 0.5f ? Brushes.LimeGreen : (ratio > 0.2f ? Brushes.Gold : Brushes.OrangeRed);
                                if (ratio > 0f)
                                    g.FillRectangle(dBrush, sr.X + 5, sr.Bottom - 7, Math.Max(2, (int)(bw * ratio)), 4);
                                else
                                    g.DrawString("X", slotF, Brushes.Red, sr.Right - 14, sr.Y + 2);
                            }
                        }
                    }
                    string keyLbl = (i == 9) ? "0" : (i + 1).ToString();
                    g.DrawString(keyLbl, slotF, selected ? Brushes.Gold : Brushes.Silver, sr.X + 4, sr.Y + 2);
                }
            }
        }

        private AnimalData FindTappedAliveAnimal(float wx, float wy)
        {
            if (_animals == null || (_world.CurrentBiome != "Fazenda" && _world.CurrentBiome != "Floresta"))
                return null;
            AnimalData best = null;
            float bestDist = 1.45f; // Comfortable finger-tap radius around moving animals
            for (int i = 0; i < _animals.Animals.Count; i++)
            {
                AnimalData a = _animals.Animals[i];
                if (a == null || a.HP <= 0) continue;
                float dx = a.X - wx;
                float dy = a.Y - wy;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < bestDist) { bestDist = d; best = a; }
            }
            return best;
        }

        private void ApplySocialOptionChoice(int optIndex)
        {
            if (_activeDialogueNpc == null || _activeSocialNode == null) return;
            SocialReplyOutcome res = _socialDialogue.ChooseOption(_activeDialogueNpc, _activeSocialNode, optIndex, _story, _time, _inventory);
            _activeDialogueText = res.ReplyText;
            _waitingForSocialOption = false;
            if (!string.IsNullOrEmpty(res.DiscoveredHintItemName))
                _statusBannerText = string.Format("Preferência descoberta ({0}): ama {1}!", _activeDialogueNpc.Name, res.DiscoveredHintItemName);
            TriggerSocialReactionFeedback(_activeDialogueNpc, res.ReactionAnim);
            PlaySound("menu_click.wav");
            SaveCurrentGame();
        }

        private void TriggerSocialReactionFeedback(NPCData npc, GiftReactionAnim anim)
        {
            if (npc == null) return;
            switch (anim)
            {
                case GiftReactionAnim.HappySpecial:
                    AddFloatingText("✦ AMOU! ✦", npc.X, npc.Y - 0.8f, Color.Gold);
                    PlaySound("coin_chime.wav");
                    break;
                case GiftReactionAnim.WarmSmile:
                    AddFloatingText("Gostou!", npc.X, npc.Y - 0.7f, Color.LightGreen);
                    PlaySound("coin_chime.wav");
                    break;
                case GiftReactionAnim.NeutralNod:
                    AddFloatingText("Obrigado", npc.X, npc.Y - 0.7f, Color.Wheat);
                    break;
                case GiftReactionAnim.DispleasedShake:
                    AddFloatingText("Não gostou...", npc.X, npc.Y - 0.7f, Color.OrangeRed);
                    break;
            }
        }

        private void HandleSocialDialogueClick(Point pt)
        {
            if (_activeDialogueNpc == null) return;
            Rectangle box = NPCInteractionAndGiftUI.GetDialoguePanelRect(ClientSize.Width, ClientSize.Height);

            if (NPCInteractionAndGiftUI.GetCloseDialogueButtonRect(box).Contains(pt))
            {
                CloseActiveDialogue();
                PlaySound("menu_click.wav");
                return;
            }
            if ((_activeDialogueNpc.OpensShop || _activeDialogueNpc.OpensBlacksmith)
                && NPCInteractionAndGiftUI.GetShopButtonRect(box).Contains(pt))
            {
                NPCData target = _activeDialogueNpc;
                CloseActiveDialogue();
                if (target.OpensBlacksmith) _showForgeModal = true;
                else if (target.OpensShop) _showShopModal = true;
                PlaySound("menu_click.wav");
                return;
            }
            if (NPCInteractionAndGiftUI.GetGiftButtonRect(box).Contains(pt))
            {
                if (_giftSystem.HasAlreadyGiftedToday(_activeDialogueNpc, _story, _time))
                {
                    NPCProfile p = NPCProfileRegistry.GetOrCreateProfile(_activeDialogueNpc);
                    _activeDialogueText = p.AlreadyGiftedTodayLine;
                    _waitingForSocialOption = false;
                    _statusBannerText = _activeDialogueNpc.Name + " já recebeu um presente hoje.";
                    PlaySound("menu_click.wav");
                    return;
                }
                _cachedGiftableSlots = _giftSystem.GetGiftableInventorySlots(_inventory);
                _selectedGiftSlotIndex = _cachedGiftableSlots.Count > 0 ? 0 : -1;
                _showGiftModal = true;
                PlaySound("menu_click.wav");
                return;
            }
            if (_waitingForSocialOption && _activeSocialNode != null && _activeSocialNode.Options != null)
            {
                for (int i = 0; i < Math.Min(3, _activeSocialNode.Options.Length); i++)
                {
                    if (NPCInteractionAndGiftUI.GetOptionButtonRect(box, i).Contains(pt))
                    {
                        ApplySocialOptionChoice(i);
                        return;
                    }
                }
            }
        }

        private void HandleGiftModalClick(Point pt)
        {
            if (_activeDialogueNpc == null) { _showGiftModal = false; return; }
            Rectangle box = NPCInteractionAndGiftUI.GetGiftModalRect(ClientSize.Width, ClientSize.Height);
            if (NPCInteractionAndGiftUI.GetGiftCancelButtonRect(box).Contains(pt) || !box.Contains(pt))
            {
                _showGiftModal = false;
                PlaySound("menu_click.wav");
                return;
            }
            if (_cachedGiftableSlots != null)
            {
                int maxShow = Math.Min(12, _cachedGiftableSlots.Count);
                for (int i = 0; i < maxShow; i++)
                {
                    if (NPCInteractionAndGiftUI.GetGiftItemCellRect(box, i).Contains(pt))
                    {
                        _selectedGiftSlotIndex = i;
                        PlaySound("menu_click.wav");
                        return;
                    }
                }
            }
            if (NPCInteractionAndGiftUI.GetGiftConfirmButtonRect(box).Contains(pt)
                && _cachedGiftableSlots != null && _selectedGiftSlotIndex >= 0 && _selectedGiftSlotIndex < _cachedGiftableSlots.Count)
            {
                string itemId = _cachedGiftableSlots[_selectedGiftSlotIndex].ItemId;
                GiftDeliveryResult res = _giftSystem.GiveGift(_activeDialogueNpc, itemId, _inventory, _story, _time);
                _showGiftModal = false;
                _waitingForSocialOption = false;
                _activeDialogueText = res.ReactionDialogue;
                if (!string.IsNullOrEmpty(res.SummaryBanner)) _statusBannerText = res.SummaryBanner;
                TriggerSocialReactionFeedback(_activeDialogueNpc, res.ReactionAnim);
                SaveCurrentGame();
            }
        }

        private void DrawDialogueBox(Graphics g)
        {
            if (_activeDialogueNpc == null) return;
            if (_showGiftModal)
            {
                NPCInteractionAndGiftUI.DrawGiftSelectionModal(g, ClientSize.Width, ClientSize.Height,
                    _activeDialogueNpc, _cachedGiftableSlots, _selectedGiftSlotIndex, _inventory, GetSprite);
                return;
            }
            if (_activeSocialNode != null && !_activeDialogueNpc.Id.StartsWith("SPIRIT_"))
            {
                bool giftedToday = _giftSystem.HasAlreadyGiftedToday(_activeDialogueNpc, _story, _time);
                NPCInteractionAndGiftUI.DrawConversationPanel(g, ClientSize.Width, ClientSize.Height,
                    _activeDialogueNpc, _activeSocialNode, _activeDialogueText, _waitingForSocialOption, giftedToday, GetSprite);
                return;
            }
#if ANDROID
            int boxH = Math.Min(380, Math.Max(250, (int)(ClientSize.Height * 0.40f * TextScaleManager.GetBoxHeightScaleFactor())));
            int padX = Math.Max(24, Math.Max(_safeLeft, _safeRight) + 16);
            int boxY = Math.Max(_safeTop + 12, ClientSize.Height - _safeBottom - boxH - 18);
            Rectangle box = new Rectangle(padX, boxY, Math.Max(320, ClientSize.Width - padX * 2), boxH);
#else
            int pcBoxH = Math.Min(230, (int)Math.Round(144 * TextScaleManager.GetBoxHeightScaleFactor()));
            Rectangle box = new Rectangle(90, ClientSize.Height - pcBoxH - 95, ClientSize.Width - 180, pcBoxH);
#endif
            Image port = GetSprite(_activeDialogueNpc.PortraitPath) ?? GetSprite(_activeDialogueNpc.SpritePath);
            // Não exibir corações automaticamente ao conversar — amizade é consultada na tela de Relações.
            string subtitle = _activeDialogueNpc.Title ?? "";
            AmazonianDialogueBox.DrawDialogue(
                g, box,
                _activeDialogueNpc.Name,
                subtitle,
                _activeDialogueText,
                port,
                _elapsedSeconds,
                GetSprite);
        }

        private void DrawCampfireModal(Graphics g)
        {
            if (_activeCampfireModal == null) return;
            PlacedObject cf = _activeCampfireModal;
                int w = 480, h = 360;
                int mx = (ClientSize.Width - w) / 2;
                int my = (ClientSize.Height - h) / 2;
                Rectangle box = new Rectangle(mx, my, w, h);

                using (Font titleF = new Font("Segoe UI", 12.5f, FontStyle.Bold))
                using (Font bodyF = new Font("Segoe UI", 9.0f, FontStyle.Bold))
                using (Font smallF = new Font("Segoe UI", 8.2f, FontStyle.Regular))
                using (Brush barBg = new SolidBrush(Color.FromArgb(45, 32, 24)))
                using (Brush barFill = new SolidBrush(cf.IsCookedReady ? Color.Goldenrod : Color.OrangeRed))
                {
                    PixelArtTheme.DrawWoodPanel(g, box);
                    g.DrawString("FOGUEIRA DE ACAMPAMENTO & CARVÃO VEGETAL", titleF, Brushes.Gold, mx + 18, my + 14);
                    g.FillRectangle(Brushes.Crimson, mx + w - 44, my + 12, 30, 26);
                    g.DrawString("X", bodyF, Brushes.White, mx + w - 34, my + 15);

                    string burnInfo = cf.IsPermanentWorldCampfire ? "Permanente" : string.Format("{0:0.0}h restantes", Math.Max(0f, cf.RemainingBurnHours));
                    string fireState = cf.IsLit
                        ? string.Format("Status: ACESA ({0}) | Madeira p/ carvão: {1}", burnInfo, cf.CharcoalWoodQueued)
                        : string.Format("Status: APAGADA (Use 1 Sílex p/ acender) | Carvão pronto: {0}", cf.CharcoalReadyCount);
                    g.DrawString(fireState, bodyF, cf.IsLit ? Brushes.Orange : Brushes.LightGray, mx + 20, my + 46);

                    int rawCount = _inventory.GetItemCount("carne");
                    int woodCount = _inventory.GetItemCount("madeira");
                    int flintCount = _inventory.GetItemCount("silex");
                    g.DrawString(string.Format("Mochila — Carne: {0}x | Madeira: {1}x | Sílex: {2}x | Carvão pronto: {3}x",
                        rawCount, woodCount, flintCount, cf.CharcoalReadyCount), smallF, Brushes.Bisque, mx + 20, my + 70);

                    // Progress Bar
                    Rectangle bar = new Rectangle(mx + 20, my + 96, w - 40, 26);
                    g.FillRectangle(barBg, bar);
                    float pct = cf.IsCookedReady ? 1f : (string.IsNullOrEmpty(cf.CookingInputItemId) ? 0f : Math.Min(1f, cf.CookingProgressSeconds / Math.Max(0.5f, cf.CookingDurationSeconds)));
                    if (pct > 0f)
                        g.FillRectangle(barFill, bar.X + 2, bar.Y + 2, (int)((bar.Width - 4) * pct), bar.Height - 4);
                    g.DrawRectangle(Pens.SandyBrown, bar);

                    string barText = cf.IsCookedReady
                        ? "CARNE ASSADA PRONTA! Clique para retirar"
                        : (!string.IsNullOrEmpty(cf.CookingInputItemId)
                            ? string.Format("Assando Carne... {0}%", (int)(pct * 100))
                            : (cf.CharcoalWoodQueued > 0 && cf.IsLit ? "Queimando madeira -> Carvão Vegetal..." : "Vazio — Insira Carne ou Madeira"));
                    g.DrawString(barText, bodyF, Brushes.White, bar.X + 10, bar.Y + 4);

                    // Action Buttons (3 rows x 2 cols)
                    Rectangle btnInsert = new Rectangle(mx + 20, my + 136, 210, 38);
                    Rectangle btnTake = new Rectangle(mx + 250, my + 136, 210, 38);
                    Rectangle btnAddWood = new Rectangle(mx + 20, my + 184, 210, 38);
                    Rectangle btnTakeCoal = new Rectangle(mx + 250, my + 184, 210, 38);
                    Rectangle btnCancel = new Rectangle(mx + 20, my + 232, 210, 38);
                    Rectangle btnToggle = new Rectangle(mx + 250, my + 232, 210, 38);

                    g.FillRectangle(Brushes.SaddleBrown, btnInsert); g.DrawRectangle(Pens.Gold, btnInsert);
                    g.DrawString("Colocar Carne Crua", bodyF, Brushes.White, btnInsert.X + 34, btnInsert.Y + 10);

                    g.FillRectangle(cf.IsCookedReady ? Brushes.SeaGreen : Brushes.DimGray, btnTake); g.DrawRectangle(Pens.Gold, btnTake);
                    g.DrawString("Retirar Carne Assada", bodyF, Brushes.White, btnTake.X + 32, btnTake.Y + 10);

                    g.FillRectangle(Brushes.Peru, btnAddWood); g.DrawRectangle(Pens.Gold, btnAddWood);
                    g.DrawString("+1 Madeira (Carvão)", bodyF, Brushes.White, btnAddWood.X + 32, btnAddWood.Y + 10);

                    g.FillRectangle(cf.CharcoalReadyCount > 0 ? Brushes.SteelBlue : Brushes.DimGray, btnTakeCoal); g.DrawRectangle(Pens.Gold, btnTakeCoal);
                    g.DrawString("Recolher Carvão (" + cf.CharcoalReadyCount + ")", bodyF, Brushes.White, btnTakeCoal.X + 32, btnTakeCoal.Y + 10);

                    g.FillRectangle(Brushes.DarkSlateGray, btnCancel); g.DrawRectangle(Pens.Silver, btnCancel);
                    g.DrawString("Cancelar Carne", bodyF, Brushes.White, btnCancel.X + 48, btnCancel.Y + 10);

                    g.FillRectangle(cf.IsLit ? Brushes.Firebrick : Brushes.DarkGoldenrod, btnToggle); g.DrawRectangle(Pens.Gold, btnToggle);
                    g.DrawString(cf.IsLit ? "Apagar Fogueira" : "Acender (1 Sílex)", bodyF, Brushes.White, btnToggle.X + 42, btnToggle.Y + 10);

                    g.DrawString("Fogueiras construídas duram 1 dia e deixam Carvão Vegetal ao apagar!", smallF, Brushes.LightGoldenrodYellow, mx + 20, my + 286);
                }
            }

        private void HandleCampfireModalClick(Point p)
        {
            if (_activeCampfireModal == null) return;
            PlacedObject cf = _activeCampfireModal;
            int w = 480, h = 360;
            int mx = (ClientSize.Width - w) / 2;
            int my = (ClientSize.Height - h) / 2;

            Rectangle closeBtn = new Rectangle(mx + w - 44, my + 12, 30, 26);
            Rectangle btnInsert = new Rectangle(mx + 20, my + 136, 210, 38);
            Rectangle btnTake = new Rectangle(mx + 250, my + 136, 210, 38);
            Rectangle btnAddWood = new Rectangle(mx + 20, my + 184, 210, 38);
            Rectangle btnTakeCoal = new Rectangle(mx + 250, my + 184, 210, 38);
            Rectangle btnCancel = new Rectangle(mx + 20, my + 232, 210, 38);
            Rectangle btnToggle = new Rectangle(mx + 250, my + 232, 210, 38);

            if (closeBtn.Contains(p) || !new Rectangle(mx, my, w, h).Contains(p))
            {
                _activeCampfireModal = null;
                PlaySound("menu_click.wav");
                return;
            }
            string msg;
            if (btnInsert.Contains(p))
            {
                if (_placed.TryInsertCampfireMeat(cf, _inventory, "carne", out msg))
                {
                    _quests.RecordCampfireAction("cooked");
                    EvaluateQuestsAndSave();
                }
                _statusBannerText = msg;
                PlaySound("menu_click.wav");
            }
            else if (btnTake.Contains(p))
            {
                if (_placed.TryTakeCampfireOutput(cf, _inventory, out msg))
                {
                    AddFloatingText("+1 Carne Assada!", cf.TileX, cf.TileY, Color.Gold);
                    _quests.RecordCampfireAction("collected");
                    EvaluateQuestsAndSave();
                }
                _statusBannerText = msg;
                PlaySound("menu_click.wav");
            }
            else if (btnAddWood.Contains(p))
            {
                _placed.TryAddWoodForCharcoal(cf, _inventory, out msg);
                _statusBannerText = msg;
                EvaluateQuestsAndSave();
                PlaySound("menu_click.wav");
            }
            else if (btnTakeCoal.Contains(p))
            {
                if (_placed.TryCollectCharcoal(cf, _inventory, out msg))
                {
                    AddFloatingText("+Carvão Vegetal!", cf.TileX, cf.TileY, Color.LightGray);
                    EvaluateQuestsAndSave();
                }
                _statusBannerText = msg;
                PlaySound("menu_click.wav");
            }
            else if (btnCancel.Contains(p))
            {
                _placed.CancelCampfireCooking(cf, _inventory, out msg);
                _statusBannerText = msg;
                PlaySound("menu_click.wav");
            }
            else if (btnToggle.Contains(p))
            {
                if (cf.IsLit)
                    _placed.ExtinguishManually(cf, out msg);
                else
                    _placed.TryLightWithFlint(cf, _inventory, out msg);
                _quests.RecordCampfireAction("lit");
                EvaluateQuestsAndSave();
                _statusBannerText = msg;
                PlaySound("menu_click.wav");
            }
        }

        private void DrawBarrelModal(Graphics g)
        {
            if (_activeBarrelModal == null) return;
            PlacedObject b = _activeBarrelModal;
            int w = 560, h = 420;
            int mx = (ClientSize.Width - w) / 2;
            int my = (ClientSize.Height - h) / 2;
            PixelArtTheme.DrawWoodPanel(g, new Rectangle(mx, my, w, h));

            using (Font tf = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (Font bf = new Font("Segoe UI", 9.0f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            {
                g.DrawString("BARRIL ARTESANAL — SUCOS & VINHOS (5 DIAS • VALOR 5x)", tf, Brushes.Gold, mx + 16, my + 12);
                PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + w - 44, my + 10, 30, 26), "X", Color.Crimson, bf);

                int today = GetCurrentTotalDay();
                if (BarrelFermentationSystem.IsBarrelBusy(b))
                {
                    int rem = BarrelFermentationSystem.GetDaysRemaining(b, today);
                    bool ready = (rem == 0);
                    ItemDefinition outDef = _inventory.GetItemDef(b.FermentOutputItemId);
                    Image outSpr = outDef != null ? GetSprite(outDef.SpriteKey) : null;
                    if (outSpr != null) g.DrawImage(outSpr, new Rectangle(mx + 24, my + 62, 64, 64));
                    g.DrawString("Produto: " + (outDef != null ? outDef.Name : b.FermentOutputItemId), tf, Brushes.White, mx + 102, my + 66);
                    g.DrawString(ready
                        ? "STATUS: PRONTO PARA RETIRADA! (Valor: " + (outDef != null ? outDef.SellPrice : 0) + " Ouro)"
                        : string.Format("STATUS: Fermentando... Faltam {0} de {1} dias de jogo.", rem, Math.Max(1, b.FermentDurationDays)),
                        bf, ready ? Brushes.LightGreen : Brushes.Orange, mx + 102, my + 96);

                    PixelArtTheme.DrawWoodButton(g, new Rectangle(mx + 24, my + 150, w - 48, 44),
                        ready ? "RETIRAR PRODUTO PRONTO PARA A MOCHILA" : "AGUARDANDO CONCLUSÃO (5 DIAS)",
                        ready ? Color.SeaGreen : Color.DimGray, bf);
                }
                else
                {
                    g.DrawString("Escolha uma receita abaixo para iniciar a fermentação de 5 dias:", sf, Brushes.Wheat, mx + 18, my + 44);
                    for (int i = 0; i < BarrelFermentationSystem.Recipes.Count && i < 7; i++)
                    {
                        BarrelRecipeDef rec = BarrelFermentationSystem.Recipes[i];
                        int ry = my + 68 + i * 46;
                        int have = _inventory.GetItemCount(rec.IngredientItemId);
                        bool can = have >= rec.IngredientQty;
                        ItemDefinition oDef = _inventory.GetItemDef(rec.OutputItemId);
                        ItemDefinition iDef = _inventory.GetItemDef(rec.IngredientItemId);
                        Rectangle row = new Rectangle(mx + 16, ry, w - 32, 42);
                        using (Brush rb = new SolidBrush(Color.FromArgb(200, 32, 22, 16)))
                        {
                            g.FillRectangle(rb, row);
                            g.DrawRectangle(can ? Pens.Gold : Pens.DimGray, row);
                        }
                        Image spr = oDef != null ? GetSprite(oDef.SpriteKey) : null;
                        if (spr != null) g.DrawImage(spr, new Rectangle(row.X + 6, row.Y + 5, 32, 32));
                        g.DrawString(string.Format("{0} ({1} Ouro)", rec.OutputName, rec.OutputSellPrice), bf, can ? Brushes.Gold : Brushes.Silver, row.X + 44, row.Y + 4);
                        g.DrawString(string.Format("Requer: {0}x {1} (Você tem: {2}) • 5 dias", rec.IngredientQty, iDef != null ? iDef.Name : rec.IngredientItemId, have),
                            sf, can ? Brushes.LightGreen : Brushes.Salmon, row.X + 44, row.Y + 22);
                        PixelArtTheme.DrawWoodButton(g, new Rectangle(row.Right - 108, row.Y + 6, 100, 30), "INICIAR", can ? Color.SeaGreen : Color.DimGray, sf);
                    }
                }
            }
        }

        private void HandleBarrelModalClick(Point p)
        {
            if (_activeBarrelModal == null) return;
            PlacedObject b = _activeBarrelModal;
            int w = 560, h = 420;
            int mx = (ClientSize.Width - w) / 2;
            int my = (ClientSize.Height - h) / 2;

            if (new Rectangle(mx + w - 44, my + 10, 30, 26).Contains(p) || !new Rectangle(mx, my, w, h).Contains(p))
            {
                _activeBarrelModal = null;
                PlaySound("menu_click.wav");
                return;
            }

            int today = GetCurrentTotalDay();
            string msg;
            if (BarrelFermentationSystem.IsBarrelBusy(b))
            {
                if (new Rectangle(mx + 24, my + 150, w - 48, 44).Contains(p))
                {
                    string outId;
                    if (BarrelFermentationSystem.TryCollectFermentedProduct(b, _inventory, today, out outId, out msg))
                    {
                        AwardXP(SkillType.Artesanato, 55, "Concluir fermentação artesanal no barril");
                        AddFloatingText("Produto Retirado!", b.TileX, b.TileY, Color.Gold);
                        PlaySound("coin_chime.wav");
                        SaveCurrentGame();
                    }
                    else PlaySound("menu_click.wav");
                    _statusBannerText = msg;
                }
                return;
            }

            for (int i = 0; i < BarrelFermentationSystem.Recipes.Count && i < 7; i++)
            {
                int ry = my + 68 + i * 46;
                Rectangle btn = new Rectangle(mx + 16 + (w - 32) - 108, ry + 6, 100, 30);
                if (btn.Contains(p))
                {
                    if (BarrelFermentationSystem.TryStartFermentation(b, BarrelFermentationSystem.Recipes[i], _inventory, today, out msg))
                    {
                        PlaySound("water_splash.wav");
                        AddFloatingText("Fermentação Iniciada (5d)!", b.TileX, b.TileY, Color.LightCyan);
                        SaveCurrentGame();
                    }
                    else PlaySound("menu_click.wav");
                    _statusBannerText = msg;
                    return;
                }
            }
        }

        private static readonly string[] FishingShopStockIds =
        {
            "tool_vara_pesca", "isca_natural", "isca_especial", "anzol_reforcado", "item_cantil_couro", "item_cesto"
        };

        private static readonly int[] FishingShopStockPrices =
        {
            120, 15, 45, 90, 85, 40
        };

        private void DrawFishingShopModal(Graphics g)
        {
            int mw = 640, mh = 490;
            int mx = (ClientSize.Width - mw) / 2;
            int my = (ClientSize.Height - mh) / 2;
            Rectangle box = new Rectangle(mx, my, mw, mh);

            using (Brush rowBg = new SolidBrush(Color.FromArgb(185, 34, 46, 58)))
            using (Font titleF = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font itemF = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font subF = new Font("Segoe UI", 8.2f, FontStyle.Regular))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString("🎣 LOJA DE PESCA DA PRAIA — ATENDIMENTO DO PESCADOR MATEUS", titleF, Brushes.Gold, mx + 20, my + 16);
                g.FillRectangle(Brushes.Crimson, mx + mw - 50, my + 12, 36, 30);
                g.DrawString("X", itemF, Brushes.White, mx + mw - 38, my + 17);

                g.DrawString("Seu Ouro: " + _player.Gold + " G  |  Compre varas, iscas, anzóis e venda peixes comuns e raros!", subF, Brushes.LightCyan, mx + 22, my + 46);

                for (int i = 0; i < FishingShopStockIds.Length; i++)
                {
                    ItemDefinition def = _inventory.GetItemDef(FishingShopStockIds[i]);
                    if (def == null) continue;
                    int price = FishingShopStockPrices[i];
                    int ry = my + 74 + i * 54;
                    g.FillRectangle(rowBg, mx + 20, ry, mw - 40, 46);
                    Image ic = GetSprite(def.SpriteKey);
                    if (ic != null) g.DrawImage(ic, new Rectangle(mx + 28, ry + 7, 32, 32));
                    g.DrawString(def.Name, itemF, Brushes.White, mx + 70, ry + 5);
                    g.DrawString(def.Description, subF, Brushes.Wheat, mx + 70, ry + 24);

                    Rectangle buyBtn = new Rectangle(mx + mw - 160, ry + 4, 132, 38);
                    g.FillRectangle(_player.Gold >= price ? Brushes.SeaGreen : Brushes.DimGray, buyBtn);
                    g.DrawRectangle(Pens.Gold, buyBtn);
                    g.DrawString("Comprar (" + price + "G)", itemF, Brushes.White, buyBtn.X + 10, buyBtn.Y + 10);
                }

                Rectangle sellBtn = new Rectangle(mx + 26, my + mh - 68, mw - 52, 46);
                g.FillRectangle(Brushes.DarkGoldenrod, sellBtn);
                g.DrawRectangle(Pens.Gold, sellBtn);
                g.DrawString("🐟 VENDER TODOS OS PEIXES (COMUNS/RAROS), CONCHAS E ITENS DE PESCA", itemF, Brushes.White, sellBtn.X + 34, sellBtn.Y + 13);
            }
        }

        private void HandleFishingShopClick(Point pt)
        {
            int mw = 640, mh = 490;
            int mx = (ClientSize.Width - mw) / 2;
            int my = (ClientSize.Height - mh) / 2;

            if (new Rectangle(mx + mw - 50, my + 12, 36, 30).Contains(pt) || !new Rectangle(mx, my, mw, mh).Contains(pt))
            {
                _showFishingShopModal = false;
                PlaySound("menu_click.wav");
                return;
            }

            for (int i = 0; i < FishingShopStockIds.Length; i++)
            {
                int ry = my + 74 + i * 54;
                Rectangle buyBtn = new Rectangle(mx + mw - 160, ry + 4, 132, 38);
                if (buyBtn.Contains(pt))
                {
                    string itemId = FishingShopStockIds[i];
                    int price = FishingShopStockPrices[i];
                    ItemDefinition def = _inventory.GetItemDef(itemId);
                    if (def == null) return;
                    if (_player.Gold < price)
                    {
                        _statusBannerText = "Ouro insuficiente para comprar " + def.Name + " (" + price + "G)!";
                        return;
                    }
                    if (!_inventory.CanFitItem(itemId, 1))
                    {
                        _statusBannerText = "Mochila cheia (20/20)! Libere espaço antes de comprar " + def.Name + ".";
                        return;
                    }
                    _player.Gold -= price;
                    _inventory.AddItem(itemId, 1);
                    PlaySound("coin_chime.wav");
                    _statusBannerText = "Comprado na Loja de Pesca: 1x " + def.Name + " (-" + price + "G)!";
                    return;
                }
            }

            Rectangle sellBtn = new Rectangle(mx + 26, my + mh - 68, mw - 52, 46);
            if (sellBtn.Contains(pt))
            {
                int earned = 0, soldCount = 0;
                for (int i = 0; i < InventorySystem.TotalSlots; i++)
                {
                    InventorySlot sl = _inventory.Slots[i];
                    if (sl.IsEmpty()) continue;
                    ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                    bool isFishOrFishingLoot = def != null && def.SellPrice > 0 &&
                        (def.Category == ItemCategory.Fish || def.Id == "concha" ||
                         def.Id == "isca_natural" || def.Id == "isca_especial" || def.Id == "anzol_reforcado");
                    if (isFishOrFishingLoot)
                    {
                        earned += def.SellPrice * sl.Quantity;
                        soldCount += sl.Quantity;
                        sl.Clear();
                    }
                }
                if (earned > 0)
                {
                    _player.Gold += earned;
                    PlaySound("coin_chime.wav");
                    _statusBannerText = string.Format("Loja de Pesca: vendeu {0} item(ns) por +{1} Ouro!", soldCount, earned);
                }
                else
                {
                    _statusBannerText = "Você não possui peixes, conchas ou itens de pesca vendáveis na mochila.";
                }
            }
        }

        private void DrawShopModal(Graphics g)
        {
            int mx = (ClientSize.Width - 620) / 2;
            int my = (ClientSize.Height - 440) / 2;
            Rectangle box = new Rectangle(mx, my, 620, 430);
            using (Brush bg = new SolidBrush(Color.FromArgb(248, 28, 34, 46)))
            using (Brush rowBg = new SolidBrush(Color.FromArgb(44, 52, 68)))
            using (Pen border = new Pen(Color.Gold, 3f))
            using (Font titleF = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font itemF = new Font("Segoe UI", 10f, FontStyle.Bold))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                List<string> catalog = GetCurrentShopCatalogIds();
                int perPage = 5;
                int maxPage = Math.Max(0, (catalog.Count - 1) / perPage);
                if (_shopPage > maxPage) _shopPage = maxPage;

                g.DrawString(string.Format("ARMAZÉM — Sementes de {0} ({1}/{2})", _time.GetSeasonName(), _shopPage + 1, maxPage + 1), titleF, Brushes.Gold, mx + 20, my + 16);
                g.FillRectangle(Brushes.Crimson, mx + 570, my + 12, 36, 30);
                g.DrawString("X", itemF, Brushes.White, mx + 582, my + 17);

                int start = _shopPage * perPage;
                for (int i = 0; i < perPage && start + i < catalog.Count; i++)
                {
                    ItemDefinition def = _inventory.GetItemDef(catalog[start + i]);
                    if (def == null) continue;
                    int ry = my + 68 + i * 52;
                    g.FillRectangle(rowBg, mx + 20, ry, 580, 44);
                    Image ic = GetSprite(def.SpriteKey);
                    if (ic != null) g.DrawImage(ic, new Rectangle(mx + 28, ry + 6, 32, 32));
                    g.DrawString(def.Name, itemF, Brushes.White, mx + 70, ry + 12);

                    Rectangle buyBtn = new Rectangle(mx + 460, ry + 3, 130, 38);
                    g.FillRectangle(Brushes.SeaGreen, buyBtn);
                    g.DrawString("Comprar (" + def.BuyPrice + "G)", itemF, Brushes.White, buyBtn.X + 10, buyBtn.Y + 10);
                }

                // Paginação
                g.FillRectangle(_shopPage > 0 ? Brushes.SteelBlue : Brushes.DimGray, mx + 20, my + 340, 120, 30);
                g.DrawString("< Anterior", itemF, Brushes.White, mx + 38, my + 346);
                g.FillRectangle(_shopPage < maxPage ? Brushes.SteelBlue : Brushes.DimGray, mx + 480, my + 340, 120, 30);
                g.DrawString("Próxima >", itemF, Brushes.White, mx + 502, my + 346);

                Rectangle sellBtn = new Rectangle(mx + 30, my + 378, 560, 40);
                g.FillRectangle(Brushes.DarkGoldenrod, sellBtn);
                g.DrawRectangle(Pens.Gold, sellBtn);
                g.DrawString("VENDER TODAS AS COLHEITAS, PEIXES E CONCHAS DA MOCHILA", itemF, Brushes.White, sellBtn.X + 75, sellBtn.Y + 10);
            }
        }

        private void DrawForgeModal(Graphics g)
        {
            int mx = (ClientSize.Width - 620) / 2;
            int my = (ClientSize.Height - 400) / 2;
            Rectangle box = new Rectangle(mx, my, 620, 370);
            using (Brush bg = new SolidBrush(Color.FromArgb(248, 36, 26, 28)))
            using (Brush rowBg = new SolidBrush(Color.FromArgb(52, 42, 46)))
            using (Pen border = new Pen(Color.OrangeRed, 3f))
            using (Font titleF = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font itemF = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString("⚒️ FORJA DO FERREIRO BASTIÃO — APRIMORAR FERRAMENTAS", titleF, Brushes.Orange, mx + 20, my + 16);
                g.FillRectangle(Brushes.Crimson, mx + 570, my + 12, 36, 30);
                g.DrawString("X", itemF, Brushes.White, mx + 582, my + 17);

                for (int i = 0; i < 4; i++)
                {
                    InventorySlot sl = _inventory.Slots[i];
                    ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                    if (def == null) continue;

                    int ry = my + 80 + i * 64;
                    g.FillRectangle(rowBg, mx + 20, ry, 580, 52);
                    Image ic = GetSprite(def.SpriteKey);
                    if (ic != null) g.DrawImage(ic, new Rectangle(mx + 28, ry + 10, 32, 32));

                    string curName = def.Name + " " + _inventory.GetToolTierName(sl.ToolLevel);
                    g.DrawString(curName, itemF, Brushes.White, mx + 70, ry + 16);

                    Rectangle btn = new Rectangle(mx + 430, ry + 4, 160, 44);
                    if (sl.ToolLevel < 4)
                    {
                        int next = sl.ToolLevel + 1;
                        int cost = next == 2 ? 150 : (next == 3 ? 350 : 750);
                        string ore = next == 2 ? "5 Cobre" : (next == 3 ? "5 Ferro" : "5 Ouro");
                        g.FillRectangle(Brushes.Firebrick, btn);
                        g.DrawString("Forjar: " + cost + "G + " + ore, itemF, Brushes.White, btn.X + 8, btn.Y + 13);
                    }
                    else
                    {
                        g.FillRectangle(Brushes.DimGray, btn);
                        g.DrawString("Nível Máximo (Ouro)", itemF, Brushes.Gold, btn.X + 14, btn.Y + 13);
                    }
                }
            }
        }

        private void DrawInventoryModal(Graphics g)
        {
            int mx = (ClientSize.Width - 580) / 2;
            int my = (ClientSize.Height - 440) / 2;
            Rectangle box = new Rectangle(mx, my, 580, 440);
            using (Brush slotBg = new SolidBrush(Color.FromArgb(44, 50, 66)))
            using (Font f = TextScaleManager.CreateScaledFont("Segoe UI", 11.2f, FontStyle.Bold, "inv_title"))
            using (Font sf = TextScaleManager.CreateScaledFont("Segoe UI", 8.6f, FontStyle.Bold, "inv_item"))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString(string.Format("🎒 MOCHILA ({0}/{1} ESPAÇOS) — {2} ({3} Ouro)",
                    _inventory.GetUsedSlotCount(), InventorySystem.TotalSlots, _player.Name, _player.Gold),
                    f, Brushes.Gold, mx + 20, my + 16);

                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 310, my + 14, 95, 28), "TODOS", !_inventoryFishFilter ? Color.SeaGreen : Color.DimGray, sf);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 415, my + 14, 105, 28), "PEIXES", _inventoryFishFilter ? Color.SteelBlue : Color.DimGray, sf);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 530, my + 12, 34, 28), "X", Color.Crimson, sf);

                if (_inventoryFishFilter)
                {
                    List<InventorySlot> fishSlots = _fishInventory.GetFishSlots(_inventory);
                    if (fishSlots.Count == 0)
                    {
                        g.DrawString("Nenhum peixe na mochila ainda. Use a Vara de Pesca na água!", f, Brushes.Silver, mx + 30, my + 140);
                    }
                    else
                    {
                        for (int i = 0; i < fishSlots.Count && i < 4; i++)
                        {
                            InventorySlot sl = fishSlots[i];
                            ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                            FishSpeciesDef fDef = FishDatabase.GetById(sl.ItemId);
                            int ry = my + 68 + i * 56;
                            g.FillRectangle(slotBg, mx + 22, ry, 536, 48);
                            Image ic = GetSprite(def.SpriteKey);
                            if (ic != null) g.DrawImage(ic, new Rectangle(mx + 30, ry + 8, 32, 32));
                            float wkg = _fishInventory.LastCaughtWeightKg.ContainsKey(sl.ItemId) ? _fishInventory.LastCaughtWeightKg[sl.ItemId] : (fDef != null ? fDef.MinWeightKg : 1f);
                            g.DrawString(string.Format("{0} x{1}  |  {2:F2} kg  |  Venda: {3}G", def.Name, sl.Quantity, wkg, def.SellPrice),
                                sf, Brushes.Gold, mx + 72, ry + 6);
                            g.DrawString(def.Description, sf, Brushes.LightGray, mx + 72, ry + 26);
                        }
                    }
                }
                else
                {
                    // Organized 5x4 Grid of the 20 Backpack Slots!
                    int hoverDropSlot = (_draggingSlotIndex >= 0) ? GetSlotIndexAtScreenPoint(_dragMousePos) : -1;
                    for (int i = 0; i < InventorySystem.TotalSlots; i++)
                    {
                        Rectangle sr = GetBackpackModalSlotRect(i);
                        PixelArtTheme.DrawSlotFrame(g, sr, i == _inventory.SelectedHotbarIndex);
                        if (i == hoverDropSlot && i != _draggingSlotIndex)
                        {
                            using (Brush hb = new SolidBrush(Color.FromArgb(90, 255, 224, 96)))
                            using (Pen hp = new Pen(Color.Gold, 3f))
                            {
                                g.FillRectangle(hb, sr);
                                g.DrawRectangle(hp, sr);
                            }
                        }
                        g.DrawString((i < 10 ? "[" + (i == 9 ? "0" : (i + 1).ToString()) + "]" : "#" + (i + 1)), sf, Brushes.Silver, sr.X + 5, sr.Y + 3);

                        InventorySlot sl = _inventory.Slots[i];
                        if (!sl.IsEmpty() && i != _draggingSlotIndex)
                        {
                            ItemDefinition def = _inventory.GetItemDef(sl.ItemId);
                            if (def != null)
                            {
                                Image ic = GetSprite(def.SpriteKey);
                                if (ic != null) g.DrawImage(ic, new Rectangle(sr.X + 22, sr.Y + 14, 42, 42));
                                if (sl.Quantity > 1)
                                    g.DrawString("x" + sl.Quantity, f, Brushes.White, sr.Right - 36, sr.Bottom - 22);
                            }
                        }
                    }
                }
                g.DrawString("Arraste itens com o mouse entre os 20 slots para mover, empilhar (máx 99) ou trocar de lugar.", sf, Brushes.Khaki, mx + 24, box.Bottom - 44);
                g.DrawString("Pressione [I] ou [ESC] para fechar. [C] Crafting  |  [N] Profissões  |  [B] Construção Modular.", sf, Brushes.Silver, mx + 24, box.Bottom - 24);
            }
        }

        private void DrawDraggedItemAndStarterPopup(Graphics g)
        {
            if (_starterToolsPopupTimer > 0f && _recentDeliveredItems.Count > 0)
            {
                int count = Math.Min(6, _recentDeliveredItems.Count);
                int pw = Math.Max(420, 48 + count * 124);
                int ph = 136;
                int px = (ClientSize.Width - pw) / 2;
                int py = 92;
                PixelArtTheme.DrawWoodPanel(g, new Rectangle(px, py, pw, ph));
                using (Font tf = new Font("Segoe UI", 11f, FontStyle.Bold))
                using (Font sf = new Font("Segoe UI", 8.2f, FontStyle.Bold))
                {
                    g.DrawString(string.Format("🎁 EQUIPAMENTO RECEBIDO DE {0}!", (_recentDeliveredNpcName ?? "MORADOR").ToUpperInvariant()), tf, Brushes.Gold, px + 18, py + 12);
                    for (int i = 0; i < count; i++)
                    {
                        string tId = _recentDeliveredItems[i];
                        ItemDefinition def = _inventory.GetItemDef(tId);
                        int ix = px + 24 + i * 124;
                        int iy = py + 44;
                        Rectangle card = new Rectangle(ix, iy, 116, 76);
                        PixelArtTheme.DrawSlotFrame(g, card, true);
                        Image ic = def != null ? GetSprite(def.SpriteKey) : null;
                        if (ic != null) g.DrawImage(ic, ix + 38, iy + 8, 36, 36);
                        string lbl = (tId == "item_flecha") ? "20x Flechas" : (def != null ? def.Name : tId);
                        g.DrawString(lbl, sf, Brushes.White, ix + 6, iy + 50);
                    }
                }
            }

            InventorySlot dragSlot = null;
            if (_draggingSlotIndex >= 0)
            {
                if (_dragSourceKind == 1 && _draggingSlotIndex < InventorySystem.TotalSlots)
                    dragSlot = _inventory.Slots[_draggingSlotIndex];
                else if (_dragSourceKind == 2 && _activeContainerModal != null && _draggingSlotIndex < _activeContainerModal.ContainerSlots.Count)
                    dragSlot = _activeContainerModal.ContainerSlots[_draggingSlotIndex];
                else if (_dragSourceKind == 3 && _draggingSlotIndex < ShippingBinSystem.BinSlotCount)
                    dragSlot = _shipping.Slots[_draggingSlotIndex];
            }
            if (dragSlot != null && !dragSlot.IsEmpty())
            {
                ItemDefinition def = _inventory.GetItemDef(dragSlot.ItemId);
                Image ic = def != null ? GetSprite(def.SpriteKey) : null;
                Rectangle card = new Rectangle(_dragMousePos.X - 28, _dragMousePos.Y - 28, 56, 56);
                using (Brush bg = new SolidBrush(Color.FromArgb(200, 32, 24, 18)))
                using (Pen bd = new Pen(Color.Gold, 2.4f))
                {
                    g.FillRectangle(bg, card);
                    g.DrawRectangle(bd, card);
                }
                if (ic != null)
                    g.DrawImage(ic, new Rectangle(_dragMousePos.X - 22, _dragMousePos.Y - 22, 44, 44));
                if (dragSlot.Quantity > 1)
                {
                    using (Font f = TextScaleManager.CreateScaledFont("Segoe UI", 9.5f, FontStyle.Bold, "drag_qty"))
                        g.DrawString("x" + dragSlot.Quantity, f, Brushes.Gold, _dragMousePos.X + 4, _dragMousePos.Y + 8);
                }
                if (def != null && !string.IsNullOrEmpty(def.Name))
                {
                    using (Font nf = TextScaleManager.CreateScaledFont("Segoe UI", 8.2f, FontStyle.Bold, "drag_name"))
                    {
                        SizeF nsz = g.MeasureString(def.Name, nf);
                        Rectangle lblR = new Rectangle(_dragMousePos.X - (int)(nsz.Width / 2f) - 6, card.Bottom + 3, (int)nsz.Width + 12, (int)nsz.Height + 4);
                        using (Brush lbg = new SolidBrush(Color.FromArgb(215, 22, 16, 12)))
                            g.FillRectangle(lbg, lblR);
                        g.DrawString(def.Name, nf, Brushes.White, lblR.X + 6, lblR.Y + 2);
                    }
                }
            }
        }

        private void DrawFishingWorldLine(Graphics g)
        {
            int ts = WorldManager.TileSize;
            float px = _player.X * ts + ts * 0.5f;
            float py = _player.Y * ts + ts * 0.1f;
            float bx = _fishing.BobberTileX * ts + ts * 0.5f;
            float by = _fishing.BobberTileY * ts + ts * 0.5f + (float)Math.Sin(_elapsedSeconds * 5f) * 3f;

            using (Pen linePen = new Pen(Color.White, 1.5f))
                g.DrawLine(linePen, px, py, bx, by);

            g.FillEllipse(Brushes.Crimson, bx - 5, by - 5, 10, 10);
            g.FillEllipse(Brushes.White, bx - 5, by, 10, 5);

            if (_fishing.Phase == FishingPhase.Biting)
            {
                using (Font bf = new Font("Segoe UI", 18f, FontStyle.Bold))
                {
                    g.DrawString("!", bf, Brushes.Black, bx - 5, by - 36);
                    g.DrawString("!", bf, Brushes.Gold, bx - 6, by - 37);
                }
            }
        }

        private void DrawFishingMiniGameHUD(Graphics g)
        {
            int cx = ViewWidth / 2;
            using (Font f = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Brush bg = new SolidBrush(Color.FromArgb(235, 18, 28, 42)))
            {
                if (_fishing.Phase == FishingPhase.Reeling)
                {
                    Rectangle panel = new Rectangle(cx - 190, ViewHeight - 115, 380, 74);
                    g.FillRectangle(bg, panel);
                    g.DrawRectangle(Pens.Gold, panel);
                    g.DrawString(string.Format("FISGOU! Aperte [Espaço] na zona verde ({0}/{1})", _fishing.HitsLanded, _fishing.HitsRequired),
                        f, Brushes.Gold, panel.X + 16, panel.Y + 8);

                    Rectangle bar = new Rectangle(panel.X + 20, panel.Y + 38, 340, 22);
                    g.FillRectangle(Brushes.DarkSlateGray, bar);
                    int gx = bar.X + (int)((_fishing.GreenZoneCenter - _fishing.GreenZoneHalfWidth) * bar.Width);
                    int gw = (int)(_fishing.GreenZoneHalfWidth * 2f * bar.Width);
                    g.FillRectangle(Brushes.LimeGreen, gx, bar.Y, gw, bar.Height);
                    int mx = bar.X + (int)(_fishing.MarkerPos * bar.Width);
                    g.FillRectangle(Brushes.Gold, mx - 4, bar.Y - 3, 8, bar.Height + 6);
                    g.DrawRectangle(Pens.White, bar);
                }
                else if (_fishing.Phase == FishingPhase.CaughtCelebration && _fishing.HookedFish != null)
                {
                    Rectangle card = new Rectangle(cx - 190, 80, 380, 96);
                    g.FillRectangle(bg, card);
                    g.DrawRectangle(Pens.Gold, card);
                    Image fi = GetSprite(_fishing.HookedFish.SpriteKey);
                    if (fi != null) g.DrawImage(fi, new Rectangle(card.X + 16, card.Y + 16, 64, 64));
                    g.DrawString("CAPTURADO: " + _fishing.HookedFish.Name, f, Brushes.Gold, card.X + 92, card.Y + 16);
                    g.DrawString(string.Format("Peso: {0:F2} kg  •  {1}  •  {2}G", _fishing.HookedWeightKg, _fishing.HookedFish.GetRarityName(), _fishing.HookedFish.SellPrice),
                        f, Brushes.LightCyan, card.X + 92, card.Y + 46);
                }
            }
        }

        private void DrawFishCatalogModal(Graphics g)
        {
            int mx = (ClientSize.Width - 760) / 2;
            int my = (ClientSize.Height - 500) / 2;
            Rectangle box = new Rectangle(mx, my, 760, 480);
            using (Brush bg = new SolidBrush(Color.FromArgb(248, 20, 28, 42)))
            using (Brush cellBg = new SolidBrush(Color.FromArgb(36, 46, 64)))
            using (Pen border = new Pen(Color.DeepSkyBlue, 3f))
            using (Font tf = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (Font sf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (Font tiny = new Font("Segoe UI", 7.5f, FontStyle.Regular))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString(string.Format("🐟 CATÁLOGO DE PEIXES BRASILEIROS ({0}/20 Descobertos • Nível de Pesca {1})",
                    _fishCatalog.GetDiscoveredCount(), _fishCatalog.FishingLevel), tf, Brushes.Gold, mx + 20, my + 14);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 710, my + 12, 36, 30), "X", Color.Crimson, sf);

                for (int i = 0; i < FishDatabase.AllSpecies.Count && i < 20; i++)
                {
                    FishSpeciesDef f = FishDatabase.AllSpecies[i];
                    int col = i % 5;
                    int row = i / 5;
                    Rectangle cr = new Rectangle(mx + 18 + col * 146, my + 58 + row * 100, 138, 92);
                    g.FillRectangle(cellBg, cr);
                    g.DrawRectangle(Pens.SlateGray, cr);

                    bool disc = _fishCatalog.IsDiscovered(f.Id);
                    if (disc)
                    {
                        Image fi = GetSprite(f.SpriteKey);
                        if (fi != null) g.DrawImage(fi, new Rectangle(cr.X + 4, cr.Y + 6, 44, 44));
                        FishCatalogEntry ent = _fishCatalog.Entries[f.Id];
                        g.DrawString(f.Name, sf, Brushes.Gold, cr.X + 50, cr.Y + 8);
                        g.DrawString(f.GetRarityName(), tiny, Brushes.LightCyan, cr.X + 50, cr.Y + 26);
                        g.DrawString(string.Format("Qtd: {0} | Max: {1:F1}kg", ent.TimesCaught, ent.MaxWeightKg), tiny, Brushes.White, cr.X + 6, cr.Y + 56);
                        g.DrawString(f.Habitat, tiny, Brushes.Silver, cr.X + 6, cr.Y + 72);
                    }
                    else
                    {
                        g.DrawString("?", tf, Brushes.DimGray, cr.X + 20, cr.Y + 14);
                        g.DrawString("???", sf, Brushes.Gray, cr.X + 52, cr.Y + 14);
                        g.DrawString(f.Habitat, tiny, Brushes.DimGray, cr.X + 6, cr.Y + 62);
                    }
                }
            }
        }

        private void DrawAnimalInfoModal(Graphics g)
        {
            AnimalData a = _selectedAnimalModal;
            if (a == null) return;
            int mx = (ClientSize.Width - 460) / 2;
            int my = (ClientSize.Height - 280) / 2;
            Rectangle box = new Rectangle(mx, my, 460, 270);
            using (Brush bg = new SolidBrush(Color.FromArgb(248, 26, 34, 44)))
            using (Pen border = new Pen(Color.Gold, 3f))
            using (Font tf = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (Font rf = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString("🐾 " + a.GetDisplayName(), tf, Brushes.Gold, mx + 20, my + 14);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 412, my + 12, 34, 28), "X", Color.Crimson, rf);

                Image spr = GetSprite(a.SpriteKey);
                if (spr != null) g.DrawImage(spr, new Rectangle(mx + 24, my + 58, 72, 72));

                g.DrawString("Espécie: " + a.GetSpeciesName() + " (" + a.ColorVariant + ")", rf, Brushes.White, mx + 112, my + 58);
                g.DrawString("Estado Atual: " + a.GetStateName(), rf, Brushes.LightCyan, mx + 112, my + 82);
                g.DrawString(string.Format("Alimentação: {0}%  |  Afeto: {1}%", a.Hunger, a.Affection), rf, Brushes.LightGreen, mx + 112, my + 106);
                string prod = string.IsNullOrEmpty(a.ProductItemId)
                    ? (a.IsWildControlled ? "Fauna nativa (observação controlada)" : "Companhia rural")
                    : (a.HasProductReady ? "Produto pronto para coleta! (🥚)" : "Produz ovos periodicamente");
                g.DrawString("Produção: " + prod, rf, Brushes.Khaki, mx + 24, my + 144);

                if (_isRenamingAnimal)
                    g.DrawString("Novo nome (Enter confirma): " + _renameBuffer + "_", rf, Brushes.Yellow, mx + 24, my + 178);

                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 24, my + 216, 195, 40),
                    a.HasProductReady ? "COLETAR OVO" : (a.IsWildControlled ? "OBSERVAR / FRUTAS" : "CARINHO & ALIMENTAR"), Color.SeaGreen, rf);
                MainMenuController.DrawMenuButton(g, new Rectangle(mx + 236, my + 216, 195, 40), "RENOMEAR ANIMAL", Color.SteelBlue, rf);
            }
        }

        private void DrawHelpModal(Graphics g)
        {
            int mx = (ClientSize.Width - 620) / 2;
            int my = (ClientSize.Height - 400) / 2;
            Rectangle box = new Rectangle(mx, my, 620, 380);
            using (Brush bg = new SolidBrush(Color.FromArgb(248, 22, 28, 38)))
            using (Pen border = new Pen(Color.Cyan, 2.5f))
            using (Font tf = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (Font rf = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            {
                PixelArtTheme.DrawWoodPanel(g, box);
                g.DrawString("📖 GUIA DE CONTROLES E MECÂNICAS — VILA YACANTO", tf, Brushes.Gold, mx + 20, my + 16);
                string[] lines =
                {
                    "• [W, A, S, D] ou Setas: Movimentar personagem (+ [Shift] para Correr)",
                    "• [Teclas 1 a 9] ou Clique na Hotbar: Selecionar ferramenta ou semente",
                    "• [Espaço] ou Clique Esquerdo: Usar ferramenta equipada / Plantar semente",
                    "• [X] ou Picareta [4] em terra vazia: Desfazer terra arada de volta para grama",
                    "• [E] ou Clique Direito: Colher plantação/arbusto, falar com NPC, dormir na cama",
                    "• [L]: Loja de Sementes da Helena  |  [F]: Forja do Ferreiro Bastião",
                    "• [I]: Mochila (36 slots)  |  [F5]: Salvar Jogo  |  [F9]: Carregar Save",
                    "• [T]: Avançar +1 Hora (testar ciclo Dia/Noite, pôr do sol e luzes noturnas)",
                    "• [K]: Alternar Estação do Ano (Primavera, Verão, Outono e Inverno)",
                    "• Biomas conectados: Casa <-> Fazenda <-> Vila <-> Montanha <-> Mina & Praia!"
                };
                for (int i = 0; i < lines.Length; i++)
                    g.DrawString(lines[i], rf, Brushes.White, mx + 24, my + 60 + i * 31);
            }
        }

        private void DrawTitleScreen(Graphics g)
        {
            // Dedicated Original Amazonian Pixel-Art Illustration & Animated Landscape (NEVER the farm tilemap!)
            Image titleBg = GetSprite("UI_HUD/title_background_amazonia.png");
            _mainMenu.Draw(g, ClientSize.Width, ClientSize.Height, _settings, titleBg, _elapsedSeconds);
        }

        private void DrawCharacterSelectionScreen(Graphics g)
        {
            // Live animated rural background behind 6-Character Selection Screen
            g.TranslateTransform(-_camX, -_camY);
            DrawBiomeTilesAndOrganicWater(g);
            DrawBridges(g);
            DrawFarmingPlots(g);
            DrawModularFoundationAndFloorLayer(g);
            DrawDynamicShadows(g);
            DrawWorldEntitiesYSorted(g);
            DrawPlacedAndConstructionLayer(g);
            DrawFallingTreesAndActionIndicator(g);
            DrawModularRoofAndBuildOverlayLayer(g);
            _ambient.DrawWorldTracesAndSmoke(g, WorldManager.TileSize);
            g.ResetTransform();
            DrawSkyStarsMoonAndParticles(g);
            _ambient.DrawSkyCloudsCrittersAndAtmosphere(g, ClientSize.Width, ClientSize.Height, "Fazenda", _time, _elapsedSeconds);

            _charSelect.Draw(g, ClientSize.Width, ClientSize.Height, GetSprite);
        }
    }

#if !ANDROID
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new VilaYacantoWindow());
        }
    }
#endif
}
