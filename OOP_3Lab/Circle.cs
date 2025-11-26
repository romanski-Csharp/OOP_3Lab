using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3Lab
{
    public class Circle : Figure
    {
        private readonly int _radius;
        public Circle(int x, int y, int radius) : base(x, y)
        {
            if (radius <= 0)
            {
                throw new ArgumentException("Radius must be bigger then 0");
            }
            this._radius = radius;
        }
        private void Draw(Graphics g, Pen color)
        {
            g.DrawEllipse(color, x - _radius, y - _radius, 2 * _radius, 2 * _radius);
        }
        public override void DrawBlack(Graphics g) => Draw(g, Pens.Black);

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor)) 
                Draw(g, pen);
        }
    }
}
