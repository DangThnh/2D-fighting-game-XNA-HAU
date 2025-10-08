using System;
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
    public class FireCharacter : Character
    {
        protected Vector2 newPosi = new Vector2(0, 35);
        protected Vector2 newPosi2 = new Vector2(100, 35);
        List<Bullet> bullets = new List<Bullet>();

        const int numOfBullets = 3;

        public FireCharacter()
        {

        }

        public override void Initialize()
        {
            if (bullets.Count == 0)
            {
                for (int i = 0; i < numOfBullets; i++)
                    bullets.Add(new Bullet());
            }
            base.Initialize();
        }

        public override void Load(ContentManager content)
        {
            if (bullets.Count < numOfBullets)
            {
                // Khởi tạo thêm đạn nếu cần
                for (int i = bullets.Count; i < numOfBullets; i++)
                    bullets.Add(new Bullet());
            }

            for (int i = 0; i < bullets.Count; i++)
                bullets[i].Load(content);

            base.Load(content);
        }

        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
        {
            for (int i = 0; i < numOfBullets; i++)
                bullets[i].Update(gameTime, objects, map);

            base.Update(gameTime, objects, map);
        }

        public void Fire()
        {
            for(int i = 0; i < numOfBullets; i++)
            {
                if (bullets[i].active == false)
                {
                    if (direction.X < 0)
                        bullets[i].Fire(this, position + newPosi, direction);
                    else if(direction.X > 0)
                        bullets[i].Fire(this, position + newPosi2, direction);
                    break;
                }    
            }
        }
         public override void DrawHUD(SpriteBatch spriteBatch, Player player1, Player2 player2)
        {
            base.DrawHUD(spriteBatch, player1, player2);
            
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < numOfBullets; i++)
                bullets[i].Draw(spriteBatch);

            base.Draw(spriteBatch);
        }
    }
}
