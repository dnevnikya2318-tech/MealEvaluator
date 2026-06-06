using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Media.Media3D;

namespace MealEvaluator
{
    public class Meal : INotifyPropertyChanged
    {
        public int Id { get; set; }
        
        public double Weight { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Fat { get; set; }
        public double Carbs { get; set; }

        public Meal(ObservableCollection<Ingredient> ingredients, bool isHeated, double weight = 0)
        {
            
            double initWeight = 0;
            double fullCalories = 0;
            double fullProtein = 0;
            double fullFat = 0;
            double fullCarbs = 0;
            foreach (Ingredient i in ingredients)
            {
                // Count initial weight
                initWeight += i._weight;
                // Count Calories
                fullCalories += i._calories * i._weight / 100;
                // Count Nutritions
                fullProtein += i._protein * i._weight / 100;
                fullFat += i._fat * i._weight    / 100;
                fullCarbs += i._carbs * i._weight / 100;
            }
            if (isHeated)
            {
                this.Weight = weight;
            }
            else
            {
                this.Weight = initWeight;
            }
            this.Calories = fullCalories / this.Weight * 100;
            this.Protein = fullProtein / this.Weight * 100;
            this.Fat = fullFat / this.Weight * 100;
            this.Carbs = fullCarbs / this.Weight * 100;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
