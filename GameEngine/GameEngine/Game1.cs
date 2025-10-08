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
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        private float minZoom = 1f; // Mức zoom tối thiểu (1x)
        private float maxZoom = 2f; // Mức zoom tối đa (2x)
        private float zoomSmoothness = 0.1f; // Tốc độ mượt mà của zoom

        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        public List<GameObject> objects = new List<GameObject>();
        public Map map = new Map();

        GameHUD gameHUD = new GameHUD();
        Editor editor;

        private Player player1;
        private Player2 player2;
        private Player3 player3;
        public Game1() //This is the constructor, this function is called whenever the game class is created.
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            Resolution.Init(ref graphics);
            Resolution.SetVirtualResolution(1280, 720); //Resolution our assets are based in
            Resolution.SetResolution(1280, 720, false);

        }

        /// <summary>
        /// This function is automatically called when the game launches to initialize any non-graphic variables.
        /// </summary>
        protected override void Initialize()
        {
#if DEBUG
            editor = new Editor(this);
            editor.Show();
#endif
            player1 = new Player();
            player2 = new Player2();    
            Player3 player3 = new Player3(player1, player2);

            base.Initialize();
            Camera.Initialize();
            Global.Initialize(this);
        }

        /// <summary>
        /// Automatically called when your game launches to load any game assets (graphics, audio etc.)
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

#if DEBUG
            
            editor.LoadTextures(Content);
#endif

            map.Load(Content);
            gameHUD.Load(Content);
            player1.Load(Content);
            player2.Load(Content);
            
            LoadLevel("LevelOne.jorge");
            
        }

        /// <summary>
        /// Called each frame to update the game. Games usually runs 60 frames per second.
        /// Each frame the Update function will run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        protected override void Update(GameTime gameTime)
        {
            Input.Update();

            UpdateObjects(gameTime);
            map.Update(gameTime, objects);
            UpdateCamera();

#if DEBUG

            editor.Update(gameTime, objects, map);
#endif
    
            //Update the things FNA handles for us underneath the hood:
            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game is ready to draw to the screen, it's also called each frame.
        /// </summary>
        protected override void Draw(GameTime gameTime)
        {
            //This will clear what's on the screen each frame, if we don't clear the screen will look like a mess:
            GraphicsDevice.Clear(Color.CornflowerBlue);

            Resolution.BeginDraw();
            
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp,
                DepthStencilState.Default, RasterizerState.CullNone, null, Camera.GetTransformMatrix());
#if DEBUG

            editor.Draw(spriteBatch);
#endif
            DrawObjects();
            map.DrawWalls(spriteBatch);
            

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp,
                DepthStencilState.Default, RasterizerState.CullNone, null, Resolution.getTransformationMatrix());
            DrawHUD();
            //player3.Drawzz(spriteBatch, player1, player2);
            spriteBatch.End();
            gameHUD.Draw(spriteBatch);

            //Draw the things FNA handles for us underneath the hood:
            base.Draw(gameTime);
           
        }
        

        public void LoadLevel(string fileName)
        {

            Global.levelName = fileName;

            //Load the level data:
            LevelData levelData = XmlHelper.Load("Content\\Levels\\" + fileName);

            map.walls = levelData.walls;
            map.decor = levelData.decor;
            objects = levelData.objects; 

            
            map.LoadMap(Content);


            LoadObjects();
        }
        public void LoadObjects()
        {
            for(int i = 0; i < objects.Count; i++) 
            {
                objects[i].Initialize();
                objects[i].Load(Content);
            }
        }

        public void UpdateObjects(GameTime gameTime)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                objects[i].Update(gameTime, objects, map);
              
            }
        }
        public void DrawObjects()
        {
            for (int i = 0; i < objects.Count; i++)
            {
                objects[i].Draw(spriteBatch);

            }

            for (int i = 0; i < map.decor.Count; i++)
            {
                map.decor[i].Draw(spriteBatch);

            }
        }
        public void DrawHUD()
        {
            //objects[1].Draw(spriteBatch);
            objects[2].Draw(spriteBatch);
        }

        private void UpdateCamera()
        {
            if (objects.Count < 2)
                return;

            // Tính toán vị trí trung điểm
            Vector2 midpoint = (objects[0].position + objects[1].position) / 2;

            // Tăng cao độ cho midpoint
            midpoint.Y -= 100;
            midpoint.X += 64;// Điều chỉnh cao độ tùy theo yêu cầu

            // Kiểm tra giá trị midpoint
            Console.WriteLine($"Midpoint: {midpoint}");

            // Tính toán khoảng cách giữa hai player
            float distance = Vector2.Distance(objects[0].position, objects[1].position);
            float maxDistance = Resolution.VirtualWidth; // Đặt giá trị tối đa cho zoom

            // Tính toán mức zoom
            float targetZoom = MathHelper.Lerp(maxZoom, minZoom, distance / maxDistance);
            targetZoom = MathHelper.Clamp(targetZoom, minZoom, maxZoom);

            // Cập nhật zoom nhẹ nhàng
            Camera.Zoom = MathHelper.Lerp(Camera.Zoom, targetZoom, zoomSmoothness);

            // Cập nhật camera với midpoint đã điều chỉnh
            Camera.Update(midpoint);
            //Camera.Update(player1.position);
        }
        
    }
}
