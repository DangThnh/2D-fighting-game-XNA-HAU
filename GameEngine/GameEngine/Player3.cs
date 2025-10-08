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
    public class Player3 : FireCharacter
    {
        private Player player1;
        private Player2 player2;
        private Player3 player3;


        public int maxHealth = 50; // Tổng lượng máu
        public int currentHealth;
        protected Texture2D healthImage;

        public Player3()
        {

        }
        public Player3(Player player1, Player2 player2)
        {

            this.player1 = player1;
            this.player2 = player2;
        }
        public Player3(Vector2 inputPosition)
        {
           
            
        }
        public override void Initialize()
        {
            player1 = new Player();
            player2 = new Player2();
            

            active = true;
            position.X = 1;
            base.Initialize();

        }
        public override void Load(ContentManager content)
        {
            
            healthImage = TextureLoader.Load("pixel", content);
           

            base.Load(content);
        }

        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
        {
            base.Update(gameTime, objects, map);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {

            base.Draw(spriteBatch);
            Drawzz(spriteBatch);
        }
        public override void DrawHUD(SpriteBatch spriteBatch, Player player1, Player2 player2)
        {
            base.DrawHUD(spriteBatch, player1, player2);
            //Drawzz(spriteBatch, player1, player2);
        }
        
        public void Drawzz(SpriteBatch spriteBatch)
        {
            
            
            DrawHealthBar2(spriteBatch, player1.GetCurrentHealth(), player1.GetMaxHealth(), new Vector2(60, 100));
            DrawHealthBar2(spriteBatch, player2.GetCurrentHealth2() , player2.GetMaxHealth2(), new Vector2(800, 100));

        }
        public void DrawHealthBar2(SpriteBatch spriteBatch, int currentHealth, int maxHealth, Vector2 position)
        {
            
            if (maxHealth <= 0) return; // Tránh chia cho 0

            float healthPercentage = (float)currentHealth / maxHealth;
            //healthPercentage = MathHelper.Clamp(healthPercentage, 0f, 1f); // Đảm bảo giá trị trong khoảng từ 0 đến 1

            int barWidth = 400;
            int barHeight = 40;

            // Vẽ nền cột máu
            Rectangle healthBar = new Rectangle((int)position.X - 5, (int)position.Y - 5, barWidth + 10, barHeight + 10);
            spriteBatch.Draw(healthImage, healthBar, Color.Black);

            // Vẽ phần máu
            Rectangle currentHealthBar = new Rectangle((int)position.X, (int)position.Y, (int)(barWidth * healthPercentage), barHeight);
            spriteBatch.Draw(healthImage, currentHealthBar, Color.Red);

        }

       



    }
}
