using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Greeting
    {
        public void PlayGreeting()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "greeting.wav";

            SoundPlayer player =  new SoundPlayer(path);

            player.Play();


        }
    }
}
