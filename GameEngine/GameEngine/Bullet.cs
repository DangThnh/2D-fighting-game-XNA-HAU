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
    public class Bullet : AnimatedObject
    {
        const float speed = 15f; //how fast the bullet will move
        Character owner;

        int destroyTimer;
        const int maxTimer = 50;

        public Bullet()
        {
            active = false;
        }
        public override void Load(ContentManager content)
        {
            image = TextureLoader.Load("purpleeffect", content);

            //Load our animation stuff:
            LoadAnimation("powereffect.anm", content);
            ChangeAnimation(Animations.CurlingBall);

            base.Load(content);

            boundingBoxOffset.X = 0; boundingBoxOffset.Y = 0; boundingBoxWidth = 32; boundingBoxHeight = 32;
        }

        public override void Update(GameTime gameTime, List<GameObject> objects, Map map)
        {
            if (active == false)
                return;

            //Update movement:
            position += direction * speed;

            CheckCollisions(objects, map);

            //Update the death timer:
            destroyTimer--;
            if (destroyTimer <= 0 && active == true)
                Destroy();
            base.Update(gameTime, objects, map);
        }

        private void CheckCollisions(List<GameObject> objects, Map map)
        {
            for(int i  = 0; i < objects.Count; i++)
            {
                if (objects[i].active == true && objects[i] != owner && objects[i].CheckCollision(BoundingBox) == true)
                {
                    Destroy();
                    objects[i].BulletResponse();
                    return;
                }

            }

            if(map.CheckCollision(BoundingBox) != Rectangle.Empty)
                Destroy();
        }
        public void Destroy()
        {
            active = false;
        }

        public void Fire(Character inputOwner, Vector2 inputPosition, Vector2 inputDirection)
        {
            owner = inputOwner;
            position = inputPosition;
            direction = inputDirection;
            active = true;
            destroyTimer = maxTimer;

        }
    }
}
