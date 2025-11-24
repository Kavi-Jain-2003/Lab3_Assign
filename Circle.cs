using System;

namespace ShapeExample
{
    // Circle derived from Shape
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        // Override CalculateArea
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
