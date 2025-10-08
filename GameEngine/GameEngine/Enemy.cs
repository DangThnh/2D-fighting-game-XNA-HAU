//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Microsoft.Xna.Framework;
//using Microsoft.Xna.Framework.Audio;
//using Microsoft.Xna.Framework.Content;
//using Microsoft.Xna.Framework.Graphics;
//using Microsoft.Xna.Framework.Input;
//using Microsoft.Xna.Framework.Media;

//namespace GameEngine
//{
//    public class Enemy : Character
//    {
//        int respawnTimer;
//        const int maxRespawnTimer = 60;

//        Random random = new Random();
//        SoundEffect explosion;

//        public int maxHealth = 50; // Tổng lượng máu
//        public int currentHealth; // Lượng máu hiện tại
//        protected Texture2D healthImage;
//        public Enemy() 
//        {
//            currentHealth = maxHealth; // Khởi tạo máu
//        }
//        public Enemy(Vector2 inputPosition)
//        {
//            position = inputPosition;
//            currentHealth = maxHealth; // Khởi tạo máu
//        }
//        public override void Initialize()
//        {
//            active = true;
//            collidable = false;
//            position.X = random.Next(0, 1100);
//            currentHealth = maxHealth; // Đặt lại máu khi respawn
//            base.Initialize();
//        }

//        public override void Load(ContentManager content)
//        {
//            image = TextureLoader.Load("reimu", content);
//            healthImage = TextureLoader.Load("pixel", content);
//            explosion = content.Load<SoundEffect>("Audio\\explosion");
//            base.Load(content);
//        }
//        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
//        {
//            if(respawnTimer > 0)
//            {
//                respawnTimer--;
//                if(respawnTimer <= 0)
//                    Initialize();
//            }
//            base.Update(gameTime, objects, map);
//        }

//        public override void BulletResponse()
//        {

//            TakeDamage(3);

            
//        }
//        public override void PunchResponse()
//        {
//            if (currentHealth > 0) // Chỉ nhận sát thương khi còn sống
//            {
//                TakeDamage(5);
//            }
//        }
//        private void TakeDamage(int damage)
//        {
//            if (currentHealth > 0) // Ngăn không cho nhận sát thương nếu đã chết
//            {
//                currentHealth -= damage;
//                if (currentHealth <= 0)
//                {
//                    currentHealth = 0; // Đảm bảo lượng máu không âm
//                    active = false; // Biến mất
//                    respawnTimer = maxRespawnTimer; // Đặt lại timer respawn
//                    Player.score++; // Tăng điểm
//                    explosion.Play();
//                }
//            }
//        }

//        public override void Draw(SpriteBatch spriteBatch)
//        {
//            base.Draw(spriteBatch); // Vẽ enemy

//            // Vẽ cột máu
//            DrawHealthBar(spriteBatch);
//        }

//        public void DrawHealthBar(SpriteBatch spriteBatch)
//        {
//            // Vẽ cột máu
//            float healthPercentage = (float)currentHealth / maxHealth; // Tính tỷ lệ máu hiện tại
//            Rectangle healthBar = new Rectangle(700, 120, 400, 40); // Kích thước cột máu

//            // Vẽ nền cột máu
//            spriteBatch.Draw(healthImage, healthBar, Color.Gray);

//            // Vẽ phần máu
//            Rectangle currentHealthBar = new Rectangle(700, 120, (int)(400 * healthPercentage), 40);
//            spriteBatch.Draw(healthImage, currentHealthBar, Color.Red);
//        }
//    }
//}

