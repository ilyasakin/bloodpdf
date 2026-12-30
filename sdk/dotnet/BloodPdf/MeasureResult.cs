namespace BloodPdf;

/// <summary>
/// Result returned by <see cref="BloodPdfEngine.Measure(string, double?, RenderOptions?)"/>.
/// </summary>
public sealed class MeasureResult
{
    /// <summary>Height of the content on paper in PDF points, with the margins of <c>&lt;body&gt;</c>.</summary>
    public double HeightPt { get; }

    /// <summary>Diagnostic warnings emitted by the engine, if any.</summary>
    public IReadOnlyList<string> Warnings { get; }

    internal MeasureResult(double heightPt, IReadOnlyList<string> warnings)
    {
        HeightPt = heightPt;
        Warnings = warnings;
    }
}
