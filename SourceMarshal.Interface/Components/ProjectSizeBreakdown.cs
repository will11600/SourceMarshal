using SourceMarshal.Application;
using Spectre.Console;
using Spectre.Console.Rendering;
using System.Globalization;

namespace SourceMarshal.Interface.Components;

internal sealed class ProjectSizeBreakdown : ILiveComponent<IProjectAnalysis>
{
    private readonly BreakdownChart _chart;

    private readonly Padder _padder;

    public Padding Padding
    {
        get => (Padding)_padder.Padding!;
        set => _padder.Padding = value;
    }

    public ProjectSizeBreakdown()
    {
        _chart = new()
        {
            ValueFormatter = FormatValue,
            Culture = CultureInfo.CurrentCulture
        };

        _padder = new(_chart, new(1));
    }

    private static string FormatValue(double value, CultureInfo culture)
    {
        return value.ToString("P", culture);
    }

    public void Update(IReadOnlyCollection<IProjectAnalysis> analyzers)
    {
        _chart.Data.Clear();
        PopulateChart(analyzers, Theme.Colors.Palette());
    }

    public Measurement Measure(RenderOptions options, int maxWidth)
    {
        return ((IRenderable)_padder).Measure(options, maxWidth);
    }

    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        return ((IRenderable)_padder).Render(options, maxWidth);
    }

    private void PopulateChart(IReadOnlyCollection<IProjectAnalysis> analyses, IEnumerable<Color> legendColors)
    {
        ReadOnlySpan<Color> colors = [.. legendColors];
        int oneLessLength = colors.Length - 1;

        var shares = CalculateSizeShares(analyses);

        double total = 0;

        for (int i = 0; i < oneLessLength && shares.MoveNext(); i++)
        {
            var (key, value) = shares.Current;
            total += value;
            _chart.AddItem(key, value, colors[i]);
        }

        if (total < 1.0)
        {
            _chart.AddItem("Other", 1.0 - total, colors[^1]);
        }
    }

    private static IEnumerator<(string key, double share)> CalculateSizeShares(IReadOnlyCollection<IProjectAnalysis> analyses)
    {
        double fracTotal = analyses.Sum(ByteCountOf);
        foreach (IProjectAnalysis analyzer in analyses.OrderByDescending(ByteCountOf))
        {
            yield return (analyzer.Source.Name, analyzer.ByteCount / fracTotal);
        }
    }

    private static long ByteCountOf(IProjectAnalysis analysis)
    {
        return analysis.ByteCount;
    }
}
