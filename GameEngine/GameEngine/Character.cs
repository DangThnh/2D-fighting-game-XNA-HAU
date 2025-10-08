using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace GameEngine
{
    public class Character : AnimatedObject
    {
        public Vector2 velocity;
        protected Character otherPlayer;

        //Customize the feel of our movement
        protected float decel = 1.2f; // the lower your decel is, the slower you slow down.
        protected float accel = .78f; // the lower your accel is, the slower you take off.
        protected float maxSpeed = 8f;

        const float gravity = 1f;
        const float jumpVelocity = 22f; //How much we jump
        const float maxFallVelocity = 32f;

        protected bool jumping;
        public static bool applyGravity = true;

        public override void Initialize()
        {
            velocity = Vector2.Zero;
            jumping = true;
            base.Initialize();
        }

        public override void Update(GameTime gameTime,List<GameObject> objects, Map map)
        {
            
            UpdateMovement(objects, map);

            // Kiểm tra va chạm giữa các nhân vật
            foreach (var obj in objects)
            {
                if (obj is Character otherCharacter && otherCharacter != this) // Đảm bảo không kiểm tra với chính mình
                {
                    if (CheckCharacterCollision(otherCharacter))
                    {
                        // Nếu đã xử lý va chạm, không cần làm gì thêm
                        continue;
                    }
                }
            }
            base.Update(gameTime, objects, map);
        }

        private void UpdateMovement(List<GameObject> objects, Map map)
        {
            foreach (var obj in objects)
            {
                if (obj is Character character && character != this)
                {
                    otherPlayer = character; // Lưu player khác
                    break;
                }
            }

            // Kiểm tra khoảng cách giữa hai player
            if (otherPlayer != null)
            {
                float distance = Vector2.Distance(this.position, otherPlayer.position);

                // Nếu khoảng cách lớn hơn 1000px, không cho phép di chuyển
                if (distance > 900f)
                {
                    // Nếu đang di chuyển ra xa, ngăn lại
                    if (velocity.X > 0 && this.position.X > otherPlayer.position.X) // Di chuyển sang phải
                    {
                        velocity.X = 0; // Ngăn không cho di chuyển
                    }
                    else if (velocity.X < 0 && this.position.X < otherPlayer.position.X) // Di chuyển sang trái
                    {
                        velocity.X = 0; // Ngăn không cho di chuyển
                    }

                
                }
            }
        

            if (velocity.X != 0 && CheckCollisions(map, objects, true) == true)
                velocity.X = 0;

            position.X += velocity.X;

            if (velocity.Y != 0 && CheckCollisions(map, objects, false) == true)
                velocity.Y = 0;

            position.Y += velocity.Y;

            if (applyGravity == true)
                ApplyGravity(map);

            velocity.X = TendToZero(velocity.X, decel);

            if(applyGravity == false)
                velocity.Y = TendToZero(velocity.Y, decel);

        }
        private void ApplyGravity(Map map)
        {
            if (jumping == true || OnGround(map) == Rectangle.Empty)
                velocity.Y += gravity;

            if(velocity.Y > maxFallVelocity)
               velocity.Y = maxFallVelocity;
        }

        protected void MoveRight()
        {
            velocity.X += accel + decel;
            
            if(velocity.X > maxSpeed)
               velocity.X = maxSpeed;

            direction.X = 1;
        }

        protected void MoveLeft()
        {
            velocity.X -= accel + decel;

            if (velocity.X < -maxSpeed)
                velocity.X = -maxSpeed;

            direction.X = -1;
        }

        protected void MoveDown()
        {
            velocity.Y += accel + decel;

            if (velocity.Y > maxSpeed)
                velocity.Y = maxSpeed;

            direction.Y = 1;
        }
        protected void MoveUp()
        {
            velocity.Y -= accel + decel;

            if (velocity.Y < -maxSpeed)
                velocity.Y = -maxSpeed;

            direction.Y = -1;
        }

        protected bool Jump(Map map)
        {
            if (jumping == true)
                return false;

            if(velocity.Y == 0 && OnGround(map) != Rectangle.Empty)
            {
                velocity.Y -= jumpVelocity;
                jumping = true;
                return true;
            }

            return false;
        }
        protected virtual bool CheckCollisions(Map map, List<GameObject> objects, bool xAxis)
        {
            Rectangle futureBoundingBox = BoundingBox;

            int maxX = (int)maxSpeed;
            int maxY = (int)maxSpeed;

            if (applyGravity == true)
                maxY = (int)jumpVelocity;

            if(xAxis == true && velocity.X != 0)
            {
                if (velocity.X > 0)
                    futureBoundingBox.X += maxX;
                else
                    futureBoundingBox.X -= maxX;
            }

            else if(applyGravity == false && xAxis == false && velocity.Y != 0) 
            {
                if(velocity.Y > 0)
                    futureBoundingBox.Y += maxY;
                else
                    futureBoundingBox.Y -= maxY;
            }

            else if (applyGravity == true && xAxis == false && velocity.Y != gravity)
            {
                if (velocity.Y > 0)
                    futureBoundingBox.Y += maxY;
                else
                    futureBoundingBox.Y -= maxY;
            }

            Rectangle wallCollision = map.CheckCollision(futureBoundingBox);
            
            if (wallCollision != Rectangle.Empty)
            {
                if (applyGravity == true && velocity.Y >= gravity &&
                   (futureBoundingBox.Bottom > wallCollision.Top - maxSpeed) &&
                   (futureBoundingBox.Bottom <= wallCollision.Top + velocity.Y))
                {
                    LandResponse(wallCollision);
                    return true;
                }
                else
                    return true;
            }
            //Check for object collisions:

            for(int i = 0; i < objects.Count; i++) 
            {
                if (objects[i] != this && objects[i].active == true && objects[i].collidable == true 
                    && objects[i].CheckCollision(futureBoundingBox) == true)
                    return true;
                   
            }
            return false;
        }
        public void LandResponse(Rectangle wallCollision)
        {
            position.Y = wallCollision.Top - (boundingBoxHeight + boundingBoxOffset.Y);
            velocity.Y = 0;
            jumping = false;
        }
        protected float TendToZero(float val, float amount)
        {
            if (val > 0f && (val -= amount) < 0f) return 0f;
            if (val < 0f && (val += amount) > 0f) return 0f;
            return val;
        }
        protected Rectangle OnGround(Map map)
        {
            Rectangle futureBoundingBox = new Rectangle((int)(position.X + boundingBoxOffset.X), 
            (int)(position.Y + boundingBoxOffset.Y + (velocity.Y + gravity)), boundingBoxWidth, boundingBoxHeight);

            return map.CheckCollision(futureBoundingBox);
        }

        protected virtual bool CheckCharacterCollision(Character other)
        {
            if (this.BoundingBox.Intersects(other.BoundingBox))
            {
                if (velocity.Y > 0)
                 {
                    position.Y = other.BoundingBox.Top - boundingBoxHeight - 20; // Đặt nhân vật lên trên
                    velocity.Y = 0; // Đặt velocity.Y về 0
                    jumping = false; // Đặt lại trạng thái nhảy
                    return true; // Đã xử lý va chạm
                 }
                    
                }
            
            return false; // Không có va chạm nào đã xử lý
        }
    }
}
