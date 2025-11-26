using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace OOP_3Lab
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void CircleButton_Click(object sender, EventArgs e)
        {
            Hide();
            InteractForm circle = new InteractForm(new Circle(200, 200, 50));
            circle.ShowDialog();
            Close();
        }

        private void SquareButton_Click(object sender, EventArgs e)
        {
            Hide();
            InteractForm square = new InteractForm(new Square(200, 200, 85));
            square.ShowDialog();
            Close();
        }

        private void RhombButton_Click(object sender, EventArgs e)
        {
            Hide();
            InteractForm rhomb = new InteractForm(new Rhomb(200, 200, 100, 155));
            rhomb.ShowDialog();
            Close();

        }
    }
}
