using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praktika17
{
    struct Color
    {
        public int R;
        public int G;
        public int B;
        public Color(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }
        public override string ToString()
        {
            return $"{R} {G} {B}";
        }
    }
}
