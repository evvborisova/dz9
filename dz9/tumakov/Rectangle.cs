namespace tumakov
{
    public class Rectangle : Point
    {
        private double Width;
        private double Height;

        public Rectangle(string color, bool visible, int x, int y, double width, double height) : base(color, visible, x, y)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }

        public override void Print()
        {
            base.Print();

            Console.WriteLine($"Площадь прямоугольника: {GetArea()}");
            Console.WriteLine($"Ширина прямоугольника: {Width}");
            Console.WriteLine($"Высота прямоугольника: {Height}");
        }
    }
}
