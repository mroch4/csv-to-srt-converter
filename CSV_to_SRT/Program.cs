using System.Diagnostics;
using CSV_to_SRT;
using CSV_to_SRT.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

var timer = Stopwatch.StartNew();
var csvLines = new List<CsvModel>();

var readConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
{
	HasHeaderRecord = false,
};

var inputPath = Path.Combine(AppContext.BaseDirectory, "input.csv");
using (var reader = new StreamReader(inputPath))
using (var csv = new CsvReader(reader, readConfiguration))
{
	var records = csv.GetRecords<CsvModel>();
	csvLines.AddRange(records);
}

var srtLines = csvLines.Select((item, index) =>
{
	var nextItemIndex = index < csvLines.Count - 1 ? index + 1 : index;
	var nextItemTiming = csvLines.ElementAt(nextItemIndex).Timing;

	return new SrtModel
    {
		Id = index + 1,
		Text = item.Text.Trim(),
		Timing = item.Timing.TimeFormatter(nextItemTiming)
	};
});

var writeConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture)
{
	Delimiter = "|",
	HasHeaderRecord = false,
	ShouldQuote = args => false
};

var outputPath = Path.Combine(AppContext.BaseDirectory, "output.csv");
using (var writer = new StreamWriter(outputPath))
using (var csv = new CsvWriter(writer, writeConfiguration))
{
	csv.WriteRecords(srtLines);
}

timer.Stop();
Console.WriteLine($"Execution took {timer.ElapsedMilliseconds} ms.");
