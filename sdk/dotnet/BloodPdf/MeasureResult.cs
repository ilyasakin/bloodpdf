namespace BloodPdf;

/// <summary>
/// Result returned by <see cref="BloodPdfEngine.Measure(string, double?, RenderOptions?)"/>.
/// </summary>
public sealed class MeasureResult
{
    /// <summary>Height of the content in CSS px, before the print scale, with the margins of <c>&lt;body&gt;</c>.</summary>
    public double Height { get; }

    /// <summary>The elements with the attribute <see cref="RenderOptions.MeasureAttr"/>, in document order.</summary>
    public IReadOnlyList<ElementMeasurement> Measurements { get; }

    /// <summary>Diagnostic warnings emitted by the engine, if any.</summary>
    public IReadOnlyList<string> Warnings { get; }

    internal MeasureResult(double height, IReadOnlyList<ElementMeasurement> measurements, IReadOnlyList<string> warnings)
    {
        Height = height;
        Measurements = measurements;
        Warnings = warnings;
    }
}
