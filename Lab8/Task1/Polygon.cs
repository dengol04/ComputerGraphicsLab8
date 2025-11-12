using System.Drawing;

namespace PlatonicSolids
{
    public class Polygon
    {
        public int[] Indices { get; }
        public Color Color { get; set; }

        public Polygon(int[] indices)
        {
            Indices = indices;
            Color = Color.White; 
        }
    }
}