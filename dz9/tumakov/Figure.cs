namespace tumakov
{
    public abstract class Figure
    {
        protected string Color;
        protected bool Visible;

        public Figure(string color, bool visible)
        {
            Color = color;
            Visible = visible;
        }

        public void MoveHorizontal(int x)
        {
            Console.WriteLine($"Фигура перемещена на {x} по горизонтали");
        }

        public void MoveVertical(int y)
        {
            Console.WriteLine($"Фигура перемещена на {y} по вертикали");
        }

        public void ChangeColor(string color)
        {
            Color = color;
        }

        public void Show()
        {
            Visible = true;
        }

        public void Hide()
        {
            Visible = false;
        }

        public virtual void Print()
        {
            Console.WriteLine($"Цвет фигуры: {Color}");
            Console.WriteLine($"Видимость фигуры: {Visible}");
        }
    }
}
