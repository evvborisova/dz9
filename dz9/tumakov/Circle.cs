namespace tumakov
{
    public class Circle : Point
    {
        private double Radius;
        public Circle(string color, bool visible, int x, int y, double radius) : base(color, visible, x, y)
        {
            Radius = radius;
        }
        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void Print()
        {
            base.Print();

            Console.WriteLine($"Площадь круга: {GetArea()}");
            Console.WriteLine($"Радиус круга: {Radius}");
        }
    }
    
}
