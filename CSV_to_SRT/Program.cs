using CSV_to_SRT;
using CSV_to_SRT.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Diagnostics;
using System.Globalization;

var timer = Stopwatch.StartNew();
var csvLines = new List<CsvModel>();

var inputPath = Path.Combine(AppContext.BaseDirectory, "input.csv");
using (var reader = new StreamReader(inputPath))
using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
{
    HasHeaderRecord = false,
}))
{
    var records = csv.GetRecords<CsvModel>();
    csvLines.AddRange(records);
}

var outputPath = Path.Combine(AppContext.BaseDirectory, "output.csv");
using (var writer = new StreamWriter(outputPath))
using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
{
    Delimiter = "|",
    HasHeaderRecord = false,
    ShouldQuote = _ => false
}))
{
    csv.WriteRecords(csvLines.Select((item, index) => new SrtModel
    {
        Id = index + 1,
        Text = item.Text.Trim(),
        Timing = item.Timing.TimeFormatter(index < csvLines.Count - 1
            ? csvLines[index + 1].Timing
            : item.Timing)
    }));
}

timer.Stop();
Console.WriteLine($"Execution took {timer.ElapsedMilliseconds} ms.");
