using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib.Tests;

public class Circle2DTests
{
    [Theory]
    [MemberData(nameof(CenterTestData))]

    public void Can_get_center_data(Point2D p, Point2D expected)
    {
        Assert.Equal((expected.X, expected.Y), (p.X, p.Y));
    }

    public static TheoryData<Point2D, Point2D> CenterTestData()
    {
        return new TheoryData<Point2D, Point2D>()
        {
            { new Point2D(0, 0), new Point2D(0, 0) },
            { new Point2D(3.5, 4.2), new Point2D(3.5, 4.2) },
            { new Point2D(-10, 5), new Point2D(-10, 5) },
            { new Point2D(100, -200), new Point2D(100, -200) },
        };
    }

    [Theory]
    [MemberData(nameof(RadiusTestData))]

    public void Can_get_radius_data(double radius, double expected)
    {
        Assert.Equal(expected, radius);
    }

    public static TheoryData<double, double> RadiusTestData()
    {
        return new TheoryData<double, double>()
        {
            { 0, 0 },
            { 1.2353245632462, 1.2353245632462 },
            { 876231578.2353245632462, 876231578.2353245632462 },
        };
    }

    [Fact]
    public void Cannot_get_radius_data()
    {
        double radius = -0.001;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            Circle2D circle = new Circle2D(new Point2D(1, 1), radius);
        });
    }

    [Theory]
    [MemberData(nameof(DiameterTestData))]

    public void Can_calculate_diameter_data(double radius, double expected)
    {
        Circle2D circle = new Circle2D(new Point2D(1, 1), radius);
        Assert.Equal(expected, circle.Diameter);
    }

    public static TheoryData<double, double> DiameterTestData()
    {
        return new TheoryData<double, double>()
        {
            { 0, 0 },
            { 1, 2 },
            { 1000, 2000 },
            { 2134.34234324, 4268.68468648 },
        };
    }

    [Theory]
    [MemberData(nameof(CircumferenceTestData))]

    public void Can_calculate_circumference(double radius, double expected)
    {
        Circle2D circle = new Circle2D(new Point2D(1, 1), radius);
        Assert.Equal(expected, circle.Circumference);
    }

    public static TheoryData<double, double> CircumferenceTestData()
    {
        return new TheoryData<double, double>()
        {
            { 0, 0 },
            { 1, 6.283185307179586 },
            { 10102012.102012, 63472814.01231216 },
        };
    }

    [Theory]
    [MemberData(nameof(AreaTestData))]

    public void Can_calculate_area(double radius, double expected)
    {
        Circle2D circle = new Circle2D(new Point2D(1, 1), radius);
        Assert.Equal(expected, circle.Area, precision: Vector3.Precision);
    }

    public static TheoryData<double, double> AreaTestData()
    {
        return new TheoryData<double, double>()
        {
            { 0, 0 },
            { 1, Math.PI },
            { 2, Math.PI * 4 },
            { 10, Math.PI * 100 },
            { 1.5, Math.PI * 2.25 },
        };
    }

    [Theory]
    [MemberData(nameof(DistanceToPointTestData))]

    public void Can_distance_point_to_circle(Circle2D circle, Point2D point, double expected)
    {
        Assert.Equal(expected, circle.DistanceTo(point), precision: Vector3.Precision);
    }

    public static TheoryData<Circle2D, Point2D, double> DistanceToPointTestData()
    {
        return new TheoryData<Circle2D, Point2D, double>()
        {
            // Точка на окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(0, 5), 0 },

            // Точка внутри окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(4, 0), 1 },
            { new Circle2D(new Point2D(1, 1), 2), new Point2D(2, 2), Math.Abs(Math.Sqrt(2) - 2) },

            // Точка снаружи окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(0, 7), 2 },

            // Точка - центр окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(0, 0), 5 },
        };
    }

    [Theory]
    [MemberData(nameof(DistanceToPointCircleTestData))]

    public void Can_distance_circle_to_circle(Circle2D a, Circle2D b, double expected)
    {
        Assert.Equal(expected, a.DistanceTo(b));
    }

    public static TheoryData<Circle2D, Circle2D, double> DistanceToPointCircleTestData()
    {
        return new TheoryData<Circle2D, Circle2D, double>()
        {
            // Расстояние = 1
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(0, 10), 2), 3 },

            // Окружности пересекаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 6), 0 },

            // Окружности соприкасаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 5), 0 },

            // Окружность внутри другой
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(0, 0), 6), 0 },
            { new Circle2D(new Point2D(0, 0), 100), new Circle2D(new Point2D(10, 10), 6), 0 },
        };
    }

    [Theory]
    [MemberData(nameof(ContainsPointTestData))]

    public void Can_cirlce_contain_point_in(Circle2D circle, Point2D point, bool expected)
    {
        Assert.Equal(expected, circle.Contains(point));
    }

    public static TheoryData<Circle2D, Point2D, bool> ContainsPointTestData()
    {
        return new TheoryData<Circle2D, Point2D, bool>()
        {
            // Внутри окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(1, 1), true },

            // Центр окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(0, 0), true },

            // За окружностью
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(6, 0), false },

            // На окружности
            { new Circle2D(new Point2D(0, 0), 5), new Point2D(0, 5), false },
        };
    }

    [Theory]
    [MemberData(nameof(CirclesIntersectsTestData))]

    public void Can_circle_intersect_with_another_cirlce(Circle2D a, Circle2D b, bool expected)
    {
        Assert.Equal(expected, a.IntersectsWith(b));
    }

    public static TheoryData<Circle2D, Circle2D, bool> CirclesIntersectsTestData()
    {
        return new TheoryData<Circle2D, Circle2D, bool>()
        {
            // Пересекаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 6), true },

            // Не пересекаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 3), false },

            // Соприкосаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 5), false },

            // Внутри
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(3, 0), 3), true },
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(0, 0), 3), true },
        };
    }

    [Theory]
    [MemberData(nameof(ContainsCricleTestData))]

    public void Can_cricle_contain_another_cirlce(Circle2D a, Circle2D b, bool expected)
    {
        Assert.Equal(expected, a.Contains(b));
    }

    public static TheoryData<Circle2D, Circle2D, bool> ContainsCricleTestData()
    {
        return new TheoryData<Circle2D, Circle2D, bool>()
        {
            // Внутри
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(3, 0), 3), true },

            // Центры совпадают
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(0, 0), 5), true },

            // Одинаковые круги
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(0, 0), 10), true },

            // Внутренний круг касается окружности: а.радиус = расстояние между центрами + b.радиус
            { new Circle2D(new Point2D(0, 0), 10), new Circle2D(new Point2D(5, 0), 5), true },

            // Не пересекаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(11, 0), 5), false },

            // Касаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(10, 0), 5), false },

            // Пересекаются
            { new Circle2D(new Point2D(0, 0), 5), new Circle2D(new Point2D(5, 0), 5), false },
        };
    }
}