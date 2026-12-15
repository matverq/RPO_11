using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace prac11_RPO
{
    public partial class UserWindow : Window
    {
        Recipe _current;

        public UserWindow()
        {
            InitializeComponent();
            RecipesList.AddHandler(AppEvents.ServingsChangedEvent, new RoutedEventHandler(OnServingsChanged));

            var nodes = new List<TreeNode>();
            foreach (var group in DataStore.Recipes.GroupBy(r => r.Cuisine))
            {
                var c = new TreeNode { Name = group.Key, Cuisine = group.Key };
                foreach (var type in group.GroupBy(r => r.DishType))
                    c.Children.Add(new TreeNode { Name = type.Key, Cuisine = group.Key, DishType = type.Key });
                nodes.Add(c);
            }
            Tree.ItemsSource = nodes;

            RecipesList.ItemsSource = DataStore.Recipes;
            RecipesList.SelectedIndex = 0;
        }

        void Tree_Selected(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (Tree.SelectedItem is TreeNode n)
            {
                var list = DataStore.Recipes.Where(r =>
                    (n.Cuisine == null || r.Cuisine == n.Cuisine) &&
                    (n.DishType == null || r.DishType == n.DishType)).ToList();
                RecipesList.ItemsSource = list;
                if (list.Count > 0) RecipesList.SelectedIndex = 0;
            }
        }

        void Recipe_Selected(object sender, SelectionChangedEventArgs e)
        {
            if (RecipesList.SelectedItem is Recipe r)
            {
                _current = r;
                TitleText.Text = r.Title;
                Grid.ItemsSource = r.Ingredients;
            }
        }

        void Servings_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox cb && cb.DataContext is Recipe)
                cb.RaiseEvent(new RoutedEventArgs(AppEvents.ServingsChangedEvent, cb));
        }

        void OnServingsChanged(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is ComboBox cb && cb.DataContext is Recipe r)
            {
                if (r.Ingredients.Any(i => i.Unit == "щепотка" && i.BaseQty * r.Servings > 3))
                {
                    MessageBox.Show("Щепоток не больше 3!");
                    r.Servings = r.LastValidServings;
                    return;
                }

                r.LastValidServings = r.Servings;
                foreach (var i in r.Ingredients)
                {
                    i.Qty = Math.Round(i.BaseQty * r.Servings, 2);
                    if (i.Unit == "щепотка" && i.Qty > 3) i.Qty = 3;
                }
            }
        }

        void Unit_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox cb && cb.DataContext is Ingredient i && _current != null)
            {
                if (i.Unit == "щепотка" && i.Qty > 3)
                {
                    MessageBox.Show("Максимум 3 щепотки!");
                    i.Qty = 3;
                }
            }
        }
    }
}