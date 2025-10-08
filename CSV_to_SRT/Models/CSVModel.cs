using CsvHelper.Configuration.Attributes;

namespace CSV_to_SRT.Models
{
	public class CsvModel
	{
		[Index(0)]
		public string Timing { get; set; }
		
		[Index(1)]
		public string Text { get; set; }
	}
}
