using System;
using System.Collections.Generic;

namespace AdvancedCSharpAssignment
{
    #region Q2 - Container<T>
    public class Container<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default;

            return items[index];
        }
    }
    #endregion

    #region Q3 - Multiple Type Parameters

    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString()
        {
            return $"Key: {Key}, Value: {Value}";
        }
    }
    #endregion

    #region Q4 - Generic Method Swap<T>

    public static class SwapHelper
    {
        public static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }
    }
    #endregion

    #region Q5 - FindMax<T>
    public static class MaxHelper
    {
        public static T FindMax<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
                throw new ArgumentException("Array is null or empty");

            T max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i].CompareTo(max) > 0)
                    max = array[i];
            }

            return max;
        }
    }
    #endregion

    #region Q6 - Generic Interface IRepository<T>

    public interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        void Update(int id, T item);
        bool Delete(int id);
    }

    public class Repository<T> : IRepository<T>
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? GetById(int id)
        {
            if (id < 0 || id >= items.Count)
                return default;

            return items[id];
        }

        public IEnumerable<T> GetAll()
        {
            return items;
        }

        public void Update(int id, T item)
        {
            if (id >= 0 && id < items.Count)
                items[id] = item;
        }

        public bool Delete(int id)
        {
            if (id < 0 || id >= items.Count)
                return false;

            items.RemoveAt(id);
            return true;
        }
    }
    #endregion

    #region Q7 - struct Constraint

    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }

        public T? NullableValue { get; set; }
    }
    #endregion

    #region Q8 - class Constraint

    public class ReferenceHolder<T> where T : class
    {
        public T? Item { get; set; }

        public bool HasItem()
        {
            return Item != null;
        }
    }
    #endregion

    #region Q9 - new() Constraint

    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
    #endregion

    #region Q10 - Interface Constraint

    public interface IPrintable
    {
        void Print();
    }

    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing report");
        }
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintAll(IEnumerable<T> items)
        {
            foreach (T item in items)
                item.Print();
        }
    }
    #endregion

    #region Q11 - Base Class Constraint

    public class Animal
    {
        public string Name { get; set; } = "Animal";

        public virtual void MakeSound()
        {
            Console.WriteLine("Some sound");
        }
    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof");
        }
    }

    public class AnimalShelter<T> where T : Animal
    {
        private readonly List<T> animals = new List<T>();

        public void Add(T animal)
        {
            animals.Add(animal);
        }

        public void MakeAllSounds()
        {
            foreach (T animal in animals)
                animal.MakeSound();
        }
    }
    #endregion

    #region Q12 - Multiple Constraints

    public class BaseEntity
    {
        public int Id { get; set; }
    }

    public class Product : BaseEntity, IComparable<Product>
    {
        public decimal Price { get; set; }

        public int CompareTo(Product? other)
        {
            return other == null ? 1 : Price.CompareTo(other.Price);
        }
    }

    public class EntityManager<TEntity, TKey>
        where TEntity : BaseEntity, IComparable<TEntity>, new()
        where TKey : struct
    {
        public TEntity CreateEntity(int id)
        {
            TEntity entity = new TEntity();
            entity.Id = id;
            return entity;
        }
    }
    #endregion

    #region Q14 - SafeList<T>
    public class SafeList<T>
    {
        private readonly List<T> items = new List<T>();

        public int Count => items.Count;

        public void Add(T item)
        {
            items.Add(item);
        }

        public T? Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default;

            return items[index];
        }
    }
    #endregion

    #region Q15 - Covariance (out)

    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce()
        {
            return new Dog();
        }
    }
    #endregion

    #region Q16 - Contravariance (in)

    public interface IConsumer<in T>
    {
        void Consume(T item);
    }

    public class AnimalConsumer : IConsumer<Animal>
    {
        public void Consume(Animal item)
        {
            item.MakeSound();
        }
    }
    #endregion

    #region Q18 - Static Members in Generic Types

    public class Counter<T>
    {
        public static int Count { get; private set; }

        public Counter()
        {
            Count++;
        }
    }
    #endregion

    #region Q19 - Inheriting from a Generic Class

    public class BaseBox<T>
    {
        public T? Content { get; set; }
    }

    public class IntBox : BaseBox<int>
    {
    }

    public class SpecialBox<T> : BaseBox<T>
    {
    }

    public class LabeledBox<T, TLabel> : BaseBox<T>
    {
        public TLabel? Label { get; set; }
    }
    #endregion

    #region Q20 - Cache<TKey, TValue>
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        private class CacheItem
        {
            public TValue Value { get; }
            public DateTime ExpiresAt { get; }

            public CacheItem(TValue value, DateTime expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }

            public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        }

        public void Add(TKey key, TValue value, TimeSpan duration)
        {
            items[key] = new CacheItem(value, DateTime.UtcNow.Add(duration));
        }

        public TValue? Get(TKey key)
        {
            return Contains(key) ? items[key].Value : default;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem? item))
                return false;

            if (item.IsExpired)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
    #endregion

    #region Main
    public class Program
    {
        public static void Main()
        {
            #region Q2
            Container<string> container = new Container<string>();
            container.Add("Ahmed");
            Console.WriteLine(container.Get(0));
            #endregion

            #region Q3
            Pair<int, string> pair = new Pair<int, string>(1, "Ali");
            Console.WriteLine(pair);
            #endregion

            #region Q4
            int x = 5, y = 10;
            SwapHelper.Swap(ref x, ref y);
            Console.WriteLine($"x = {x}, y = {y}");
            #endregion

            #region Q5
            Console.WriteLine(MaxHelper.FindMax(new[] { 3, 9, 2, 7 }));
            #endregion

            #region Q6
            IRepository<string> repository = new Repository<string>();
            repository.Add("First");
            repository.Update(0, "Updated");
            Console.WriteLine(repository.GetById(0));
            #endregion

            #region Q7
            ValueHolder<int> valueHolder = new ValueHolder<int> { Value = 20 };
            Console.WriteLine(valueHolder.Value);
            #endregion

            #region Q8
            ReferenceHolder<string> referenceHolder = new ReferenceHolder<string> { Item = "Hello" };
            Console.WriteLine(referenceHolder.HasItem());
            #endregion

            #region Q9
            Factory<Product> factory = new Factory<Product>();
            Console.WriteLine(factory.Create().Id);
            #endregion

            #region Q10
            Printer<Report> printer = new Printer<Report>();
            printer.PrintAll(new[] { new Report() });
            #endregion

            #region Q11
            AnimalShelter<Dog> shelter = new AnimalShelter<Dog>();
            shelter.Add(new Dog());
            shelter.MakeAllSounds();
            #endregion

            #region Q12
            EntityManager<Product, int> manager = new EntityManager<Product, int>();
            Console.WriteLine(manager.CreateEntity(100).Id);
            #endregion

            #region Q14
            SafeList<int> safeList = new SafeList<int>();
            safeList.Add(50);
            Console.WriteLine(safeList.Get(0));
            Console.WriteLine(safeList.Get(5));
            #endregion

            #region Q15
            IProducer<Animal> producer = new DogProducer();
            producer.Produce().MakeSound();
            #endregion

            #region Q16
            IConsumer<Dog> consumer = new AnimalConsumer();
            consumer.Consume(new Dog());
            #endregion

            #region Q18
            _ = new Counter<int>();
            _ = new Counter<int>();
            _ = new Counter<string>();
            Console.WriteLine(Counter<int>.Count);
            Console.WriteLine(Counter<string>.Count);
            #endregion

            #region Q19
            IntBox intBox = new IntBox { Content = 5 };
            LabeledBox<double, string> labeledBox = new LabeledBox<double, string> { Content = 2.5, Label = "Weight" };
            Console.WriteLine($"{intBox.Content} - {labeledBox.Label}: {labeledBox.Content}");
            #endregion

            #region Q20
            Cache<string, int> cache = new Cache<string, int>();
            cache.Add("age", 22, TimeSpan.FromSeconds(30));
            Console.WriteLine(cache.Contains("age"));
            Console.WriteLine(cache.Get("age"));
            cache.Remove("age");
            Console.WriteLine(cache.Contains("age"));
            #endregion
        }
    }
    #endregion
}