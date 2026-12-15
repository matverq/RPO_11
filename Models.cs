using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace prac11_RPO
{
    public class Ingredient : INotifyPropertyChanged
    {
        private string _name;
        private double _baseQty;
        private double _qty;
        private string _unit;

        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public double BaseQty { get => _baseQty; set { _baseQty = value; OnPropertyChanged(); } }
        public double Qty { get => _qty; set { _qty = value; OnPropertyChanged(); } }
        public string Unit { get => _unit; set { _unit = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }

    public class Recipe : INotifyPropertyChanged
    {
        private int _servings = 1;

        public string Title { get; set; }
        public string Cuisine { get; set; }
        public string DishType { get; set; }
        public int LastValidServings { get; set; } = 1;
        public ObservableCollection<Ingredient> Ingredients { get; set; } = new ObservableCollection<Ingredient>();

        public int Servings
        {
            get => _servings;
            set { _servings = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }

    public class TreeNode
    {
        public string Name { get; set; }
        public string Cuisine { get; set; }
        public string DishType { get; set; }
        public ObservableCollection<TreeNode> Children { get; set; } = new ObservableCollection<TreeNode>();
    }

    // Всплывающее событие для пересчета порций
    public static class AppEvents
    {
        public static readonly RoutedEvent ServingsChangedEvent = EventManager.RegisterRoutedEvent(
            "ServingsChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(AppEvents));
    }

    // Общие данные для всех окон
    public static class DataStore
    {
        public static List<int> ServingsRange { get; } = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        public static List<string> Units { get; } = new List<string> { "г", "мл", "шт", "щепотка" };
        public static List<string> AllIngredients { get; } = new List<string>
        {
            "Соль", "Перец", "Базилик", "Сыр", "Чеснок", "Томаты", "Сливки", "Мука", "Масло", "Мясо"
        };

        public static ObservableCollection<Recipe> Recipes { get; } = CreateData();

        static ObservableCollection<Recipe> CreateData()
        {
            var list = new ObservableCollection<Recipe>();

            var r1 = new Recipe { Title = "Паста", Cuisine = "Итальянская", DishType = "Паста" };
            r1.Ingredients.Add(new Ingredient { Name = "Спагетти", BaseQty = 100, Qty = 100, Unit = "г" });
            r1.Ingredients.Add(new Ingredient { Name = "Соль", BaseQty = 1, Qty = 1, Unit = "щепотка" });

            var r2 = new Recipe { Title = "Пицца", Cuisine = "Итальянская", DishType = "Пицца" };
            r2.Ingredients.Add(new Ingredient { Name = "Мука", BaseQty = 150, Qty = 150, Unit = "г" });
            r2.Ingredients.Add(new Ingredient { Name = "Томаты", BaseQty = 2, Qty = 2, Unit = "шт" });
            r2.Ingredients.Add(new Ingredient { Name = "Базилик", BaseQty = 1, Qty = 1, Unit = "щепотка" });

            var r3 = new Recipe { Title = "Борщ", Cuisine = "Русская", DishType = "Суп" };
            r3.Ingredients.Add(new Ingredient { Name = "Мясо", BaseQty = 200, Qty = 200, Unit = "г" });
            r3.Ingredients.Add(new Ingredient { Name = "Чеснок", BaseQty = 2, Qty = 2, Unit = "шт" });
            r3.Ingredients.Add(new Ingredient { Name = "Перец", BaseQty = 1, Qty = 1, Unit = "щепотка" });

            list.Add(r1);
            list.Add(r2);
            list.Add(r3);
            return list;
        }
    }
}