using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace OOP_3Lab
{
    public partial class InteractForm : Form
    {
        private Figure f;
        public InteractForm(Figure figure)
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            f = figure;

            this.Paint += Form_Paint;
        }
        private void Form_Paint(object sender, PaintEventArgs e)
        {
            f.DrawBlack(e.Graphics);
        }
        private void MainButton_Click(object sender, EventArgs e)
        {
            Hide();
            MainForm mainForm = new MainForm();
            mainForm.ShowDialog();
            this.Close();
        }

        private void MoveButton_Click(object sender, EventArgs e)
        {
            f.MoveRight(this.CreateGraphics(), this.BackColor);
            this.Invalidate();
        }
    }
}
