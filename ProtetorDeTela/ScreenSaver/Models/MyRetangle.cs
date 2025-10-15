using System.Runtime.InteropServices;

namespace Models.BaseShapes;

public class MyRetangle : Shape
{
    //Atributos
   
    //Construtores
    public MyRetangle(int x, int y, Color color, int width, int height) : base(x, y, color, width,height){}
   
    //Metodos
        
    public void Draw(Graphics g)
    {
        using var brush = new SolidBrush(ColorShape);
        g.FillRectangle(brush, x: X, y: Y, width: Width, height: Height);
    }
}