using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace dudejump
{
    public class Imagemsistema : ModSystem
    {
        public static bool Ativo = false;
        public static int FrameAtual = 1;
        public static int VarianteSorteada = 0; 

        private int tempoPorFrame = 0;
        private const int TOTAL_FRAMES = 88; 

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            if (!Ativo)
                return;

            string frame01 = $"dudejump/Assets/Jumpframes/ezgif-frame-{FrameAtual}";

            Texture2D textura = ModContent.Request<Texture2D>(frame01, AssetRequestMode.ImmediateLoad).Value;

            Rectangle destino = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);

            spriteBatch.Draw(textura, destino, Color.White);

            tempoPorFrame++;
            if (tempoPorFrame >= 4) 
            {
                tempoPorFrame = 0;

                FrameAtual++;

                if (FrameAtual >= TOTAL_FRAMES)
                {
                    Ativo = false;
                    FrameAtual = 1;
                }
            }
        }
    }
}