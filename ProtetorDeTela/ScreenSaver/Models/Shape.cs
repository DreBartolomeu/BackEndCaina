namespace Models.BaseShapes;

public abstract class Shape
{
    //Atributos
    protected int X;
    protected int Y;
    protected int SpeedX;
    protected int SpeedY;
    protected int Width;
    protected int Height;
    protected Color ColorShape;

    //Construtor
    public Shape(int x, int y, Color color, int width, int height)
    {
        X = x;
        Y = y;
        SpeedX = 16;
        SpeedY = 16;
        Width = width;
        Height = height;
        ColorShape = color;
    }
    //Métodos
    public void Move(int xLimit, int yLimit)
    {
        if (X > xLimit - Width || X < 0)
            SpeedX = -SpeedX;

        if (Y > yLimit - Height || Y < 0)
            SpeedY = -SpeedY;

            
            X += SpeedX;
            Y += SpeedY;
    }
    //To String
    public override string ToString()
    {
        return $"Pos X: {X}, Pos Y: {Y}, Cor: {ColorShape}";
    }
}

//Desafio: toda vez que ele bater na borda ele muda de cor.