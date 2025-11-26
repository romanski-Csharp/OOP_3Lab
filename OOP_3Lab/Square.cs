using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3Lab
{
    public class Square : Figure
    {
        private readonly int _sideLen;

        public Square(int x, int y, int side) : base(x, y)
        {
            this._sideLen = side;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawRectangle(Pens.Black, x - _sideLen / 2, y - _sideLen / 2, _sideLen, _sideLen);
        }

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor))
                g.DrawRectangle(pen, x - _sideLen / 2, y - _sideLen / 2, _sideLen, _sideLen);
        }
    }
}
