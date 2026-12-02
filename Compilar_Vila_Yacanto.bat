@echo off
chcp 65001 >nul
echo Compilando Vila Yacanto (Edicao de Polimento Visual e Imersao)...
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:VilaYacanto.exe /optimize+ ^
  /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll ^
  Scripts\Time\TimeSystem.cs ^
  Scripts\Inventory\InventorySystem.cs ^
  Scripts\Inventory\FishInventory.cs ^
  Scripts\Farming\FarmingSystem.cs ^
  Scripts\Resources\ResourceSystem.cs ^
  Scripts\Mining\MiningSystem.cs ^
  Scripts\NPCs\NPCSystem.cs ^
  Scripts\World\WorldManager.cs ^
  Scripts\Player\PlayerController.cs ^
  Scripts\Player\PlayableCharacterCatalog.cs ^
  Scripts\Player\CharacterAppearance.cs ^
  Scripts\Player\MovementController.cs ^
  Scripts\Player\AnimationController.cs ^
  Scripts\Animals\AnimalController.cs ^
  Scripts\Animals\AnimalAI.cs ^
  Scripts\Animals\AnimalManager.cs ^
  Scripts\Fishing\FishData.cs ^
  Scripts\Fishing\FishCatalog.cs ^
  Scripts\Fishing\FishingController.cs ^
  Scripts\Effects\AmbientEffectsManager.cs ^
  Scripts\Audio\AudioManager.cs ^
  Scripts\Camera\CameraZoomController.cs ^
  Scripts\Story\StoryManager.cs ^
  Scripts\Story\IntroSequenceController.cs ^
  Scripts\SaveSystem\SaveManager.cs ^
  Scripts\UI\PixelArtTheme.cs ^
  Scripts\UI\MainMenuController.cs ^
  Scripts\UI\CharacterSelectionController.cs ^
  Scripts\UI\CharacterCreationController.cs ^
  Scripts\UI\PauseMenuController.cs ^
  Scripts\UI\UIManager.cs
if %ERRORLEVEL% EQU 0 (
  echo Sucesso! VilaYacanto.exe compilado.
) else (
  echo Erro na compilacao!
)
pause
