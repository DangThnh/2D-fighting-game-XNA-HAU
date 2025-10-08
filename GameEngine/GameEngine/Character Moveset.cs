/*using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace GameEngine
{
    public class Character_Moveset : Game1
    {
        protected Vector2 direction = new Vector2(1, 0);
        AnimationState currentAnimationState = AnimationState.IdleRight;
        float animationTimer = 0f;
        float animationDuration = 1f; // Thời gian cho mỗi animation
        enum AnimationState
        {
            RunRight, RunLeft, IdleRight, IdleLeft, JumpRight, WhileJumpRight, JumpLeft, WhileJumpLeft,
            JumpFireRight, JumpFireLeft, StandFireRight, StandFireLeft, RunFireRight, RunFireLeft,
            CycleBall, CurlingBall
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            // Kiểm tra input
            bool isRunning = keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.D);
            bool isFiring = keyboardState.IsKeyDown(Keys.C); // Giả sử phím ... dùng để bắn

            // Cập nhật trạng thái animation
            if (isRunning && isFiring && direction.X > 0)
            {
        
                currentAnimationState = AnimationState.RunFireLeft;
            }
            else if (isRunning && isFiring && direction.X < 0)
            {
                currentAnimationState = AnimationState.RunFireRight;
            }
           
            else if (isRunning && direction.X > 0)
            {
                currentAnimationState = AnimationState.RunLeft;
            }
            else if (isRunning && direction.X < 0)
            {
                currentAnimationState = AnimationState.RunRight;
            }

            else if (isFiring && direction.X > 0)
            {
                currentAnimationState = AnimationState.StandFireLeft;
            }
            else if (isFiring && direction.X < 0)
            {
                currentAnimationState = AnimationState.StandFireRight;
            }

            // Cập nhật animation timer
            animationTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            switch (currentAnimationState)
            {
                case AnimationState.StandFireRight:
                    // Kiểm tra nếu animation bắn đã hoàn thành
                    if (animationTimer >= animationDuration)
                    {
                        animationTimer = 0f;
                        currentAnimationState = AnimationState.RunRight; // Quay lại animation chạy
                    }
                    break;

                case AnimationState.StandFireLeft:
                    // Kiểm tra nếu animation bắn đã hoàn thành
                    if (animationTimer >= animationDuration)
                    {
                        animationTimer = 0f;
                        currentAnimationState = AnimationState.RunLeft; // Quay lại animation chạy
                    }
                    break;

                case AnimationState.RunFireRight:
                    // Kiểm tra nếu animation bắn đã hoàn thành
                    if (animationTimer >= animationDuration)
                    {
                        animationTimer = 0f;
                        // Có thể giữ lại trạng thái RunAndFire nếu cần
                    }
                    break;

                case AnimationState.RunLeft:
                case AnimationState.RunRight:
                case AnimationState.IdleLeft:
                case AnimationState.IdleRight:
                    // Không cần thêm logic gì ở đây, chỉ cần cập nhật timer
                    break;
            }

            
            base.Update(gameTime);
        }
        protected override void Draw(GameTime gameTime)
        {

            base.Draw(gameTime);
        }
    }
}
*/