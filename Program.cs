using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //1.
            Console.Write("1. Nhập số thứ nhất: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập số thứ hai: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"{a} + {b} = {a + b}");
            Console.WriteLine($"{a} - {b} = {a - b}");
            Console.WriteLine($"{a} x {b} = {a * b}");
            Console.WriteLine($"{a} : {b} = {a / b}");
            //2.
            Console.WriteLine("2. x = y^2 + 2y + 1 ");
            for (int y = -5; y <= 5; y++)
            {
                int x = y * y + 2 * y + 1;
                Console.WriteLine($"y = {y}, x = {x}");
            }
            //3.
            Console.Write("3. Nhập quãng đường (km): ");
            double distance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhập giờ: ");
            int h = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhập phút: ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.Write("Nhập giây: ");
            int s = Convert.ToInt32(Console.ReadLine());

            double totalHours = h + m / 60.0 + s / 3600.0;

            double speedKm = distance / totalHours;
            double speedMiles = speedKm * 0.621371;

            Console.WriteLine("Tốc độ: " + speedKm + " km/h");
            Console.WriteLine("Tốc độ: " + speedMiles + " miles/h");
            //4.
            Console.Write("4. Nhập bán kính: ");
            double r = Convert.ToDouble(Console.ReadLine());

            double surface = 4 * Math.PI * r * r;
            double volume = (4.0 / 3) * Math.PI * r * r * r;

            Console.WriteLine("Diện tích: " + surface);
            Console.WriteLine("Thể tích: " + volume);
            //5.
            Console.Write("5. Nhập 1 ký tự: ");
            char c = Convert.ToChar(Console.ReadLine());

            if (char.IsDigit(c))
            {
                Console.WriteLine("Là chữ số");
            }
            else if ("aeiouAEIOU".Contains(c))
            {
                Console.WriteLine("Là nguyên âm");
            }
            else
            {
                Console.WriteLine("Là ký tự khác");
            }
            //6.
            Console.Write("6. Nhập cạnh thứ nhất của tam giác: ");
            float c1 = float.Parse(Console.ReadLine());
            Console.Write("Nhập cạnh thứ hai của tam giác: ");
            float c2 = float.Parse(Console.ReadLine());
            Console.Write("Nhập cạnh thứ ba của tam giác: ");
            float c3 = float.Parse(Console.ReadLine());
            if ((c1 == c2) && (c2 == c3))
            { Console.WriteLine("Tam giác đều");
            }
            else if ((c1 == c2) || (c2 == c3) || (c1 == c3))
            {
                Console.WriteLine("Tam giác cân");
            }
            else
            {
                Console.WriteLine("Tam giác thường");
            }
            //7.
            Console.WriteLine("7. ");
            int sum = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"Nhập số thứ {i}: ");
                int x = int.Parse(Console.ReadLine());
                sum += x;
            }

            double avg = sum / 10.0;

            Console.WriteLine("Tổng: " + sum);
            Console.WriteLine("Trung bình: " + avg);
            //8.
            Console.Write("8. Nhập số nguyên: ");
            int sn = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 9; i++)
            {
                Console.WriteLine($"{sn} x {i} = {sn * i}");
            }
            //9.
            Console.WriteLine("9. ");
            for (int i = 1; i <= 4; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }
                Console.WriteLine();
            }
            //10.
            Console.Write("10. Nhập số nguyên bạn muốn: ");
            int n = int.Parse(Console.ReadLine());
            double sum10 = 0;

            for (int i = 1; i <= n; i++)
            {
                sum10 += 1.0 / i;
            }

            Console.WriteLine($"Tổng 1/1+1/2+..+1/{n} là: {sum10}");
            //11.
            Console.Write("11. Nhập khoảng giới hạn: ");
            int gh  = int.Parse(Console.ReadLine());

            for (int i = 1; i <= gh; i++)
            {
                int sum11 = 0;

                for (int j = 1; j < i; j++)
                {
                    if (i % j == 0)
                        sum11 += j;
                }

                if (sum11 == i)
                    Console.WriteLine($"Số hoàn hảo là: {i}");
            }
            //12.
            Console.Write("12. Nhập số nguyên mà bạn cần kiểm tra: ");
            int num = int.Parse(Console.ReadLine());

            bool isPrime = true;

            if (num < 2)
                isPrime = false;
            else
            {
                for (int i = 2; i <= Math.Sqrt(num); i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }

            if (isPrime)
                Console.WriteLine("Đây là số nguyên tố");
            else
                Console.WriteLine("Không phải số nguyên tố");

        }
    }
}
