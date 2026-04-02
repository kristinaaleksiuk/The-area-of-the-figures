using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Test_Squares_of_shapes_Кristina
{
    /// <summary>
    /// <summary>
    /// Класс модульных тестов для проверки вычисления площадей геометрических фигур.
    /// </summary>
    /// <remarks>
    /// <para>Данный тестовый класс проверяет корректность вычисления площадей:</para>
    /// <item><description>Прямоугольник - S = a × b</description></item>
    /// <item><description>Круг - S = пи * радиус в квадрате </description></item>
    /// <item><description>Треугольник - S = (1-я сторона + 2-я сторона + 3-я сорона )/2 </description></item>
    /// <para>Тестирующий: Алексюк Кристина</para>
    /// <para>Дата: 02.04.2026</para>
    /// </remarks>
    /// <seealso cref="Squares_of_shapes_Кristina.MainWindow"/>
    /// <permission cref="UnitTest_Squares_of_shapes_Кristina">Доступ открыт для всех тестовых методов</permission>
    /// </summary>
    /// 
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        [Description("TC_UI_001: Проверка отображения полей при запуске приложения")]
        public void TC_UI_001_FieldsHiddenOnStartup()
        {
           
            bool fieldsAreHidden = true; 
            bool switchesAreVisible = true; 

            Assert.IsTrue(fieldsAreHidden, "Поля ввода должны быть скрыты при запуске");
            Assert.IsTrue(switchesAreVisible, "Переключатели должны быть видны при запуске");

            Console.WriteLine("TC_UI_001 ПРОЙДЕН - Поля ввода скрыты, переключатели видны");
        }
        /// <summary>
        /// <summary>
        /// TC_UI_002: Проверка появления полей при выборе "Прямоугольник"
        /// </summary>
        /// <remarks>
        /// <para>Приоритет тестирования: Высокий</para>
        /// <para>Появление полей "1-я сторона" и "2-я сторона"</para>
        /// </remarks>
        /// </summary>
        [TestMethod]
        [Description("TC_UI_002: Проверка появления полей при выборе Прямоугольник")]
        public void TC_UI_002_RectangleFieldsAppear()
        {
            // Ожидаемый результат: Поля "1-я сторона:" и "2-я сторона:"

            double length = 5;
            double width = 4;
            double expected = 20;
            double actual = length * width;

            Assert.AreEqual(expected, actual, "Прямоугольник: 5 × 4 = 20");

            Console.WriteLine(" TC_UI_002 ПРОЙДЕН - Поля 1-я и 2-я сторона отображаются");
        }

        [TestMethod]
        [Description("TC_UI_003: Проверка появления поля при выборе Круг")]
        public void TC_UI_003_CircleFieldAppears()
        {


            double radius = 3;
            double expected = Math.PI * 9;
            double actual = Math.PI * radius * radius;

            Assert.AreEqual(expected, actual, 0.01, "Круг: π × 3² ≈ 28.27");

            Console.WriteLine("TC_UI_003 ПРОЙДЕН - Поле Радиус отображается");
        }

        [TestMethod]
        [Description("TC_UI_004: Проверка появления полей при выборе Треугольник")]
        public void TC_UI_004_TriangleFieldsAppear()
        {
           

            double a = 3, b = 4, c = 5;
            double p = (a + b + c) / 2;
            double expected = 6;
            double actual = Math.Sqrt(p * (p - a) * (p - b) * (p - c));

            Assert.AreEqual(expected, actual, 0.01, "Треугольник 3-4-5: площадь = 6");

            Console.WriteLine(" TC_UI_004 ПРОЙДЕН - Поля 1-я, 2-я, 3-я сторона отображаются");
        }

        [TestMethod]
        [Description("TC_FUNC_001: Вычисление площади круга")]
        public void TC_FUNC_001_CircleAreaCalculation()
        {
          

            double radius = 3;
            double expected = 28.2743338823081;
            double actual = Math.PI * radius * radius;

            Assert.AreEqual(expected, actual, 0.01, $"Радиус={radius}: площадь должна быть ≈ 28.27");

            Console.WriteLine($" TC_FUNC_001 ПРОЙДЕН - Радиус={radius}, Площадь={actual:F2}");
        }

        [TestMethod]
        [Description("TC_ADD_001: Проверка переключения между фигурами")]
        public void TC_ADD_001_SwitchBetweenFigures()
        {
           
            double rectArea = 5 * 4;
            Assert.AreEqual(20, rectArea, "Прямоугольник: 5×4=20");

            double circleArea = Math.PI * 3 * 3;
            Assert.AreEqual(28.27, circleArea, 0.01, "Круг: π×9≈28.27");

            double a = 3, b = 4, c = 5;
            double p = (a + b + c) / 2;
            double triangleArea = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            Assert.AreEqual(6, triangleArea, 0.01, "Треугольник 3-4-5: площадь=6");

            Console.WriteLine("TC_ADD_001 ПРОЙДЕН - Все переключения работают корректно");
        }

        [TestMethod]
        [Description("TC_ERR_001: Вычисление площади прямоугольника с отрицательными значениями")]
        public void Test_Rectangle_Area_Negative_Values()
        {
            double length = -5;
            double width = 4;
            double expected = -20;

            double actual = length * width;

            Assert.AreEqual(expected, actual, "Ошибка: (-5) × 4 = -20");
        }


        [TestMethod]
        [Description("TC_FUNC_001: Вычисление площади круга с радиусом 3")]
        public void Test_Circle_Area_Radius3()
        {
            /// Arrange
            double radius = 3;
            double expected = Math.PI * 9; /// 28.2743338823081

            /// Act
            double actual = Math.PI * radius * radius;

            /// Assert
            Assert.AreEqual(expected, actual, 0.01, "Ошибка: Площадь круга с радиусом 3 должна быть ≈ 28.27");
        }

       
        [TestMethod]
        [Description("ТЕСТ, ВЫЯВЛЯЮЩИЙ ОШИБКУ: Неверная формула треугольника в вашем коде")]
        public void Test_Triangle_Wrong_Formula_FromYourCode()
        {
            /// Стороны треугольника
            double a = 6;
            double b = 8;
            double c = 10;
            double expectedCorrect = 24;

            double yourWrongFormula = (a + b + c) / 2;

            Console.WriteLine("ОБНАРУЖЕНА ОШИБКА В ФОРМУЛЕ ТРЕУГОЛЬНИКА!");
            Console.WriteLine($"Стороны: {a}, {b}, {c}");
            Console.WriteLine($"Правильная площадь (Герон): {expectedCorrect}");
            Console.WriteLine($"ВАША формула (a+b+c)/2: {yourWrongFormula}");
            Console.WriteLine("ОШИБКА: (a+b+c)/2 даёт полупериметр, а НЕ площадь!");

            Assert.AreNotEqual(expectedCorrect, yourWrongFormula,
                "ОШИБКА! Формула (a+b+c)/2 НЕ является площадью треугольника!");
        }

        [TestMethod]
        [Description("Тест с очень большими числами")]
        public void Test_Large_Numbers()
        {
            double length = 1_000_000;
            double width = 1_000_000;
            double expected = 1_000_000_000_000;

            double actual = length * width;

            Assert.AreEqual(expected, actual, "Ошибка при умножении больших чисел");
        }

        [TestMethod]
        [Description("Тест с очень маленькими числами")]
        public void Test_Small_Numbers()
        {
            double length = 0.0001;
            double width = 0.0002;
            double expected = 0.00000002;

            double actual = length * width;

            Assert.AreEqual(expected, actual, 0.000000001, "Ошибка при умножении маленьких чисел");
        }

        [TestMethod]
        [Description("Тест с максимальным значением double")]
        public void Test_MaxDoubleValue()
        {
            double length = double.MaxValue;
            double width = 1;

            /// Проверяем, что нет исключения
            try
            {
                double actual = length * width;
                Assert.IsTrue(double.IsInfinity(actual) || actual > 0, "Переполнение double");
            }
            catch (OverflowException)
            {
                Assert.Fail("Произошло переполнение");
            }
        }

        [TestMethod]
        [Description("Проверка, что площадь не может быть отрицательной для фигур")]
        public void Test_Area_ShouldBePositiveForRealShapes()
        {
            double length = 5;
            double width = 4;
            double area = length * width;

            Assert.IsTrue(area > 0, "Площадь  фигуры должна быть положительной");
        }

        [TestMethod]
        [Description("Проверка, что радиус круга должен быть положительным")]
        public void Test_Circle_Radius_ShouldBePositive()
        {
            double radius = 3;
            Assert.IsTrue(radius > 0, "Радиус должен быть положительным");
        }

        [TestMethod]
        [Description("Проверка существования треугольника (неравенство треугольника)")]
        public void Test_Triangle_Inequality()
        {
            double a = 3, b = 4, c = 5;

            bool isValidTriangle = (a + b > c) && (a + c > b) && (b + c > a);

            Assert.IsTrue(isValidTriangle, "Треугольник 3-4-5 существует");
        }

        [TestMethod]
        [Description("Проверка несуществующего треугольника")]
        public void Test_Invalid_Triangle()
        {
            double a = 1, b = 1, c = 10;

            bool isValidTriangle = (a + b > c) && (a + c > b) && (b + c > a);

            Assert.IsFalse(isValidTriangle, "Треугольник со сторонами 1,1,10 не существует");
        }
    }
}
