using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2025Day9
{
    internal class Tile
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Tile (int x, int y)
        {
            X = x; 
            Y = y;
        }
    }
}
