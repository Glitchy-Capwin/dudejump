using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace dudejump
{
    public class Jumpscareplayer : ModPlayer
    {
        private int contadorFrames = 0;

        public override void PostUpdate()
        {
            contadorFrames++;

            if (contadorFrames >= 360)
            {
                contadorFrames = 0;

                int numeroA = Main.rand.Next(1, 10000);

                if (numeroA == 1)
                {
                    GatilharJumpscare();
                }
            }
        }

        private void GatilharJumpscare()
        {
            int escolha = Main.rand.Next(3);

            if (escolha == 0){
                Terraria.Audio.SoundEngine.PlaySound(new Terraria.Audio.SoundStyle("dudejump/Assets/Sounds/dude_normal"));
            }else if(escolha == 1){
                Terraria.Audio.SoundEngine.PlaySound(new Terraria.Audio.SoundStyle("dudejump/Assets/Sounds/dude_esponja"));
            }else{
                Terraria.Audio.SoundEngine.PlaySound(new Terraria.Audio.SoundStyle("dudejump/Assets/Sounds/dude_vilage"));
            }
    
            Imagemsistema.FrameAtual = 1;
            Imagemsistema.Ativo = true;
        }
    }
}