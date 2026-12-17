using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Globalization;
using System.Text;

namespace AERION.WinForms.Services;

public static class CsvData
{
    public static DataTable Read(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Data file not found", path);
        using var reader = new StreamReader(path, Encoding.UTF8);
        var first = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(first)) throw new InvalidDataException("CSV file is empty");
        var columns = Split(first);
        var table = new DataTable();
        foreach (var name in columns) table.Columns.Add(name.Trim().TrimStart('﻿'));
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var values = Split(line);
            if (values.Count != columns.Count) throw new InvalidDataException("CSV column count does not match the header");
            table.Rows.Add(values.Cast<object>().ToArray());
        }
        return table;
    }

    private static List<string> Split(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else quoted = !quoted;
            }
            else if (c == ',' && !quoted)
            {
                values.Add(current.ToString());
                current.Clear();
            }
            else current.Append(c);
        }
        values.Add(current.ToString());
        return values;
    }

    public static decimal Number(DataRow row, string column)
    {
        return decimal.TryParse(row[column]?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : 0;
    }

    public static string Text(DataRow row, string column)
    {
        return row[column]?.ToString() ?? string.Empty;
    }

    public static List<(string Label, double Value)> Series(string file, string category, string number)
    {
        var data = Read(file);
        return data.Rows.Cast<DataRow>().Select(row =>
            (Text(row, category), (double)Number(row, number))).ToList();
    }
}
