namespace task2;

public class Circle
{
    private double Radius{get;set;}
    private const double  PI = 3.14;

    public Circle(double radius)
    {
       Radius = radius; 
    }
    public Circle()
    {
        Radius = 0.0;
    }
   
    public double GetArea()
    {
        return PI * Radius * Radius;
    }
    public double GetDiameter()
    {
        int Diametr = Radius * 2;
        return Diametr;
    }
    public double GetCircumference()
    {
        int Circumference = 2 * PI * Radius;
        return Circumference;
    }

}