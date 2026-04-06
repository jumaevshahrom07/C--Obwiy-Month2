namespace Task1;

public static class Cache<T>
{
    static List<T> _caches = new List<T>();

    public static void Add(T cache)
    {
        _caches.Add(cache);
    }

    public static List<T> GetValues()
    {
        return _caches;
    }

    public static void Remove(T cache)
    {
        _caches.Remove(cache);
    }
}