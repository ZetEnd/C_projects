
using System.Security.Cryptography.X509Certificates;
using System.Xml.Schema;

Console.WriteLine("Hello, World!");
/*
float func(float y, float x)
{
    return 1 + 2 * x * y + 2 * x;
}*/

class Runge_Kutta_methods{


    float y,x,h;
    float c0,c1,c2,c3, z;

    //float func;
    public Runge_Kutta_methods(float x, float y, float h)
    {
        this.x = x;
        this.y = y;
        this.h = h;
    }
    public void Func_out(out float XX, out float YY)
    {
        XX = x;
        YY = y;
    }
    /*public void Func_in(float func)
    {
        this.func = func;
    }*/

    public float func(float y, float x)
    {
        return 1 + 2 * x * y + 2 * x;
    }

    public float Go()
    {
        c0 = func(y,x);
        x = x + h / 2;
        c1 = func(x, y + h / 2 * c0);
        c2 = func(x, y + h / 2 * c1);
        x = x + h / 2;
        c3 = func(x, y + h * c2);

        y = y + (c0 + 2 * c1 + 2 * c2 + c3) * h / 6;

        return y;
    }
}
