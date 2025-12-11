using System.Drawing;
using System.Reflection;
namespace 反射
{
    public enum CarType
    {
        Sedan,
        Crossover,
    }
    public class Car
    {
        public CarType type;
        public int wheelSize;

        public override string ToString()
        {
            return $"{nameof(type)}:{type},{nameof(wheelSize)}:{wheelSize}";
        }
    }

    public interface ICarType
    {
        public ICarWheel TypeInput(CarType type);
    }

    public interface ICarWheel
    {
        public Icar WheelInput(int size);
    }

    public interface Icar
    {
        public Car Build();
    }
    public class CarBuilder
    {
        private class Iput : ICarType, ICarWheel, Icar
        {
            private Car car = new Car();

            public Car Build()
            {
                return car;
            }

            public ICarWheel TypeInput(CarType type)
            {
                car.type = type;
                return this;
            }

            public Icar WheelInput(int size)
            {
                switch (car.type)
                {
                    case CarType.Crossover when size < 17 || size > 20:
                    case CarType.Sedan when size < 15 || size > 17:
                        throw new ArgumentException($"Wrong size of wheel for {car.type}");
                }
                car.wheelSize = size;
                return this;
            }
        }

        public static ICarType Creat()
        {
            return new Iput();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            var car = CarBuilder.Creat();
            Console.WriteLine(car); 
            
         
            
        }
    }
}
