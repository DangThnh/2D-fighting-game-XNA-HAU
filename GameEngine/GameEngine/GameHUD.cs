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
    public class GameHUD
    {
        private SpriteFont font;
        private Texture2D healthImage;

        // Tải các tài nguyên cần thiết
        public void Load(ContentManager content)
        {
            font = content.Load<SpriteFont>("Fonts\\Arial");
            healthImage = TextureLoader.Load("pixel", content);
        }

        // Vẽ HUD, bao gồm điểm số và cột máu cho cả hai nhân vật
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp,DepthStencilState.Default,
            RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
            spriteBatch.DrawString(font, "Player 1 Score: " + Player.score.ToString(), new Vector2(60, 10), Color.White);
            spriteBatch.DrawString(font, "Player 2 Score: " + Player2.score.ToString(), new Vector2(800, 10), Color.White);

            //Vẽ cột máu cho Player 1


            spriteBatch.End();
        }

        // Vẽ cột máu
      
    }
}
