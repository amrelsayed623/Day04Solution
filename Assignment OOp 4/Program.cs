using System;

#region Part 1

// Q1 
class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Add(int a, int b, int c) => a + b + c;
    public double Add(double a, double b) => a + b;
}

// Q2 
class Rectangle
{
    int width;
    int height;

    public Rectangle()
    {
        width = 0; height = 0;
    }

    public Rectangle(int w, int h)
    {
        width = w; height = h;
    }

    public Rectangle(int v)
    {
        width = v; height = v;
    }
}

// Q3 
class ComplexNumber
{
    public double Real { get; set; }
    public double Imag { get; set; }

    public ComplexNumber(double r, double i)
    {
        Real = r;
        Imag = i;
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        => new ComplexNumber(a.Real + b.Real, a.Imag + b.Imag);

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        => new ComplexNumber(a.Real - b.Real, a.Imag - b.Imag);
}

// Q4 
class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }
}

class Manager : Employee
{
    public override void Work()
    {
        base.Work();
        Console.WriteLine("Manager is managing");
    }
}

// Q5 
class BaseClass
{
    public virtual void DisplayMessage()
    {
        Console.WriteLine("Message from BaseClass");
    }
}

class DerivedClass1 : BaseClass
{
    public override void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass1");
    }
}

class DerivedClass2 : BaseClass
{
    public new void DisplayMessage()
    {
        Console.WriteLine("Message from DerivedClass2");
    }
}

#endregion

#region Part 2 — Duration Class

class Duration
{
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public int Seconds { get; set; }

    // Constructors
    public Duration(int h, int m, int s)
    {
        Hours = h; Minutes = m; Seconds = s;
        Normalize();
    }

    public Duration(int totalSeconds)
    {
        Hours = totalSeconds / 3600;
        totalSeconds %= 3600;
        Minutes = totalSeconds / 60;
        Seconds = totalSeconds % 60;
        Normalize();
    }

    // Normalize time
    void Normalize()
    {
        if (Seconds >= 60)
        {
            Minutes += Seconds / 60;
            Seconds %= 60;
        }

        if (Minutes >= 60)
        {
            Hours += Minutes / 60;
            Minutes %= 60;
        }
    }

    // Overrides
    public override string ToString()
    {
        return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
    }

    public override bool Equals(object obj)
    {
        Duration d = obj as Duration;
        if (d == null) return false;
        return Hours == d.Hours && Minutes == d.Minutes && Seconds == d.Seconds;
    }

    public override int GetHashCode()
    {
        return Hours ^ Minutes ^ Seconds;
    }

    // Convert to total seconds
    int TotalSeconds()
    {
        return Hours * 3600 + Minutes * 60 + Seconds;
    }

    // Operator Overloading
    public static Duration operator +(Duration d1, Duration d2)
        => new Duration(d1.TotalSeconds() + d2.TotalSeconds());

    public static Duration operator +(Duration d, int seconds)
        => new Duration(d.TotalSeconds() + seconds);

    public static Duration operator +(int seconds, Duration d)
        => new Duration(d.TotalSeconds() + seconds);

    public static Duration operator ++(Duration d)
        => new Duration(d.Hours, d.Minutes + 1, d.Seconds);

    public static Duration operator --(Duration d)
        => new Duration(d.Hours, d.Minutes - 1, d.Seconds);

    public static Duration operator -(Duration d1, Duration d2)
        => new Duration(d1.TotalSeconds() - d2.TotalSeconds());

    // Comparisons
    public static bool operator >(Duration d1, Duration d2)
        => d1.TotalSeconds() > d2.TotalSeconds();

    public static bool operator <(Duration d1, Duration d2)
        => d1.TotalSeconds() < d2.TotalSeconds();

    public static bool operator >=(Duration d1, Duration d2)
        => d1.TotalSeconds() >= d2.TotalSeconds();

    public static bool operator <=(Duration d1, Duration d2)
        => d1.TotalSeconds() <= d2.TotalSeconds();

    public static bool operator true(Duration d)
        => d.TotalSeconds() > 0;

    public static bool operator false(Duration d)
        => d.TotalSeconds() <= 0;

    // Cast to DateTime
    public static explicit operator DateTime(Duration d)
    {
        return new DateTime(1, 1, 1).AddSeconds(d.TotalSeconds());
    }
}

#endregion


