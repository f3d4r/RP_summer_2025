using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib;

public readonly struct Point2D(double x, double y)
{
    public double X { get; } = x;

    public double Y { get; } = y;

    public double DistanceTo(Point2D otherPoint)
    {
        double x = X - otherPoint.X;
        double y = Y - otherPoint.Y;
        return Math.Sqrt(x * x + y * y);
    }
}