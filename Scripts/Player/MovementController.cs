using System;

namespace VilaYacanto.Player
{
    public class MovementController
    {
        public float VelocityX { get; private set; }
        public float VelocityY { get; private set; }
        public float CurrentSpeed { get { return (float)Math.Sqrt(VelocityX * VelocityX + VelocityY * VelocityY); } }
        public bool IsRunning { get; private set; }

        // High responsiveness acceleration/deceleration so movement feels crisp and smooth without sliding
        private const float AccelRate = 28.0f;
        private const float DecelRate = 34.0f;

        public void ResetVelocity()
        {
            VelocityX = 0f;
            VelocityY = 0f;
        }

        public void UpdateMovement(
            PlayerController player,
            float inputX,
            float inputY,
            bool sprintHeld,
            float dt,
            Func<float, float, bool> isBlocked)
        {
            IsRunning = sprintHeld && (inputX != 0f || inputY != 0f);

            // Normalize diagonal input so speed is consistent in all directions
            float targetVx = 0f;
            float targetVy = 0f;
            if (inputX != 0f || inputY != 0f)
            {
                float len = (float)Math.Sqrt(inputX * inputX + inputY * inputY);
                float nx = inputX / len;
                float ny = inputY / len;
                float maxSpeed = player.MoveSpeed * (sprintHeld ? 1.50f : 1.0f);
                targetVx = nx * maxSpeed;
                targetVy = ny * maxSpeed;

                if (Math.Abs(inputX) > Math.Abs(inputY))
                    player.Facing = inputX < 0 ? FacingDirection.Left : FacingDirection.Right;
                else
                    player.Facing = inputY < 0 ? FacingDirection.Up : FacingDirection.Down;
            }

            float rate = (inputX != 0f || inputY != 0f) ? AccelRate : DecelRate;
            float blend = Math.Min(1f, dt * rate);
            VelocityX += (targetVx - VelocityX) * blend;
            VelocityY += (targetVy - VelocityY) * blend;

            // Snap tiny residual velocity to 0 so character stops crisply without sliding
            if (Math.Abs(VelocityX) < 0.05f && inputX == 0f) VelocityX = 0f;
            if (Math.Abs(VelocityY) < 0.05f && inputY == 0f) VelocityY = 0f;

            float nextX = player.X + VelocityX * dt;
            if (!isBlocked(nextX, player.Y))
                player.X = nextX;
            else
                VelocityX = 0f;

            float nextY = player.Y + VelocityY * dt;
            if (!isBlocked(player.X, nextY))
                player.Y = nextY;
            else
                VelocityY = 0f;
        }
    }
}
