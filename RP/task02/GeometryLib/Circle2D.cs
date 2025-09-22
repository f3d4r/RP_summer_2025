using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib;
public class Circle2D
{
    public Circle2D(Point2D center, double radius)
    {
        if (radius < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius), "Радиус не может быть меньше нуля");
        }

        Center = center;
        Radius = radius;
    }

    public Point2D Center { get; }

    public double Radius { get; }

    public double Diameter => 2 * Radius;

    public double Circumference => 2 * Math.PI * Radius;

    public double Area => Math.PI * Radius * Radius;

    public double DistanceTo(Point2D p)
    {
        double distanceToCenter = Center.DistanceTo(p);
        return Math.Abs(distanceToCenter - Radius);
    }

    public double DistanceTo(Circle2D p)
    {
        double centerDistance = Center.DistanceTo(p.Center);
        return Math.Max(0, (centerDistance - Radius) - p.Radius);
    }

    public bool Contains(Point2D p)
    {
        return Center.DistanceTo(p) < Radius;
    }

    public bool IntersectsWith(Circle2D other)
    {
        double centerDistance = Center.DistanceTo(other.Center);
        return centerDistance < Radius + other.Radius;
    }

    public bool Contains(Circle2D other)
    {
        double centerDistance = Center.DistanceTo(other.Center);
        return Radius >= centerDistance + other.Radius;
    }
}