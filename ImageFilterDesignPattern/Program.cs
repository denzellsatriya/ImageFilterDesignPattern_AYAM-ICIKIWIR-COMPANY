using System;

//CREATIONAL PATTERN: FACTORY METHOD
public interface IImageFilter
{
    void Apply(string imageName);
}

public class GrayscaleFilter : IImageFilter
{
    public void Apply(string img) => Console.WriteLine($"- Efek Hitam-Putih pada: {img}");
}

public class SepiaFilter : IImageFilter
{
    public void Apply(string img) => Console.WriteLine($"- Efek Sepia pada: {img}");
}

public static class FilterFactory
{
    public static IImageFilter CreateFilter(string type)
    {
        if (type.ToUpper() == "GRAYSCALE") return new GrayscaleFilter();
        return new SepiaFilter(); 
    }
}

//STRUCTURAL PATTERN: DECORATOR
public abstract class FilterDecorator : IImageFilter
{
    protected readonly IImageFilter _wrappedFilter;
    protected FilterDecorator(IImageFilter filter) => _wrappedFilter = filter;
    public virtual void Apply(string img) => _wrappedFilter.Apply(img);
}

public class BlurDecorator : FilterDecorator
{
    public BlurDecorator(IImageFilter filter) : base(filter) { }
    public override void Apply(string img)
    {
        base.Apply(img); 
        Console.WriteLine("-> Ditumpuk efek BLUR");
    }
}

public class BrightnessDecorator : FilterDecorator
{
    public BrightnessDecorator(IImageFilter filter) : base(filter) { }
    public override void Apply(string img)
    {
        base.Apply(img); 
        Console.WriteLine("-> Ditumpuk efek BRIGHTNESS");
    }
}

//BEHAVIORAL PATTERN: STRATEGY
public interface IBlurStrategy
{
    void ExecuteBlur();
}

public class BoxBlurStrategy : IBlurStrategy
{
    public void ExecuteBlur() => Console.WriteLine("[Box Blur]: Proses cepat & hemat baterai.");
}

public class GaussianBlurStrategy : IBlurStrategy
{
    public void ExecuteBlur() => Console.WriteLine("[Gaussian Blur]: Proses berat & detail.");
}

public class SmartBlurFilter
{
    private IBlurStrategy _strategy;
    public void SetStrategy(IBlurStrategy strategy) => _strategy = strategy;
    public void ApplyBlur() => _strategy?.ExecuteBlur(); 
}

// MAIN PROGRAM
public class Program
{
    public static void Main(string[] args)
    {
        string fileFoto = "telkom.png";

        Console.WriteLine("--- CREATIONAL (FACTORY METHOD) ---");
        FilterFactory.CreateFilter("SEPIA").Apply(fileFoto); 

        Console.WriteLine("\n--- STRUCTURAL (DECORATOR LAYER) ---");
        IImageFilter fotoBerlapis = new BrightnessDecorator(
                                        new BlurDecorator(
                                            FilterFactory.CreateFilter("GRAYSCALE")
                                        )
                                    );
        fotoBerlapis.Apply(fileFoto);

        Console.WriteLine("\n--- BEHAVIORAL (STRATEGY ADAPTIF) ---");
        SmartBlurFilter mesinBlur = new SmartBlurFilter();

        mesinBlur.SetStrategy(true ? new BoxBlurStrategy() : new GaussianBlurStrategy());
        mesinBlur.ApplyBlur();
    }
}