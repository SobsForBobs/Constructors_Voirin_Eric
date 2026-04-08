using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Constructors_Voirin_Eric
{
    class Game
    {
        public string title, genre;

        public Game(string titleParam = "Unkniwn Title", string genreParam = "Casual")
        {
            title = titleParam;
            genre = genreParam;
        }
    }
}
