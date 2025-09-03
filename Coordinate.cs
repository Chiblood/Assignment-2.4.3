class Coordinate
{
    public double X { get; set; }
    public double Y { get; set; }
    public string Quadrant
    {
        get
        {
            if (X == 0 && Y == 0) return "at the Origin";
            if (Y == 0 && X != 0) return "on the positive X axis";
            if (Y == 0 && X < 0) return "on the negative X axis";
            if (X == 0 && Y > 0) return "on the positive Y axis";
            if (X == 0 && Y < 0) return "on the negative Y axis";
            if (X > 0 && Y > 0) return "in the First Quadrant";
            if (X < 0 && Y > 0) return "in the Second Quadrant";
            if (X < 0 && Y < 0) return "in the Third Quadrant";
            if (X > 0 && Y < 0) return "in the Fourth Quadrant";
            return "Unknown";
        }
    }
}