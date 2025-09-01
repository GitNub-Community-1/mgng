using System;

namespace T2;

public static class Treg
{
    static double pi = 3.14;
    public static double CalcCircleArea(double radius)
    {
        return pi * radius * pi * radius;
    }
    public static double CalcCirclePerimetr(double radius)
    {
        return 2 * (pi * radius);
    }
}
