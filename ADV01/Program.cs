namespace ADV01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1

            /*
            Generic class = class that works with any data type using <T>

            Why use generics?
            - Reusability
            - Type safety
            - Performance (no boxing/unboxing)
            */

            #endregion


            #region Q2

            Container<int> c = new Container<int>();
            c.Add(10);
            Console.WriteLine(c.Get());

            #endregion


            #region Q3

            Pair<int, string> p = new Pair<int, string>(1, "Ahmed");
            Console.WriteLine($"{p.Key} - {p.Value}");

            #endregion


            #region Q4

            int a = 5, b = 10;
            Swap(ref a, ref b);
            Console.WriteLine($"{a} {b}");

            #endregion


            #region Q5

            int max = FindMax(3, 7, 2);
            Console.WriteLine(max);

            #endregion


            #region Q6

            IRepository<string> repo = new SimpleRepo<string>();
            repo.Add("Hello");
            Console.WriteLine(repo.Get());

            #endregion


            #region Q7 (struct)

            StructExample<int> s1 = new StructExample<int>();

            #endregion


            #region Q8 (class)

            ClassExample<string> s2 = new ClassExample<string>();

            #endregion


            #region Q9 (new())

            NewExample<MyClass> s3 = new NewExample<MyClass>();

            #endregion


            #region Q10 (interface constraint)

            InterfaceExample<MyPrintable> i = new InterfaceExample<MyPrintable>();
            i.Print(new MyPrintable());

            #endregion


            #region Q11 (base class constraint)

            BaseExample<Dog> d = new BaseExample<Dog>();

            #endregion


            #region Q12 (multiple constraints)

            MultiExample<MyClass> m = new MultiExample<MyClass>();

            #endregion


            #region Q13

            /*
            default(T):
            returns default value:
            int → 0
            bool → false
            class → null
            */

            #endregion


            #region Q14

            SafeList<int> list = new SafeList<int>();
            list.Add(5);
            Console.WriteLine(list.Get(10)); // default

            #endregion


            #region Q15

            /*
            Covariance (out):
            Allows returning more derived types
            */

            #endregion


            #region Q16

            /*
            Contravariance (in):
            Allows accepting less derived types
            */

            #endregion


            #region Q17

            /*
            Covariance → output (out)
            Contravariance → input (in)
            */

            #endregion


            #region Q18

            /*
            Static members are shared per type
            Example: Generic<int> != Generic<string>
            */

            #endregion


            #region Q19

            /*
            You can inherit:
            class Child<T> : Parent<T>
            */

            #endregion


            #region Q20 (Cache)

            Cache<string, string> cache = new Cache<string, string>();

            cache.Add("key1", "value1", 5);
            Console.WriteLine(cache.Get("key1"));

            #endregion

        }


        // ================= CLASSES =================

        #region Q2 Container

        class Container<T>
        {
            private T item;

            public void Add(T value)
            {
                item = value;
            }

            public T Get()
            {
                return item;
            }
        }

        #endregion


        #region Q3 Pair

        class Pair<TKey, TValue>
        {
            public TKey Key;
            public TValue Value;

            public Pair(TKey k, TValue v)
            {
                Key = k;
                Value = v;
            }
        }

        #endregion


        #region Q4 Swap

        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        #endregion


        #region Q5 FindMax

        static T FindMax<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;

            if (b.CompareTo(max) > 0) max = b;
            if (c.CompareTo(max) > 0) max = c;

            return max;
        }

        #endregion


        #region Q6 IRepository

        interface IRepository<T>
        {
            void Add(T item);
            T Get();
        }

        class SimpleRepo<T> : IRepository<T>
        {
            private T data;

            public void Add(T item)
            {
                data = item;
            }

            public T Get()
            {
                return data;
            }
        }

        #endregion


        #region Q7 struct

        class StructExample<T> where T : struct { }

        #endregion


        #region Q8 class

        class ClassExample<T> where T : class { }

        #endregion


        #region Q9 new()

        class NewExample<T> where T : new()
        {
            public T Create()
            {
                return new T();
            }
        }

        class MyClass { }

        #endregion


        #region Q10 interface constraint

        interface IPrintable
        {
            void Print();
        }

        class MyPrintable : IPrintable
        {
            public void Print()
            {
                Console.WriteLine("Printing...");
            }
        }

        class InterfaceExample<T> where T : IPrintable
        {
            public void Print(T obj)
            {
                obj.Print();
            }
        }

        #endregion


        #region Q11 base class

        class Animal { }
        class Dog : Animal { }

        class BaseExample<T> where T : Animal { }

        #endregion


        #region Q12 multiple constraints

        class MultiExample<T> where T : class, new() { }

        #endregion


        #region Q14 SafeList

        class SafeList<T>
        {
            private List<T> list = new List<T>();

            public void Add(T item)
            {
                list.Add(item);
            }

            public T Get(int index)
            {
                if (index < 0 || index >= list.Count)
                    return default(T);

                return list[index];
            }
        }

        #endregion


        #region Q20 Cache

        class Cache<TKey, TValue>
        {
            class CacheItem
            {
                public TValue Value;
                public DateTime Expiry;
            }

            private Dictionary<TKey, CacheItem> data = new Dictionary<TKey, CacheItem>();

            public void Add(TKey key, TValue value, int seconds)
            {
                data[key] = new CacheItem
                {
                    Value = value,
                    Expiry = DateTime.Now.AddSeconds(seconds)
                };
            }

            public TValue Get(TKey key)
            {
                if (data.ContainsKey(key))
                {
                    var item = data[key];

                    if (DateTime.Now < item.Expiry)
                        return item.Value;

                    data.Remove(key);
                }

                return default(TValue);
            }

            public bool Contains(TKey key)
            {
                return data.ContainsKey(key);
            }

            public void Remove(TKey key)
            {
                data.Remove(key);
            }
        }

        #endregion

    }
}