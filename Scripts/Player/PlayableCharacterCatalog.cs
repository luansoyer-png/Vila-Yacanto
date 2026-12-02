using System;
using System.Collections.Generic;
using System.Drawing;

namespace VilaYacanto.Player
{
    public class PlayableCharacterDef
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string FolderName { get; set; }
        public string AppearanceSummary { get; set; }
        public Color AccentColor { get; set; }

        public string IdleSpriteKey { get { return "PlayableCharacters/" + FolderName + "/idle_down.png"; } }
        public string ActionSpriteKey { get { return "PlayableCharacters/" + FolderName + "/work.png"; } }
        public string PortraitSpriteKey { get { return "PlayableCharacters/" + FolderName + "/portrait.png"; } }
        public string IconSpriteKey { get { return "PlayableCharacters/" + FolderName + "/icon.png"; } }

        public string GetIdleDirectionalKey(FacingDirection facing)
        {
            string dir = AnimationController.DirectionToName(facing);
            return string.Format("PlayableCharacters/{0}/idle_{1}.png", FolderName, dir);
        }

        public string GetWalkDirectionalKey(FacingDirection facing, int frameIndex)
        {
            string dir = AnimationController.DirectionToName(facing);
            int idx = ((frameIndex % 4) + 4) % 4;
            return string.Format("PlayableCharacters/{0}/walk_{1}_{2}.png", FolderName, dir, idx);
        }

        public string GetActionPoseKey(AnimationState state)
        {
            string pose = "work";
            switch (state)
            {
                case AnimationState.UseHoe: pose = "use_hoe"; break;
                case AnimationState.UseWateringCan: pose = "use_watering"; break;
                case AnimationState.UseAxe: pose = "use_axe"; break;
                case AnimationState.UsePickaxe: pose = "use_pickaxe"; break;
                case AnimationState.Fishing: pose = "fishing"; break;
                case AnimationState.Harvest: pose = "harvest"; break;
                case AnimationState.Interact: pose = "interact"; break;
            }
            return string.Format("PlayableCharacters/{0}/{1}.png", FolderName, pose);
        }

        public string GetWalkSpriteKey(int frameIndex)
        {
            int idx = ((frameIndex % 4) + 4) % 4;
            return string.Format("PlayableCharacters/{0}/walk_down_{1}.png", FolderName, idx);
        }
    }

    public static class PlayableCharacterCatalog
    {
        public static readonly List<PlayableCharacterDef> AllCharacters = new List<PlayableCharacterDef>
        {
            new PlayableCharacterDef
            {
                Id = "char_lanita",
                Name = "Lanita",
                FolderName = "Lanita",
                AppearanceSummary = "Tranças roxas e jaqueta vermelho-preta",
                AccentColor = Color.FromArgb(156, 72, 184)
            },
            new PlayableCharacterDef
            {
                Id = "char_elisa",
                Name = "Elisa",
                FolderName = "Elisa",
                AppearanceSummary = "Cabelos cacheados, óculos e casaco escuro",
                AccentColor = Color.FromArgb(92, 128, 168)
            },
            new PlayableCharacterDef
            {
                Id = "char_luan",
                Name = "Luan",
                FolderName = "Luan",
                AppearanceSummary = "Camiseta laranja vibrante e calça escura",
                AccentColor = Color.FromArgb(228, 124, 36)
            },
            new PlayableCharacterDef
            {
                Id = "char_danilo",
                Name = "Danilo",
                FolderName = "Danilo",
                AppearanceSummary = "Óculos, barba, camisa xadrez vermelha e jeans",
                AccentColor = Color.FromArgb(182, 54, 48)
            },
            new PlayableCharacterDef
            {
                Id = "char_wagner",
                Name = "Wagner",
                FolderName = "Wagner",
                AppearanceSummary = "Barba grisalha e moletom vinho com capuz",
                AccentColor = Color.FromArgb(136, 56, 66)
            },
            new PlayableCharacterDef
            {
                Id = "char_ytalo",
                Name = "Ytalo",
                FolderName = "Ytalo",
                AppearanceSummary = "Camiseta preta com estampa amarela e tênis azul",
                AccentColor = Color.FromArgb(52, 138, 206)
            }
        };

        public static PlayableCharacterDef GetById(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                for (int i = 0; i < AllCharacters.Count; i++)
                {
                    if (string.Equals(AllCharacters[i].Id, id, StringComparison.OrdinalIgnoreCase))
                        return AllCharacters[i];
                }
            }
            return AllCharacters[0];
        }

        public static PlayableCharacterDef GetDefaultForLegacySave(string savedName)
        {
            if (!string.IsNullOrEmpty(savedName))
            {
                for (int i = 0; i < AllCharacters.Count; i++)
                {
                    if (string.Equals(AllCharacters[i].Name, savedName, StringComparison.OrdinalIgnoreCase))
                        return AllCharacters[i];
                }
            }
            return AllCharacters[0];
        }
    }
}
