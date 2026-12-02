using System;
using System.Drawing;
using VilaYacanto.SaveSystem;

namespace VilaYacanto.UI
{
    public enum PauseMenuAction
    {
        None,
        Resume,
        SaveGame,
        OpenManual,
        ReturnToMainMenu,
        SaveAndReturnToMainMenu,
        ApplySettings
    }

    public class PauseMenuController
    {
        public bool IsOpen { get; set; }
        public bool ShowSettings { get; set; }
        public bool ConfirmReturnPrompt { get; set; }

        public void Open()
        {
            IsOpen = true;
            ShowSettings = false;
            ConfirmReturnPrompt = false;
        }

        public void Close()
        {
            IsOpen = false;
            ShowSettings = false;
            ConfirmReturnPrompt = false;
        }

        public PauseMenuAction HandleClick(Point pt, int w, int h, GameSettings settings, Action onResetZoom = null)
        {
            if (ShowSettings)
            {
                MainMenuAction act = MainMenuController.HandleSettingsClick(pt, w, h, settings, () => ShowSettings = false, onResetZoom);
                return act == MainMenuAction.ApplySettings ? PauseMenuAction.ApplySettings : PauseMenuAction.None;
            }

            int cx = w / 2;
            int cy = h / 2;

            if (ConfirmReturnPrompt)
            {
                if (new Rectangle(cx - 190, cy + 16, 180, 42).Contains(pt)) { Close(); return PauseMenuAction.SaveAndReturnToMainMenu; }
                if (new Rectangle(cx + 10, cy + 16, 180, 42).Contains(pt)) { Close(); return PauseMenuAction.ReturnToMainMenu; }
                if (new Rectangle(cx - 100, cy + 72, 200, 36).Contains(pt)) { ConfirmReturnPrompt = false; return PauseMenuAction.None; }
                return PauseMenuAction.None;
            }

            if (new Rectangle(cx - 140, cy - 112, 280, 42).Contains(pt)) { Close(); return PauseMenuAction.Resume; }
            if (new Rectangle(cx - 140, cy - 62,  280, 42).Contains(pt)) return PauseMenuAction.SaveGame;
            if (new Rectangle(cx - 140, cy - 12,  280, 42).Contains(pt)) return PauseMenuAction.OpenManual;
            if (new Rectangle(cx - 140, cy + 38,  280, 42).Contains(pt)) { ShowSettings = true; return PauseMenuAction.None; }
            if (new Rectangle(cx - 140, cy + 88,  280, 42).Contains(pt)) { ConfirmReturnPrompt = true; return PauseMenuAction.None; }
            return PauseMenuAction.None;
        }

        public void Draw(Graphics g, int w, int h, GameSettings settings)
        {
            using (Brush shade = new SolidBrush(Color.FromArgb(165, 8, 12, 20)))
                g.FillRectangle(shade, 0, 0, w, h);

            if (ShowSettings)
            {
                MainMenuController.DrawSettingsPanel(g, w, h, settings);
                return;
            }

            int cx = w / 2;
            int cy = h / 2;
            using (Brush bg = new SolidBrush(Color.FromArgb(246, 24, 30, 42)))
            using (Pen border = new Pen(Color.Gold, 3f))
            using (Font tf = TextScaleManager.CreateScaledFont("Segoe UI", 14.5f, FontStyle.Bold, "pause_title"))
            using (Font bf = TextScaleManager.CreateScaledFont("Segoe UI", 10.2f, FontStyle.Bold, "pause_btn"))
            {
                if (ConfirmReturnPrompt)
                {
                    Rectangle box = new Rectangle(cx - 220, cy - 90, 440, 215);
                    PixelArtTheme.DrawWoodPanel(g, box);
                    g.DrawString("VOLTAR AO MENU INICIAL?", tf, Brushes.Gold, cx - 135, cy - 72);
                    g.DrawString("Deseja salvar seu progresso antes de sair?", bf, Brushes.White, cx - 155, cy - 28);
                    MainMenuController.DrawMenuButton(g, new Rectangle(cx - 190, cy + 16, 180, 42), "SALVAR E SAIR", Color.SeaGreen, bf);
                    MainMenuController.DrawMenuButton(g, new Rectangle(cx + 10, cy + 16, 180, 42), "SAIR SEM SALVAR", Color.Firebrick, bf);
                    MainMenuController.DrawMenuButton(g, new Rectangle(cx - 100, cy + 72, 200, 36), "CANCELAR", Color.DimGray, bf);
                    return;
                }

                Rectangle pbox = new Rectangle(cx - 180, cy - 170, 360, 325);
                PixelArtTheme.DrawWoodPanel(g, pbox);
                g.DrawString("JOGO PAUSADO", tf, Brushes.Gold, cx - 80, cy - 154);

                MainMenuController.DrawMenuButton(g, new Rectangle(cx - 140, cy - 112, 280, 42), "CONTINUAR", Color.SeaGreen, bf);
                MainMenuController.DrawMenuButton(g, new Rectangle(cx - 140, cy - 62,  280, 42), "SALVAR JOGO", Color.SteelBlue, bf);
                MainMenuController.DrawMenuButton(g, new Rectangle(cx - 140, cy - 12,  280, 42), "MANUAL DE INSTRUÇÕES", Color.DarkOliveGreen, bf);
                MainMenuController.DrawMenuButton(g, new Rectangle(cx - 140, cy + 38,  280, 42), "CONFIGURAÇÕES", Color.DarkGoldenrod, bf);
                MainMenuController.DrawMenuButton(g, new Rectangle(cx - 140, cy + 88,  280, 42), "VOLTAR AO MENU INICIAL", Color.Firebrick, bf);
            }
        }
    }
}
