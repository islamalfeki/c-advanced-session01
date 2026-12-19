namespace c_advanced_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* 
             * What is a generic class? Why use generics?
             * 
             * Generic class is a class that can have more than one type parameter
             * 
             * Why use generics?
             * 
             * Because of :
             * Type Saftey -> error are caught at compile time
             * reusablility -> one implementation works for many types
             * Better Performance -> no boxing - unboxing for value types
             * Cleaner Code -> avoids code duplication
             * 
            */
            #endregion

            #region Q2
            // Write a generic class Container<T> with Add and Get methods.
            #endregion

            #region Q3
            /*
             * What are multiple type parameters? Write Pair<TKey, TValue>
             * A generic type can declare more than one type parameter
             */

            Pair<string, int> pair = new("Age", 25);
            Console.WriteLine(pair);
            #endregion
        }
    }
}
