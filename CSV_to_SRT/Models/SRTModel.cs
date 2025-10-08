using CsvHelper.Configuration.Attributes;

namespace CSV_to_SRT.Models
{
	public class SrtModel
	{
		[Index(0)]
		public int Id { get; set; }

		[Index(1)]
		public string Timing { get; set; }
		
		[Index(2)]
		public string Text { get; set; }
	}
}
