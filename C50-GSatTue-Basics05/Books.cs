using System;
using System.Collections.Generic;
using System.Text;
using static C50_GSatTue_Basics05.Program;

namespace C50_GSatTue_Basics05
{
    internal class Books
    {
        string password = "secret";
        internal int copiesInStock = 5;

        public string Title;


        public Genre genre { get; set; }
    }
}
