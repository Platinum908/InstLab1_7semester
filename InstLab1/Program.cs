interface IGraphicObject
{
    void SetName(string name);
    string GetName();
    IGraphicObject Clone();
}

abstract class GraphicObject : IGraphicObject
{
    protected string _name;

    public void SetName(string name) => _name = name;
    public string GetName() => _name;

    public abstract IGraphicObject Clone();
}

class Circle : GraphicObject
{
    public double Radius { get; set; }

    public Circle() { }
    public Circle(Circle source)
    {
        _name = source._name;
        Radius = source.Radius;
    }

    public override IGraphicObject Clone() => new Circle(this);
}

class Rectangle : GraphicObject
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle() { }
    public Rectangle(Rectangle source)
    {
        _name = source._name;
        Width = source.Width;
        Height = source.Height;
    }

    public override IGraphicObject Clone() => new Rectangle(this);
}

class Line : GraphicObject
{
    public double X1 { get; set; }
    public double Y1 { get; set; }
    public double X2 { get; set; }
    public double Y2 { get; set; }

    public Line() { }
    public Line(Line source)
    {
        _name = source._name;
        X1 = source.X1;
        Y1 = source.Y1;
        X2 = source.X2;
        Y2 = source.Y2;
    }

    public override IGraphicObject Clone() => new Line(this);
}

class Text : GraphicObject
{
    public string Content { get; set; }

    public Text() { }
    public Text(Text source)
    {
        _name = source._name;
        Content = source.Content;
    }

    public override IGraphicObject Clone() => new Text(this);
}

class GraphicEditorClient
{
    static void Main(string[] args)
    {
        IGraphicObject originalCircle = new Circle();
        originalCircle.SetName("Original Circle");
        ((Circle)originalCircle).Radius = 5.0;

        IGraphicObject originalRectangle = new Rectangle();
        originalRectangle.SetName("Original Rectangle");
        ((Rectangle)originalRectangle).Width = 10.0;
        ((Rectangle)originalRectangle).Height = 20.0;

        IGraphicObject originalLine = new Line();
        originalLine.SetName("Original Line");
        ((Line)originalLine).X1 = 0.0;
        ((Line)originalLine).Y1 = 0.0;
        ((Line)originalLine).X2 = 10.0;
        ((Line)originalLine).Y2 = 10.0;

        IGraphicObject originalText = new Text();
        originalText.SetName("Original Text");
        ((Text)originalText).Content = "Hello, World!";

        IGraphicObject clonedCircle = originalCircle.Clone();
        clonedCircle.SetName("Cloned Circle");

        IGraphicObject clonedRectangle = originalRectangle.Clone();
        clonedRectangle.SetName("Cloned Rectangle");
        ((Rectangle)clonedRectangle).Width = 15.0;

        IGraphicObject clonedLine = originalLine.Clone();
        clonedLine.SetName("Cloned Line");
        ((Line)clonedLine).X2 = 20.0;

        IGraphicObject clonedText = originalText.Clone();
        clonedText.SetName("Cloned Text");
        ((Text)clonedText).Content = "Cloned Hello, World!";

        Console.WriteLine("=== Circles ===");
        Console.WriteLine($"Original: {originalCircle.GetName()}, Radius: {((Circle)originalCircle).Radius}");
        Console.WriteLine($"Clone: {clonedCircle.GetName()}, Radius: {((Circle)clonedCircle).Radius}");

        Console.WriteLine("\n=== Rectangles ===");
        Console.WriteLine($"Original: {originalRectangle.GetName()}, Width: {((Rectangle)originalRectangle).Width}, Height: {((Rectangle)originalRectangle).Height}");
        Console.WriteLine($"Clone: {clonedRectangle.GetName()}, Width: {((Rectangle)clonedRectangle).Width}, Height: {((Rectangle)clonedRectangle).Height}");

        Console.WriteLine("\n=== Lines ===");
        Console.WriteLine($"Original: {originalLine.GetName()}, X2: {((Line)originalLine).X2}");
        Console.WriteLine($"Clone: {clonedLine.GetName()}, X2: {((Line)clonedLine).X2}");

        Console.WriteLine("\n=== Texts ===");
        Console.WriteLine($"Original: {originalText.GetName()}, Content: {((Text)originalText).Content}");
        Console.WriteLine($"Clone: {clonedText.GetName()}, Content: {((Text)clonedText).Content}");
    }
}