using System;

public class Rectangle
{
    public double Length { get; set; }
    public double Width { get; set; }

    public double CalculateArea()
    {
        return Length * Width;
    }

    public static double CalculateArea(double length, double width)
    {
        return length * width;
    }

    // Example Function usage
   public double rectangleArea1 = CalculateArea(5.0, 3.0);
   
}

public class Program
{
    public static void Main(string[] args)
    {
        // Example Method usage
        Rectangle rectangle = new Rectangle { Length = 5.0, Width = 3.0 };
        double rectangleArea = rectangle.CalculateArea();
        Console.WriteLine($"Area of the rectangle: {rectangleArea}");
        
         Console.WriteLine($"Area of the rectangle: {rectangle.rectangleArea1}");
    }
}