using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Runtime.CompilerServices;

namespace MealEvaluator
{
    public class Ingredient : INotifyPropertyChanged
    {
        public string _name;
        public double _weight;
        public double _calories;
        public double _protein;
        public double _fat;
        public double _carbs;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }
        public double Weight
        {
            get => _weight;
            set { _weight = value; OnPropertyChanged(); }
        }
        public double Calories
        {
            get => _calories;
            set { _calories = value; OnPropertyChanged(); }
        }
        public double Protein
        {
            get => _protein;
            set { _protein = value; OnPropertyChanged(); }
        }
        public double Fat
        {
            get => _fat;
            set { _fat = value; OnPropertyChanged(); }
        }
        public double Carbs
        {
            get => _carbs;
            set { _carbs = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
