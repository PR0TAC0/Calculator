namespace Derivate
{
    public partial class Form1 : Form
    {
        int scalar = 20;
        int size = 400;
        Point[] points;
        bool check = false;

        public Form1()
        {
            points = new Point[size];
            
            InitializeComponent();

            panel1.Paint += panel1_Paint;
            panel2.Paint += panel2_Paint;
        }

        private int ConvertY(int y)
        {
            if (y > panel1.Size.Height / 2)
            {
                return y;
            }
            else
            {
                return y / 2;
            }
        }

        private void Graph(Point[] points, Graphics g)
        {
            int size = 400;

            Pen pen = new Pen(Color.Black);

            for (int i = 1; i < size; i++)
            {
                g.DrawLine(pen, points[i - 1], points[i]);
            }
        }

        private int ConvertYToMath(int y)
        {
            return (y * -1) + (-1  *((int)Math.Pow(scalar, 1.75))) * -1;
        }

        private Point GeneratePoint(int x, int y)
        {
            int Y = ConvertYToMath(y);

            return new Point(x, ConvertY(Y));
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Point[] points = new Point[size];

            for (int i = 1; i < size; i++)
            {
                Point point2 = this.points[i];
                Point point1 = this.points[i - 1];

                points[i] = GeneratePoint(point1.X, point1.Y - point2.Y);
            }

            Graph(points, g);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Func<int, int> fun = n => (int)Math.Round(Math.Pow(n, (int)Math.Round(Math.Cos(n))));

            for (int i = 0; i < size; i++)
            {
                int x = i * scalar;
                points[i] = GeneratePoint(x, fun(x));
            }

            Graph(points, g);

            if (!check)
            {
                panel2.Invalidate();

                check = true;
            }
        }
    }
}
