using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Squares_of_shapes_Кristina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            /// При запуске все поля скрыты, только переключатели
            HideAllFields();
        }

        private void HideAllFields()
        {
            /// Скрываем все поля ввода и подписи
            lblSide1.Visibility = Visibility.Collapsed;
            txtSide1.Visibility = Visibility.Collapsed;
            lblSide2.Visibility = Visibility.Collapsed;
            txtSide2.Visibility = Visibility.Collapsed;
            lblSide3.Visibility = Visibility.Collapsed;
            txtSide3.Visibility = Visibility.Collapsed;
            lblRadius.Visibility = Visibility.Collapsed;
            txtRadius.Visibility = Visibility.Collapsed;

            /// Скрываем результат
            lblAreaTitle.Visibility = Visibility.Collapsed;
            lblAreaValue.Visibility = Visibility.Collapsed;

            /// Очищаем текстовые поля
            txtSide1.Text = "";
            txtSide2.Text = "";
            txtSide3.Text = "";
            txtRadius.Text = "";
        }

        private void Figure_Checked(object sender, RoutedEventArgs e)
        {
            /// Сначала скрываем всё
            HideAllFields();

            /// Включаем кнопку вычисления
            btnCalculate.IsEnabled = true;

            /// Показываем нужные поля в зависимости от выбранной фигуры
            if (rbRectangle.IsChecked == true)
            {
                /// Прямоугольник: нужны 1-я и 2-я стороны
                lblSide1.Visibility = Visibility.Visible;
                txtSide1.Visibility = Visibility.Visible;
                lblSide2.Visibility = Visibility.Visible;
                txtSide2.Visibility = Visibility.Visible;

                lblSide1.Text = "1-я сторона";
                lblSide2.Text = "2-я сторона";
            }
            else if (rbCircle.IsChecked == true)
            {
                /// Круг: нужен радиус
                lblRadius.Visibility = Visibility.Visible;
                txtRadius.Visibility = Visibility.Visible;
            }
            else if (rbTriangle.IsChecked == true)
            {
                /// Треугольник: нужны 1-я и 2-я с третьей стороной 
                lblSide1.Visibility = Visibility.Visible;
                txtSide1.Visibility = Visibility.Visible;
                lblSide2.Visibility = Visibility.Visible;
                txtSide2.Visibility = Visibility.Visible;
                lblSide3.Visibility = Visibility.Visible;
                txtSide3.Visibility = Visibility.Visible;

                lblSide1.Text = "1-я сторона";
                lblSide2.Text = "2-я сторона";
                lblSide3.Text = "3-я сторона";
            }
        }

        private void Figure_Unchecked(object sender, RoutedEventArgs e)
        {
            /// Если ни одна фигура не выбрана, отключаем кнопку
            if (rbRectangle.IsChecked == false &&
                rbCircle.IsChecked == false &&
                rbTriangle.IsChecked == false)
            {
                btnCalculate.IsEnabled = false;
                HideAllFields();
            }
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double area = 0;
                string figureName = "";

                if (rbRectangle.IsChecked == true)
                {
                    figureName = "прямоугольника";
                    double Length1 = Convert.ToDouble(txtSide1.Text);
                    double Length2 = Convert.ToDouble(txtSide2.Text);
                    area = Length1 * Length2;
                }
                else if (rbCircle.IsChecked == true)
                {
                    figureName = "круга";
                    double radius = Convert.ToDouble(txtRadius.Text);
                    area = Math.PI * radius * radius;
                }
                else if (rbTriangle.IsChecked == true)
                {
                    figureName = "треугольника";
                    double Length1 = Convert.ToDouble(txtSide1.Text);
                    double Length2 = Convert.ToDouble(txtSide2.Text);
                    double Length3 = Convert.ToDouble(txtSide3.Text);
                    area = (Length1 + Length2 + Length3) / 2;
                }
                else
                {
                    MessageBox.Show("Выберите вид фигуры!",
                                    "Предупреждение",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                /// Показываем результат
                lblAreaTitle.Visibility = Visibility.Visible;
                lblAreaValue.Visibility = Visibility.Visible;
                lblAreaValue.Text = $"{area} кв. ед.";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: Введите корректные числовые значения!","Ошибка ввода",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}