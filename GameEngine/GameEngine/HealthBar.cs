//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.Xna.Framework;
//using Microsoft.Xna.Framework.Audio;
//using Microsoft.Xna.Framework.Content;
//using Microsoft.Xna.Framework.Graphics;
//using Microsoft.Xna.Framework.Input;
//using Microsoft.Xna.Framework.Media;

//namespace GameEngine
//{
//    public class HealthBar : FireCharacter
//    {
//         // Lưu trữ các enemy đã bị đấm


        
//        public int maxHealth = 50; // Tổng lượng máu
//        public int currentHealth;

//        protected Texture2D healthImage;
//        protected Texture2D boundingBoxImage;
//        private KeyboardState previousState;
//        public HealthBar()
//        {
//            currentHealth = maxHealth;
            
//        }
//        public HealthBar(Vector2 inputPosition)
//        {
//            currentHealth = maxHealth;
//            position = inputPosition;
//        }

//        public override void Initialize()
//        {
//            active = true;
//            currentHealth = maxHealth;
//            base.Initialize();

//        }
//        public override void Load(ContentManager content)
//        {
//            healthImage = TextureLoader.Load("pixel", content);   
//        }

//        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
//        {

//            base.Update(gameTime, objects, map);
//        }
      
//        public override void Draw(SpriteBatch spriteBatch)
//        {
//            base.Draw(spriteBatch);

            
//            //DrawHealthBar2(spriteBatch);
//        }

//        public override void DrawHUD(SpriteBatch spriteBatch)
//        {
//            base.DrawHUD(spriteBatch);
            
//        }

//         public void Drawzz(SpriteBatch spriteBatch, Player player1, Player2 player2)
//         {
//             //spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default,
//             //RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
//             // Vẽ cột máu
//             DrawHealthBar2(spriteBatch, player1.GetCurrentHealth(), player1.GetMaxHealth(), new Vector2(60, 50));

//             // Vẽ cột máu cho Player 2

//             //spriteBatch.End();
//         }
//        public void DrawHealthBar2(SpriteBatch spriteBatch, int currentHealth, int maxHealth, Vector2 position)
//        {
//            //spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.Default,
//            //RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
//            if (maxHealth <= 0) return; // Tránh chia cho 0

//            float healthPercentage = (float)currentHealth / maxHealth;
//            //healthPercentage = MathHelper.Clamp(healthPercentage, 0f, 1f); // Đảm bảo giá trị trong khoảng từ 0 đến 1

//            int barWidth = 400;
//            int barHeight = 40;

//            // Vẽ nền cột máu
//            Rectangle healthBar = new Rectangle(60 - 5, 400 - 5, barWidth + 10, barHeight + 10);
//            spriteBatch.Draw(healthImage, healthBar, Color.Black);

//            // Vẽ phần máu
//            Rectangle currentHealthBar = new Rectangle(60, 400, (int)(barWidth * healthPercentage), barHeight);
//            spriteBatch.Draw(healthImage, currentHealthBar, Color.Red);
//            //spriteBatch.End();
//        }

       
        
//    }
//}
