#nullable enable

using System;
using System.Collections.Generic;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new();

    public int Count => _items.Count;

    public void Add(T item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item));

        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException($"Entity with Id = {item.Id} already exists.");

        _items[item.Id] = item;
    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_items.TryGetValue(id, out T? item))
            return item;

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        return new List<T>(_items.Values);
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        if (predicate is null)
            throw new ArgumentNullException(nameof(predicate));

        List<T> result = new();

        foreach (T item in _items.Values)
        {
            if (predicate(item))
                result.Add(item);
        }

        return result;
    }
}

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        HashSet<T> seen = new();
        List<T> result = new();

        foreach (T item in source)
        {
            if (seen.Add(item))
                result.Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (keySelector is null)
            throw new ArgumentNullException(nameof(keySelector));

        Dictionary<TKey, List<TValue>> result = new();

        foreach (TValue item in source)
        {
            TKey key = keySelector(item);

            if (!result.ContainsKey(key))
                result[key] = new List<TValue>();

            result[key].Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        if (first is null)
            throw new ArgumentNullException(nameof(first));

        if (second is null)
            throw new ArgumentNullException(nameof(second));

        if (conflictResolver is null)
            throw new ArgumentNullException(nameof(conflictResolver));

        Dictionary<TKey, TValue> result = new();

        foreach (KeyValuePair<TKey, TValue> pair in first)
            result[pair.Key] = pair.Value;

        foreach (KeyValuePair<TKey, TValue> pair in second)
        {
            if (result.ContainsKey(pair.Key))
                result[pair.Key] = conflictResolver(result[pair.Key], pair.Value);
            else
                result[pair.Key] = pair.Value;
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (selector is null)
            throw new ArgumentNullException(nameof(selector));

        if (source.Count == 0)
            throw new InvalidOperationException("Collection is empty.");

        T maxItem = source[0];
        TKey maxKey = selector(source[0]);

        for (int i = 1; i < source.Count; i++)
        {
            T currentItem = source[i];
            TKey currentKey = selector(currentItem);

            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxItem = currentItem;
                maxKey = currentKey;
            }
        }

        return maxItem;
    }
}

public class Product : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Product(Id={Id}, Name={Name}, Price={Price})";
    }
}

public class User : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public string Email { get; }

    public User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    public override string ToString()
    {
        return $"User(Id={Id}, Name={Name}, Email={Email})";
    }
}

public class Program
{
    public static void Main()
    {
        TestRepository();
        Console.WriteLine();

        TestCollectionUtils();
    }

    private static void TestRepository()
    {
        Console.WriteLine("=== Repository<T> ===");

        Repository<Product> productRepository = new();

        productRepository.Add(new Product(1, "Laptop", 120000));
        productRepository.Add(new Product(2, "Mouse", 1500));
        productRepository.Add(new Product(3, "Book", 800));

        Console.WriteLine($"Products count: {productRepository.Count}");

        Product? product = productRepository.GetById(1);
        Console.WriteLine($"Product with Id = 1: {product}");

        IReadOnlyList<Product> expensiveProducts = productRepository.Find(p => p.Price > 1000);

        Console.WriteLine("Products with price > 1000:");
        foreach (Product item in expensiveProducts)
            Console.WriteLine(item);

        try
        {
            productRepository.Add(new Product(1, "Duplicate Laptop", 99999));
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Duplicate add error: {exception.Message}");
        }

        bool removed = productRepository.Remove(3);
        Console.WriteLine($"Product with Id = 3 removed: {removed}");
        Console.WriteLine($"Products count after remove: {productRepository.Count}");

        Repository<User> userRepository = new();

        userRepository.Add(new User(1, "Alice", "alice@example.com"));
        userRepository.Add(new User(2, "Bob", "bob@example.com"));

        Console.WriteLine("Users:");
        foreach (User user in userRepository.GetAll())
            Console.WriteLine(user);
    }

    private static void TestCollectionUtils()
    {
        Console.WriteLine("=== CollectionUtils ===");

        List<int> numbers = new() { 1, 2, 2, 3, 1, 4, 3 };
        List<int> uniqueNumbers = CollectionUtils.Distinct(numbers);

        Console.WriteLine("Distinct int:");
        PrintList(uniqueNumbers);

        List<string> names = new() { "Ann", "Bob", "Ann", "Tom", "Bob" };
        List<string> uniqueNames = CollectionUtils.Distinct(names);

        Console.WriteLine("Distinct string:");
        PrintList(uniqueNames);

        List<string> words = new() { "cat", "dog", "apple", "car", "table", "hi" };
        Dictionary<int, List<string>> groupedWords =
            CollectionUtils.GroupBy(words, word => word.Length);

        Console.WriteLine("GroupBy word length:");
        foreach (KeyValuePair<int, List<string>> pair in groupedWords)
        {
            Console.Write($"Length {pair.Key}: ");
            PrintList(pair.Value);
        }

        Dictionary<string, int> firstCounter = new()
        {
            ["hello"] = 2,
            ["world"] = 1
        };

        Dictionary<string, int> secondCounter = new()
        {
            ["hello"] = 3,
            ["mipt"] = 5
        };

        Dictionary<string, int> mergedCounter =
            CollectionUtils.Merge(firstCounter, secondCounter, (a, b) => a + b);

        Console.WriteLine("Merged dictionaries:");
        foreach (KeyValuePair<string, int> pair in mergedCounter)
            Console.WriteLine($"{pair.Key}: {pair.Value}");

        List<Product> products = new()
        {
            new Product(1, "Laptop", 120000),
            new Product(2, "Mouse", 1500),
            new Product(3, "Monitor", 25000)
        };

        Product mostExpensive = CollectionUtils.MaxBy(products, product => product.Price);

        Console.WriteLine($"Most expensive product: {mostExpensive}");
    }

    private static void PrintList<T>(List<T> list)
    {
        Console.Write("[");
        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i]);

            if (i + 1 < list.Count)
                Console.Write(", ");
        }

        Console.WriteLine("]");
    }
}
