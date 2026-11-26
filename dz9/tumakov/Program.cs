namespace tumakov
{
    public class Program
    {
        static void Main(string[] args)
        {
            Task101();
            Task102();
        }

        //упр 10.1
        static void Task101()
        {
            Console.WriteLine("Упражнение 10.1");

            AChipher aCipher = new AChipher();
            BCipher bCipher = new BCipher();

            Console.WriteLine("Введите строку:");
            string text = Console.ReadLine();

            string encodedA = aCipher.Encode(text);
            Console.WriteLine($"ACipher: {encodedA}");
            Console.WriteLine($"Расшифровка: {aCipher.Decode(encodedA)}");

            string encodedB = bCipher.Encode(text);
            Console.WriteLine($"BCipher: {encodedB}");
            Console.WriteLine($"Расшифровка: {bCipher.Decode(encodedB)}");
        }

        //дз 10.1

        static void Task102()
        {
            Console.WriteLine("Домашнее задание 10.1");

            Point point = new Point("Красный", true, 5, 10);

            Circle circle = new Circle("Синий", true, 3, 4, 5);

            Rectangle rectangle = new Rectangle("Зелёный", false, 2, 6, 4, 8);

            Console.WriteLine("Точка");
            point.Print();

            Console.WriteLine("Окружность");
            circle.Print();

            Console.WriteLine("Прямоугольник");
            rectangle.Print();
        }
    }
}
