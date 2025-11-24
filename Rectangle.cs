using System;

namespace ShapeExample
{
    // Rectangle derived from Shape
    public class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        // Override CalculateArea
        public override double CalculateArea()
        {
            return Length * Width;
        }
    }
}
