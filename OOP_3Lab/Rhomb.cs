using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3Lab
{
    public class Rhomb : Figure
    {
        private readonly int diagHalf1, diagHalf2;

        public Rhomb(int x, int y, int d1, int d2) : base(x, y)
        {
            diagHalf1 = d1 / 2;
            diagHalf2 = d2 / 2;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawPolygon(Pens.Black, new Point[] { new Point(x, y - diagHalf2),
                new Point(x + diagHalf1, y),
                new Point(x, y + diagHalf2),
                new Point(x - diagHalf1, y) });
        }

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor))
                g.DrawPolygon(pen, new Point[] { new Point(x, y - diagHalf2),
                new Point(x + diagHalf1, y),
                new Point(x, y + diagHalf2),
                new Point(x - diagHalf1, y) });
        }
    }
}
