using Spectre.Console;

namespace SourceMarshal.Interface;

internal static class ConsoleExtensions
{
    public static Table AddTextColumn(this Table table, string title, Style? style = null)
    {
        ArgumentNullException.ThrowIfNull(table, nameof(table));
        Text text = new(title, style);
        TableColumn column = new(text);
        return table.AddColumn(column);
    }
}
