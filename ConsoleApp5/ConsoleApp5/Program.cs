using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

namespace ConsoleApp5
{
    public class Program
    {
        static void Main(string[] args)
        {


            /*   //----------------------------1-------------------------
             *   int[] ints = { 4, -2, 7, 0 };int max = 0, min = 0 ;
               for (int i = 0; i < ints.Length; i++)
               {
                   if(ints[i] > max)
                   {
                       max = ints[i];
                   }
                   if (ints[i] < min)
                   {
                       min = ints[i];
                   }
               }
               Console.WriteLine($"Min:{min}, Max:{max}");*/

            /* //--------------------------2---------------------------
             int[] ints = { 1, 2, 3 };
             for(int i=ints.Length-1; i>=0; i--)
             {
                 Console.WriteLine(ints[i]);
             }*/
            /*//-----------------------------3----------------------------
            int[] ints = { 1, 2, 3, 4, 5, 6 };
            List<int> list = new List<int>();
            for (int i = 0; i < ints.Length; i++)
            {
                if (ints[i] % 2 == 0)
                {
                    list.Add(ints[i]);
                }
            }

            foreach(int i in list)
            {
                Console.WriteLine(i);
            }*/
            /* //----------------------------4---------------------------
                         //-------------------------4---------------------
                         Days bugun = Days.Sun;  
                         bool netice = True_False(bugun);
             bool netice1 = true;
             if (netice == true)
             {
                 netice1 = false;
             }

                         Console.WriteLine(netice1); 
             static bool True_False(Days gun)
             {

                 return gun == Days.Sun || gun == Days.Sat;

             }*/
            /*    //---------------------5----------------------
                Point point = new Point{X = 3, Y = 4};
                double netice = point.Length();
                Console.WriteLine(netice);
    */
            /*  //---------------6-----------------------
              Console.WriteLine("Hello ");
              ConsoleGreet consoleGreet = new ConsoleGreet();
              consoleGreet.Greet("Remzi");
              Console.WriteLine(consoleGreet);*/
            /*       // ----------------------------------------7----------------
                        string[] strings = { "A", "", "B" };bool x = false;
                        for (int i = 0; i < strings.Length; i++)
                        {
                            if(strings[i] == "")
                            {
                                x = true;
                            }
                        }
                        Console.WriteLine(x);
            */

            /*            //--------------8--------------
                        List<int> numbers = new List<int> { 1, 2, 3, 1, 1 };

                        HashSet<int> numbers1 = new HashSet<int>(numbers);


                        foreach (var number in numbers1)
                        {
                            Console.WriteLine(number);
                        }
            */
            /*  ----------------9-----------------
             *  
             * List<int> list = new List<int> { 1,3,1,1,5};
          for(int i=0;i<list.Count; i++)
          {
              if(list[i] == 1)
              {
                  Console.WriteLine(i);
              }
          }*/

            /*  //--------------10-----------------------
              string x = "saLam DUNYa";
              string y = Char.ToUpper(x[0]) + x.Substring(1).ToLower();
              Console.WriteLine(y);*/

            /*   //-----------11---------------
                Console.WriteLine(Advance(OrderStatus.Created, OrderAction.Pay));   
                Console.WriteLine(Advance(OrderStatus.Created, OrderAction.Ship));  
                Console.WriteLine(Advance(OrderStatus.Paid, OrderAction.Ship));    
                Console.WriteLine(Advance(OrderStatus.Shipped, OrderAction.Deliver));
                Console.WriteLine(Advance(OrderStatus.Delivered, OrderAction.Cancel));*/
            /*  //-----------12---------------
              Point2D point = new Point2D(1, 1);


              Point2D movedPoint = point.Move(2, 3);


              Console.WriteLine($"Orijinal: {point}");
              Console.WriteLine($"Moved: {movedPoint}");*/

            /*      //----------13-------------
                  List<IShape> shapes = new List<IShape>
              {
                  new Circle(3),
                  new Circle(5),
                  new Rectangle(4, 6)
              };


                  double totalArea = 0;
                  double totalPerimeter = 0;


                  foreach (var shape in shapes)
                  {
                      totalArea += shape.Area();
                      totalPerimeter += shape.Perimeter();
                  }

                  Console.WriteLine($" Area: {totalArea}");
                  Console.WriteLine($" Perimeter: {totalPerimeter}");*/
            /*
                         //---------14------------------
                        string i1 = "paid";
                        string i2 = "foo";


                        OrderStatus1? r1 = ConvertToOrderStatus(i1);
                        OrderStatus1? r2 = ConvertToOrderStatus(i2);


                        Console.WriteLine(r1.HasValue ? r1.Value.ToString() : "null");
                        Console.WriteLine(r2.HasValue ? r2.Value.ToString() : "null");*/

            /*    //-----15----------
                var products = new List<Product>
                {
                    new Product("Laptop", 1500.0),
                    new Product("Telefon", 800.0),
                    new Product("SAat", 250.0),
                    new Product("Qulaqcciq", 400.0)
                };


                Product mostExpensiveProduct = GetMostExpensiveProduct(products);


                if (mostExpensiveProduct != null)
                {
                    Console.WriteLine($"Ən bahalı məhsul: {mostExpensiveProduct.Name} - Qiymət: {mostExpensiveProduct.Price} AZN");
                }
        */

            /*   //---------------17------------

               List<string> f = new List<string>
           {
               "apple", "banana", "apricot", "avocado", "apple", "pear", "ape", "ant", "apricot"
           };


               var result = f
                .Where(x => x.Length >= 4 && x.StartsWith("a", StringComparison.OrdinalIgnoreCase))  // Uzzunlugu 4 olan a ynan baslaayanlarei 
                .Distinct()  // tekrarlar islmek ucun
                .OrderBy(x => x)  // Siraliyir
                .Select(x => x.ToUpper())
                .ToList();  // 

               foreach (var word in result)
               {
                   Console.WriteLine(word);
               }*/
            /*   //-----18--------
               var students = new List<Student>
           {
               new Student("Ferid", new List<int> { 75, 80, 85 }),
               new Student("Veli", new List<int> { 50, 55, 60 }),
               new Student("Ayse", new List<int> { 90, 95, 100 }),
               new Student("Aysen", new List<int> { 40, 45, 50 })
           };


               var g = students
                   .Where(student => student.GetAverage() > 60)
                   .ToList();

               Console.WriteLine("Ortalamasi 60 da n yuxari telebeler");
               foreach (var student in g)
               {
                   Console.WriteLine($"{student.Name} - Ortalama: {student.GetAverage():F2}");
               }
           }*/
            /*//----19---------------
                        var products = new List<Product32>
                    {
                        new Product32("Laptop", 1500.0),
                        new Product32("telefon", 800.0),
                        new Product32("nausnik", 150.0),
                        new Product32("Klaviatura", 120.0),
                        new Product32("Monitor", 300.0)
                    };


                        Console.Write("Məhsul adini daxil edin: ");
                        string productName = Console.ReadLine();


                        var product = products.FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

                        if (product != null)
                        {

                            Console.WriteLine($"{product.Name} məhsulunun qiyməti: {product.Price} AZN");
                        }
                        else
                        {

                            Console.WriteLine("Bu adla mehsyl tapilmadi");
                        }*/
           /* //-----20---
            double[] temperatures = new double[7];


            string[] daysOfWeek = { "Bazar ertesi", "cərsenbe axsami", "cersenbe", "Cume axsami", "Cume", "senbe", "Bazar" };


            for (int i = 0; i < 7; i++)
            {
                Console.Write($"Heftenin {daysOfWeek[i]} günü ücün temperaturu daxil edin: ");
                temperatures[i] = Convert.ToDouble(Console.ReadLine());
            }


            double averageTemperature = 0;
            foreach (double temp in temperatures)
            {
                averageTemperature += temp;
            }
            averageTemperature /= 7;


            double maxTemperature = temperatures[0];
            double minTemperature = temperatures[0];
            int maxTempDayIndex = 0;
            int minTempDayIndex = 0;

            for (int i = 1; i < 7; i++)
            {
                if (temperatures[i] > maxTemperature)
                {
                    maxTemperature = temperatures[i];
                    maxTempDayIndex = i;
                }
                if (temperatures[i] < minTemperature)
                {
                    minTemperature = temperatures[i];
                    minTempDayIndex = i;
                }
            }


            Console.WriteLine($"Ortalama temperatur: {averageTemperature:F2}°C");
            Console.WriteLine($"Ən isti gün: {daysOfWeek[maxTempDayIndex]}, {maxTemperature}°C");
            Console.WriteLine($"Ən soyuq gün: {daysOfWeek[minTempDayIndex]}, {minTemperature}°C")
        }*/


    enum Days
        {

            Mon = 1,
            Tue = 2,
            Wed = 3,
            Thu = 4,
            Fri = 5,
            Sat = 6,
            Sun = 7
        }
        struct Point
        {
            public int X;
            public int Y;
            public double Length()
            {
                return Math.Sqrt(X * X + Y * Y);
            }
        }

        public interface IGreeter
        {
            string Name { get; set; }
        }

        public class ConsoleGreet : IGreeter
        {
            public string Name { get; set; }

            public string Greet(string name)
            {
                Name = name;
                return "Hello, " + Name;
            }


            public override string ToString()
            {
                return " " + Name;
            }
        }
        public enum OrderStatus
        {
            Created,
            Paid,
            Shipped,
            Delivered,
            Cancelled
        }

        public enum OrderAction
        {
            Pay,
            Ship,
            Deliver,
            Cancel
        }
        public static object Advance(OrderStatus current, OrderAction action)
        {
            switch (current)
            {
                case OrderStatus.Created:
                    if (action == OrderAction.Pay)
                        return OrderStatus.Paid;
                    if (action == OrderAction.Ship)
                        return false;
                    break;

                case OrderStatus.Paid:
                    if (action == OrderAction.Ship)
                        return OrderStatus.Shipped;
                    if (action == OrderAction.Cancel)
                        return OrderStatus.Cancelled;
                    break;

                case OrderStatus.Shipped:
                    if (action == OrderAction.Deliver)
                        return OrderStatus.Delivered;
                    if (action == OrderAction.Cancel)
                        return OrderStatus.Cancelled;
                    break;

                case OrderStatus.Delivered:
                    if (action == OrderAction.Cancel)
                        return false; 
                    break;

                case OrderStatus.Cancelled:
                    return false; 
            }

            return false; 


        }
        public readonly struct Point2D
        {
            public int X { get; }
            public int Y { get; }

         
            public Point2D(int x, int y)
            {
                X = x;
                Y = y;
            }

          
            public Point2D Move(int dx, int dy)
            {
                return new Point2D(X + dx, Y + dy);
            }

      
            public override string ToString()
            {
                return $"({X}, {Y})";
            }
        }
        public interface IShape
        {
            double Area();
            double Perimeter();
        }


        public class Circle : IShape
        {
            public double Radius { get; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public double Area()
            {
                return Math.PI * Radius * Radius;
            }


            public double Perimeter()
            {
                return 2 * Math.PI * Radius;
            }
        }


        public class Rectangle : IShape
        {
            public double WWW { get; }
            public double HHH { get; }

            public Rectangle(double W, double H)
            {
                WWW = W;
                HHH = H;
            }


            public double Area()
            {
                return WWW * HHH;
            }

            public double Perimeter()
            {
                return 2 * (WWW + HHH);
            }
        }
        public enum OrderStatus2
        {
            Pending,
            Paid,
            Shipped,
            Delivered,
            Canceled
        }
        public static OrderStatus2? ConvertToOrderStatus(string input)
        {
            if (Enum.TryParse(input, true, out OrderStatus2 status))
            {
                return status;
            }
            return null;
        }
        class Product
        {
            public string Name { get; set; }
            public double Price { get; set; }


            public Product(string name, double price)
            {
                Name = name;
                Price = price;
            }
        }
        static Product GetMostExpensiveProduct(List<Product> products)
        {
            Product mostExpensiveProduct = null;

            foreach (var product in products)
            {
                if (mostExpensiveProduct == null || product.Price > mostExpensiveProduct.Price)
                {
                    mostExpensiveProduct = product;
                }
            }

            return mostExpensiveProduct;
        }

        class Student
        {
            public string Name { get; set; }
            public List<int> Grades { get; set; }

            public Student(string name, List<int> grades)
            {
                Name = name;
                Grades = grades;
            }

            public double GetAverage()
            {
                return Grades.Average();
            }
        }
        class Product32
        {
            public string Name { get; set; }
            public double Price { get; set; }

            public Product32(string name, double price)
            {
                Name = name;
                Price = price;
            }
        }

    }
}









