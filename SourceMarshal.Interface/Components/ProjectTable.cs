using SourceMarshal.Application;
using Spectre.Console;
using Spectre.Console.Rendering;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SourceMarshal.Interface.Components;

internal sealed class ProjectTable : ILiveComponent<IProjectAnalysis>
{
    private const long BytesPerMegabyte = 1_000_000;

    private const string DateFormat = "G";
    private const string CountFormat = "N0";
    private const string SizeFormat = "N2";

    private const int FileColumnIndex = 2;
    private const int SizeColumnIndex = 3;

    private readonly Table _table;

    public ProjectTable()
    {
        _table = new Table()
        {
            Expand = true,
            Title = new TableTitle("Projects", Theme.Styles.CoralPink),
            BorderStyle = Theme.Colors.CoralPink,
            Border = TableBorder.Horizontal
        };

        _table.AddTextColumn("Last Modified", Theme.Styles.FrenchGray);
        _table.AddTextColumn("Title", Theme.Styles.FrenchGray);
        _table.AddTextColumn("Files", Theme.Styles.VividSkyBlue);
        _table.AddTextColumn("Size (MB)", Theme.Styles.Amethyst);
    }

    public Measurement Measure(RenderOptions options, int maxWidth)
    {
        return ((IRenderable)_table).Measure(options, maxWidth);
    }

    public IEnumerable<Segment> Render(RenderOptions options, int maxWidth)
    {
        return ((IRenderable)_table).Render(options, maxWidth);
    }

    public void Update(IReadOnlyCollection<IProjectAnalysis> data)
    {
        _table.Rows.Clear();

        long totalFiles = 0;
        long totalBytes = 0;

        foreach (var analysis in data.OrderBy(NameOf))
        {
            var entry = EntryRow(analysis);
            totalFiles += analysis.FileCount;
            totalBytes += analysis.ByteCount;
            _table.AddRow(entry);
        }

        var columns = _table.Columns;
        columns[FileColumnIndex].Footer = CreateText(totalFiles, Theme.Styles.VividSkyBlue, CountFormat);
        columns[SizeColumnIndex].Footer = CreateText(Megabytes(totalBytes), Theme.Styles.Amethyst, SizeFormat);
    }

    private static IEnumerable<IRenderable> EntryRow(IProjectAnalysis analyzer)
    {
        yield return CreateText(analyzer.LastModified, Theme.Styles.FrenchGray, DateFormat);
        yield return new Text(analyzer.Source.Name, Theme.Styles.FrenchGray);
        yield return CreateText(analyzer.FileCount, Theme.Styles.VividSkyBlue, CountFormat);
        yield return CreateText(Megabytes(analyzer.ByteCount), Theme.Styles.Amethyst, SizeFormat);
    }

    private static Text CreateText<T>(T formattable, Style style, string? format = default) where T : IFormattable
    {
        string text = formattable.ToString(format, CultureInfo.CurrentCulture);
        return new Text(text, style);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double Megabytes(long totalBytes)
    {
        return (double)totalBytes / BytesPerMegabyte;
    }

    private static string NameOf(IProjectAnalysis analysis)
    {
        return analysis.Source.Name;
    }
}
