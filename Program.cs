using System;
using System.Collections.Generic;

namespace AdvancedGenericsAssignment
{
    // Q1: What is a generic class? Why use generics?
    // A generic class is a class that uses a type parameter such as T.
    // Generics allow the same class to work with different data types.
    // They improve code reuse and type safety and reduce casting.

    // Q2: Write a generic class Container<T> with Add and Get methods.
    public class Container<T>
    {
        private T _item;

        public void Add(T item)
        {
            _item = item;
        }

        public T Get()
        {
            return _item;
        }
    }

    // Q3: What are multiple type parameters? Write Pair<TKey, TValue>.
    // Multiple type parameters mean that a generic type uses more than one type.
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    public class GenericExamples
    {
        // Q4: What is a generic method? Write Swap<T>.
        // A generic method is a method that declares its own type parameter.
        public static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }

        // Q5: Write a generic method FindMax<T> that finds maximum value.
        // IComparable<T> allows values to be compared with each other.
        public static T FindMax<T>(T first, T second)
            where T : IComparable<T>
        {
            return first.CompareTo(second) >= 0 ? first : second;
        }

        // Q7: What is the 'struct' constraint? Write an example.
        // The struct constraint means T must be a value type.
        public static void PrintStruct<T>(T value) where T : struct
        {
            Console.WriteLine(value);
        }

        // Q8: What is the 'class' constraint? Write an example.
        // The class constraint means T must be a reference type.
        public static void PrintClass<T>(T value) where T : class
        {
            Console.WriteLine(value);
        }

        // Q9: What is the 'new()' constraint? Write an example.
        // The new() constraint requires T to have a public parameterless constructor.
        public static T CreateObject<T>() where T : new()
        {
            return new T();
        }

        // Q10: What is the interface constraint? Write an example.
        // The interface constraint requires T to implement a specific interface.
        public static void Save<T>(T item) where T : ISavable
        {
            item.Save();
        }

        // Q11: What is the base class constraint? Write an example.
        // The base class constraint requires T to inherit from the specified class.
        public static void ShowName<T>(T item) where T : Person
        {
            Console.WriteLine(item.Name);
        }

        // Q12: How do you apply multiple constraints? Write an example.
        // Use commas to apply more than one constraint.
        // The class constraint comes first, followed by interfaces, then new().
        public static T CreateAndCompare<T>(T first, T second)
            where T : Person, IComparable<T>, new()
        {
            T created = new T();
            return first.CompareTo(second) >= 0 ? first : second;
        }

        // Q13: What does the 'default' keyword do in generics?
        // default(T) returns the default value of type T:
        // 0 for int, false for bool, and null for reference types.
        public static T GetDefault<T>()
        {
            return default(T);
        }

        // Q14: Write a SafeList<T> that returns default when the index is invalid.
        public static T GetSafe<T>(List<T> items, int index)
        {
            if (index < 0 || index >= items.Count)
                return default(T);

            return items[index];
        }
    }

    // Q6: What is a generic interface? Write IRepository<T>.
    // A generic interface defines a contract that can work with different data types.
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
    }

    // Supporting types used in the constraint examples.
    public interface ISavable
    {
        void Save();
    }

    public class Person
    {
        public string Name { get; set; }

        public Person()
        {
            Name = "Unknown";
        }
    }

    public class Employee : Person, ISavable, IComparable<Employee>
    {
        public int Id { get; set; }

        public void Save()
        {
            Console.WriteLine("Employee saved.");
        }

        public int CompareTo(Employee other)
        {
            if (other == null) return 1;
            return Id.CompareTo(other.Id);
        }
    }

    // Q15: What is covariance? Explain the 'out' keyword.
    // Covariance allows a generic type to use a more derived type
    // where a less derived type is expected. The 'out' keyword is used
    // for type parameters that are returned from members.
    public interface IProducer<out T>
    {
        T Get();
    }

    // Q16: What is contravariance? Explain the 'in' keyword.
    // Contravariance allows a generic type to use a less derived type
    // where a more derived type is expected. The 'in' keyword is used
    // for type parameters that are accepted as method parameters.
    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    // Q17: Difference between covariance and contravariance.
    // Covariance (out) is used for output/return values.
    // Contravariance (in) is used for input/method parameters.

    public class Animal { }
    public class Dog : Animal { }

    public class AnimalProducer : IProducer<Animal>
    {
        public Animal Get()
        {
            return new Animal();
        }
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            Console.WriteLine("Animal received.");
        }
    }

    // Q18: How do static members work in generic types?
    // Each closed constructed type has its own copy of static members.
    public class GenericCounter<T>
    {
        public static int Count;

        public GenericCounter()
        {
            Count++;
        }
    }

    // Q19: How can you inherit from a generic class?
    // A derived class can inherit from a generic base class
    // by specifying a type argument or by passing its own type parameter.
    public class Repository<T>
    {
        public virtual void Add(T item)
        {
            Console.WriteLine("Item added.");
        }
    }

    public class EmployeeRepository : Repository<Employee>
    {
        public override void Add(Employee item)
        {
            Console.WriteLine("Employee added.");
        }
    }

    // Q20: Generic Cache<TKey, TValue> with Add, Get, Remove,
    // Contains, and expiration support.
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; }
            public DateTimeOffset? ExpiresAt { get; }

            public CacheItem(TValue value, DateTimeOffset? expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }
        }

        private readonly Dictionary<TKey, CacheItem> _items =
            new Dictionary<TKey, CacheItem>();

        // expiration is optional. If omitted, the item does not expire.
        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            DateTimeOffset? expiresAt = expiration.HasValue
                ? DateTimeOffset.UtcNow.Add(expiration.Value)
                : (DateTimeOffset?)null;

            _items[key] = new CacheItem(value, expiresAt);
        }

        // Returns default(TValue) if the key does not exist or has expired.
        public TValue Get(TKey key)
        {
            if (!Contains(key))
                return default(TValue);

            return _items[key].Value;
        }

        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!_items.ContainsKey(key))
                return false;

            CacheItem item = _items[key];

            if (item.ExpiresAt.HasValue &&
                DateTimeOffset.UtcNow >= item.ExpiresAt.Value)
            {
                _items.Remove(key);
                return false;
            }

            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Q2 example
            Container<int> container = new Container<int>();
            container.Add(100);
            Console.WriteLine(container.Get());

            // Q3 example
            Pair<int, string> pair = new Pair<int, string>(1, "One");
            Console.WriteLine(pair.Key + " - " + pair.Value);

            // Q4 example
            int a = 10;
            int b = 20;
            GenericExamples.Swap(ref a, ref b);
            Console.WriteLine("a = " + a + ", b = " + b);

            // Q5 example
            Console.WriteLine(GenericExamples.FindMax(10, 25));

            // Q10 example
            Employee employee = new Employee();
            GenericExamples.Save(employee);

            // Q14 example
            List<int> numbers = new List<int> { 10, 20, 30 };
            Console.WriteLine(GenericExamples.GetSafe(numbers, 5));

            // Q18 example: each type has a separate static Count.
            new GenericCounter<int>();
            new GenericCounter<int>();
            new GenericCounter<string>();
            Console.WriteLine(GenericCounter<int>.Count);    // 2
            Console.WriteLine(GenericCounter<string>.Count); // 1

            // Q20 example
            Cache<string, string> cache = new Cache<string, string>();
            cache.Add("name", "Sally", TimeSpan.FromMinutes(5));
            Console.WriteLine(cache.Get("name"));
            Console.WriteLine(cache.Contains("name"));
            cache.Remove("name");
        }
    }
}

namespace assignment_advanced_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
        }
    }
}
