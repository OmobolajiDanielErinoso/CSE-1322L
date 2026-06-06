using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class Song : Media, IPlayable
    {
        double duration;

        public Song() : base()
        {
            duration = 1;
        }

        public Song(string t, string c, double d)
        {
            setTitle(t);
            setCreator(c);
            duration = d;
        }

        public void playMedia()
        {
            Console.WriteLine("Playing");
        }
        public void pauseMedia()
        {
            Console.WriteLine("Pausing");
        }
        public void stopMedia()
        {
            Console.WriteLine("Stopping");
        }
    }
}
