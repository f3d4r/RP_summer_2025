using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib.Tests;

public class Point2DTests
{
    [Theory]
    [MemberData(nameof(DistanceTestData))]

    public void Can_distance_to_point(Point2D a, Point2D b, double expected)
    {
        double result = a.DistanceTo(b);
        Assert.Equal(expected, result, precision: Vector3.Precision);
    }

    public static TheoryData<Point2D, Point2D, double> DistanceTestData()
    {
        return new TheoryData<Point2D, Point2D, double>
        {
            { new Point2D(0, 0), new Point2D(3, 4), 5 },
            { new Point2D(-1, -1), new Point2D(1, 1), Math.Sqrt(8) },

            // Та же точка
            { new Point2D(1, 1), new Point2D(1, 1), 0 },

            // Случаи с отрицательными координатами
            { new Point2D(-3, -4), new Point2D(0, 0), 5 },

            // Перемещение влево и вниз
            { new Point2D(-2, -2), new Point2D(-5, -6), 5 },

            // Десятичные координаты
            { new Point2D(1.5, 2.5), new Point2D(4.5, 6.5), 5 },          // смещение по диагонали
            { new Point2D(0.1, 0.1), new Point2D(0.1, 0.1), 0 },          // совпадающие дробные точки
            { new Point2D(0.1, 0.1), new Point2D(0.1, 5.1), 5 },          // по оси Y

            // Дальние точки
            { new Point2D(1000, 1000), new Point2D(2000, 2000), Math.Sqrt(2000000) },
            { new Point2D(-1000, -1000), new Point2D(-2000, -2000), 1414.2135623731 },

            // Одна ось отличается
            { new Point2D(0, 0), new Point2D(0, 5), 5 },
            { new Point2D(0, 0), new Point2D(5, 0), 5 },
        };
    }
}