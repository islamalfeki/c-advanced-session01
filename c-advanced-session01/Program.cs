using c_advanced_session01.BaseClassConstraint;
using c_advanced_session01.CompleteExercise;
using c_advanced_session01.ConvarianceAndContravariance;
using c_advanced_session01.GenericInheritance;
using c_advanced_session01.InterfaceConstraint;
using c_advanced_session01.StaticWithGenerics;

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

            //Pair<string, int> pair = new("Age", 25);
            //Console.WriteLine(pair);
            #endregion

            #region Q4
            /*
             * What is a generic method? Write Swap<T> method
             * generic method is a method that declares its own type parameter
             */

            //int a = 5;
            //int b = 3;
            //Console.WriteLine($"A Before Swap : {a}"); // 5
            //Console.WriteLine($"B Before Swap : {b}"); // 3
            //Console.WriteLine();
            //Utility.Swap(ref a, ref b);

            //Console.WriteLine($"A After Swap : {a}"); // 3
            //Console.WriteLine($"B After Swap : {b}"); // 5
            #endregion

            #region Q5
            // Write a generic method FindMax<T> that finds maximum value

            //int[] numbers = { 5, 2, 3, 8, 1, 9, 3 };
            //int max = Utility.FindMax(numbers);
            //Console.WriteLine(max); // 9

            #endregion

            #region Q6
            /*
             * What is a generic interface? Write IRepository<T>
             * A generic interface declares type parameters so implementations can work with any 
             * type.
            */
            #endregion

            #region Q7
            /*
             * What is the 'struct' constraint? Write an example.
             * 
             * where T : struct -> means T is a value type 
             */

            //StructConstraint<int> structConstraint = new StructConstraint<int>(); // True
            //StructConstraint<string> structConstraint1 = new StructConstraint<string>(); // error because string is a reference type and T has struct contraint
            #endregion

            #region Q8
            /*
             * What is the 'class' constraint? Write an example.
             * where T : class -> means T is a reference type (classes, interfaces, delegates, arrays)  
            */

            //ClassConstraint<string> constraint = new ClassConstraint<string>();
            //ClassConstraint<int> constraint = new ClassConstraint<int>(); // error int is a value type 
            #endregion

            #region Q9
            /*
             * What is the 'new()' constraint? Write an example
             * where T : new() requires T to have a public parameterless constructor
             */

            //NewConstraint<List<int>> items = new NewConstraint<List<int>>();
            //List<int> list = items.Create();
            #endregion

            #region Q10
            /*
             * What is the interface constraint? Write an example
             * where T : Interface requires T to implement the interface, so you can call its members.
             * 
             */

            //AreaPrinter<Circle> areaOfCircle = new AreaPrinter<Circle>();
            //areaOfCircle.Print(new Circle(5));

            //AreaPrinter<Rectangle> areaOfRectangle = new AreaPrinter<Rectangle>();
            //areaOfRectangle.Print(new Rectangle(3, 4));
            #endregion

            #region Q11
            /*
             * What is the base class constraint? Write an example
             * where T : BaseClass requires T to be that class or derive from it
             */

            //Zoo<Cat> zoo = new Zoo<Cat>();
            //zoo.MakeSound(new Cat());

            #endregion

            #region Q12
            /*
             * How do you apply multiple constraints? Write an example
             * List them after where T : separated by commas. Order: class / struct first, then base 
             * class, then interfaces, and new() last
             * ex. Box class
             */

            #endregion

            #region Q13
            /*
             * What does the 'default' keyword do in generics?
             * 
             * it gives the default value of the type
             * reference type => null
             * value type => 0
             */

            #endregion

            #region Q14
            /*
             *  Write a SafeList<T> that returns default when the index is invalid.
             */

            //SafeList<int> values = new SafeList<int>();
            //values.Add(1);
            //values.Add(2);
            //values.Add(3);
            //Console.WriteLine(values.GetAt(0));
            //Console.WriteLine(values.GetAt(3)); // 0  default

            //SafeList<string> names = new SafeList<string>();
            //names.Add("Ahmed");
            //names.Add("Mohamed");

            //Console.WriteLine(names.GetAt(3)); // null default

            #endregion

            #region Q15
            /*
             * What is covariance? Explain the 'out' keyword
             * Covariance allows a method to return a more derived type than originally specified
             * out keyword means T can only be used as an output (return type), never as a method parameter
             */

            //IBasket<Apple> appleBasket = new AppleProvider();
            //IBasket<Fruit> fruitBasket = appleBasket;   // covariance => Assign derived to base
            // Apple Basket IS A Fruit Basket
            #endregion

            #region Q16
            /*
             * What is contravariance? Explain the 'in' keyword
             * Contravariance allows a method to accept arguments of a less derived type.
             * Assigning Base to Derived
             * In keyword means T can only be used as an input (method parameter)
             */

            //IEater<Fruit> fruitEater = new FruitEater();
            //IEater<Apple> appleEater = fruitEater; // contravariance => base to derived
            // Fruit eater can be Apple eater
            #endregion

            #region Q17
            /*
             *  What is the difference between covariance and contravariance?
             *  
             *  Covariance => * using out keyword so T can only be return type not parameter
             *                * same direction as inheritance  assign derived to base
             *                * A provider of apple IS A provider of fruit
             *                * (Producer)
             *                
             *  Contravariance => * using in keyword so T can be only input parameter not return type
             *                    * Reversing dirction of inheritance assign base to derived
             *                    * A Fruit eater CAN BE apple eater 
             *                    * (Consumer)
             */
            #endregion

            #region Q18
            /*
             * How do static members work in generic types?
             * static with generics makes a copy for each type
             */

            //Counter<int>.Increment();
            //Counter<int>.Increment();
            //Counter<int>.Increment();
            //Counter<int>.Increment();
            //Counter<string>.Increment();
            //Counter<string>.Increment();
            //Counter<string>.Increment();
            //Counter<string>.Increment();

            //Console.WriteLine(Counter<int>.Count);
            //Console.WriteLine(Counter<string>.Count);
            #endregion

            #region Q19
            /*
             * How can you inherit from a generic class?
             * IntList inherit from MyList 
             */

            //IntList intList = new IntList();
            //intList.Add(1);
            //intList.Add(2);
            //intList.Add(3);
            //intList.Add(4);
            //Console.WriteLine(intList.Count);
            //int total = intList.Sum();
            //Console.WriteLine(total);
            #endregion

            #region Q20
            /*
             * Complete Exercise - Create a generic Cache<TKey, TValue>
             * with Add, Get, Remove, Contains, and expiration support.
             */

            Cache<string, int> cache = new Cache<string, int>();
            cache.Add("a", 100, 5);
            cache.Add("b", 300, 2);

            Console.WriteLine(cache.Get("a")); //100
            Console.WriteLine(cache.Get("b")); //300

            Console.WriteLine($"Removing b: {cache.Remove("b")}"); // True

            Console.WriteLine($"Cache Contains a: {cache.Contains("a")}"); // True
            Console.WriteLine($"Cache Contains b: {cache.Contains("b")}"); // False

            #endregion
        }
    }
}
