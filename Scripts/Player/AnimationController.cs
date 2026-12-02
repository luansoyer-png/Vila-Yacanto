using System;
using System.Drawing;

namespace VilaYacanto.Player
{
    public enum AnimationState
    {
        Idle,
        Walk,
        UseHoe,
        UseWateringCan,
        UseAxe,
        UsePickaxe,
        Fishing,
        Harvest,
        Interact
    }

    public class AnimationController
    {
        public AnimationState CurrentState { get; private set; }
        public FacingDirection Facing { get; set; }
        public float WalkPhase { get; private set; }
        public float ActionTimer { get; private set; }
        public float ActionDuration { get; private set; }
        public float IdleBreathPhase { get; private set; }

        public AnimationController()
        {
            CurrentState = AnimationState.Idle;
            Facing = FacingDirection.Down;
            WalkPhase = 0f;
            ActionTimer = 0f;
            ActionDuration = 0.25f;
            IdleBreathPhase = 0f;
        }

        public void TriggerAction(AnimationState actionState, float duration = 0.26f)
        {
            CurrentState = actionState;
            ActionDuration = Math.Max(0.12f, duration);
            ActionTimer = ActionDuration;
        }

        public void Update(float dt, float currentSpeed, float maxSpeed, FacingDirection facing)
        {
            Facing = facing;
            IdleBreathPhase += dt * 2.6f;

            if (ActionTimer > 0f)
            {
                ActionTimer = Math.Max(0f, ActionTimer - dt);
                if (ActionTimer <= 0f)
                    CurrentState = currentSpeed > 0.15f ? AnimationState.Walk : AnimationState.Idle;
                return;
            }

            if (currentSpeed > 0.12f)
            {
                CurrentState = AnimationState.Walk;
                // Natural walking cadence synchronized with actual walking velocity
                float speedRatio = Math.Max(0.55f, Math.Min(1.45f, currentSpeed / Math.Max(1f, maxSpeed)));
                WalkPhase += dt * 5.6f * speedRatio;
            }
            else
            {
                // Smoothly return to idle pose when character stops walking
                CurrentState = AnimationState.Idle;
                WalkPhase = 0f;
            }
        }

        public string GetPlayerSpriteKey(Func<string, bool> spriteExists)
        {
            string dir = DirectionToName(Facing);

            if (ActionTimer > 0f)
            {
                string actionKey = null;
                switch (CurrentState)
                {
                    case AnimationState.UseHoe: actionKey = "Player/player_use_enxada.png"; break;
                    case AnimationState.UseWateringCan: actionKey = "Player/player_use_regador.png"; break;
                    case AnimationState.UseAxe: actionKey = "Player/player_use_machado.png"; break;
                    case AnimationState.UsePickaxe: actionKey = "Player/player_use_picareta.png"; break;
                    case AnimationState.Fishing: actionKey = "Player/player_use_vara_pesca.png"; break;
                }
                if (!string.IsNullOrEmpty(actionKey) && spriteExists(actionKey))
                    return actionKey;
            }

            if (CurrentState == AnimationState.Walk)
            {
                int step = ((int)WalkPhase % 2) + 1;
                string walkKey = string.Format("Player/player_{0}_walk_{1}.png", dir, step);
                if (spriteExists(walkKey))
                    return walkKey;
            }

            return string.Format("Player/player_{0}.png", dir);
        }

        public static string DirectionToName(FacingDirection d)
        {
            switch (d)
            {
                case FacingDirection.Up: return "up";
                case FacingDirection.Left: return "left";
                case FacingDirection.Right: return "right";
                default: return "down";
            }
        }

        /// <summary>
        /// Draws any character (Player or NPC) preserving exact aspect ratio, consistent foot alignment,
        /// smooth directional facing flip/lean, subtle idle breathing, and speed-synced walking stride bob.
        /// </summary>
        public static void DrawCharacterAligned(
            Graphics g,
            Image sprite,
            float worldX,
            float worldY,
            int tileSize,
            int facing,
            bool isMoving,
            float walkPhase,
            float idlePhase,
            float actionProgress,
            bool alreadyDirectional = true)
        {
            if (sprite == null) return;

            // Uniform 64x96 (32x48 2x) modular boneco_base canvas across all characters guarantees zero size change!
            float targetH = tileSize * 1.62f;
            float targetW = targetH * (64f / 96f);

            float footCenterX = worldX * tileSize + tileSize * 0.5f;
            float footBottomY = worldY * tileSize + tileSize;

            // Gentle, natural walking step rhythm (1px) with feet firmly aligned to the ground
            float bobY = isMoving ? (float)Math.Abs(Math.Sin(walkPhase * Math.PI * 0.5f)) * 1.2f : 0f;

            float actionOffsetX = 0f, actionOffsetY = 0f;
            if (actionProgress > 0f)
            {
                float pulse = (float)Math.Sin(actionProgress * Math.PI) * 3.5f;
                if (facing == 0) actionOffsetY = pulse;
                else if (facing == 1) actionOffsetY = -pulse;
                else if (facing == 2) actionOffsetX = -pulse;
                else if (facing == 3) actionOffsetX = pulse;
            }

            float left = (float)Math.Round(footCenterX - targetW * 0.5f + actionOffsetX);
            float top = (float)Math.Round(footBottomY - targetH - bobY + actionOffsetY);

            bool flipHorizontal = (!alreadyDirectional && facing == 2);
            PointF[] dest;
            if (flipHorizontal)
            {
                dest = new PointF[]
                {
                    new PointF(left + targetW, top),
                    new PointF(left, top),
                    new PointF(left + targetW, top + targetH)
                };
            }
            else
            {
                dest = new PointF[]
                {
                    new PointF(left, top),
                    new PointF(left + targetW, top),
                    new PointF(left, top + targetH)
                };
            }
            g.DrawImage(sprite, dest);
        }
    }
}
