// 3.1
using System;

//class Point2D
//{
//    private double _x;
//    private double _y;

//    private static int _count = 0;

//    public static int Count
//    {
//        get { return _count; }
//    }

//    public double X
//    {
//        get { return _x; }
//        set { _x = value; }
//    }

//    public double Y
//    {
//        get { return _y; }
//        set { _y = value; }
//    }
//    public Point2D()
//    {
//        _x = 0;
//        _y = 0;
//        _count++;
//    }
//    public Point2D(double x, double y)
//    {
//        _x = x;
//        _y = y;
//        _count++;
//    }
//    public Point2D(Point2D other)
//    {
//        _x = other._x;
//        _y = other._y;
//        _count++;
//    }

//    public double DistanceTo(Point2D other)
//    {
//        double dx = _x - other._x;
//        double dy = _y - other._y;

//        return Math.Sqrt(dx * dx + dy * dy);
//    }

//    public Point2D Midpoint(Point2D other)
//    {
//        double mx = (_x + other._x) / 2;
//        double my = (_y + other._y) / 2;

//        return new Point2D(mx, my);
//    }

//    public bool IsOrigin()
//    {
//        return _x == 0 && _y == 0;
//    }

//    public static double Distance(Point2D a, Point2D b)
//    {
//        double dx = a._x - b._x;
//        double dy = a._y - b._y;

//        return Math.Sqrt(dx * dx + dy * dy);
//    }

//    public override string ToString()
//    {
//        return _x.ToString("0.00") + "; " + _y.ToString("0.00");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Point2D p1 = new Point2D(3, 4);
//        Point2D p2 = new Point2D(0, 0);
//        Point2D p3 = new Point2D(5, 6);
//        Point2D p4 = new Point2D(-2, 7);
//        Point2D p5 = new Point2D(p1);

//        Console.WriteLine("Points:");
//        Console.WriteLine(p1);
//        Console.WriteLine(p2);
//        Console.WriteLine(p3);
//        Console.WriteLine(p4);
//        Console.WriteLine(p5);

//        Console.WriteLine("Distances:");
//        Console.WriteLine(Point2D.Distance(p1, p2));
//        Console.WriteLine(Point2D.Distance(p1, p3));
//        Console.WriteLine(p1.DistanceTo(p4));


//        Console.WriteLine("Midpoint p1-p3: " + p1.Midpoint(p3));


//        Console.WriteLine("Is origin:");
//        Console.WriteLine("p1: " + p1.IsOrigin());
//        Console.WriteLine("p2: " + p2.IsOrigin());

//        Console.WriteLine("Total points created: " + Point2D.Count);
//    }
//}


// 3.2
//class Temperature
//{
//    private double _celsius;

//    public double Celsius
//    {
//        get
//        {
//            return _celsius;
//        }
//        set
//        {
//            if (value < -273.15)
//            {
//                throw new ArgumentException("Температура не може бути нижче абсолютного нуля (-273.15°C)");
//            }

//            _celsius = value;
//        }
//    }
//    public double Fahrenheit
//    {
//        get
//        {
//            return _celsius * 9 / 5 + 32;
//        }
//    }

//    public double Kelvin
//    {
//        get
//        {
//            return _celsius + 273.15;
//        }
//    }

//    public Temperature(double celsius)
//    {
//        Celsius = celsius;
//    }
//    public Temperature()
//    {
//        Celsius = 20;
//    }
//    public static Temperature FromFahrenheit(double f)
//    {
//        double c = (f - 32) * 5 / 9;
//        return new Temperature(c);
//    }

//    public static Temperature FromKelvin(double k)
//    {
//        double c = k - 273.15;
//        return new Temperature(c);
//    }

//    public bool IsFreezing()
//    {
//        return _celsius <= 0;
//    }

//    public bool IsBoiling()
//    {
//        return _celsius >= 100;
//    }

//    public string GetState()
//    {
//        if (_celsius <= 0)
//        {
//            return "Лід";
//        }
//        else if (_celsius >= 100)
//        {
//            return "Пара";
//        }
//        else
//        {
//            return "Вода";
//        }
//    }

//    public override string ToString()
//    {
//        return _celsius.ToString("0.0") + "°C | " +
//               Fahrenheit.ToString("0.0") + "°F | " +
//               Kelvin.ToString("0.0") + "K | " +
//               GetState();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Temperature t1 = new Temperature(-10);
//        Temperature t2 = new Temperature();
//        Temperature t3 = Temperature.FromFahrenheit(212);
//        Temperature t4 = Temperature.FromKelvin(273.15);

//        Console.WriteLine(t1);
//        Console.WriteLine(t2);
//        Console.WriteLine(t3);
//        Console.WriteLine(t4);

//        Console.WriteLine();

//        Console.WriteLine("Перевірки:");
//        Console.WriteLine("t1 freezing: " + t1.IsFreezing());
//        Console.WriteLine("t3 boiling: " + t3.IsBoiling());
//    }
//}

// 3.3

//class Point2D
//{
//    private double _x;
//    private double _y;

//    private static int _count = 0;

//    public static int Count
//    {
//        get { return _count; }
//    }

//    public double X
//    {
//        get { return _x; }
//        set { _x = value; }
//    }

//public double Y
//{
//get { return _y; }
//set { _y = value; }
//}
//    public Point2D()
//    {
//        _x = 0;
//        _y = 0;
//        _count++;
//    }
//    public Point2D(double x, double y)
//    {
//        _x = x;
//        _y = y;
//        _count++;
//    }
//    public Point2D(Point2D other)
//    {
//        _x = other._x;
//        _y = other._y;
//        _count++;
//    }

//     ~Point2D()
//    {
//        _count--;
//        Console.WriteLine("Point2D object destroyed");
//    }

//    public double DistanceTo(Point2D other)
//        {
//        double dx = _x - other._x;
//        double dy = _y - other._y;

//        return Math.Sqrt(dx * dx + dy * dy);
//    }

//    public Point2D Midpoint(Point2D other)
//    {
//        double mx = (_x + other._x) / 2;
//        double my = (_y + other._y) / 2;

//        return new Point2D(mx, my);
//    }

//    public bool IsOrigin()
//    {
//        return _x == 0 && _y == 0;
//    }

//    public static double Distance(Point2D a, Point2D b)
//    {
//        double dx = a._x - b._x;
//        double dy = a._y - b._y;

//        return Math.Sqrt(dx * dx + dy * dy);
//    }

//    public override string ToString()
//    {
//        return _x.ToString("0.00") + "; " + _y.ToString("0.00");    
//    }
//}

//class Program
//{


//    static void CreatePoints()
//    {
//        Point2D p1 = new Point2D(1, 1);
//        Point2D p2 = new Point2D(2, 2);
//        Point2D p3 = new Point2D(3, 3);

//        Console.WriteLine("Inside method Count: " + Point2D.Count);
//    }
//    static void Main()
//    {
//        CreatePoints();

//        Console.WriteLine("After method Count: " + Point2D.Count);

//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        Console.WriteLine("After GC Count: " + Point2D.Count);
//    }
//}

// 4


using System.Collections.Generic;

class Recipe
{
    private string _name;
    private string _author;
    private int _cookingTime;
    private string _category;
    private int _servings;

    private static int _count = 0;

    public static int Count
    {
        get { return _count; }
    }

    public List<string> Ingredients { get; set; }
    public string Name
    {
        get { return _name; }
        set
        {
            string val = value.Trim();
            if (val == "")
            {
                throw new ArgumentException("Name не може бути порожнім");
            }
            _name = val;
        }
    }

    public string Author
    {
        get { return _author; }
        set
        {
            string val = value.Trim();
            if (val == "")
            {
                throw new ArgumentException("Author не може бути порожнім");
            }
            _author = val;
        }
    }

    public int CookingTime
    {
        get { return _cookingTime; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("CookingTime має бути > 0");
            }
            _cookingTime = value;
        }
    }

    public string Category
    {
        get { return _category; }
        set
        {
            _category = value.Trim();
        }
    }

    public int Servings
    {
        get { return _servings; }
        set
        {
            if (value < 1 || value > 100)
            {
                throw new ArgumentException("Servings 1-100");
            }
            _servings = value;
        }
    }
    public string Complexity
    {
        get
        {
            if (_cookingTime <= 30)
            {
                return "Легко";
            }
            else if (_cookingTime <= 60)
            {
                return "Середньо";
            }
            else
            {
                return "Складно";
            }
        }
    }

    public int IngredientsCount
    {
        get
        {
            return Ingredients.Count;
        }
    }

    public Recipe(string name, string author, int cookingTime, string category)
    {
        Name = name;
        Author = author;
        CookingTime = cookingTime;
        Category = category;
        Servings = 4;

        Ingredients = new List<string>();

        _count++;
    }

    public Recipe(string name, int cookingTime)
    {
        Name = name;
        Author = "Невідомий";
        CookingTime = cookingTime;
        Category = "Загальне";
        Servings = 4;

        Ingredients = new List<string>();

        _count++;
    }
    public Recipe(Recipe other)
    {
        Name = other.Name;
        Author = other.Author;
        CookingTime = other.CookingTime;
        Category = other.Category;
        Servings = other.Servings;

        Ingredients = new List<string>();

        _count++;
    }

    public void AddIngredient(string ingredient)
    {
        string ing = ingredient.Trim();

        if (ing == "")
        {
            return;
        }

        foreach (string item in Ingredients)
        {
            if (item.ToLower() == ing.ToLower())
            {
                return;
            }
        }

        Ingredients.Add(ing);
    }

    public bool RemoveIngredient(string ingredient)
    {
        string ing = ingredient.Trim().ToLower();

        for (int i = 0; i < Ingredients.Count; i++)
        {
            if (Ingredients[i].ToLower() == ing)
            {
                Ingredients.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public bool ContainsIngredient(string ing)
    {
        string search = ing.ToLower();

        foreach (string item in Ingredients)
        {
            if (item.ToLower() == search)
            {
                return true;
            }
        }

        return false;
    }

    public Recipe Scale(int newServings)
    {
        Recipe newRecipe = new Recipe(this);
        newRecipe.Servings = newServings;
        return newRecipe;
    }

    public override string ToString()
    {
        return Name + " | Автор: " + Author + " | " +
               CookingTime + " хв | " +
               Complexity + " | " +
               Servings + " порцій | " +
               IngredientsCount + " інгредієнтів";
    }

    public static Recipe[] FindByIngredient(Recipe[] recipes, string ingredient)
    {
        List<Recipe> result = new List<Recipe>();

        foreach (Recipe rec in recipes)
        {
            if (rec.ContainsIngredient(ingredient))
            {
                result.Add(rec);
            }
        }

        return result.ToArray();
    }

    public static Recipe GetQuickest(Recipe[] recipes)
    {
        if (recipes.Length == 0)
        {
            return null;
        }

        Recipe min = recipes[0];

        foreach (Recipe r in recipes)
        {
            if (r.CookingTime < min.CookingTime)
            {
                min = r;
            }
        }

        return min;
    }
}


//class Program
//{
//    static void Main()
//    {
//        Recipe r1 = new Recipe("Борщ", "Бабуся", 90, "Супи");
//        Recipe r2 = new Recipe("Салат", 15);
//        Recipe r3 = new Recipe("Пюре", "Мама", 40, "Гарнір");
//        Recipe r4 = new Recipe("Паста", "Італієць", 25, "Основне");
//        Recipe r5 = new Recipe("Суп", 50);

//        r1.AddIngredient("Картопля");
//        r1.AddIngredient("Буряк");

//        r2.AddIngredient("Картопля");
//        r2.AddIngredient("Огірок");

//        r3.AddIngredient("Картопля");

//        r4.AddIngredient("Сир");

//        r5.AddIngredient("Морква");

//        r2.RemoveIngredient("Огірок");

//        Recipe scaled2 = r1.Scale(2);
//        Recipe scaled8 = r1.Scale(8);

//        Console.WriteLine(scaled2);
//        Console.WriteLine(scaled8);

//        Recipe[] all = new Recipe[] { r1, r2, r3, r4, r5 };

//        Console.WriteLine("\nЗ картоплею:");
//        Recipe[] withPotato = Recipe.FindByIngredient(all, "картопля");

//        foreach (Recipe r in withPotato)
//        {
//            Console.WriteLine(r);
//        }


//        Array.Sort(all, (a, b) => a.CookingTime.CompareTo(b.CookingTime));

//        Console.WriteLine("\nВідсортовано:");
//        foreach (Recipe r in all)
//        {
//            Console.WriteLine(r);
//        }

//        Console.WriteLine("\nНайшвидший:");
//        Console.WriteLine(Recipe.GetQuickest(all));
//    }
//}


// СР

class CookBook
{
    public string Title { get; set; }

    private List<Recipe> recipes;

    public CookBook(string title)
    {
        Title = title;
        recipes = new List<Recipe>();
    }

    public void Add(Recipe recipe)
    {
        recipes.Add(recipe);
    }

    public bool Remove(string name)
    {
        for (int i = 0; i < recipes.Count; i++)
        {
            if (recipes[i].Name.ToLower() == name.ToLower())
            {
                recipes.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public List<Recipe> FindByCategory(string category)
    {
        List<Recipe> result = new List<Recipe>();

        foreach (Recipe r in recipes)
        {
            if (r.Category.ToLower() == category.ToLower())
            {
                result.Add(r);
            }
        }

        return result;
    }

    public List<string> GetShoppingList(Recipe r)
    {
        List<string> list = new List<string>();

        foreach (string ing in r.Ingredients)
        {
            list.Add(ing);
        }

        return list;
    }


    public Dictionary<string, int> GetStats()
    {
        Dictionary<string, int> stats = new Dictionary<string, int>();

        foreach (Recipe r in recipes)
        {
            if (stats.ContainsKey(r.Category))
            {
                stats[r.Category]++;
            }
            else
            {
                stats[r.Category] = 1;
            }
        }

        return stats;
    }

    public void PrintMenu(string category)
    {
        Console.WriteLine("=== Меню: " + category + " ===");

        foreach (Recipe r in recipes)
        {
            if (r.Category.ToLower() == category.ToLower())
            {
                Console.WriteLine(
                    r.Name + " | " +
                    r.Complexity + " | " +
                    r.CookingTime + " хв"
                );
            }
        }
    }
}



class Program
{
    static void Main()
    {
        CookBook book = new CookBook("Моя кулінарна книга");

        Recipe r1 = new Recipe("Борщ", "Бабуся", 90, "Супи");
        Recipe r2 = new Recipe("Салат", 15);
        Recipe r3 = new Recipe("Пюре", "Мама", 40, "Гарнір");

        r1.AddIngredient("Картопля");
        r1.AddIngredient("Буряк");

        r2.AddIngredient("Огірок");

        r3.AddIngredient("Картопля");

        book.Add(r1);
        book.Add(r2);
        book.Add(r3);

        book.PrintMenu("Супи");


        Console.WriteLine("\nСтатистика:");
        var stats = book.GetStats();

        foreach (var pair in stats)
        {
            Console.WriteLine(pair.Key + ": " + pair.Value);
        }


        Console.WriteLine("\nСписок покупок для Борщу:");
        var list = book.GetShoppingList(r1);

        foreach (string item in list)
        {
            Console.WriteLine(item);
        }

        book.Remove("Салат");

        Console.WriteLine("\nПісля видалення:");
        book.PrintMenu("Загальне");
    }
}
