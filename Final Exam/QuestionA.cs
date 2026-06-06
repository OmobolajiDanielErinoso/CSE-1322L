using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Exam
{
    internal class QuestionA
    {
        public static void main(string[] args){
            List<Media> myMedia = new List<Media>();
            myMedia.Add(new Song("Fifteen", "Taylor Swift", 4.55));
            myMedia.Add(new Book("Dracule", "Bram Stroker", "Simon & Shuster"));

        }
    }
}
