// See https://aka.ms/new-console-template for more information
using System.Security.Cryptography.X509Certificates;
using System.IO;
Console.WriteLine("Hello, World!");

List<float[]> result = new List<float[]>();

float[] floats = new float[] { 1, 2, 3};

for(int b = 0; b < 5; b++)
{
result.Add(floats);
}

Console.WriteLine($"ите {result[2][2]} ee {result.Count}");


Console.WriteLine("Введите t0 tk dt");
float t0 = (float)Convert.ToDouble(Console.ReadLine());
float tk = (float)Convert.ToDouble(Console.ReadLine());
float dt = (float)Convert.ToDouble(Console.ReadLine());

TRungeKutta Runge = new TRungeKutta(t0,tk,dt);


float Rsafe_CP = 20;
float X_CP = 0;
float Y_CP = 0;

TCommandPost CPost = new TCommandPost(Rsafe_CP, X_CP, Y_CP);

float Rmax_RLS = 100;
float X_RLS = 0;
float Y_RLS = 0;
TRLS RLS = new TRLS(X_RLS, Y_RLS, Rmax_RLS);
TSimulator Simulation = new TSimulator(Runge, CPost, RLS);

int i = 0, k = 0;
while (i==k)
{
    Console.WriteLine("Кого хотите создать? 0-самолет, 1,2-ракету");
    int j = Convert.ToInt32(Console.ReadLine());
    if(j == 0){

        Console.WriteLine("ВВедите X Y V");
        float x = (float)Convert.ToDouble(Console.ReadLine());
        float y = (float)Convert.ToDouble(Console.ReadLine());
        float v = (float)Convert.ToDouble(Console.ReadLine());

        Simulation.CreateTarget(TTargetType.Aircraft, x, y, v);
    }
    else if(j == 1){
        Console.WriteLine("ВВедите X Y V");
        float x = (float)Convert.ToDouble(Console.ReadLine());
        float y = (float)Convert.ToDouble(Console.ReadLine());
        float v = (float)Convert.ToDouble(Console.ReadLine());

        Simulation.CreateTarget(TTargetType.Missile_1, x, y, v);

    }
    else if (j == 2){
        Console.WriteLine("ВВедите X Y V A");
        float x = (float)Convert.ToDouble(Console.ReadLine());
        float y = (float)Convert.ToDouble(Console.ReadLine());
        float v = (float)Convert.ToDouble(Console.ReadLine());
        float a = (float)Convert.ToDouble(Console.ReadLine());

        Simulation.CreateTarget(TTargetType.Missile_2, x, y, v, a);
    }

    k++;
    Console.WriteLine("хотите продолжить? 1 - да, !1 - я устал");
    int go = Convert.ToInt32(Console.ReadLine());
    if (go == 1) i++;
}
Simulation.Run();
struct TPoint
{
    public float X;
    public float Y;
}
enum TTargetType
{
    Missile_1, Aircraft, Missile_2
}
abstract class TPosObject
{
    protected TPoint CurPosition;
    protected float CurTime;
    public TPoint InitPosition;

    public abstract float[] RightParts(float[] State_vector);

    public List<float[]> Vector = new List<float[]>();

    public void Move(float amount)
    {
        CurTime = amount;
    }
}
class TCommandPost
{
    public TCommandPost(float Rsafe,float X,float Y)
    {
        SafetyDistance = Rsafe;
        this.X = X;
        this.Y = Y;
    }
    public float SafetyDistance, X, Y;
    public void Move(float amount) { }
}
class TRLS : TPosObject
{
    public TRLS(float X, float Y,float Rmax)
    {
        InitPosition.X = X;
        InitPosition.Y = Y;
        this.RMax = Rmax;
    }
    public float RMax, Distance, Peleng;
    public bool Measure(float amount, TTargetType type)
    {
        return true;
    }
    public override float[] RightParts(float[] State_vector) {
        float[] RP = new float[State_vector.Length];

        return RP;
    }

}
abstract class TTarget : TPosObject
{
    public float V, Course;
    public TTargetType TargetType;
}
class TAiracraft : TTarget
{

    public TAiracraft(float X, float Y, float V, float Course)
    {
        InitPosition.X = X;
        InitPosition.Y = Y;
        this.V = V;
        this.Course = Course;
        TargetType = TTargetType.Aircraft;

    }
    //public float[] RP = new float[2];
    public override float[] RightParts(float[] State_vector)
    {
        float[] RP = new float[State_vector.Length];

        RP[0] = State_vector[2] * (float)(Math.Cos(Course));
        RP[1] = State_vector[2] * (float)(Math.Sin(Course));


        return RP;

    }
}
class TMissile_1 : TTarget
{
    const float Cx = 5, S = 2, ro = 4;
    float P, Xdrag, m, dm;
    public TMissile_1(float X, float Y, float V, float Course)
    {
        InitPosition.X = X;
        InitPosition.Y = Y;
        this.V = V;
        this.Course = Course;
        TargetType = TTargetType.Missile_1;
    }

    public override float[] RightParts(float[] State_vector)
    {

        float[] RP = new float[State_vector.Length];

        float Xdrug = (float)(Cx * ro * Math.Pow(State_vector[2], 2) / 2);

        RP[0] = State_vector[2] * (float)(Math.Cos(Course));
        RP[1] = State_vector[2] * (float)(Math.Sin(Course));
        RP[2] = (P - Xdrag) / m;

        return RP;
    }
}
class TMissile_2 : TTarget
{
    float A;
    public TMissile_2(float X, float Y, float V, float Course, float A)
    {
        InitPosition.X = X;
        InitPosition.Y = Y;
        this.V = V;
        this.Course = Course;
        this.A = A;
        TargetType = TTargetType.Missile_2;
    }
    public override float[] RightParts(float[] State_vector) //float Y, float X, float V
    {
        float[] RP = new float[State_vector.Length];

        RP[0] = State_vector[2] * (float)(Math.Cos(Course));
        RP[1] = State_vector[2] * (float)(Math.Sin(Course));
        RP[2] = A;
        return RP;
    }
}
class TSimulator
{
    StreamWriter FT;
    TRungeKutta RungeKutta;
    public TSimulator(TRungeKutta Runge, TCommandPost CP, TRLS RLS, string path_file = @"C:\Users\ptimo\Desktop\LR@2.txt")
    {
        FT = new StreamWriter(path_file);
        this.CP = CP;
        this.RLS = RLS;
        this.RungeKutta = Runge;
        CountTarget = 0;
        T0 = Runge.t0;
        Tk = Runge.tk;
        dt = Runge.dt;
        CurTime = 0;
    }
    public float T0, Tk, dt, CurTime;
    int CountTarget;

    List<TTarget> Targets = new List<TTarget>();

    TCommandPost CP;

    TRLS RLS;

    public void Run()
    {
        float[] vector;

        for (int i = 0; i< Targets.Count; i++)
        {
            vector = new float[3] { Targets[i].InitPosition.X, Targets[i].InitPosition.Y, Targets[i].V };
            Targets[i].Vector = RungeKutta.Integrate(Targets[i].RightParts, vector);

            FT.WriteLine($"dddddd{Targets[i].Vector.Count}");
            for (int j = 0; j< Targets[i].Vector.Count; j++)
            {
                if (Math.Sqrt(Math.Pow(Targets[i].Vector[j][0] - RLS.InitPosition.X, 2) + Math.Pow(Targets[i].Vector[j][1] - RLS.InitPosition.Y, 2)) <= RLS.RMax)
                {
                    FT.WriteLine($"Peleng, time:{CurTime}, Target {i} is {Targets[i].TargetType}. Position: X:{Targets[i].Vector[j][0]}, Y:{Targets[i].Vector[j][1]}, V:{Targets[i].Vector[j][2]}");
                }
                CurTime = CurTime + dt;

                if (Math.Sqrt(Math.Pow(Targets[i].Vector[j][0] - CP.X, 2) + Math.Pow(Targets[i].Vector[j][1] - CP.Y, 2)) >= CP.SafetyDistance)
                {
                    FT.WriteLine($"CP IS DEASTROYED ");
                    continue;
                }
            }
            CurTime = 0;
        }
        FT.Close();
    }

    public void CreateTarget(TTargetType target, float X, float Y, float V, float A = 0)
    {
        float K = (float)Math.Atan2((Y-CP.Y),(X - CP.X));

        if (target == TTargetType.Aircraft)
        {
            Targets.Add(new TAiracraft(X,Y,V,K));
            CountTarget++;
        }
        else if (target == TTargetType.Missile_1)
        {
            Targets.Add(new TMissile_1(X, Y, V, K));
            CountTarget++;
        }
        else if (target == TTargetType.Missile_2)
        {
            Targets.Add(new TMissile_2(X, Y, V, K, A));
            CountTarget++;
        }
        else { Console.WriteLine("Wrong Type"); }
    }
}


abstract class TIntegrator
{
    public float t0, tk, dt, CurTime;

    public delegate float[] func(float[] State_vector);
    public abstract List<float[]> Integrate(func RP, float[] State_vector);

    public abstract float[] OneStep(float h, func function, float[] State_vector);
}
class TRungeKutta : TIntegrator
{
    public TRungeKutta(float t0, float tk, float dt)
    {
        this.t0 = t0;
        this.tk = tk;
        this.dt = dt;
        //function = RP;
        //this.State_vector = State_vector;
    }

    public override List<float[]> Integrate(func RP, float[] vector) // интегрирование, цикл для вычисления i+1 ветора состояния
    {
        func function = RP;
        float[] State_vector = vector;

        List<float[]> result = new List<float[]>();

        result.Add(State_vector);

        CurTime = t0;
        while (CurTime < tk)
        {
            //CurTime = CurTime + dt;
            float[] step = OneStep(dt, RP, State_vector);
            result.Add(step);
            State_vector = step;
            CurTime = CurTime + dt;
        }

        return result;
    }
    public override float[] OneStep(float h, func function, float[] State_vector)//на вход дискрет - на выходе кетор состояния  i+1
    {

        float c0, c1, c2, c3, k0, k1, k2, k3, m0, m1, m2, m3;

        float[] results = new float[State_vector.Length];

        float[] number_0 = { State_vector[0], State_vector[1], State_vector[2] };

        c0 = function(number_0)[0] * h;
        k0 = function(number_0)[1] * h;
        m0 = function(number_0)[2] * h;

        float[] number_1 = { State_vector[0] + c0 / 2, State_vector[1] + k0 / 2, State_vector[2] + m0 / 2 };
        c1 = function(number_1)[0] * h;
        k1 = function(number_1)[1] * h;
        m1 = function(number_1)[2] * h;

        float[] number_2 = { State_vector[0] + c1 / 2, State_vector[1] + k1 / 2, State_vector[2] + m1 / 2 };

        c2 = function(number_2)[0] * h;
        k2 = function(number_2)[1] * h;
        m2 = function(number_2)[2] * h;

        float[] number_3 = { State_vector[0] + c2, State_vector[1] + k2, State_vector[2] + m2 };

        c3 = function(number_3)[0] * h;
        k3 = function(number_3)[1] * h;
        m3 = function(number_3)[2] * h;


        results[0] = State_vector[0] + (c1 + 2 * c1 + 2 * c2 + c3) / 6;
        results[1] = State_vector[1] + (k1 + 2 * k1 + 2 * k2 + k3) / 6;
        results[2] = State_vector[2] + (m1 + 2 * m1 + 2 * m2 + m3) / 6;

        return results;
    }
}