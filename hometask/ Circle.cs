namespace hometask;

public class  Circle
{
    private double radius;
    
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public Circle()
    {
        
    }

    public void SetRadius(double radius)
    {
        this.radius = radius;
    }

    public double GetRadius()
    {
        return radius;
    }

    public double GetArea()
    {
        return Math.PI * radius * radius;
    }
     public double GetDiameter()
    {
        return radius * 2;
    }

    public double GetCircumference()
    {
        return 2 * Math.PI * radius;
    }
}
