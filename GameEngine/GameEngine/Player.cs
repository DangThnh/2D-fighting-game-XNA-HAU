using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace GameEngine
{
    public class Player : FireCharacter
    {
        private HashSet<Player2> punchedEnemies = new HashSet<Player2>(); // Lưu trữ các enemy đã bị đấm
        private Player2 player2;
        

        Random random = new Random();
        int respawnTimer;
        const int maxRespawnTimer = 60;
        public int maxHealth = 50; // Tổng lượng máu
        public int currentHealth;
        
        protected Texture2D healthImage;



        private List<Rectangle> hitBoxes;
        protected Texture2D boundingBoxImage;
        private Rectangle punchHitBox; // Hit box cho hành động đấm
        private float punchHitBoxDuration = 0.35f; // Thời gian tồn tại của hit box
        private float punchHitBoxTimer = 0f; // Timer cho hit box
        private bool isPunching = false; // Kiểm tra xem có đang đấm hay không

        private KeyboardState previousState;

        private int punchComboCount = 0;
        private int maxCombo = 3;

        private int comboCount = 0;
        private float lastPunchTime; // Thời điểm nhấn phím cuối cùng
        private const float punchDelay = 0.7f; // Thời gian tối đa giữa các nhấn phím để xem là liên tục

        private float punchHitBoxDelay = 0.2f; // Thời gian delay cho hit box
        private float punchHitBoxDelayTimer = 0.1f;

        private bool isHurt = false; // Biến trạng thái cho hoạt ảnh bị thương
        private float hurtAnimationTimer = 0f;
        private const float hurtAnimationDuration = 0.15f; // Thời gian hiển thị hoạt ảnh bị thương

        //float animationTimer = 1f;
        //float animationDuration = 2f;

        private float fireAnimationTimer = 0f;
        private float fireAnimationDuration = 0.5f; // Thời gian bắn là 1 giây
        private bool isFiring = false; // Kiểm tra xem có đang bắn hay không

        SoundEffect punching;
        SoundEffect firing;
        SoundEffect hurt;
        SoundEffect airHit;
        SoundEffect explosion;
        public static int score;

        SoundEffect song;
        SoundEffectInstance songInstance;

        
        public Player() 
        {
            //player2 = new Player2();
            currentHealth = maxHealth;
            hitBoxes = new List<Rectangle>();
        }
        public Player(Vector2 inputPosition)
        {
            
            currentHealth = maxHealth;
            position = inputPosition;
        }

       /* public void Reset()
        {
            if (player2.GetCurrentHealth2() <= 0) 
            { 
                 currentHealth = maxHealth-10;
                 position.X = 500;
            }
        }*/

        public override void Initialize()
        {
            active = true;
            position.X = random.Next(1,490);
            currentHealth = maxHealth;
            base.Initialize();
            
        }
        public override void Load(ContentManager content)
        {
            image = TextureLoader.Load("maincharsprite", content);
            healthImage = TextureLoader.Load("pixel", content);
            boundingBoxImage = TextureLoader.Load("pixel", content);

            //Load our animation stuff:
            //Load hoạt ảnh animation
            LoadAnimation("MainChar.anm", content);
            ChangeAnimation(Animations.IdleRight);


            firing = content.Load<SoundEffect>("Audio\\FireBall");
            punching = content.Load<SoundEffect>("Audio\\punch");
            explosion = content.Load<SoundEffect>("Audio\\explosion");
            hurt = content.Load<SoundEffect>("Audio\\hitSound");
            airHit = content.Load<SoundEffect>("Audio\\airHit");
            base.Load(content);

            boundingBoxOffset.X = 35; boundingBoxOffset.Y = 10;
            boundingBoxWidth = animationSet.width - 70; boundingBoxHeight = animationSet.height -10;

            //Load our song/load nhạc 
            song = content.Load<SoundEffect>("Audio\\SlaySong");
            if (songInstance == null)
                songInstance = song.CreateInstance();
                
        }

        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
        {
            if (isHurt)
            {
                hurtAnimationTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                ChangeAnimation(direction.X < 0 ? Animations.HurtTwoRight : Animations.HurtTwoLeft);
                if (hurtAnimationTimer <= 0)
                {
                    isHurt = false; // Kết thúc trạng thái bị thương
                   
                }
                else
                {
                    
                    // Không cập nhật gì khác, giữ nguyên hoạt ảnh bị thương
                    return;
                }
            }

            CheckInput(objects, map, gameTime);
            UpdatePunchHitBox(gameTime); // Cập nhật hit box đấm
            UpdatePunchHitBoxPosition(); // Cập nhật vị trí hit box
            CheckPunchCollisions(objects);
            UpdateMusic();
            if (respawnTimer > 0)
            {
                respawnTimer--;
                if (respawnTimer <= 0)
                    Initialize();
            }

            base.Update(gameTime, objects, map);
        }

        private void UpdateMusic()
        {
            if (songInstance.State != SoundState.Playing)
            {
                songInstance.IsLooped = true;
                songInstance.Volume = 0.1f;
                songInstance.Play();

            }
        }
        private void CheckInput(List<GameObject> objects, Map map, GameTime gameTime)
        {
            KeyboardState currentState = Keyboard.GetState();

            previousState = currentState; // Cập nhật trạng thái phím trước đó
            if (!isPunching && !isFiring)
            {
                if (Character.applyGravity == false)
                {

                    if (Input.IsKeyDown(Keys.D) == true)
                        MoveRight();
                    else if (Input.IsKeyDown(Keys.A) == true)
                        MoveLeft();

                    if (Input.IsKeyDown(Keys.S) == true)
                        MoveDown();
                    else if (Input.IsKeyDown(Keys.W) == true)
                        MoveUp();
                }
                else
                {
                    if (Input.IsKeyDown(Keys.D) == true)
                        MoveRight();
                    else if (Input.IsKeyDown(Keys.A) == true)
                        MoveLeft();

                    if (Input.KeyPressed(Keys.W) == true)
                        Jump(map);
                }
            }

            if (Input.KeyPressed(Keys.C) && !isFiring && !isPunching )
            {
                Fire();
                firing.Play();
                isFiring = true; // Bắt đầu hành động bắn
                fireAnimationTimer = fireAnimationDuration; // Đặt lại timer cho animation bắn

                // Đổi animation
                

                if (velocity.Y == 0 && jumping == false && !isPunching)
                {
                    if (direction.X < 0 && AnimationIsNot(Animations.StandFireRight))

                        ChangeAnimation(Animations.StandFireRight);

                    else if (direction.X > 0 && AnimationIsNot(Animations.StandFireLeft))

                        ChangeAnimation(Animations.StandFireLeft);

                }
                if (velocity.Y != 0 && jumping == true && !isPunching)
                {
                    if (direction.X < 0 && AnimationIsNot(Animations.JumpFireRight))

                        ChangeAnimation(Animations.JumpFireRight);

                    else if (direction.X > 0 && AnimationIsNot(Animations.JumpFireLeft))

                        ChangeAnimation(Animations.JumpFireLeft);

                }
            }

            // Kiểm tra nếu đang bắn và update timer
            if (isFiring)
            {
                fireAnimationTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (fireAnimationTimer <= 0)
                {
                    isFiring = false; // Kết thúc hành động bắn
                                      // Chuyển về animation Idle hoặc Run
                    if (velocity == Vector2.Zero)
                    {
                        if (direction.X < 0)
                        {
                            ChangeAnimation(Animations.IdleRight);
                            velocity.X += 2f;
                        }

                        else
                        {
                            ChangeAnimation(Animations.IdleLeft);
                            velocity.X -= 2f;
                        }
                    }
                    else
                    {
                        if (direction.X < 0)
                            ChangeAnimation(Animations.RunRight);
                        else
                            ChangeAnimation(Animations.RunLeft);
                    }
                }
            }

            if (Input.KeyPressed(Keys.V) && !isFiring && !isPunching )
            {
                
                StartPunch(); // Bắt đầu hành động đấm

                float currentTime = (float)gameTime.TotalGameTime.TotalSeconds;

                if (currentTime - lastPunchTime < punchDelay)
                {
                    // Nếu bấm nút V đủ nhanh, tăng số lượng cú đấm
                    punchComboCount++;
                }
                else
                {
                    // Reset lại số lượng cú đấm nếu thời gian giữa các cú đấm quá lâu
                    punchComboCount = 1; // Bắt đầu lại combo với cú đấm đầu tiên
                }

                lastPunchTime = currentTime;

                // Gọi phương thức để thực hiện cú đấm
                StartPunch2(punchComboCount);

            }


        }
        private void StartPunch2(int comboCount)
        {
            // Chạy hoạt ảnh dựa trên comboCount
            switch (comboCount)
            {
                case 1:
                    // Chạy hoạt ảnh Pose1
                    if (direction.X < 0)
                        ChangeAnimation(Animations.PoseOneRight);
                    else
                        ChangeAnimation(Animations.PoseOneLeft);
                    break;
                case 2:
                    // Chạy hoạt ảnh Pose2
                    if (direction.X < 0)
                        ChangeAnimation(Animations.PoseTwoRight);
                    else
                        ChangeAnimation(Animations.PoseTwoLeft);
                    break;
                case 3:
                    // Chạy hoạt ảnh Pose3
                    if (direction.X < 0)
                        ChangeAnimation(Animations.PoseThreeRight);
                    else
                        ChangeAnimation(Animations.PoseThreeLeft);
                    break;
                default:
                    if (direction.X < 0)
                        ChangeAnimation(Animations.PoseOneRight);
                    else
                        ChangeAnimation(Animations.PoseOneLeft);
                    // Nếu vượt quá số lượng combo, có thể reset lại hoặc làm gì đó khác
                    punchComboCount = 1; // Giới hạn số lượng combo
                    break;
            }
        }

        private void StartPunch()
        {
            airHit.Play();
            isPunching = true; // Đánh dấu là đang đấm

            punchHitBoxTimer = punchHitBoxDuration; // Đặt lại timer cho hit box
            punchHitBoxDelayTimer = punchHitBoxDelay; // Đặt lại timer cho delay hit box
            comboCount = 1;
            UpdatePunchHitBoxPosition();
        }

        private void UpdatePunchHitBoxPosition()
        {
            if (isPunching)
            {
                if (direction.X < 0) // Nếu đang quay sang trái
                {
                    punchHitBox = new Rectangle((int)(position.X ), (int)position.Y +40, 30, 20); // Kích thước và vị trí tùy chỉnh
                    MoveLeftBit();
                }
                else // Nếu đang quay sang phải
                {
                    punchHitBox = new Rectangle((int)(position.X + boundingBoxWidth + 40), (int)position.Y +40, 30, 20); // Kích thước và vị trí tùy chỉnh
                    MoveRightBit();
                }
            }
        }

        private void UpdatePunchHitBox(GameTime gameTime)
        {
            if (isPunching)
            {
                // Giảm timer cho hit box
                punchHitBoxTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                // Giảm timer cho delay hit box
                punchHitBoxDelayTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                // Vẽ hit box nếu đã vượt qua delay
                if (punchHitBoxDelayTimer <= 0)
                {
                    // Cập nhật lại kích thước và vị trí hit box sau khi delay
                    UpdatePunchHitBoxPosition();
                }

                if (punchHitBoxTimer <= 0)
                {
                    isPunching = false; // Kết thúc hành động đấm
                }
            }
        }
        private void CheckPunchCollisions(List<GameObject> objects)
        {
            if (isPunching)
            {
                foreach (var obj in objects)
                {
                    if (obj is Player2 enemy) // Kiểm tra xem đối tượng là Enemy không
                    {
                        if (punchHitBox.Intersects(enemy.BoundingBox)) // Kiểm tra va chạm
                        {
                            if (!punchedEnemies.Contains(enemy)) // Nếu chưa bị đánh
                            {
                                enemy.PunchResponse(); // Gọi phương thức PunchResponse của Enemy
                                punchedEnemies.Add(enemy); // Đánh dấu enemy là đã bị đánh
                            }
                        }
                    }
                }
            }
            else
            {
                // Reset danh sách các enemy đã bị đánh khi không đấm
                punchedEnemies.Clear();
            }
        }
     
        protected void MoveRightBit()
        {
            velocity.X += 1f;

            if (velocity.X > maxSpeed)
                velocity.X = maxSpeed;

            direction.X = 1;
        }
        protected void MoveLeftBit()
        {
            velocity.X -= 1f;

            if (velocity.X < -maxSpeed)
                velocity.X = -maxSpeed;

            direction.X = -1;
        }

        public override void BulletResponse()
        {
            if (currentHealth > 0) // Chỉ nhận sát thương khi còn sống
            {
              
                TakeDamage(3);
                hurt.Play();
                explosion.Play();
                //ChangeAnimation(Animations.HurtRight);

                isHurt = true; // Đánh dấu là đang bị thương
                hurtAnimationTimer = hurtAnimationDuration; // Đặt lại timer cho hoạt ảnh bị thương
               


            }
        }

        public override void PunchResponse()
        {

            if (currentHealth > 0) // Chỉ nhận sát thương khi còn sống
            {
               
                TakeDamage(5);
                hurt.Play();
                punching.Play();
                isHurt = true; // Đánh dấu là đang bị thương
                hurtAnimationTimer = hurtAnimationDuration;
               


            }
        }
      
        private void TakeDamage(int damage)
        {

            if (currentHealth > 0) // Ngăn không cho nhận sát thương nếu đã chết
            {
                
                currentHealth -= damage;
                if (currentHealth <= 0)
                {
                    currentHealth = 0; // Đảm bảo lượng máu không âm
                    active = false; // Biến mất
                    
                    respawnTimer = maxRespawnTimer; // Đặt lại timer respawn
                    
                    Player2.score++;
                   
                    explosion.Play();
                    
                
                        
                    
                }
                
            }
        }

        public int GetCurrentHealth()
        {
            return currentHealth;
        }

        // Phương thức trả về tổng sức khỏe
        public int GetMaxHealth()
        {
            return maxHealth;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            // Vẽ hit box đấm nếu đang đấm
            if (isPunching && punchHitBoxDelayTimer <= 0)
            {
                spriteBatch.Draw(boundingBoxImage, punchHitBox, Color.Red * 0f); // Vẽ hit box
            }
            //DrawHealthBar2(spriteBatch);
        }

        /*public override void DrawHUD(SpriteBatch spriteBatch)
        {
            base.DrawHUD(spriteBatch);
            DrawHealthBar2(spriteBatch);
        }*/

        /* public void Drawzz(SpriteBatch spriteBatch)
         {
             spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default,
             RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
             // Vẽ cột máu
             DrawHealthBar2(spriteBatch, currentHealth, maxHealth, new Vector2(60, 50));
             // Vẽ cột máu cho Player 2
             spriteBatch.End();
         }*/
        public void DrawHealthBar2(SpriteBatch spriteBatch)
        {
            //spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default,
            //RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
            if (maxHealth <= 0) return; // Tránh chia cho 0

            float healthPercentage = (float)currentHealth / maxHealth;
            //healthPercentage = MathHelper.Clamp(healthPercentage, 0f, 1f); // Đảm bảo giá trị trong khoảng từ 0 đến 1

            int barWidth = 400;
            int barHeight = 40;

            // Vẽ nền cột máu
            Rectangle healthBar = new Rectangle(60 - 5, 400 - 5, barWidth + 10, barHeight + 10);
            spriteBatch.Draw(healthImage, healthBar, Color.Black);

            // Vẽ phần máu
            Rectangle currentHealthBar = new Rectangle(60, 400, (int)(barWidth * healthPercentage), barHeight);
            spriteBatch.Draw(healthImage, currentHealthBar, Color.Red);
            //spriteBatch.End();
        }

        protected override async void UpdateAnimations()
        {
            if (currentAnimation == null) 
                return;

            if (isFiring)
              return;

            base.UpdateAnimations();

            if (velocity == Vector2.Zero && jumping == false && Input.KeyPressed(Keys.C) && !isPunching)
            {
                if (direction.X < 0 && AnimationIsNot(Animations.StandFireRight))
                
                    ChangeAnimation(Animations.StandFireRight);
   
                else if (direction.X > 0 && AnimationIsNot(Animations.StandFireLeft))
               
                    ChangeAnimation(Animations.StandFireLeft);
                   
            }

            else if (velocity != Vector2.Zero && jumping == false && !isPunching)
            {
                if (direction.X < 0 && AnimationIsNot(Animations.RunRight))
                    ChangeAnimation(Animations.RunRight);
                else if (direction.X > 0 && AnimationIsNot(Animations.RunLeft))
                    ChangeAnimation(Animations.RunLeft);
            }

            else if(velocity == Vector2.Zero && jumping == false && !isPunching )
            {
                if (direction.X < 0 && AnimationIsNot(Animations.IdleRight))
                    ChangeAnimation(Animations.IdleRight);
                else if (direction.X > 0 && AnimationIsNot(Animations.IdleLeft))
                    ChangeAnimation(Animations.IdleLeft);
            }
            

            else if(velocity != Vector2.Zero && jumping == true && !isPunching )
            {
                if (direction.X < 0 && AnimationIsNot(Animations.JumpRight))
                    ChangeAnimation(Animations.WhileJumpRight);

                
                else if (direction.X > 0 && AnimationIsNot(Animations.JumpLeft))
                
                    ChangeAnimation(Animations.WhileJumpLeft);
            }
        }
    }
}
