namespace tumakov
{
    public class Point : Figure
    {
        protected int X;
        protected int Y;

        public Point(string color, bool visible, int x, int y) : base(color, visible)
        {
            X = x;
            Y = y;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Координаты точки: ({X}, {Y})");
        }
    }
}
