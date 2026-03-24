namespace hw_mod7
{
    //1
    interface IOutput
    {
        void Show();
        void Show(string info);
    }

    //2
    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    //3
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }

    //4
    interface IShape
    {
        double CalculateArea();
        double CalculatePerimeter();
        void ShowInfo();
    }

    //5
    interface IDrivable
    {
        void StartEngine();
        void StopEngine();
        void Drive();
    }

    class MyArray : IOutput, IMath, ISort
    {
        private int[] data;
        public MyArray(int[] inputData)
        {
            data = (int[])inputData.Clone();
        }

        //1
        public void Show() => Console.WriteLine(string.Join(", ", data));
        public void Show(string info) { Console.WriteLine($"Info: {info}"); Show(); }

        //2
        public int Max() { int m = data[0]; foreach (int v in data) if (v > m) m = v; return m; }
        public int Min() { int m = data[0]; foreach (int v in data) if (v < m) m = v; return m; }
        public float Avg() { float s = 0; foreach (int v in data) s += v; return s / data.Length; }
        public bool Search(int v) { foreach (int x in data) if (x == v) return true; return false; }

        //3
        public void SortAsc()
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public void SortDesc()
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] < data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc();
            else SortDesc();
        }
    }

    //4
    class Circle : IShape
    {
        public double Radius { get; set; }
        public Circle(double radius) => Radius = radius;
        public double CalculateArea() => Math.PI * Math.Pow(Radius, 2);
        public double CalculatePerimeter() => 2 * Math.PI * Radius;

        public void ShowInfo()
        {
            Console.WriteLine($"\n--- Circle (R={Radius}) ---");
            Console.WriteLine($"Area: {CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
        }
    }

    class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(double w, double h)
        {
            Width = w;
            Height = h;
        }
        public double CalculateArea() => Width * Height;
        public double CalculatePerimeter() => 2 * (Width + Height);

        public void ShowInfo()
        {
            Console.WriteLine($"--- Rectangle ({Width}x{Height}) ---");
            Console.WriteLine($"Area: {CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
        }
    }

    class Triangle : IShape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(double a, double b, double c)
        {
            A = a; B = b; C = c;
        }
        public double CalculatePerimeter() => A + B + C;
        public double CalculateArea()
        {
            double p = CalculatePerimeter() / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }
        public void ShowInfo()
        {
            Console.WriteLine($"--- Triangle ({A}, {B}, {C}) ---");
            Console.WriteLine($"Area: {CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
        }
    }

    //5
    class Car : IDrivable
    {
        public string Model { get; set; }
        private bool isEngineStarted = false;
        public Car(string model) => Model = model;
        public void StartEngine()
        {
            isEngineStarted = true;
            Console.WriteLine($"[Car {Model}]: Engine started");
        }

        public void StopEngine()
        {
            isEngineStarted = false;
            Console.WriteLine($"[Car {Model}]: Engine stopped");
        }

        public void Drive()
        {
            if (isEngineStarted)
                Console.WriteLine($"[Car {Model}]: Driving on 4 wheels");
            else
                Console.WriteLine($"[Car {Model}]: Cannot drive. Start the engine first");
        }
    }

    class Motorcycle : IDrivable
    {
        public string Type { get; set; }
        private bool isEngineStarted = false;
        public Motorcycle(string type) => Type = type;

        public void StartEngine()
        {
            isEngineStarted = true;
            Console.WriteLine($"[Motorcycle {Type}]: Engine started");
        }

        public void StopEngine()
        {
            isEngineStarted = false;
            Console.WriteLine($"[Motorcycle {Type}]: Engine stopped");
        }

        public void Drive()
        {
            if (isEngineStarted)
                Console.WriteLine($"[Motorcycle {Type}]: Riding on 2 wheels");
            else
                Console.WriteLine($"[Motorcycle {Type}]: Cannot ride. Start the engine first");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            int[] numbers = { 12, 45, 7, 33, 21, 50, 2 };
            MyArray array = new MyArray(numbers);
            Console.WriteLine("--- Testing IOutput interface ---");
            array.Show();
            Console.WriteLine("---------------------------------");
            array.Show("Displaying data from custom array class");

            //2
            array.Show("Testing Math functions on array");
            Console.WriteLine("\n--- Math Operations Results ---");
            Console.WriteLine($"Maximum: {array.Max()}");
            Console.WriteLine($"Minimum: {array.Min()}");
            Console.WriteLine($"Average: {array.Avg():F2}");

            int find = 33;
            int notFind = 100;

            Console.WriteLine($"Is {find} in array? {array.Search(find)}");
            Console.WriteLine($"Is {notFind} in array? {array.Search(notFind)}");

            //3
            Console.WriteLine("--- Testing ISort Interface ---");
            array.Show("Original Array");

            Console.WriteLine("\nSorting Ascending:");
            array.SortAsc();
            array.Show();

            Console.WriteLine("\nSorting Descending:");
            array.SortDesc();
            array.Show();

            Console.WriteLine("\nSorting by parameter (isAsc = true):");
            array.SortByParam(true);
            array.Show();

            //4
            IShape[] shapes = new IShape[]
            {
            new Circle(5),
            new Rectangle(4, 10),
            new Triangle(3, 4, 5)
            };

            foreach (var shape in shapes)
            {
                shape.ShowInfo();
                Console.WriteLine();
            }

            //5
            IDrivable[] vehicles = new IDrivable[]
            {
                new Car("Tesla Model S"),
                new Motorcycle("Ducati Panigale")
            };

            Console.WriteLine("--- Vehicle test drive ---");

            foreach (var vehicle in vehicles)
            {
                vehicle.StartEngine();
                vehicle.Drive();
                vehicle.StopEngine();
                Console.WriteLine();
            }
        }
    }
}