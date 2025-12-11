using Builder;

namespace Builder
{
    public class Person
    {
        public string Name, Position;

        public override string ToString()
        {
            return $"{nameof(Name)}:{Name},{nameof(Position)}:{Position}";
        }
    }

    public class Car
    {
        public string Name;
        public int Price;

        public override string ToString()
        {
            return $"{nameof(Name)}:{Name},{nameof(Price)}:{Price}";
        }
    }
    



    public abstract class FunctionalBuilder<TSubject, TSelf>
        where TSelf : FunctionalBuilder<TSubject, TSelf>  //TSelf 约束 使类型必须是该基类本身或者是该基类的子类
        where TSubject : new() //TSubject 约束 使类型必须具有公共无参构造器

    {
        private readonly List<Func<TSubject, TSubject>> actions = new();
            
        public TSelf Do(Action<TSubject> action)
            => AddAction(action);

        private TSelf AddAction(Action<TSubject> action)
        {
            actions.Add(p => {
                action(p);
                return p;
            });
            return (TSelf)this;
        }

        public TSubject Build()
            => actions.Aggregate(new TSubject(), (p, f) => f(p));  //p = new TSubject() 为种子值， f是actions中下一个的元素， 积累函数逻辑是  f（p）
        // Aggregate是一个非常重要的方法，允许使用种子值或者集合中首个元素作为初始值，以初始值和遍历集合的值为参数执行积累方法。 


    }

    public sealed class PersonBuilder
        : FunctionalBuilder<Person, PersonBuilder>  
    {
        public PersonBuilder Called(string name)
            => Do(p => p.Name = name);
    }

    public sealed class CarBuilder
        :FunctionalBuilder<Car,CarBuilder>
    {
        public CarBuilder Called(string name)
            => Do(p => p.Name = name);

        public CarBuilder Pricing(int price)
            => Do(p => p.Price = price);
       
    }


    public static class PersonBuilderExtension
    {
        public static PersonBuilder WorksAs
            (this PersonBuilder builder, string position)  //拓展Builder
            => builder.Do(p => p.Position = position);
    }
    internal class FunctionalBuild
    {
        static void Main(string[] args)
        {
            var person = new PersonBuilder()
                .Called("Doudou")
                .WorksAs("Developer")
                .Build();
            Console.WriteLine(person);

            var car = new CarBuilder()
                .Called("Benz")
                .Pricing(50000)
                .Build();
            Console.WriteLine(car);
            
                
        }
    }
}
