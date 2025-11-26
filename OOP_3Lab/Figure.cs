using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3Lab
{
    public abstract class Figure
    {
        protected int x;
        protected int y;
        const int tempOfMove = 5;
        const int distance = 30;

        public int X { get ; set; }
        public int Y { get; set; }
        protected Figure(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public abstract void DrawBlack(Graphics g);
        public abstract void HideDrawingBackGround(Graphics g, Color backColor);

        public void MoveRight(Graphics g, Color backColor)
        {
            for (int i = 0; i < distance; i++)
            {
                DrawBlack(g);
                Thread.Sleep(50);
                HideDrawingBackGround(g, backColor);
                x += tempOfMove;
            }
            DrawBlack(g);
        }
    }
}
