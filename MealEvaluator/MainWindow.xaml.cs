using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MealEvaluator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private bool _isHeated;
        public bool IsHeated
        {
            get => _isHeated;
            set
            {
                _isHeated = value;
                OnPropertyChanged();
            }
        }

        public double _weight;
        public double Weight
        {
            get => _weight;
            set 
            { 
                _weight = value; 
                OnPropertyChanged(); 
            }
        }

        public ObservableCollection<Ingredient> Ingredients { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            Ingredients = new ObservableCollection<Ingredient>
            {
                new Ingredient { Name = "", Weight = 0, Calories = 0, Protein = 0, Fat = 0, Carbs = 0 }
            };

            ingredientsDataGrid.ItemsSource = Ingredients;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Meal meal = new Meal(Ingredients, _isHeated, _weight);
            MessageBox.Show($"Калории: {meal.Calories:F2}\n" +
                            $"Белки: {meal.Protein:F2}\n" +
                            $"Жиры: {meal.Fat:F2}\n" +
                            $"Углеводы: {meal.Carbs:F2}");
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void CheckBox_Checked_1(object sender, RoutedEventArgs e)
        {

        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}